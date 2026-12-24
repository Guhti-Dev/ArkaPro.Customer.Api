using ArkaPro.Customer.Domain.Common;
using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;
    private readonly IBusinessDirectory _businesses;

    public ClientRepository(AppDbContext context, IBusinessDirectory businesses)
    {
        _context    = context;
        _businesses = businesses;
    }

    public async Task<bool> OperationalUnitBelongsToBusinessAsync(
        Guid operationalUnitId,
        Guid businessId,
        CancellationToken cancellationToken = default)
    {
        // Checagem de toda requisição multi-empresa (listas, painel, relatórios…): vem do cache
        return await GetBusinessIdByOperationalUnitAsync(operationalUnitId, cancellationToken) == businessId;
    }

    /// <summary>Unidade → empresa vem do ArkaPro.Business.Api (em cache: nunca muda).</summary>
    public Task<Guid?> GetBusinessIdByOperationalUnitAsync(Guid operationalUnitId, CancellationToken cancellationToken = default) =>
        _businesses.GetBusinessIdByUnitAsync(operationalUnitId, cancellationToken);

    public async Task AddAsync(Person person, Client client, CancellationToken cancellationToken = default)
    {
        await _context.Persons.AddAsync(person, cancellationToken);
        await _context.Clients.AddAsync(client, cancellationToken);
    }

    public async Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonContacts)
                    .ThenInclude(pc => pc.Contact)
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonDocuments)
                    .ThenInclude(pd => pd.Document)
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonAddresses)
                    .ThenInclude(pa => pa.Address)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task UpdatePersonDataAsync(
        Person person,
        List<PersonContact> contacts,
        List<PersonDocument> documents,
        List<(PersonAddress pa, Address addr)> addresses,
        CancellationToken cancellationToken = default)
    {
        var oldAddresses = person.PersonAddresses.Select(pa => pa.Address!).ToList();
        var oldContacts  = person.PersonContacts.Select(pc => pc.Contact!).ToList();
        var oldDocuments = person.PersonDocuments.Select(pd => pd.Document!).ToList();

        _context.PersonContacts.RemoveRange(person.PersonContacts);
        _context.Contacts.RemoveRange(oldContacts);

        _context.PersonDocuments.RemoveRange(person.PersonDocuments);
        _context.Documents.RemoveRange(oldDocuments);

        _context.PersonAddresses.RemoveRange(person.PersonAddresses);
        _context.Addresses.RemoveRange(oldAddresses);

        // Each PersonContact has a Contact navigation — EF will add both
        await _context.PersonContacts.AddRangeAsync(contacts, cancellationToken);
        // Each PersonDocument has a Document navigation — EF will add both
        await _context.PersonDocuments.AddRangeAsync(documents, cancellationToken);

        foreach (var (pa, addr) in addresses)
        {
            await _context.Addresses.AddAsync(addr, cancellationToken);
            await _context.PersonAddresses.AddAsync(pa, cancellationToken);
        }
    }

    public async Task<List<Client>> GetByOperationalUnitAsync(
        Guid businessId,
        Guid operationalUnitId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonContacts)
                    .ThenInclude(pc => pc.Contact)
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonAddresses)
                    .ThenInclude(pa => pa.Address)
            .Where(c => c.BusinessId == businessId && c.IsActive
                     && c.OperationalUnits.Any(ou => ou.OperationalUnitId == operationalUnitId))
            .ToListAsync(cancellationToken);
    }

    public Task<PagedList<Client>> SearchAsync(
        Guid businessId, Guid operationalUnitId, ListFilter filter, CancellationToken cancellationToken = default)
    {
        var query = _context.Clients
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonContacts)
                    .ThenInclude(pc => pc.Contact)
            .Include(c => c.Person)
                .ThenInclude(p => p!.PersonAddresses)
                    .ThenInclude(pa => pa.Address)
            .Where(c => c.BusinessId == businessId && c.IsActive
                     && c.OperationalUnits.Any(ou => ou.OperationalUnitId == operationalUnitId));

        if (filter.From is { } from) query = query.Where(c => c.CreatedAt >= from);
        if (filter.To is { } to)     query = query.Where(c => c.CreatedAt < to);

        if (filter.HasSearch)
        {
            var pattern = filter.SearchPattern;
            query = query.Where(c =>
                EF.Functions.ILike(c.Person!.Name, pattern, ListFilter.LikeEscape)
                || c.Person.PersonContacts.Any(pc =>
                       pc.Contact!.Type == ContactType.Phone && EF.Functions.ILike(pc.Contact.Value, pattern, ListFilter.LikeEscape)));
        }

        return query
            .OrderBy(c => c.Person!.Name)
            .ThenBy(c => c.Id)
            .AsSplitQuery()
            .ToPagedListAsync(filter, cancellationToken);
    }

    public async Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        return await _context.Clients
            .Where(c => idList.Contains(c.Id))
            .Join(_context.Persons, c => c.PersonId, p => p.Id, (c, p) => new { c.Id, p.Name })
            .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);
    }
}
