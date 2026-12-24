using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.Services;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Interfaces;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Handlers;

public class UploadProfilePhotoHandler : IUploadProfilePhotoHandler
{
    private readonly ICacheInvalidator _invalidator;
    private readonly IStorageService _storage;
    private readonly IPersonRepository _repo;
    private readonly IUnitOfWork _uow;

    public UploadProfilePhotoHandler(
        IStorageService storage,
        IPersonRepository repo,
        IUnitOfWork uow, ICacheInvalidator invalidator)
    {
        _storage = storage;
        _repo    = repo;
        _uow     = uow;
        _invalidator = invalidator;
    }

    public async Task<UploadProfilePhotoResult> HandleAsync(
        UploadProfilePhotoCommand cmd,
        CancellationToken cancellationToken = default)
    {
        var person = await _repo.GetByUserIdAsync(cmd.UserId, cancellationToken)
            ?? throw new NotFoundException("Usuário não encontrado.");

        // Lê os bytes uma vez: valida o formato pelo conteúdo real e envia o mesmo buffer.
        using var buffer = new MemoryStream();
        await cmd.Content.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();

        var format = ImageFormatDetector.Detect(bytes)
            ?? throw new DomainException("Formato não suportado. Use PNG, JPG ou WebP.");

        var newKey      = ProfilePhotoKey.Create(cmd.BusinessId, person.Id, format.Extension);
        var previousKey = ProfilePhotoKey.Normalize(person.ProfilePhotoUrl);

        await _storage.UploadAsync(new MemoryStream(bytes), newKey, format.ContentType, cancellationToken);

        try
        {
            // Armazenamos a KEY no banco; a URL é gerada na leitura
            person.SetProfilePhotoUrl(newKey);
            await _uow.CommitAsync(cancellationToken);
            await _invalidator.UserProfileChangedAsync(cmd.UserId, cancellationToken);
        }
        catch
        {
            // Sem registro no banco, o objeto novo vira órfão: remove antes de propagar o erro.
            await _storage.DeleteAsync(newKey, cancellationToken);
            throw;
        }

        // Só apaga a foto anterior depois que o banco já aponta para a nova.
        if (!string.IsNullOrWhiteSpace(previousKey) && previousKey != newKey)
            await _storage.DeleteAsync(previousKey, cancellationToken);

        return new UploadProfilePhotoResult(_storage.GetUrl(newKey));
    }
}
