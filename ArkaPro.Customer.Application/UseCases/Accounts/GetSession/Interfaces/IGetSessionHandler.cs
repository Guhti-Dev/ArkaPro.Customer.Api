using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Contracts;

namespace ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Interfaces;

public interface IGetSessionHandler
{
    /// <param name="tokenEmail">E-mail do token (do Auth), usado se a pessoa não tiver e-mail de contato.</param>
    Task<SessionResult> HandleAsync(Guid userId, Guid businessId, string? tokenEmail, CancellationToken cancellationToken = default);
}
