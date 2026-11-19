using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ApplicabilityChangeMigrationTests
{
    [Fact]
    public async Task Applicability_change_provenance_is_durable_and_schema_is_repeatable()
    {
        var database = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        var migrator = new SchemaMigrator(database);
        await migrator.ApplyAsync();
        await using var connection = await database.OpenAsync();
        var table = await Count(connection, "SELECT COUNT(*) FROM sys.tables WHERE object_id=OBJECT_ID('verification.SchoolApplicabilityChange')");
        var foreignKeys = await Count(connection, "SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID('verification.SchoolApplicabilityChange')");
        var checks = await Count(connection, "SELECT COUNT(*) FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('verification.SchoolApplicabilityChange')");
        var version = await Count(connection, "SELECT MAX(Version) FROM verification.SchemaMigration");
        await migrator.ApplyAsync();
        var repeated = await Count(connection, "SELECT COUNT(*) FROM verification.SchemaMigration WHERE Version=18");

        Assert.Equal(1, table);
        Assert.Equal(6, foreignKeys);
        Assert.Equal(3, checks);
        Assert.Equal(18, version);
        Assert.Equal(1, repeated);
    }

    private static async Task<int> Count(SqlConnection connection, string query)
    {
        using var command = new SqlCommand(query, connection);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
}
