using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Interfaces;

public interface IUploadProfilePhotoHandler
{
    Task<UploadProfilePhotoResult> HandleAsync(
        UploadProfilePhotoCommand command,
        CancellationToken cancellationToken = default);
}
