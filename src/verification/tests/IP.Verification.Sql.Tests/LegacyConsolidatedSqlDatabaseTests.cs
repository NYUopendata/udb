using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedSqlDatabaseTests
{
    [Fact]
    public void Reference_database_is_rejected_without_exposing_password()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new LegacyConsolidatedSqlDatabase(
            "Server=127.0.0.1,14339;Database=VerificationLegacyReference;User ID=verification_migration;Password=secret-sentinel",
            "fixture-machine"));
        Assert.DoesNotContain("secret-sentinel", error.Message);
    }

    [Fact]
    public async Task Service_login_opens_the_marked_consolidated_database()
    {
        var database = Database();
        await using var connection = await database.OpenAsync();
        Assert.Equal("VerificationLegacyConsolidated", connection.Database);
    }

    [Fact]
    public async Task Service_login_cannot_overwrite_response_history()
    {
        var database = Database();
        await using var connection = await database.OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG SET COMMENT=N'forbidden' WHERE 1=0";
        var error = await Assert.ThrowsAsync<SqlException>(() => command.ExecuteNonQueryAsync());
        Assert.Equal(229, error.Number);
    }

    private LegacyConsolidatedSqlDatabase Database()
    {
        var connection = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION")
            ?? throw new InvalidOperationException("Consolidated SQL test connection is required.");
        var machine = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")
            ?? throw new InvalidOperationException("SQL test machine is required.");
        return new(connection, machine);
    }
}
