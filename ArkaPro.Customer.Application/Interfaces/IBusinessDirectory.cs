namespace ArkaPro.Customer.Application.Interfaces;

/// <summary>Vínculo do usuário com uma unidade, vindo do ArkaPro.Business.Api (sessão do app).</summary>
public sealed record UserUnitInfo(Guid OperationalUnitId, Guid BusinessId, string Type, bool IsPrimary, string BusinessType);

/// <summary>O que o Customer lê do ArkaPro.Business.Api (empresa, unidades e equipe).</summary>
public interface IBusinessDirectory
{
    /// <summary>Empresa dona da unidade (em cache: nunca muda); null se a unidade não existe.</summary>
    Task<Guid?> GetBusinessIdByUnitAsync(Guid operationalUnitId, CancellationToken cancellationToken = default);

    /// <summary>Unidades em que o usuário trabalha, de todas as empresas.</summary>
    Task<List<UserUnitInfo>> GetUserUnitsAsync(Guid userId, CancellationToken cancellationToken = default);
}
