using ArkaPro.Customer.Domain.Common;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;

namespace ArkaPro.Customer.Domain.Interfaces;

public interface IClientRepository
{
    /// <summary>A unidade é da empresa? (em cache: unidade → empresa nunca muda)</summary>
    Task<bool> OperationalUnitBelongsToBusinessAsync(Guid operationalUnitId, Guid businessId, CancellationToken cancellationToken = default);

    /// <summary>Empresa dona da unidade, ou null se ela não existe (em cache, como acima).</summary>
    Task<Guid?> GetBusinessIdByOperationalUnitAsync(Guid operationalUnitId, CancellationToken cancellationToken = default);
    Task AddAsync(Person person, Client client, CancellationToken cancellationToken = default);
    Task<List<Client>> GetByOperationalUnitAsync(Guid businessId, Guid operationalUnitId, CancellationToken cancellationToken = default);

    /// <summary>Busca paginada: texto no nome ou telefone, período pela data de cadastro.</summary>
    Task<PagedList<Client>> SearchAsync(Guid businessId, Guid operationalUnitId, ListFilter filter, CancellationToken cancellationToken = default);
    Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdatePersonDataAsync(Person person, List<PersonContact> contacts, List<PersonDocument> documents, List<(PersonAddress pa, Address addr)> addresses, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, string>> GetNamesByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
