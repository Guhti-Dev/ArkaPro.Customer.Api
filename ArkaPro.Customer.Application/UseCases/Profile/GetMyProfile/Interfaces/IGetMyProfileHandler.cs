using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Interfaces;

public interface IGetMyProfileHandler
{
    Task<GetMyProfileResult> HandleAsync(GetMyProfileQuery query, CancellationToken cancellationToken = default);
}
