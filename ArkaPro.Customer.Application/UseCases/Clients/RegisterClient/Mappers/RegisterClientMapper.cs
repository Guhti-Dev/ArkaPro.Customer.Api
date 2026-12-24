using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Mappers;

public static class RegisterClientMapper
{
    public static (Person person, Client client) ToEntities(RegisterClientCommand command)
    {
        var person = Person.Create(command.Name);

        foreach (var addr in command.Addresses)
        {
            var address = Address.Create(addr.PostalCode, addr.PublicPlace, addr.Number, addr.City, addr.State, addr.Country, addr.Complement);
            person.PersonAddresses.Add(PersonAddress.Create(person, address));
        }

        foreach (var contact in command.Contacts)
        {
            var c = contact.Type == ContactType.Email
                ? Contact.CreateEmail(contact.Value, contact.IsPrimary)
                : Contact.CreatePhone(contact.Value, contact.IsPrimary);
            person.PersonContacts.Add(PersonContact.Create(person.Id, c));
        }

        foreach (var doc in command.Documents)
        {
            var d = Document.Create(doc.Number, doc.Type, doc.IsPrimary);
            person.PersonDocuments.Add(PersonDocument.Create(person.Id, d));
        }

        var client = Client.Create(person, command.BusinessId);
        client.OperationalUnits.Add(ClientOperationalUnit.Create(client.Id, command.OperationalUnitId));
        person.Clients.Add(client);

        return (person, client);
    }

    public static RegisterClientResult ToResult(Person person, Client client) =>
        new(client.Id, person.Id);
}
