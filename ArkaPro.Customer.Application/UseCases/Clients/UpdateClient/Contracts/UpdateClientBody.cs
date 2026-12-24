namespace ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Contracts;

public record UpdateClientBody(
    string Name,
    List<UpdateClientDocumentDto> Documents,
    List<UpdateClientContactDto> Contacts,
    List<UpdateClientAddressDto> Addresses
);
