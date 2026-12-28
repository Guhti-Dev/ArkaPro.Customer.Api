namespace ArkaPro.Customer.Domain.Entity.User;

public class User
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public Person.Person? Person { get; private set; }
    // Login (senha, Google, redefinição) fica no ArkaPro.Auth.Api: CONTA.CD_CONTA = CD_USUARIO

    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? UpdatedByUserId { get; private set; }

    private User() { }

    /// <summary>Conta desativada (o próprio usuário pediu a exclusão): os dados ficam, o acesso não.</summary>
    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive  = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        if (IsActive) return;
        IsActive  = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public static User Create(Person.Person person) => Create(person, Guid.NewGuid());

    /// <summary>Usuário com o id da conta no ArkaPro.Auth.Api (o mesmo nos dois serviços).</summary>
    public static User Create(Person.Person person, Guid id)
    {
        return new User
        {
            Id = id,
            PersonId = person.Id,
            Person = person,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
