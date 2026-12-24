using ArkaPro.Customer.Domain.Entity.Business;
using ArkaPro.Customer.Domain.Entity.OperationalUnit;

namespace ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Contracts;

/// <summary>
/// O que o app precisa ao entrar (o mesmo que o login devolvia junto do token): usuário, plano,
/// empresa do token e unidades. O BFF devolve isto ao front no login e ao reabrir o app.
/// Conta sem organização (acabou de se cadastrar): BusinessId vazio, sem unidades e
/// HasOrganization falso; o front leva para a tela de organizações.
/// </summary>
public record SessionResult(
    SessionUserDto User,
    Guid BusinessId,
    List<SessionOperationalUnitDto> OperationalUnits,
    bool HasOrganization);

public record SessionUserDto(Guid Id, string Name, string Email, BusinessType Plan);

public record SessionOperationalUnitDto(Guid Id, OperationalUnitType Type, bool IsPrimary);
