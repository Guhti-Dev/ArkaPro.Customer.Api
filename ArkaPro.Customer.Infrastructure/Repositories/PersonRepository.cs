using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Entity.Business;
using ArkaPro.Customer.Domain.Entity.Person;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly AppDbContext _context;

    public PersonRepository(AppDbContext context) => _context = context;

    public async Task RegisterAsync(Person person, CancellationToken cancellationToken = default)
        => await _context.AddAsync(person, cancellationToken);

    public async Task<Person?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Persons
            .Include(p => p.User!)
            .Include(p => p.PersonContacts)
                .ThenInclude(pc => pc.Contact)
            .Include(p => p.PersonDocuments)
                .ThenInclude(pd => pd.Document)
            .Include(p => p.PersonAddresses)
                .ThenInclude(pa => pa.Address)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.User != null && p.User.Id == userId && !p.IsDeleted, cancellationToken);
}
