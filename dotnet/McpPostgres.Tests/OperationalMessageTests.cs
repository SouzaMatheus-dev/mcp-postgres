using McpPostgres.Services;
using Xunit;

namespace McpPostgres.Tests;

public class OperationalMessageTests
{
    [Fact]
    public void Auth_failure_keeps_existing_login_mechanism()
    {
        var text = PgErrorFormatter.Format("28P01", "password authentication failed for user \"leitura\"");
        Assert.Contains("28P01", text, StringComparison.Ordinal);
        Assert.Contains("não troca o mecanismo de login", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Missing_pg_stat_statements_is_explicit()
    {
        var text = PgErrorFormatter.Format("42P01", "relation \"pg_stat_statements\" does not exist");
        Assert.Contains("Extensão não instalada", text, StringComparison.Ordinal);
        Assert.Contains("pg_stat_statements", text, StringComparison.Ordinal);
    }
}
