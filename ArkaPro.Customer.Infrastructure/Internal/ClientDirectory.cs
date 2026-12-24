using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Common;
using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Internal;

/// <summary>Leituras de clientes e usuários para os outros serviços (Order, Financial, Business).</summary>
public sealed class ClientDirectory
{
    private readonly AppDbContext _db;

    public ClientDirectory(AppDbContext db) => _db = db;

    /// <summary>Cliente com contatos, documentos e endereços (o snapshot do orçamento sai daqui).</summary>
    public async Task<ClientCardDto?> GetCardAsync(Guid clientId, CancellationToken ct)
    {
        var client = await _db.Clients.AsNoTracking()
            .Include(c => c.OperationalUnits)
            .Include(c => c.Person!).ThenInclude(p => p.PersonContacts).ThenInclude(pc => pc.Contact)
            .Include(c => c.Person!).ThenInclude(p => p.PersonDocuments).ThenInclude(pd => pd.Document)
            .Include(c => c.Person!).ThenInclude(p => p.PersonAddresses).ThenInclude(pa => pa.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == clientId, ct);
        return client is null ? null : ToCard(client);
    }

    public async Task<List<ClientNameDto>> GetNamesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().Take(1000).ToList();
        if (list.Count == 0) return [];
        return await _db.Clients.AsNoTracking()
            .Where(c => list.Contains(c.Id))
            .Select(c => new ClientNameDto(c.Id, c.Person!.Name))
            .ToListAsync(ct);
    }

    /// <summary>Clientes da empresa cujo nome contém o termo (busca da lista de orçamentos).</summary>
    public async Task<List<Guid>> SearchIdsAsync(Guid businessId, string term, CancellationToken ct)
    {
        var filter = new ListFilter(term);
        if (!filter.HasSearch) return [];
        var pattern = filter.SearchPattern;
        return await _db.Clients.AsNoTracking()
            .Where(c => c.BusinessId == businessId && EF.Functions.ILike(c.Person!.Name, pattern, ListFilter.LikeEscape))
            .Select(c => c.Id)
            .Take(5000)
            .ToListAsync(ct);
    }

    public async Task<FinancialClientInfo?> GetFinancialAsync(Guid businessId, Guid clientId, CancellationToken ct)
    {
        var card = await GetCardAsync(clientId, ct);
        return card is null || card.BusinessId != businessId
            ? null
            : new FinancialClientInfo(card.Id, card.Name, card.Document, card.Email, card.Phone);
    }

    public async Task<UserInfoDto?> GetUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.Person!).ThenInclude(p => p.PersonContacts).ThenInclude(pc => pc.Contact)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user?.Person is null) return null;
        var email = user.Person.PersonContacts.Select(pc => pc.Contact)
            .Where(c => c?.Type == ContactType.Email)
            .OrderByDescending(c => c!.IsPrimary)
            .FirstOrDefault()?.Value;
        return new UserInfoDto(user.Id, user.Person.Name, email, user.IsActive);
    }

    /// <summary>Dos usuários informados, os ativos.</summary>
    public async Task<List<Guid>> FilterActiveUsersAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return [];
        return await _db.Users.AsNoTracking().Where(u => list.Contains(u.Id) && u.IsActive).Select(u => u.Id).ToListAsync(ct);
    }

    /// <summary>Mesmas regras do snapshot do monólito (BudgetPartySnapshot.BuildClient).</summary>
    private static ClientCardDto ToCard(Client client)
    {
        var person   = client.Person;
        var contacts = person?.PersonContacts.Select(pc => pc.Contact).ToList() ?? [];
        var phone    = contacts.FirstOrDefault(c => c?.Type == ContactType.Phone)?.Value;
        var email    = contacts.FirstOrDefault(c => c?.Type == ContactType.Email)?.Value;
        var doc      = person?.PersonDocuments.Select(pd => pd.Document).FirstOrDefault();
        var addr     = person?.PersonAddresses.FirstOrDefault()?.Address;

        return new ClientCardDto(
            client.Id,
            client.BusinessId,
            person?.Name ?? "—",
            client.IsActive,
            phone,
            email,
            doc?.Number,
            doc?.Type.ToString(),
            addr is null ? null : new ClientAddressDto(
                addr.PostalCode, addr.PublicPlace, addr.Number, addr.Complement, addr.Neighborhood,
                addr.City, addr.State, addr.Country),
            client.OperationalUnits.Select(o => o.OperationalUnitId).ToList());
    }
}
