namespace ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Contracts;

public record UploadProfilePhotoCommand(
    Guid   UserId,
    Guid   BusinessId,
    Stream Content,
    string FileName,
    string ContentType);

public record UploadProfilePhotoResult(string PhotoUrl);
