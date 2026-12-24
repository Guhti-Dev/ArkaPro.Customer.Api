namespace ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Contracts;

public record RegisterClientBody(
    string Name,
    List<RegisterClientDocumentDto> Documents,
    List<RegisterClientContactDto> Contacts,
    List<RegisterClientAddressDto> Addresses
);
