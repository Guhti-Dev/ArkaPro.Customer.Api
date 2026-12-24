using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context) => _context = context;
    
    public async Task<bool> IsDocumentExist(string documentNumber, CancellationToken cancellationToken)
    {
        return await _context.Documents
            .AnyAsync(d => d.Number == documentNumber, cancellationToken);
    }
}