using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.Services;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Internal;

/// <summary>
/// Ciclo de vida do usuário, para o ArkaPro.App.Api: desativar (o próprio usuário excluiu a conta),
/// reativar (painel) e apagar de vez (painel, contas de teste). A exclusão usa o mesmo escopo da
/// exclusão de empresa (<see cref="CustomerPurge"/>) só com este usuário: sai o USUARIO e a PESSOA,
/// contatos, endereços e documentos que só ele usa; se a pessoa também for cliente de alguém, ela fica.
/// </summary>
public sealed class UserLifecycle
{
    private readonly AppDbContext _db;
    private readonly CustomerPurge _purge;
    private readonly IStorageService _storage;
    private readonly ICacheInvalidator _invalidator;
    private readonly ILogger<UserLifecycle> _logger;

    public UserLifecycle(AppDbContext db, CustomerPurge purge, IStorageService storage, ICacheInvalidator invalidator, ILogger<UserLifecycle> logger)
    {
        _db          = db;
        _purge       = purge;
        _storage     = storage;
        _invalidator = invalidator;
        _logger      = logger;
    }

    /// <summary>Ativa ou desativa. Falso se o usuário não existe.</summary>
    public async Task<bool> SetActiveAsync(Guid userId, bool active, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return false;
        if (active) user.Reactivate(); else user.Deactivate();
        await _db.SaveChangesAsync(ct);
        await _invalidator.UserProfileChangedAsync(userId, CancellationToken.None);
        _logger.LogWarning("Usuário {User} {State}.", userId, active ? "reativado" : "desativado");
        return true;
    }

    /// <summary>Prévia (execute = false) ou exclusão definitiva. Nulo se o usuário não existe.</summary>
    public async Task<PurgeResult?> PurgeAsync(Guid userId, bool execute, CancellationToken ct)
    {
        if (!await _db.Users.AsNoTracking().AnyAsync(u => u.Id == userId, ct)) return null;

        // Sem empresa e sem unidades: o escopo pega só o usuário e o que é exclusivo dele
        var result = await _purge.RunAsync(new PurgeRequest(Guid.Empty, [], [userId], execute), ct);
        if (!execute) return result;

        foreach (var key in result.FileKeys.Select(ProfilePhotoKey.Normalize).Where(k => k.Length > 0).Distinct())
        {
            try { await _storage.DeleteAsync(key, CancellationToken.None); }
            catch (Exception ex) { _logger.LogError(ex, "Exclusão do usuário {User}: foto {Key} não foi apagada.", userId, key); }
        }
        return result;
    }
}
