using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Infrastructure.Internal;

// Contratos das rotas internas (Business, Order e Financial). Mudou aqui → mudar nos clientes de lá.

public sealed record ProvisionDocument(string Number, DocumentType Type);

public sealed record ProvisionAddress(string PostalCode, string PublicPlace, string Number, string City, string State, string Country);

/// <summary>Pessoa e usuário da conta nova (Business, no cadastro vindo do Auth).</summary>
public sealed record ProvisionUserRequest(
    Guid UserId,
    string FullName,
    string Email,
    string? Phone,
    List<ProvisionDocument> Documents,
    ProvisionAddress Address);

public sealed record ClientAddressDto(
    string PostalCode, string PublicPlace, string Number, string? Complement, string? Neighborhood,
    string City, string State, string Country);

/// <summary>Cliente para o orçamento: nome, contatos, documento principal e primeiro endereço.</summary>
public sealed record ClientCardDto(
    Guid Id,
    Guid BusinessId,
    string Name,
    bool IsActive,
    string? Phone,
    string? Email,
    string? Document,
    string? DocumentType,
    ClientAddressDto? Address,
    List<Guid> OperationalUnitIds);

public sealed record ClientNameDto(Guid Id, string Name);

public sealed record ClientNamesRequest(List<Guid> Ids);

/// <summary>O que o Financial guarda no título (mesmo contrato do monólito).</summary>
public sealed record FinancialClientInfo(Guid Id, string Name, string? Document, string? Email, string? Phone);

public sealed record UserInfoDto(Guid Id, string Name, string? Email, bool IsActive);

public sealed record PurgeRequest(Guid BusinessId, List<Guid> OperationalUnitIds, List<Guid> UserIds, bool Execute);

public sealed record PurgeStep(string Table, string Label, int Rows);

public sealed record PurgeResult(List<PurgeStep> Steps, List<string> FileKeys);
