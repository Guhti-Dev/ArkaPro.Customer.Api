using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Interfaces;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Handlers;

public class UpdateMyProfileHandler : IUpdateMyProfileHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IPersonRepository _repo;
    private readonly IUnitOfWork _uow;

    public UpdateMyProfileHandler(IPersonRepository repo, IUnitOfWork uow, ICacheInvalidator invalidator)
    {
        _repo = repo;
        _uow  = uow;
        _invalidator = invalidator;
    }

    public async Task HandleAsync(UpdateMyProfileCommand cmd, CancellationToken cancellationToken = default)
    {
        var person = await _repo.GetByUserIdAsync(cmd.UserId, cancellationToken)
            ?? throw new NotFoundException("Usuário não encontrado.");

        person.UpdateName(cmd.Name);

        // Telefone: atualiza o existente, cria se não houver; vazio remove o vínculo.
        var phoneLink = person.PersonContacts.FirstOrDefault(pc => pc.Contact?.Type == ContactType.Phone);
        if (!string.IsNullOrWhiteSpace(cmd.Phone))
        {
            if (phoneLink?.Contact is not null)
                phoneLink.Contact.UpdateValue(cmd.Phone);
            else
                person.PersonContacts.Add(PersonContact.Create(person.Id, Contact.CreatePhone(cmd.Phone)));
        }
        else if (phoneLink is not null)
        {
            person.PersonContacts.Remove(phoneLink);
        }

        // Endereço pessoal: atualiza o existente ou cria um novo se algum campo foi informado.
        var address = person.PersonAddresses.Select(pa => pa.Address).FirstOrDefault(a => a is not null);
        if (address is not null)
        {
            address.Update(cmd.PostalCode, cmd.PublicPlace, cmd.Number, cmd.Complement,
                           cmd.Neighborhood, cmd.City, cmd.State);
        }
        else if (new[] { cmd.PostalCode, cmd.PublicPlace, cmd.Number, cmd.City, cmd.State }
                     .Any(v => !string.IsNullOrWhiteSpace(v)))
        {
            var created = Address.Create(
                cmd.PostalCode ?? string.Empty,
                cmd.PublicPlace ?? string.Empty,
                cmd.Number ?? string.Empty,
                cmd.City ?? string.Empty,
                cmd.State ?? string.Empty,
                "Brasil",
                cmd.Complement,
                cmd.Neighborhood);
            person.PersonAddresses.Add(PersonAddress.Create(person, created));
        }

        await _uow.CommitAsync(cancellationToken);
        await _invalidator.UserProfileChangedAsync(cmd.UserId, cancellationToken);
    }
}
