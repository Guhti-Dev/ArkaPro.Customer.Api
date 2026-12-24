using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.Services;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Interfaces;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Handlers;

public class RemoveProfilePhotoHandler : IRemoveProfilePhotoHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IStorageService _storage;
    private readonly IPersonRepository _repo;
    private readonly IUnitOfWork _uow;

    public RemoveProfilePhotoHandler(
        IStorageService storage,
        IPersonRepository repo,
        IUnitOfWork uow, ICacheInvalidator invalidator)
    {
        _storage = storage;
        _repo    = repo;
        _uow     = uow;
        _invalidator = invalidator;
    }

    public async Task HandleAsync(
        RemoveProfilePhotoCommand cmd,
        CancellationToken cancellationToken = default)
    {
        var person = await _repo.GetByUserIdAsync(cmd.UserId, cancellationToken);
        if (person?.ProfilePhotoUrl is null) return;

        var key = ProfilePhotoKey.Normalize(person.ProfilePhotoUrl);

        // Remove a referência primeiro: se o storage falhar, o banco não aponta para um arquivo já apagado.
        person.SetProfilePhotoUrl(null);
        await _uow.CommitAsync(cancellationToken);
        await _invalidator.UserProfileChangedAsync(cmd.UserId, cancellationToken);

        if (!string.IsNullOrWhiteSpace(key))
            await _storage.DeleteAsync(key, cancellationToken);
    }
}
