using Microsoft.EntityFrameworkCore;
using ArkaPro.Customer.Domain.Entity.Address;
using ArkaPro.Customer.Domain.Entity.Contact;
using ArkaPro.Customer.Domain.Entity.Document;
using ArkaPro.Customer.Domain.Entity.Person;
using ArkaPro.Customer.Domain.Exceptions;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Persistence;

using UserEntity = ArkaPro.Customer.Domain.Entity.User.User;

namespace ArkaPro.Customer.Infrastructure.Internal;

/// <summary>
/// Pessoa + usuário da conta nova, com o id da conta do Auth. Chamado pelo Business no cadastro
/// (antes de criar empresa, unidade e colaborador). Idempotente: o mesmo id de novo não faz nada.
/// </summary>
public sealed class UserProvisioning
{
    private readonly AppDbContext _db;
    private readonly IDocumentRepository _documents;

    public UserProvisioning(AppDbContext db, IDocumentRepository documents)
    {
        _db        = db;
        _documents = documents;
    }

    /// <returns>true se criou; false se o usuário já existia.</returns>
    public async Task<bool> ProvisionAsync(ProvisionUserRequest request, CancellationToken ct)
    {
        if (request.UserId == Guid.Empty) throw new DomainException("Id da conta obrigatório.");
        if (string.IsNullOrWhiteSpace(request.FullName)) throw new DomainException("Nome obrigatório.");
        if (string.IsNullOrWhiteSpace(request.Email)) throw new DomainException("E-mail obrigatório.");

        if (await _db.Users.AnyAsync(u => u.Id == request.UserId, ct)) return false;

        // Uma conta por documento (o App já conferiu; aqui cobre dois cadastros ao mesmo tempo).
        // Cliente de empresa com o mesmo CPF não conta: é outra pessoa.
        foreach (var doc in request.Documents ?? [])
            if (await _documents.UserDocumentExistsAsync(doc.Number, request.UserId, ct))
                throw new DomainException("Este documento já está cadastrado");

        var person = Person.Create(request.FullName);

        var a = request.Address;
        person.PersonAddresses.Add(PersonAddress.Create(person,
            Address.Create(a.PostalCode, a.PublicPlace, a.Number, a.City, a.State, a.Country)));

        person.PersonContacts.Add(PersonContact.Create(person.Id, Contact.CreateEmail(request.Email, isPrimary: true)));
        if (!string.IsNullOrWhiteSpace(request.Phone))
            person.PersonContacts.Add(PersonContact.Create(person.Id, Contact.CreatePhone(request.Phone)));

        var isFirst = true;
        foreach (var doc in request.Documents ?? [])
        {
            person.PersonDocuments.Add(PersonDocument.Create(person.Id, Document.Create(doc.Number, doc.Type, isPrimary: isFirst)));
            isFirst = false;
        }

        // E-mail e senha ficam no Auth: aqui o usuário não tem credencial
        person.User = UserEntity.Create(person, request.UserId);

        await _db.Persons.AddAsync(person, ct);
        try
        {
            await _db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Duas chamadas ao mesmo tempo (nova tentativa do Business): a outra criou
            if (await StillExistsAsync(request.UserId)) return false;
            throw;
        }
    }

    private async Task<bool> StillExistsAsync(Guid userId)
    {
        _db.ChangeTracker.Clear();
        return await _db.Users.AnyAsync(u => u.Id == userId);
    }
}
