using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using ArkaPro.Customer.Application.Caching;
using ArkaPro.Customer.Infrastructure.Persistence;

namespace ArkaPro.Customer.Infrastructure.Internal;

/// <summary>
/// Exclusão de empresa, parte do Customer: clientes da empresa, usuários exclusivos dela (o Business
/// manda os ids) e as pessoas, endereços, contatos e documentos que só eles usam. O Business orquestra:
/// chama aqui antes de apagar os próprios dados. A prévia (Execute = false) só conta.
/// </summary>
public sealed class CustomerPurge
{
    // (tabela, rótulo, filtro). Ordem = ordem de exclusão.
    private static readonly (string Table, string Label, string Where)[] Steps =
    [
        ("CLIENTE_UNIDADE_OPERACIONAL", "Vínculos cliente × unidade",   """ "CD_UNIDADE_OPERACIONAL" IN (SELECT id FROM p_ou) OR "CD_CLIENTE" IN (SELECT id FROM p_client) """),
        ("CLIENTE",                     "Clientes",                     """ "CD_CLIENTE" IN (SELECT id FROM p_client) """),
        ("USUARIO",                     "Usuários",                     """ "CD_USUARIO" IN (SELECT id FROM p_user) """),
        ("PESSOA_CONTATO",              "Vínculos pessoa × contato",    """ "CD_PESSOA" IN (SELECT id FROM p_person) """),
        ("PESSOA_DOCUMENTO",            "Vínculos pessoa × documento",  """ "CD_PESSOA" IN (SELECT id FROM p_person) """),
        ("PESSOA_ENDERECO",             "Vínculos pessoa × endereço",   """ "CD_PESSOA" IN (SELECT id FROM p_person) """),
        ("PESSOA",                      "Pessoas (clientes e equipe)",  """ "CD_PESSOA" IN (SELECT id FROM p_person) """),
        ("ENDERECO",                    "Endereços de pessoas",         """ "CD_ENDERECO" IN (SELECT id FROM p_address) """),
        ("CONTATO",                     "Contatos de pessoas",          """ "CD_CONTATO" IN (SELECT id FROM p_contact) """),
        ("DOCUMENTO",                   "Documentos de pessoas",        """ "CD_DOCUMENTO" IN (SELECT id FROM p_document) """),
    ];

    // {{B}} = empresa, {{OU}} = unidades, {{U}} = usuários (listas de uuid já formatadas)
    private const string ScopeSql = """
        CREATE TEMP TABLE p_ou ON COMMIT DROP AS SELECT unnest({{OU}}) AS id;
        CREATE TEMP TABLE p_client ON COMMIT DROP AS
            SELECT "CD_CLIENTE" AS id, "CD_PESSOA" AS person FROM "CLIENTE" WHERE "CD_EMPRESA" = {{B}};
        CREATE TEMP TABLE p_user ON COMMIT DROP AS
            SELECT "CD_USUARIO" AS id, "CD_PESSOA" AS person FROM "USUARIO" WHERE "CD_USUARIO" = ANY({{U}});
        -- Pessoa só sai se nada que fica (cliente de outra empresa ou outro usuário) usar
        CREATE TEMP TABLE p_person ON COMMIT DROP AS
            SELECT DISTINCT x.person AS id FROM (SELECT person FROM p_client UNION SELECT person FROM p_user) x
             WHERE NOT EXISTS (SELECT 1 FROM "CLIENTE" c WHERE c."CD_PESSOA" = x.person AND c."CD_CLIENTE" NOT IN (SELECT id FROM p_client))
               AND NOT EXISTS (SELECT 1 FROM "USUARIO" u WHERE u."CD_PESSOA" = x.person AND u."CD_USUARIO" NOT IN (SELECT id FROM p_user));
        CREATE TEMP TABLE p_address ON COMMIT DROP AS
            SELECT DISTINCT "CD_ENDERECO" AS id FROM "PESSOA_ENDERECO" a WHERE a."CD_PESSOA" IN (SELECT id FROM p_person)
               AND NOT EXISTS (SELECT 1 FROM "PESSOA_ENDERECO" r WHERE r."CD_ENDERECO" = a."CD_ENDERECO" AND r."CD_PESSOA" NOT IN (SELECT id FROM p_person));
        CREATE TEMP TABLE p_contact ON COMMIT DROP AS
            SELECT DISTINCT "CD_CONTATO" AS id FROM "PESSOA_CONTATO" a WHERE a."CD_PESSOA" IN (SELECT id FROM p_person)
               AND NOT EXISTS (SELECT 1 FROM "PESSOA_CONTATO" r WHERE r."CD_CONTATO" = a."CD_CONTATO" AND r."CD_PESSOA" NOT IN (SELECT id FROM p_person));
        CREATE TEMP TABLE p_document ON COMMIT DROP AS
            SELECT DISTINCT "CD_DOCUMENTO" AS id FROM "PESSOA_DOCUMENTO" a WHERE a."CD_PESSOA" IN (SELECT id FROM p_person)
               AND NOT EXISTS (SELECT 1 FROM "PESSOA_DOCUMENTO" r WHERE r."CD_DOCUMENTO" = a."CD_DOCUMENTO" AND r."CD_PESSOA" NOT IN (SELECT id FROM p_person));
        """;

