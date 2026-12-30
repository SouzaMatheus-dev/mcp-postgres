using Npgsql;

namespace McpPostgres.Services;

internal static class PgErrorFormatter
{
    public static string Format(PostgresException exception)
    {
        return Format(exception.SqlState ?? "", exception.MessageText);
    }

    internal static string Format(string sqlState, string message)
    {
        message = message.Trim();
        var hint = sqlState switch
        {
            "42501" => " Dica: verifique GRANT/permissões no PostgreSQL ou use ferramentas de catálogo.",
            "28P01" or "28000" => " Dica: a autenticação falhou para o usuário da connection string já configurada. O MCP não troca o mecanismo de login.",
            "3D000" => " Dica: o banco informado no parâmetro database não existe ou não aceita conexão.",
            "42P01" when message.Contains("pg_stat_statements", StringComparison.OrdinalIgnoreCase) =>
                " Extensão não instalada. Dica: CREATE EXTENSION pg_stat_statements no banco (exige permissão de administrador) ou mantenha PG_ENABLE_PERFORMANCE_STATS desligado.",
            _ => string.Empty,
        };

        return $"Erro PostgreSQL ({sqlState}): {message}{hint}";
    }
}
