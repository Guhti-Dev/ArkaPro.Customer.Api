using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Interfaces;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Handlers;

public class DeactivateClientHandler : IDeactivateClientHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateClientHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, ICacheInvalidator invalidator)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
        _invalidator = invalidator;
    }

    public async Task HandleAsync(DeactivateClientCommand command, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(command.ClientId, cancellationToken);

        if (client is null || client.BusinessId != command.BusinessId)
            throw new NotFoundException("Cliente não encontrado.");

        client.Deactivate();

        await _unitOfWork.CommitAsync(cancellationToken);
        await _invalidator.ClientChangedAsync(command.BusinessId, cancellationToken);
    }
}
