using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Interfaces;

public interface IUpdateMyProfileHandler
{
    Task HandleAsync(UpdateMyProfileCommand command, CancellationToken cancellationToken = default);
}
