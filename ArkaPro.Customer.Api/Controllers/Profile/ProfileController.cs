using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Interfaces;

namespace ArkaPro.Customer.Api.Controllers.Profile;

/// <summary>Perfil do usuário logado (dados pessoais e foto).</summary>
[ApiController]
[Route("api/profile")]
[Produces("application/json")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IGetMyProfileHandler       _getHandler;
    private readonly IUpdateMyProfileHandler    _updateHandler;
    private readonly IUploadProfilePhotoHandler _uploadPhotoHandler;
    private readonly IRemoveProfilePhotoHandler _removePhotoHandler;

    public ProfileController(
        IGetMyProfileHandler       getHandler,
        IUpdateMyProfileHandler    updateHandler,
        IUploadProfilePhotoHandler uploadPhotoHandler,
        IRemoveProfilePhotoHandler removePhotoHandler)
    {
        _getHandler         = getHandler;
        _updateHandler      = updateHandler;
        _uploadPhotoHandler = uploadPhotoHandler;
        _removePhotoHandler = removePhotoHandler;
    }

    // O "sub" do JWT chega mapeado para NameIdentifier (MapInboundClaims padrão).
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    private Guid CurrentBusinessId => Guid.Parse(User.FindFirstValue("business_id")!);

    /// <summary>Retorna os dados do usuário logado</summary>
    [HttpGet]
    [ProducesResponseType(typeof(GetMyProfileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _getHandler.HandleAsync(new GetMyProfileQuery(CurrentUserId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Atualiza os dados do usuário logado (e-mail e CPF não são alteráveis)</summary>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        [FromBody] UpdateMyProfileBody body,
        CancellationToken cancellationToken)
    {
        await _updateHandler.HandleAsync(new UpdateMyProfileCommand(
            CurrentUserId,
            body.Name, body.Phone,
            body.PostalCode, body.PublicPlace, body.Number,
            body.Complement, body.Neighborhood, body.City, body.State), cancellationToken);
        return NoContent();
    }

    /// <summary>Faz upload da foto de perfil</summary>
    [HttpPost("photo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadProfilePhotoResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadPhoto(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Nenhum arquivo enviado.");

        var allowed = new[] { "image/png", "image/jpeg", "image/jpg", "image/webp" };
        if (!allowed.Contains(file.ContentType.ToLower()))
            return BadRequest("Formato não suportado. Use PNG, JPG ou WebP.");

        if (file.Length > 2 * 1024 * 1024)
            return BadRequest("Arquivo muito grande. Máximo: 2MB.");

        await using var stream = file.OpenReadStream();
        var result = await _uploadPhotoHandler.HandleAsync(
            new UploadProfilePhotoCommand(CurrentUserId, CurrentBusinessId, stream, file.FileName, file.ContentType),
            cancellationToken);

        return Ok(result);
    }

    /// <summary>Remove a foto de perfil</summary>
    [HttpDelete("photo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemovePhoto(CancellationToken cancellationToken)
    {
        await _removePhotoHandler.HandleAsync(new RemoveProfilePhotoCommand(CurrentUserId), cancellationToken);
        return NoContent();
    }
}

public record UpdateMyProfileBody(
    string  Name,
    string? Phone,
    string? PostalCode,
    string? PublicPlace,
    string? Number,
    string? Complement,
    string? Neighborhood,
    string? City,
    string? State
);
