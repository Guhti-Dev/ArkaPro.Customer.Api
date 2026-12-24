namespace ArkaPro.Customer.Infrastructure.Persistence.Import;

/// <summary>
/// Recorte do Customer no banco principal: pessoas de clientes e usuários, os vínculos delas
/// com endereço/contato/documento, clientes (com as unidades) e usuários. Mesmos ids.
/// </summary>
public static class ImportPlan
{
    private const string Persons = """
        (SELECT "CD_PESSOA" FROM "CLIENTE" UNION SELECT "CD_PESSOA" FROM "USUARIO")
        """;

    public static readonly IReadOnlyList<ImportTable> Tables =
    [
        new("PESSOA",           $"""t."CD_PESSOA" IN {Persons}"""),
        new("ENDERECO",         $"""t."CD_ENDERECO" IN (SELECT "CD_ENDERECO" FROM "PESSOA_ENDERECO" WHERE "CD_PESSOA" IN {Persons})"""),
        new("CONTATO",          $"""t."CD_CONTATO" IN (SELECT "CD_CONTATO" FROM "PESSOA_CONTATO" WHERE "CD_PESSOA" IN {Persons})"""),
        new("DOCUMENTO",        $"""t."CD_DOCUMENTO" IN (SELECT "CD_DOCUMENTO" FROM "PESSOA_DOCUMENTO" WHERE "CD_PESSOA" IN {Persons})"""),
        new("PESSOA_ENDERECO",  $"""t."CD_PESSOA" IN {Persons}"""),
        new("PESSOA_CONTATO",   $"""t."CD_PESSOA" IN {Persons}"""),
        new("PESSOA_DOCUMENTO", $"""t."CD_PESSOA" IN {Persons}"""),
        new("USUARIO"),
        new("CLIENTE"),
        new("CLIENTE_UNIDADE_OPERACIONAL"),
    ];

    /// <summary>Sem pré-condição: CLIENTE.CD_EMPRESA e as unidades viram referência externa (sem FK).</summary>
    public const string? PreCheck = null;

    public const string PreCheckMessage = "";

    /// <summary>Nada a acertar depois da cópia no Customer.</summary>
    public static Task AfterImportAsync(AppDbContext db, CancellationToken ct) => Task.CompletedTask;
}
