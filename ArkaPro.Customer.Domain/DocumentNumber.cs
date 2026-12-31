namespace ArkaPro.Customer.Domain;

/// <summary>Número de documento só com os dígitos (CPF/CNPJ com ou sem máscara viram o mesmo valor).</summary>
public static class DocumentNumber
{
    public static string Digits(string? number) =>
        new((number ?? string.Empty).Where(char.IsAsciiLetterOrDigit).ToArray());
}
