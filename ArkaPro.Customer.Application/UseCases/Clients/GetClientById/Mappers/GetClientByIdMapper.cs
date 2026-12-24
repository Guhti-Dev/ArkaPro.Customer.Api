using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;
using ArkaPro.Customer.Domain.Entity.Client;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Mappers;

public static class GetClientByIdMapper
{
    public static GetClientByIdResult ToResult(Client client) =>
        new(
            client.Id,
            client.Person!.Name,
            client.Status,
            client.IsActive,
            client.CreatedAt,
            client.Person.PersonContacts
                .Select(pc => new GetClientByIdContactDto(pc.Contact!.Type, pc.Contact.Value, pc.Contact.IsPrimary))
                .ToList(),
            client.Person.PersonDocuments
                .Select(pd => new GetClientByIdDocumentDto(pd.Document!.Type, pd.Document.Number, pd.Document.IsPrimary))
                .ToList(),
            client.Person.PersonAddresses
                .Select(pa => new GetClientByIdAddressDto(
                    pa.Address!.PostalCode,
                    pa.Address.PublicPlace,
                    pa.Address.Number,
                    pa.Address.Complement,
                    pa.Address.City,
                    pa.Address.State,
                    pa.Address.Country))
                .ToList()
        );
}
