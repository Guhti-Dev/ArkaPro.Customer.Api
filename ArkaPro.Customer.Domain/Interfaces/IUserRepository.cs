using ArkaPro.Customer.Domain.Entity.User;

namespace ArkaPro.Customer.Domain.Interfaces;

public interface IUserRepository
{
    /// <summary>Usuário com pessoa e contatos — o que a sessão do app precisa daqui (as unidades vêm do Business).</summary>
    Task<User?> GetWithSessionDataAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Dos usuários informados, os ativos (avisos do orçamento vão só para eles).</summary>
    Task<List<Guid>> FilterActiveAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default);
}
