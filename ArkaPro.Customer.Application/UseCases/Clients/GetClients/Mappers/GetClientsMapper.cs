using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;
using ArkaPro.Customer.Domain.Common;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClients.Mappers;

public static class GetClientsMapper
{
    public static GetClientsResult ToResult(List<Client> clients) =>
        new(clients.Select(ToDto).ToList(), clients.Count);

    public static GetClientsResult ToResult(PagedList<Client> page, ListFilter filter) =>
        new(page.Items.Select(ToDto).ToList(),
            page.TotalCount,
            filter.IsPaged ? filter.SafePage : null,
            filter.IsPaged ? filter.SafePageSize : null);

    private static GetClientDto ToDto(Client client)
    {
        var phone = client.Person!.PersonContacts
            .Select(pc => pc.Contact)
            .FirstOrDefault(c => c?.Type == ContactType.Phone)?.Value;

        var address = client.Person.PersonAddresses
            .Select(pa => pa.Address)
            .FirstOrDefault();

        return new GetClientDto(
            client.Id,
            client.Person.Name,
            phone,
            address?.City,
            address?.State,
            client.IsActive,
            address is not null && new[] { address.PostalCode, address.PublicPlace, address.City }
                .Any(v => !string.IsNullOrWhiteSpace(v))
        );
    }
}
