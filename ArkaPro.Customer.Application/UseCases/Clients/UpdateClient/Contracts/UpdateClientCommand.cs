using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;

namespace ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;

public record UpdateClientCommand(
    Guid ClientId,
    Guid BusinessId,
    string Name,
    List<UpdateClientDocumentDto> Documents,
    List<UpdateClientContactDto> Contacts,
    List<UpdateClientAddressDto> Addresses
);

public record UpdateClientDocumentDto(
    DocumentType Type,
    string Number,
    bool IsPrimary
);

public record UpdateClientContactDto(
    ContactType Type,
    string Value,
    bool IsPrimary
);

public record UpdateClientAddressDto(
    string PostalCode,
    string PublicPlace,
    string Number,
    string City,
    string State,
    string Country,
    string? Complement = null
);
