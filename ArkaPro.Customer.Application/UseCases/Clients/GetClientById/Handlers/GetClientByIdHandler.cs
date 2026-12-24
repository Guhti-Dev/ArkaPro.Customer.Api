using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Mappers;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Handlers;

public class GetClientByIdHandler : IGetClientByIdHandler
{
    private readonly ICacheService _cache;
    private readonly CacheKeys _keys;
    private readonly IClientRepository _clientRepository;

    public GetClientByIdHandler(IClientRepository clientRepository, ICacheService cache, CacheKeys keys)
        {
        _clientRepository = clientRepository;
        _cache = cache;
        _keys  = keys;
    }

    public async Task<GetClientByIdResult> HandleAsync(
        GetClientByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var key = await _keys.ForBusinessAsync(query.BusinessId, "client", new { query.ClientId }, cancellationToken, CacheArea.Clients);
        return await _cache.GetOrSetAsync(key, ct => LoadAsync(query, ct), CacheTtl.Reference, cancellationToken);
    }

    private async Task<GetClientByIdResult> LoadAsync(
        GetClientByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(query.ClientId, cancellationToken);

        if (client is null || client.BusinessId != query.BusinessId)
            throw new NotFoundException("Cliente não encontrado.");

        return GetClientByIdMapper.ToResult(client);
    }
}
