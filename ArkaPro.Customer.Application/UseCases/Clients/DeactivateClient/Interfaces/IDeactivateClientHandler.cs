using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Interfaces;

public interface IDeactivateClientHandler
{
    Task HandleAsync(DeactivateClientCommand command, CancellationToken cancellationToken = default);
}
