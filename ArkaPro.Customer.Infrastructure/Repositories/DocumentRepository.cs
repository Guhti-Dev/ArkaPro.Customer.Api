using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Repositories;

/// <inheritdoc cref="IDocumentRepository"/>
public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context) => _context = context;

    public async Task<bool> UserDocumentExistsAsync(string documentNumber, Guid? exceptUserId, CancellationToken cancellationToken)
    {
        var digits = DocumentNumber.Digits(documentNumber);
        if (digits.Length == 0) return false;
        return await Matching(digits)
            .Join(_context.Users, pd => pd.PersonId, u => u.PersonId, (pd, u) => u.Id)
            .AnyAsync(userId => exceptUserId == null || userId != exceptUserId, cancellationToken);
    }

    public async Task<bool> ClientDocumentExistsAsync(Guid businessId, string documentNumber, Guid? exceptClientId, CancellationToken cancellationToken)
    {
        var digits = DocumentNumber.Digits(documentNumber);
        if (digits.Length == 0) return false;
        return await Matching(digits)
            .Join(_context.Clients, pd => pd.PersonId, c => c.PersonId, (pd, c) => c)
            .AnyAsync(c => c.BusinessId == businessId && (exceptClientId == null || c.Id != exceptClientId), cancellationToken);
    }

    /// <summary>Vínculos pessoa × documento cujo número, sem máscara, é <paramref name="digits"/> (pessoas não excluídas).</summary>
    private IQueryable<PersonDocument> Matching(string digits) =>
        _context.PersonDocuments.Where(pd =>
            !pd.Person!.IsDeleted &&
            pd.Document!.Number.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "") == digits);
}
