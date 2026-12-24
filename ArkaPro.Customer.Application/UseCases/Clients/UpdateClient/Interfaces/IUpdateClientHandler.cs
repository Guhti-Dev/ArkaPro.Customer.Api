using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Interfaces;

public interface IUpdateClientHandler
{
    Task HandleAsync(UpdateClientCommand command, CancellationToken cancellationToken = default);
}
