namespace ArkaPro.Customer.Domain.Entity.Client;

public class ClientOperationalUnit
{
    public Guid ClientId { get; private set; }
    public Client? Client { get; private set; }
    /// <summary>Unidade (ArkaPro.Business.Api). Referência externa, sem FK.</summary>
    public Guid OperationalUnitId { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public Guid? CreatedByUserId { get; private set; }

    private ClientOperationalUnit() { }

    public static ClientOperationalUnit Create(Guid clientId, Guid operationalUnitId)
    {
        return new ClientOperationalUnit
        {
            ClientId = clientId,
            OperationalUnitId = operationalUnitId,
            CreatedAt = DateTime.UtcNow
        };
    }
}
