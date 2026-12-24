using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;

namespace ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Mappers;

public static class UpdateClientMapper
{
    public static (List<PersonContact> contacts, List<PersonDocument> documents, List<(PersonAddress pa, Address addr)> addresses)
        ToEntities(UpdateClientCommand command, Person person)
    {
        var contacts = command.Contacts.Select(c =>
        {
            var contact = c.Type == ContactType.Email
                ? Contact.CreateEmail(c.Value, c.IsPrimary)
                : Contact.CreatePhone(c.Value, c.IsPrimary);
            return PersonContact.Create(person.Id, contact);
        }).ToList();

        var documents = command.Documents.Select(d =>
        {
            var doc = Document.Create(d.Number, d.Type, d.IsPrimary);
            return PersonDocument.Create(person.Id, doc);
        }).ToList();

        var addresses = command.Addresses.Select(a =>
        {
            var addr = Address.Create(a.PostalCode, a.PublicPlace, a.Number, a.City, a.State, a.Country, a.Complement);
            var pa   = PersonAddress.Create(person, addr);
            return (pa, addr);
        }).ToList();

        return (contacts, documents, addresses);
    }
}
