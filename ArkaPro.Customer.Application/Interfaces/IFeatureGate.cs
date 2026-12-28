namespace ArkaPro.Customer.Application.Interfaces;

/// <summary>
/// Recursos e módulos ligados para a empresa, segundo o painel (internal/businesses/{id}/features).
/// Painel fora ou não configurado → libera (fail-open).
/// </summary>
public interface IFeatureGate
{
    Task<bool> IsEnabledAsync(Guid businessId, string featureKey, CancellationToken cancellationToken = default);
}

/// <summary>Chaves usadas aqui (as mesmas do painel).</summary>
public static class FeatureKeys
{
    /// <summary>Clientes: ligada quando algum módulo ligado da organização usa clientes (Orçamento, Financeiro…).</summary>
    public const string Clients = "app.clients";
}
