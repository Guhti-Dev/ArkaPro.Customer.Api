namespace ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;

public record GetClientByIdQuery(Guid ClientId, Guid BusinessId);
