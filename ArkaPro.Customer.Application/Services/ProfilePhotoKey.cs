namespace ArkaPro.Customer.Application.Services;

/// <summary>
/// Chave da foto de perfil no storage. O valor gravado em <c>Person.ProfilePhotoUrl</c>
/// é a KEY (não uma URL); a URL de leitura é montada sob demanda pelo <c>IStorageService</c>.
/// Fica dentro da pasta da empresa, como a logo.
/// </summary>
public static class ProfilePhotoKey
{
    /// <summary>Chave única por upload: cada foto nova tem uma URL nova, sem cache velho.</summary>
    public static string Create(Guid businessId, Guid personId, string extension) =>
        $"Empresa-{businessId}/Usuarios/{personId}/Foto/{Guid.NewGuid():N}{extension}";

    /// <summary>Devolve a key a partir do valor gravado (aceita também URL completa). Vazio quando não há foto.</summary>
    public static string Normalize(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored)) return string.Empty;
        if (!stored.StartsWith("http://") && !stored.StartsWith("https://")) return stored;

        var idx = stored.IndexOf("Empresa-", StringComparison.Ordinal);
        return idx >= 0 ? stored[idx..] : string.Empty;
    }
}
