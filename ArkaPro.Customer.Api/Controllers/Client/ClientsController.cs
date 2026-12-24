using ArkaPro.Customer.Api.Controllers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Interfaces;

namespace ArkaPro.Customer.Api.Controllers.Client;

[ApiController]
[Route("api/clients")]
[Produces("application/json")]
[Authorize]
public class ClientsController : ControllerBase
{
    private readonly IRegisterClientHandler _registerHandler;
    private readonly IGetClientsHandler _getClientsHandler;
    private readonly IGetClientByIdHandler _getClientByIdHandler;
    private readonly IDeactivateClientHandler _deactivateHandler;
    private readonly IUpdateClientHandler _updateHandler;

    public ClientsController(
        IRegisterClientHandler registerHandler,
        IGetClientsHandler getClientsHandler,
        IGetClientByIdHandler getClientByIdHandler,
        IDeactivateClientHandler deactivateHandler,
        IUpdateClientHandler updateHandler)
    {
        _registerHandler = registerHandler;
        _getClientsHandler = getClientsHandler;
        _getClientByIdHandler = getClientByIdHandler;
        _deactivateHandler = deactivateHandler;
        _updateHandler = updateHandler;
    }

    /// <summary>Cadastra um novo cliente vinculado à empresa e unidade operacional</summary>
    /// <param name="body">Dados do cliente</param>
    /// <param name="operationalUnitId">ID da unidade operacional (header X-Operational-Unit-Id)</param>
    /// <param name="cancellationToken"></param>
    /// <response code="201">Cliente cadastrado com sucesso</response>
    /// <response code="400">Erro de validação</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="422">Unidade operacional não pertence à empresa</response>
    [HttpPost]
    [ProducesResponseType(typeof(RegisterClientResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] RegisterClientBody body,  [FromHeader(Name = "X-Operational-Unit-Id")] Guid operationalUnitId, CancellationToken cancellationToken)
    {
        var businessId = Guid.Parse(User.FindFirstValue("business_id")!);

        var command = new RegisterClientCommand(
            businessId,
            operationalUnitId,
            body.Name,
            body.Documents,
            body.Contacts,
            body.Addresses);

        var result = await _registerHandler.HandleAsync(command, cancellationToken);

        return Created($"/api/clients/{result.ClientId}", result);
    }

    /// <summary>Lista todos os clientes da unidade operacional</summary>
    /// <param name="operationalUnitId">ID da unidade operacional (header X-Operational-Unit-Id)</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">Lista retornada com sucesso</response>
    /// <response code="401">Não autenticado</response>
    [HttpGet]
    [ProducesResponseType(typeof(GetClientsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromHeader(Name = "X-Operational-Unit-Id")] Guid operationalUnitId,
        [FromQuery] ListQueryParams list,
        CancellationToken cancellationToken)
    {
        var businessId = Guid.Parse(User.FindFirstValue("business_id")!);
        var result = await _getClientsHandler.HandleAsync(new GetClientsQuery(businessId, operationalUnitId, list.ToFilter()), cancellationToken);
        return Ok(result);
    }

    /// <summary>Retorna todos os dados de um cliente pelo ID</summary>
    /// <param name="id">ID do cliente</param>
    /// <param name="cancellationToken"></param>
    /// <response code="200">Dados retornados com sucesso</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="404">Cliente não encontrado ou não pertence à empresa</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetClientByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var businessId = Guid.Parse(User.FindFirstValue("business_id")!);
        var result = await _getClientByIdHandler.HandleAsync(new GetClientByIdQuery(id, businessId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Atualiza os dados de um cliente</summary>
    /// <param name="id">ID do cliente</param>
    /// <param name="body">Novos dados do cliente</param>
    /// <param name="cancellationToken"></param>
    /// <response code="204">Cliente atualizado com sucesso</response>
    /// <response code="400">Erro de validação</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="404">Cliente não encontrado ou não pertence à empresa</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClientBody body, CancellationToken cancellationToken)
    {
        var businessId = Guid.Parse(User.FindFirstValue("business_id")!);

        var command = new UpdateClientCommand(
            id,
            businessId,
            body.Name,
            body.Documents,
            body.Contacts,
            body.Addresses);

        await _updateHandler.HandleAsync(command, cancellationToken);
        return NoContent();
    }

    /// <summary>Desativa um cliente (soft delete)</summary>
    /// <param name="id">ID do cliente</param>
    /// <param name="cancellationToken"></param>
    /// <response code="204">Cliente desativado com sucesso</response>
    /// <response code="401">Não autenticado</response>
    /// <response code="404">Cliente não encontrado ou não pertence à empresa</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var businessId = Guid.Parse(User.FindFirstValue("business_id")!);
        await _deactivateHandler.HandleAsync(new DeactivateClientCommand(id, businessId), cancellationToken);
        return NoContent();
    }
}
