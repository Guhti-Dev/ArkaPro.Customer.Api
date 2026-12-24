using ArkaPro.Customer.Domain.Entity.Client;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Contracts;

public record GetClientByIdResult(
    Guid Id,
    string Name,
    ClientStatus Status,
    bool IsActive,
    DateTime CreatedAt,
    List<GetClientByIdContactDto> Contacts,
    List<GetClientByIdDocumentDto> Documents,
    List<GetClientByIdAddressDto> Addresses
);

public record GetClientByIdContactDto(
    ContactType Type,
    string Value,
    bool IsPrimary
);

public record GetClientByIdDocumentDto(
    DocumentType Type,
    string Number,
    bool IsPrimary
);

public record GetClientByIdAddressDto(
    string? PostalCode,
    string? PublicPlace,
    string? Number,
    string? Complement,
    string? City,
    string? State,
    string? Country
);
