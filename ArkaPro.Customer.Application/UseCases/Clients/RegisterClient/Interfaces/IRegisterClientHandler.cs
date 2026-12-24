using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Interfaces;

public interface IRegisterClientHandler
{
    Task<RegisterClientResult> HandleAsync(RegisterClientCommand command, CancellationToken cancellationToken = default);
}
