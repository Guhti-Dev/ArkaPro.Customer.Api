using ArkaPro.Customer.Domain.Exceptions;

namespace ArkaPro.Customer.Domain.Entity.Person;

public class Person
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public PersonStatus Status { get; private set; }

    /// <summary>
    /// KEY da foto de perfil no storage (não é URL). A URL de leitura é montada
    /// sob demanda pelo IStorageService — mesmo padrão de BusinessProfile.LogoUrl.
    /// </summary>
    public string? ProfilePhotoUrl { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? UpdatedByUserId { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public Guid? DeletedByUserId { get; private set; }
    public bool IsDeleted { get; private set; }

    public User.User? User { get; set; }
    public List<Client.Client> Clients { get; private set; } = new();
    public List<Address.PersonAddress> PersonAddresses { get; private set; } = new();
    public List<Contact.PersonContact> PersonContacts { get; private set; } = new();
    public List<Document.PersonDocument> PersonDocuments { get; private set; } = new();

    private Person() { }

    public static Person Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome é obrigatório.");

        return new Person
        {
            Id        = Guid.NewGuid(),
            Name      = name.Trim(),
            Status    = PersonStatus.Active,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome é obrigatório.");

        Name      = name.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetProfilePhotoUrl(string? photoKey)
    {
        ProfilePhotoUrl = string.IsNullOrWhiteSpace(photoKey) ? null : photoKey.Trim();
        UpdatedAt       = DateTime.UtcNow;
    }
}
