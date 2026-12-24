using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Common;

namespace ArkaPro.Customer.Infrastructure.Repositories;

internal static class QueryPagingExtensions
{
    /// <summary>
    /// Conta o total e devolve a página pedida. Sem página no filtro, devolve tudo.
    /// A consulta precisa chegar já ordenada (Skip/Take sem ordem é indeterminado).
    /// </summary>
    public static async Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query, ListFilter filter, CancellationToken cancellationToken)
    {
        if (!filter.IsPaged)
        {
            var all = await query.ToListAsync(cancellationToken);
            return new PagedList<T>(all, all.Count);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip(filter.Skip)
            .Take(filter.SafePageSize)
            .ToListAsync(cancellationToken);
        return new PagedList<T>(items, total);
    }
}
