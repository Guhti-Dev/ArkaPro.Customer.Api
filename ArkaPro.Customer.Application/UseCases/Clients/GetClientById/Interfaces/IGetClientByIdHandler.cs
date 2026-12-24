using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Interfaces;

public interface IGetClientByIdHandler
{
    Task<GetClientByIdResult> HandleAsync(GetClientByIdQuery query, CancellationToken cancellationToken = default);
}
