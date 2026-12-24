using Microsoft.Extensions.Options;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Infrastructure.Settings;

namespace ArkaPro.Customer.Infrastructure.Peers;

/// <summary>ArkaPro.Business.Api: unidade → empresa (cache compartilhado entre os serviços) e unidades do usuário.</summary>
public sealed class BusinessDirectoryClient : PeerClient, IBusinessDirectory
{
    private readonly ICacheService _cache;
    protected override string Service => "Business";

    public BusinessDirectoryClient(HttpClient http, IOptionsMonitor<PeerSettings> settings, ICacheService cache)
        : base(http, settings.Get("Business")) => _cache = cache;

    public Task<Guid?> GetBusinessIdByUnitAsync(Guid operationalUnitId, CancellationToken cancellationToken = default) =>
        // Unidade → empresa nunca muda. Unidade inexistente não entra no cache.
        _cache.GetOrSetAsync(
            CacheKeys.OperationalUnitBusiness(operationalUnitId),
            async ct => (await SendAsync<UnitInfo>(HttpMethod.Get, $"internal/units/{operationalUnitId}", null, ct, notFoundAsNull: true))?.BusinessId,
            CacheTtl.Ownership,
            businessId => businessId is not null,
            cancellationToken);

    public async Task<List<UserUnitInfo>> GetUserUnitsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await SendAsync<List<UserUnitInfo>>(HttpMethod.Get, $"internal/users/{userId}/units", null, cancellationToken) ?? [];

    private sealed record UnitInfo(Guid OperationalUnitId, Guid BusinessId);
}
