using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Mappers;
using ArkaPro.Customer.Domain.Common;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClients.Handlers;

public class GetClientsHandler : IGetClientsHandler
{
    private readonly ICacheService _cache;
    private readonly CacheKeys _keys;
    private readonly IClientRepository _clientRepository;

    public GetClientsHandler(IClientRepository clientRepository, ICacheService cache, CacheKeys keys)
        {
        _clientRepository = clientRepository;
        _cache = cache;
        _keys  = keys;
    }

    public async Task<GetClientsResult> HandleAsync(
        GetClientsQuery query,
        CancellationToken cancellationToken = default)
    {
        var key = await _keys.ForBusinessAsync(query.BusinessId, "clients", new { query.OperationalUnitId, query.Filter }, cancellationToken, CacheArea.Clients);
        return await _cache.GetOrSetAsync(key, ct => LoadAsync(query, ct), CacheTtl.Reference, cancellationToken);
    }

    private async Task<GetClientsResult> LoadAsync(
        GetClientsQuery query,
        CancellationToken cancellationToken = default)
    {
        var filter = query.Filter ?? ListFilter.None;
        var page = await _clientRepository.SearchAsync(
            query.BusinessId, query.OperationalUnitId, filter, cancellationToken);

        return GetClientsMapper.ToResult(page, filter);
    }
}
