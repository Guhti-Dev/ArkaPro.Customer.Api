using ArkaPro.Customer.Domain.Entity.Person;

namespace ArkaPro.Customer.Domain.Interfaces;

public interface IPersonRepository
{
    Task RegisterAsync(Person person, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pessoa vinculada ao usuário, com credencial, contatos, documentos e endereços
    /// carregados (rastreada pelo contexto, pronta para edição).
    /// </summary>
    Task<Person?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
