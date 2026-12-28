using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Infrastructure.Settings;

namespace ArkaPro.Customer.Infrastructure.Manager;

/// <summary>
/// Pergunta ao painel quais recursos e módulos estão ligados para a empresa. Resposta do painel
/// fica 60 s no cache. Painel fora ou não configurado → libera e NÃO guarda no cache.
/// </summary>
public class ManagerFeatureGate : IFeatureGate
{
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(60);

    private readonly HttpClient _http;
    private readonly ManagerSettings _settings;
    private readonly ICacheService _cache;
    private readonly ILogger<ManagerFeatureGate> _logger;

    public ManagerFeatureGate(HttpClient http, IOptions<ManagerSettings> settings, ICacheService cache, ILogger<ManagerFeatureGate> logger)
    {
        _http     = http;
        _settings = settings.Value;
        _cache    = cache;
        _logger   = logger;
    }

    public async Task<bool> IsEnabledAsync(Guid businessId, string featureKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.BaseUrl)) return true;

        var result = await _cache.GetOrSetAsync($"v1:biz:{businessId}:features",
            ct => FetchAsync(businessId, ct), Ttl, r => r.FromManager, cancellationToken);
        return !result.FromManager || result.Features.Contains(featureKey, StringComparer.OrdinalIgnoreCase);
    }

    private async Task<FeatureSet> FetchAsync(Guid businessId, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"internal/businesses/{businessId}/features");
            request.Headers.Add("X-Api-Key", _settings.ApiKey);
            using var response = await _http.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<ManagerResponse>(cancellationToken);
            return new FeatureSet(body?.Features ?? [], FromManager: true);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            // Fail-open: falha nossa não pode travar o cliente
            _logger.LogWarning(ex, "Painel de gerenciamento indisponível; recursos liberados para a empresa {BusinessId}.", businessId);
            return new FeatureSet([], FromManager: false);
        }
    }

    /// <summary>Como fica no cache.</summary>
    public sealed record FeatureSet(List<string> Features, bool FromManager);

    private sealed record ManagerResponse(Guid BusinessId, List<string> Features);
}
