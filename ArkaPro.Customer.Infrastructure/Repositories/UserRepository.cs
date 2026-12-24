using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Entity.User;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    public async Task<User?> GetWithSessionDataAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Users
            .AsNoTracking()
            .Include(u => u.Person)
                .ThenInclude(p => p!.PersonContacts)
                    .ThenInclude(pc => pc.Contact)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        _context.Users.AnyAsync(u => u.Id == userId, cancellationToken);

    public async Task<List<Guid>> FilterActiveAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var ids = userIds.Distinct().ToList();
        if (ids.Count == 0) return [];
        return await _context.Users.Where(u => ids.Contains(u.Id) && u.IsActive).Select(u => u.Id).ToListAsync(cancellationToken);
    }
}
