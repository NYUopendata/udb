using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedFormReadTests
{
    [Fact]
    public async Task Closed_form_reads_updated_serial_version_and_utc_close_time()
    {
        await using var fixture = await CreateFixture();
        await new LegacyFormCloseWriter().CloseAsync(fixture.Connection, fixture.Transaction,
            fixture.Key, fixture.Version, new VerificationActor("fixture-issuer", Guid.NewGuid(), "WI06"),
            1, "close", Guid.NewGuid());
        var result = await new LegacyFormConfigurationReader().ReadAsync(fixture.Connection,
            fixture.Transaction, fixture.Key, fixture.Key);
        Assert.NotNull(result);
        Assert.Equal(fixture.Key, result.Key);
        Assert.Equal("fixture", result.ReportKey);
        Assert.Equal("first", result.Stage);
        Assert.Equal("CLOSED", result.State);
        Assert.Equal(2, result.Serial);
        Assert.NotEqual(fixture.Version, result.Version);
        Assert.NotNull(result.ClosedAt);
        Assert.Equal(TimeSpan.Zero, result.ClosedAt.Value.Offset);
    }

    [Fact]
    public async Task Existing_form_is_not_returned_under_another_period()
    {
        await using var fixture = await CreateFixture();
        var result = await new LegacyFormConfigurationReader().ReadAsync(fixture.Connection,
            fixture.Transaction, Guid.NewGuid().ToString("N")[..12], fixture.Key);
        Assert.Null(result);
    }

    [Fact]
    public async Task Unknown_legacy_state_is_not_presented_as_open()
    {
        await using var fixture = await CreateFixture();
        using var change = fixture.Command("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET CHECK_STATUS=NULL WHERE QA_OPENDATA_STAT_KEY=@key");
        await change.ExecuteNonQueryAsync();
        var reader = new LegacyFormConfigurationReader();
        await Assert.ThrowsAsync<InvalidOperationException>(() => reader.ReadAsync(fixture.Connection,
            fixture.Transaction, fixture.Key, fixture.Key));
    }

    private async Task<Fixture> CreateFixture()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var connection = await database.OpenAsync();
        var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var fixture = new Fixture(connection, transaction, Guid.NewGuid().ToString("N")[..12]);
        try
        {
            using var seed = fixture.Command("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                    PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                OUTPUT INSERTED.ROW_VERSION
                VALUES(@key,1,@key,N'First',N'fixture',N'Processing',N'Y',N'2026/11/19 00:00:00',N'WI06',1)
                """);
            fixture.Version = (byte[])(await seed.ExecuteScalarAsync())!;
            return fixture;
        }
        catch { await fixture.DisposeAsync(); throw; }
    }

    private sealed class Fixture(SqlConnection connection, SqlTransaction transaction, string key) : IAsyncDisposable
    {
        public SqlConnection Connection { get; } = connection;
        public SqlTransaction Transaction { get; } = transaction;
        public string Key { get; } = key;
        public byte[] Version { get; set; } = [];
        public SqlCommand Command(string sql)
        {
            var command = new SqlCommand(sql, Connection, Transaction);
            command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = Key;
            return command;
        }
        public async ValueTask DisposeAsync()
        {
            await Transaction.RollbackAsync();
            await Transaction.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }
}
