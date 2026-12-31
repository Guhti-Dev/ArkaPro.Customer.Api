using FluentValidation;
using FluentValidation.Results;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Validators;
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
    private readonly IDocumentRepository _documents;

    public UpdateClientHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, ICacheInvalidator invalidator, IDocumentRepository documents)
    {
        _documents = documents;
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
        _invalidator = invalidator;
    }

    public async Task HandleAsync(UpdateClientCommand command, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(command.ClientId, cancellationToken);

        if (client is null || client.BusinessId != command.BusinessId)
            throw new NotFoundException("Cliente não encontrado.");

        // Cliente único por empresa: outro cliente daqui com o mesmo documento (ele mesmo não conta)
        var duplicated = new List<ValidationFailure>();
        for (var i = 0; i < (command.Documents?.Count ?? 0); i++)
        {
            var number = command.Documents![i].Number;
            if (!string.IsNullOrWhiteSpace(number) &&
                await _documents.ClientDocumentExistsAsync(command.BusinessId, number, client.Id, cancellationToken))
                duplicated.Add(new ValidationFailure($"Documents[{i}].Number", RegisterClientValidator.DuplicatedMessage));
        }
        if (duplicated.Count > 0) throw new ValidationException(duplicated);

        client.Person!.UpdateName(command.Name);

        var (contacts, documents, addresses) = UpdateClientMapper.ToEntities(command, client.Person);

        await _clientRepository.UpdatePersonDataAsync(client.Person, contacts, documents, addresses, cancellationToken);

        await _unitOfWork.CommitAsync(cancellationToken);
        await _invalidator.ClientChangedAsync(command.BusinessId, cancellationToken);
    }
}
