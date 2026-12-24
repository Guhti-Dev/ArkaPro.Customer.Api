using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClients.Interfaces;

public interface IGetClientsHandler
{
    Task<GetClientsResult> HandleAsync(GetClientsQuery query, CancellationToken cancellationToken = default);
}
