namespace ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Contracts;

/// <summary>Campos editáveis do usuário logado. E-mail e CPF não podem ser alterados por aqui.</summary>
public record UpdateMyProfileCommand(
    Guid    UserId,
    string  Name,
    string? Phone,
    string? PostalCode,
    string? PublicPlace,
    string? Number,
    string? Complement,
    string? Neighborhood,
    string? City,
    string? State);
