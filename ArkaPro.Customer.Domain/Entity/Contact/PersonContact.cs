namespace ArkaPro.Customer.Domain.Entity.Contact;

public class PersonContact
{
    public Guid PersonId { get; private set; }
    public Person.Person? Person { get; private set; }
    public Guid ContactId { get; private set; }
    public Contact? Contact { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private PersonContact() { }

    public static PersonContact Create(Guid personId, Contact contact) =>
        new()
        {
            PersonId  = personId,
            ContactId = contact.Id,
            Contact   = contact,
            CreatedAt = DateTime.UtcNow,
        };
}
