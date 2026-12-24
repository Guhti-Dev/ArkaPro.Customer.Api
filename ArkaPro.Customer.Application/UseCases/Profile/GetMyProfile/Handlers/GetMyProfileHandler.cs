using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Contracts;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Interfaces;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;

namespace ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Handlers;

public class GetMyProfileHandler : IGetMyProfileHandler
{
    private readonly ICacheService _cache;
    private readonly CacheKeys _keys;
    private readonly IPersonRepository _repo;
    private readonly IStorageService _storage;

    public GetMyProfileHandler(IPersonRepository repo, IStorageService storage, ICacheService cache, CacheKeys keys)
    {
        _repo    = repo;
        _storage = storage;
        _cache = cache;
        _keys  = keys;
    }

    public Task<GetMyProfileResult> HandleAsync(
        GetMyProfileQuery query, CancellationToken cancellationToken = default)
        => _cache.GetOrSetAsync(CacheKeys.MyProfile(query.UserId), ct => LoadAsync(query, ct), CacheTtl.Reference, cancellationToken);

    private async Task<GetMyProfileResult> LoadAsync(
        GetMyProfileQuery query, CancellationToken cancellationToken = default)
    {
        var person = await _repo.GetByUserIdAsync(query.UserId, cancellationToken)
            ?? throw new NotFoundException("Usuário não encontrado.");

        var contacts = person.PersonContacts.Select(pc => pc.Contact).Where(c => c is not null).ToList();
        // O e-mail de login fica no Auth; aqui vale o contato (o cadastro grava os dois iguais)
        var email = contacts.Where(c => c!.Type == ContactType.Email).OrderByDescending(c => c!.IsPrimary).FirstOrDefault()?.Value;
        var phone = contacts.FirstOrDefault(c => c!.Type == ContactType.Phone)?.Value;
        var cpf   = person.PersonDocuments
            .Select(pd => pd.Document)
            .FirstOrDefault(d => d is not null && d.Type == DocumentType.Cpf)?.Number;
        var addr  = person.PersonAddresses.Select(pa => pa.Address).FirstOrDefault(a => a is not null);

        var photoUrl = !string.IsNullOrWhiteSpace(person.ProfilePhotoUrl)
            ? _storage.GetUrl(person.ProfilePhotoUrl!)
            : null;

        return new GetMyProfileResult(
            person.Name,
            email,
            cpf,
            phone,
            addr?.PostalCode,
            addr?.PublicPlace,
            addr?.Number,
            addr?.Complement,
            addr?.Neighborhood,
            addr?.City,
            addr?.State,
            photoUrl);
    }
}
