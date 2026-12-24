using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Contracts;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Interfaces;

namespace ArkaPro.Customer.Api.Controllers.Session;

/// <summary>Dados da sessão (usuário, plano, empresa e unidades). O BFF chama no login e ao reabrir o app.</summary>
[ApiController]
[Route("api/session")]
[Produces("application/json")]
[Authorize]
public class SessionController : ControllerBase
{
    private readonly IGetSessionHandler _handler;

    public SessionController(IGetSessionHandler handler) => _handler = handler;

    [HttpGet]
    [ProducesResponseType(typeof(SessionResult), StatusCodes.Status200OK)]
    public async Task<SessionResult> Get(CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        Guid.TryParse(User.FindFirstValue("business_id"), out var businessId);
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue(JwtRegisteredClaimNames.Email);
        return await _handler.HandleAsync(userId, businessId, email, ct);
    }
}
