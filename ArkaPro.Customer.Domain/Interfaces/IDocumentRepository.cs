namespace ArkaPro.Customer.Domain.Interfaces;

public interface IDocumentRepository
{
    Task<bool> IsDocumentExist(string documentNumber, CancellationToken cancellationToken);
}