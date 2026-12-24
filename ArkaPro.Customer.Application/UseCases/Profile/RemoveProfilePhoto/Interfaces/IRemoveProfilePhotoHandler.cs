using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Interfaces;

public interface IRemoveProfilePhotoHandler
{
    Task HandleAsync(RemoveProfilePhotoCommand command, CancellationToken cancellationToken = default);
}
