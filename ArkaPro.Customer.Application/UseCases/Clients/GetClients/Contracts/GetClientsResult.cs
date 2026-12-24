namespace ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;

public record GetClientsResult(
    List<GetClientDto> Clients,
    int TotalCount = 0,
    int? Page = null,
    int? PageSize = null);

public record GetClientDto(
    Guid Id,
    string Name,
    string? Phone,
    string? City,
    string? State,
    bool IsActive,
    /// <summary>True quando o cliente tem endereço cadastrado (para o orçamento decidir se calcula distância).</summary>
    bool HasAddress
);
