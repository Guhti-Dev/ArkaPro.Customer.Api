namespace ArkaPro.Customer.Domain.Entity.Client;

public class Client
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Person.Person? Person { get; private set; }
    /// <summary>Empresa (ArkaPro.Business.Api). Referência externa, sem FK.</summary>
    public Guid BusinessId { get; private set; }
    public ClientStatus Status { get; private set; }
    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? UpdatedByUserId { get; private set; }

    public List<ClientOperationalUnit> OperationalUnits { get; private set; } = new();

    private Client() { }

    public static Client Create(Person.Person person, Guid businessId)
    {
        return new Client
        {
            Id = Guid.NewGuid(),
            PersonId = person.Id,
            Person = person,
            BusinessId = businessId,
            Status = ClientStatus.Active,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Deactivate()
    {
        IsActive = false;
        Status = ClientStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }
}
