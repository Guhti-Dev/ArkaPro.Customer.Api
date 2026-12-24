using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;

public record RegisterClientCommand(
    Guid BusinessId,
    Guid OperationalUnitId,
    string Name,
    List<RegisterClientDocumentDto> Documents,
    List<RegisterClientContactDto> Contacts,
    List<RegisterClientAddressDto> Addresses
);

public record RegisterClientDocumentDto(
    string Number,
    DocumentType Type,
    bool IsPrimary
);

public record RegisterClientContactDto(
    ContactType Type,
    string Value,
    bool IsPrimary
);

public record RegisterClientAddressDto(
    string PostalCode,
    string PublicPlace,
    string Number,
    string City,
    string State,
    string Country,
    string? Complement = null
);
