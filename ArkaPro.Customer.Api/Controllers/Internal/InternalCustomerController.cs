using Microsoft.AspNetCore.Mvc;
using ArkaPro.Customer.Api.Security;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Internal;

namespace ArkaPro.Customer.Api.Controllers.Internal;

/// <summary>
/// Leituras dos outros serviços do domínio (Business e Order): clientes do orçamento, nomes
/// para listas, busca por nome, usuários e documentos. Rede interna + chave de quem chama.
/// </summary>
[ApiController]
[Route("internal")]
[InternalApiKey(ConfigKey = "Business:InboundApiKey,Order:InboundApiKey")]
[ApiExplorerSettings(IgnoreApi = true)]
public class InternalCustomerController : ControllerBase
{
    private readonly ClientDirectory _directory;
    private readonly IDocumentRepository _documents;

    public InternalCustomerController(ClientDirectory directory, IDocumentRepository documents)
    {
        _directory = directory;
        _documents = documents;
    }

    /// <summary>Cliente com contatos, documento e primeiro endereço (404 se não existe).</summary>
    [HttpGet("clients/{clientId:guid}")]
    public async Task<IActionResult> Client(Guid clientId, CancellationToken ct)
    {
        var card = await _directory.GetCardAsync(clientId, ct);
        return card is null ? NotFound() : Ok(card);
    }

    /// <summary>Nomes dos clientes informados (listas de orçamentos, painel, relatórios).</summary>
    [HttpPost("clients/names")]
    public async Task<List<ClientNameDto>> Names([FromBody] ClientNamesRequest request, CancellationToken ct) =>
        await _directory.GetNamesAsync(request.Ids ?? [], ct);

    /// <summary>Ids dos clientes da empresa cujo nome contém <paramref name="q"/>.</summary>
    [HttpGet("businesses/{businessId:guid}/clients/search")]
    public async Task<List<Guid>> Search(Guid businessId, [FromQuery] string? q, CancellationToken ct) =>
        await _directory.SearchIdsAsync(businessId, q ?? string.Empty, ct);

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> User(Guid userId, CancellationToken ct)
    {
        var user = await _directory.GetUserAsync(userId, ct);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>Dos usuários informados, os ativos (avisos de resposta do orçamento).</summary>
    [HttpPost("users/active")]
    public async Task<List<Guid>> ActiveUsers([FromBody] List<Guid> userIds, CancellationToken ct) =>
        await _directory.FilterActiveUsersAsync(userIds ?? [], ct);

    /// <summary>Documento já cadastrado para alguma pessoa?</summary>
    [HttpGet("documents/exists")]
    public async Task<IActionResult> DocumentExists([FromQuery] string number, CancellationToken ct) =>
        Ok(new { exists = !string.IsNullOrWhiteSpace(number) && await _documents.IsDocumentExist(number, ct) });
}

/// <summary>
/// ArkaPro.App.Api: conta nova (cadastro do Auth, só a pessoa e o usuário) e a checagem do CPF
/// do cadastro. Rede interna + App:InboundApiKey.
/// </summary>
[ApiController]
[Route("internal")]
[InternalApiKey(ConfigKey = "App:InboundApiKey")]
[ApiExplorerSettings(IgnoreApi = true)]
public class InternalAppController : ControllerBase
{
    private readonly UserProvisioning _provisioning;
    private readonly IDocumentRepository _documents;
    private readonly ClientDirectory _directory;
    private readonly UserLifecycle _lifecycle;

    public InternalAppController(UserProvisioning provisioning, IDocumentRepository documents, ClientDirectory directory, UserLifecycle lifecycle)
    {
        _provisioning = provisioning;
        _documents    = documents;
        _directory    = directory;
        _lifecycle    = lifecycle;
    }

