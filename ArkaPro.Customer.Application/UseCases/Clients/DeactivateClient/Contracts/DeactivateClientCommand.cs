namespace ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Contracts;

public record DeactivateClientCommand(Guid ClientId, Guid BusinessId);
