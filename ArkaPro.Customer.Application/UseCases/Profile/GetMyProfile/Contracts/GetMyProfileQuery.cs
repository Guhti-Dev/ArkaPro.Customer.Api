namespace ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Contracts;

public record GetMyProfileQuery(Guid UserId);

/// <summary>Dados do usuário logado. E-mail e CPF são somente leitura.</summary>
public record GetMyProfileResult(
    string  Name,
    string? Email,
    string? Cpf,
    string? Phone,
    string? PostalCode,
    string? PublicPlace,
    string? Number,
    string? Complement,
    string? Neighborhood,
    string? City,
    string? State,
    string? PhotoUrl);
