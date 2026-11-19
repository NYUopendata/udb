using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedCloseRollbackTests
{
    [Fact]
    public async Task Failure_after_close_preserves_committed_form_and_removes_new_audit()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        await using var connection = await database.OpenAsync();
        var key = Guid.NewGuid().ToString("N")[..12];
        try
        {
            using var seed = Command(connection, key, """
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                    PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                OUTPUT INSERTED.ROW_VERSION
                VALUES(@key,1,@key,N'First',N'rollback-fixture',N'Processing',N'Y',N'2026/11/19 00:00:00',N'WI06',1)
                """);
            var version = (byte[])(await seed.ExecuteScalarAsync())!;
            var outcome = await CloseThenFail(connection, key, version);
            using var read = Command(connection, key, """
                SELECT CHECK_STATUS,QA_OPENDATA_STAT_SERIAL_KEY,CLOSED_AT_UTC,ROW_VERSION,
                    (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@key)
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key
                """);
            await using var reader = await read.ExecuteReaderAsync();
            var found = await reader.ReadAsync();
            Assert.True(found);
            Assert.Equal((2, 51099), outcome);
            Assert.Equal("Processing", reader.GetString(0));
            Assert.Equal(1, reader.GetInt32(1));
            Assert.True(reader.IsDBNull(2));
            Assert.Equal(version, (byte[])reader[3]);
            Assert.Equal(0, reader.GetInt32(4));
        }
        finally
        {
            using var cleanup = Command(connection, key, "DELETE dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=@key");
            await cleanup.ExecuteNonQueryAsync();
        }
    }

    private async Task<(int?, int)> CloseThenFail(SqlConnection connection, string key, byte[] version)
    {
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var serial = await new LegacyFormCloseWriter().CloseAsync(connection, transaction, key, version, new VerificationActor("fixture-issuer", Guid.Parse("11111111-1111-4111-8111-111111111111"), "WI06"), 1, "fixture-close", Guid.NewGuid());
        try
        {
            using var failure = new SqlCommand("THROW 51099, 'Injected failure after FORM and legacy audit writes', 1", connection, transaction);
            await failure.ExecuteNonQueryAsync();
            throw new InvalidOperationException("Injected failure did not execute.");
        }
        catch (SqlException error) when (error.Number == 51099)
        {
            if (transaction.Connection is not null) await transaction.RollbackAsync();
            return (serial, error.Number);
        }
    }

    private SqlCommand Command(SqlConnection connection, string key, string sql)
    {
        var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        return command;
    }
}