    // Fotos de perfil das pessoas que saem: o Business apaga no storage depois do commit
    private const string FilesSql = """
        SELECT "URL_FOTO" FROM "PESSOA" WHERE "CD_PESSOA" IN (SELECT id FROM p_person) AND "URL_FOTO" IS NOT NULL
        """;

    private readonly AppDbContext _db;
    private readonly ICacheInvalidator _invalidator;
    private readonly ILogger<CustomerPurge> _logger;

    public CustomerPurge(AppDbContext db, ICacheInvalidator invalidator, ILogger<CustomerPurge> logger)
    {
        _db          = db;
        _invalidator = invalidator;
        _logger      = logger;
    }

    public async Task<PurgeResult> RunAsync(PurgeRequest request, CancellationToken ct)
    {
        // Ids vão como literais: CREATE TABLE AS não aceita parâmetro. Guid formatado = sem injeção.
        static string Uuids(IEnumerable<Guid>? ids) =>
            $"ARRAY[{string.Join(",", (ids ?? []).Distinct().Select(i => $"'{i}'"))}]::uuid[]";
        string Sql(string sql) => sql
            .Replace("{{B}}", $"'{request.BusinessId}'::uuid")
            .Replace("{{OU}}", Uuids(request.OperationalUnitIds))
            .Replace("{{U}}", Uuids(request.UserIds));

        var conn = (NpgsqlConnection)_db.Database.GetDbConnection();
        var openedHere = conn.State != System.Data.ConnectionState.Open;
        if (openedHere) await conn.OpenAsync(ct);
        try
        {
            await using var tx = await conn.BeginTransactionAsync(ct);
            await ExecAsync(conn, tx, Sql(ScopeSql), ct);

            var files = await ListAsync<string>(conn, tx, FilesSql, ct);
            var steps = new List<PurgeStep>();
            foreach (var (table, label, where) in Steps)
            {
                var rows = request.Execute
                    ? await ExecAsync(conn, tx, $"""DELETE FROM "{table}" WHERE {where}""", ct)
                    : (int)await ScalarAsync<long>(conn, tx, $"""SELECT COUNT(*) FROM "{table}" WHERE {where}""", ct);
                steps.Add(new PurgeStep(table, label, rows));
            }

            if (!request.Execute)
            {
                await tx.RollbackAsync(ct);
                return new PurgeResult(steps, files);
            }

            await tx.CommitAsync(ct);
            _logger.LogWarning("Empresa {BusinessId}: clientes e usuários EXCLUÍDOS ({Rows} linhas).", request.BusinessId, steps.Sum(s => s.Rows));

            await _invalidator.ClientChangedAsync(request.BusinessId, CancellationToken.None);
            foreach (var userId in request.UserIds ?? []) await _invalidator.UserProfileChangedAsync(userId, CancellationToken.None);
            return new PurgeResult(steps, files);
        }
        finally
        {
            if (openedHere) await conn.CloseAsync();
        }
    }

    private static async Task<int> ExecAsync(NpgsqlConnection conn, DbTransaction tx, string sql, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, (NpgsqlTransaction)tx) { CommandTimeout = 120 };
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<T?> ScalarAsync<T>(NpgsqlConnection conn, DbTransaction tx, string sql, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, (NpgsqlTransaction)tx) { CommandTimeout = 120 };
        var value = await cmd.ExecuteScalarAsync(ct);
        return value is null or DBNull ? default : (T)value;
    }

    private static async Task<List<T>> ListAsync<T>(NpgsqlConnection conn, DbTransaction tx, string sql, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(sql, conn, (NpgsqlTransaction)tx) { CommandTimeout = 120 };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<T>();
        while (await reader.ReadAsync(ct)) list.Add(reader.GetFieldValue<T>(0));
        return list;
    }
}
