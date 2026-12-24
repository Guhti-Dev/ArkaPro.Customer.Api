using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Contracts;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Interfaces;
using ArkaPro.Customer.Domain.Entity.Business;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.OperationalUnit;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Handlers;

/// <summary>
/// Sessão do app (login e reabertura pelo BFF). Pessoa daqui + unidades do Business, no Redis
/// por usuário; a escolha da empresa do token é feita em cima dessa cópia. Perfil alterado ou
/// usuário excluído derrubam a cópia (<see cref="ICacheInvalidator.UserProfileChangedAsync"/>).
/// </summary>
public class GetSessionHandler : IGetSessionHandler
{
    private readonly IUserRepository _users;
    private readonly IBusinessDirectory _businesses;
    private readonly ICacheService _cache;

    public GetSessionHandler(IUserRepository users, IBusinessDirectory businesses, ICacheService cache)
    {
        _users      = users;
        _businesses = businesses;
        _cache      = cache;
    }

    public async Task<SessionResult> HandleAsync(Guid userId, Guid businessId, string? tokenEmail, CancellationToken cancellationToken = default)
    {
        // Conta inexistente não vai para o cache (null não é guardado): cada tentativa confere o banco
        var snapshot = await _cache.GetOrSetAsync(CacheKeys.Session(userId), ct => LoadAsync(userId, ct), CacheTtl.Session,
                           s => s is not null, cancellationToken)
                       ?? throw new UnauthorizedException("Conta não encontrada ou desativada.");

        // Empresa do token; o token sem empresa (conta antiga) cai na principal
        var inBusiness = snapshot.Units.Where(u => u.BusinessId == businessId).ToList();
        if (inBusiness.Count == 0)
        {
            var primary = snapshot.Units.FirstOrDefault(u => u.IsPrimary) ?? snapshot.Units.FirstOrDefault();
            businessId = primary?.BusinessId ?? Guid.Empty;
            inBusiness = snapshot.Units.Where(u => u.BusinessId == businessId).ToList();
        }
        var plan = inBusiness.FirstOrDefault()?.BusinessType ?? BusinessType.Company;

        return new SessionResult(
            new SessionUserDto(snapshot.UserId, snapshot.Name, snapshot.Email ?? tokenEmail ?? string.Empty, plan),
            businessId,
            inBusiness.Select(u => new SessionOperationalUnitDto(u.OperationalUnitId, u.Type, u.IsPrimary)).ToList(),
            HasOrganization: businessId != Guid.Empty);
    }

    private async Task<SessionSnapshot?> LoadAsync(Guid userId, CancellationToken ct)
    {
        var user = await _users.GetWithSessionDataAsync(userId, ct);
        if (user?.Person is null || !user.IsActive) return null;

        var email = user.Person.PersonContacts
            .Select(pc => pc.Contact)
            .Where(c => c is not null && c.Type == ContactType.Email)
            .OrderByDescending(c => c!.IsPrimary)
            .Select(c => c!.Value)
            .FirstOrDefault();

        // Unidades (e empresas) do usuário vêm do ArkaPro.Business.Api, onde fica a equipe
        var units = (await _businesses.GetUserUnitsAsync(userId, ct))
            .Select(u => new SessionUnitSnapshot(
                u.OperationalUnitId,
                u.BusinessId,
                Enum.TryParse<OperationalUnitType>(u.Type, out var type) ? type : OperationalUnitType.Headquarters,
                u.IsPrimary,
                Enum.TryParse<BusinessType>(u.BusinessType, out var plan) ? plan : BusinessType.Company))
            .ToList();

        return new SessionSnapshot(user.Id, user.Person.Name, email, units);
    }
}

/// <summary>Cópia em cache do que a sessão precisa do banco (todas as empresas do usuário).</summary>
public record SessionSnapshot(Guid UserId, string Name, string? Email, List<SessionUnitSnapshot> Units);

public record SessionUnitSnapshot(Guid OperationalUnitId, Guid BusinessId, OperationalUnitType Type, bool IsPrimary, BusinessType BusinessType);
