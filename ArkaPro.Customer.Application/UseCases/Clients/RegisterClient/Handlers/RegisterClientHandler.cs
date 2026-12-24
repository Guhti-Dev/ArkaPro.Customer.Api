using ArkaPro.Customer.Application.Caching;
using FluentValidation;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Mappers;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Handlers;

public class RegisterClientHandler : IRegisterClientHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IClientRepository _clientRepository;
    private readonly IValidator<RegisterClientCommand> _validator;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterClientHandler(
        IClientRepository clientRepository,
        IValidator<RegisterClientCommand> validator,
        IUnitOfWork unitOfWork, ICacheInvalidator invalidator)
    {
        _clientRepository = clientRepository;
        _validator = validator;
        _unitOfWork = unitOfWork;
        _invalidator = invalidator;
    }

    public async Task<RegisterClientResult> HandleAsync(
        RegisterClientCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var ouBelongsToBusiness = await _clientRepository.OperationalUnitBelongsToBusinessAsync(
            command.OperationalUnitId, command.BusinessId, cancellationToken);

        if (!ouBelongsToBusiness)
            throw new DomainException("Unidade operacional não pertence à empresa informada.");

        var (person, client) = RegisterClientMapper.ToEntities(command);

        await _clientRepository.AddAsync(person, client, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        await _invalidator.ClientChangedAsync(command.BusinessId, cancellationToken);

        return RegisterClientMapper.ToResult(person, client);
    }
}
