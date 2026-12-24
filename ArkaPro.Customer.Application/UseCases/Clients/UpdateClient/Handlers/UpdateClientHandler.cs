using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Mappers;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Handlers;

public class UpdateClientHandler : IUpdateClientHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClientHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, ICacheInvalidator invalidator)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
        _invalidator = invalidator;
    }

    public async Task HandleAsync(UpdateClientCommand command, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(command.ClientId, cancellationToken);

        if (client is null || client.BusinessId != command.BusinessId)
            throw new NotFoundException("Cliente não encontrado.");

        client.Person!.UpdateName(command.Name);

        var (contacts, documents, addresses) = UpdateClientMapper.ToEntities(command, client.Person);

        await _clientRepository.UpdatePersonDataAsync(client.Person, contacts, documents, addresses, cancellationToken);

        await _unitOfWork.CommitAsync(cancellationToken);
        await _invalidator.ClientChangedAsync(command.BusinessId, cancellationToken);
    }
}