    /// <summary>Desativa o usuário (exclusão da própria conta: os dados ficam). Idempotente.</summary>
    [HttpPost("app/users/{userId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid userId, CancellationToken ct) =>
        await _lifecycle.SetActiveAsync(userId, active: false, ct) ? NoContent() : NotFound();

    /// <summary>Reativa o usuário (painel). Idempotente.</summary>
    [HttpPost("app/users/{userId:guid}/reactivate")]
    public async Task<IActionResult> Reactivate(Guid userId, CancellationToken ct) =>
        await _lifecycle.SetActiveAsync(userId, active: true, ct) ? NoContent() : NotFound();

    /// <summary>O que a exclusão do usuário apagaria aqui (nada muda).</summary>
    [HttpGet("app/users/{userId:guid}/deletion-preview")]
    public async Task<IActionResult> DeletionPreview(Guid userId, CancellationToken ct) =>
        await _lifecycle.PurgeAsync(userId, execute: false, ct) is { } result ? Ok(result) : NotFound();

    /// <summary>Apaga o usuário de vez: USUARIO, PESSOA (se não for cliente de ninguém), contatos, endereços, documentos e foto.</summary>
    [HttpDelete("app/users/{userId:guid}")]
    public async Task<IActionResult> Purge(Guid userId, CancellationToken ct) =>
        await _lifecycle.PurgeAsync(userId, execute: true, ct) is { } result ? Ok(result) : NotFound();

    /// <summary>Usuário já criado? (o Auth repete o cadastro depois de uma resposta perdida)</summary>
    [HttpGet("app/users/{userId:guid}")]
    public async Task<IActionResult> User(Guid userId, CancellationToken ct)
    {
        var user = await _directory.GetUserAsync(userId, ct);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>Pessoa + usuário com o id da conta do Auth. 201 criou, 200 já existia.</summary>
    [HttpPost("users")]
    public async Task<IActionResult> Provision([FromBody] ProvisionUserRequest request, CancellationToken ct) =>
        await _provisioning.ProvisionAsync(request, ct)
            ? StatusCode(StatusCodes.Status201Created, new { userId = request.UserId })
            : Ok(new { userId = request.UserId });

    /// <summary>Documento já cadastrado para alguma pessoa? (CPF do cadastro)</summary>
    [HttpGet("app/documents/exists")]
    public async Task<IActionResult> DocumentExists([FromQuery] string number, CancellationToken ct) =>
        Ok(new { exists = !string.IsNullOrWhiteSpace(number) && await _documents.IsDocumentExist(number, ct) });
}

/// <summary>Só o Business: exclusão de empresa.</summary>
[ApiController]
[Route("internal")]
[InternalApiKey(ConfigKey = "Business:InboundApiKey")]
[ApiExplorerSettings(IgnoreApi = true)]
public class InternalBusinessCallsController : ControllerBase
{
    private readonly CustomerPurge _purge;

    public InternalBusinessCallsController(CustomerPurge purge) => _purge = purge;

    /// <summary>Exclusão (ou prévia) dos clientes e usuários da empresa.</summary>
    [HttpPost("purge")]
    public async Task<PurgeResult> Purge([FromBody] PurgeRequest request, CancellationToken ct) =>
        await _purge.RunAsync(request, ct);
}

/// <summary>ArkaPro.Financial.Api: cliente final no título (mesmo contrato do monólito).</summary>
[ApiController]
[Route("internal/financial/businesses/{businessId:guid}")]
[InternalApiKey(ConfigKey = "Financial:InboundApiKey")]
[ApiExplorerSettings(IgnoreApi = true)]
public class InternalFinancialController : ControllerBase
{
    private readonly ClientDirectory _directory;

    public InternalFinancialController(ClientDirectory directory) => _directory = directory;

    [HttpGet("clients/{clientId:guid}")]
    public async Task<IActionResult> Client(Guid businessId, Guid clientId, CancellationToken ct)
    {
        var client = await _directory.GetFinancialAsync(businessId, clientId, ct);
        return client is null ? NotFound() : Ok(client);
    }
}
