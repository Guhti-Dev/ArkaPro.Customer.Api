namespace ArkaPro.Customer.Domain.Interfaces;

/// <summary>
/// Unicidade de documento. Usuário e cliente são pessoas diferentes (cada cliente tem a própria PESSOA):
/// - usuário: único no sistema todo (uma conta por CPF);
/// - cliente: único dentro de cada empresa (pode ser cliente de várias, e também usuário).
/// A comparação é só pelos dígitos: "507.401.448-47" = "50740144847".
/// </summary>
public interface IDocumentRepository
{
    /// <summary>Algum usuário (conta) já tem este documento?</summary>
    Task<bool> UserDocumentExistsAsync(string documentNumber, Guid? exceptUserId, CancellationToken cancellationToken);

    /// <summary>Algum cliente da empresa já tem este documento? <paramref name="exceptClientId"/>: o próprio, na edição.</summary>
    Task<bool> ClientDocumentExistsAsync(Guid businessId, string documentNumber, Guid? exceptClientId, CancellationToken cancellationToken);
}
