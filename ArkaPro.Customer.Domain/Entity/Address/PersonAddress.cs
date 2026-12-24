namespace ArkaPro.Customer.Domain.Entity.Address;

public class PersonAddress
{
    public Guid PersonId { get; private set; }
    public Person.Person? Person { get; private set; }
    public Guid AddressId { get; private set; }
    public Address? Address { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private PersonAddress() { }

    public static PersonAddress Create(Person.Person person, Address address)
    {
        return new PersonAddress
        {
            PersonId = person.Id,
            Person = person,
            AddressId = address.Id,
            Address = address,
            CreatedAt = DateTime.UtcNow
        };
    }
}
