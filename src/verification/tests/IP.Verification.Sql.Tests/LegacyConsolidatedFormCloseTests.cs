using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedFormCloseTests
{
    [Fact]
    public async Task Close_updates_form_serial_and_matching_legacy_audit()
    {
        await using var fixture = await CreateFixture();
        var serial = await new LegacyFormCloseWriter().CloseAsync(fixture.Connection, fixture.Transaction,
            fixture.Key, fixture.Version, new VerificationActor("fixture-issuer", Guid.Parse("11111111-1111-4111-8111-111111111111"), "WI06"), 1, "fixture-close", Guid.NewGuid());
        using var query = fixture.Command("""
            SELECT f.CHECK_STATUS,f.QA_OPENDATA_STAT_SERIAL_KEY,l.QA_OPENDATA_STAT_SERIAL_KEY,
                f.CLOSED_AT_UTC,l.TRX_USER_KEY,l.ACTOR_ISSUER,l.ACTOR_SUBJECT,l.CLOSE_REASON,
                l.BEFORE_VERSION,l.AFTER_VERSION,f.ROW_VERSION,l.OCCURRED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.QA_OPENDATA_STAT_KEY=@key
            """);
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.True(found);
        Assert.Equal(2, serial);
        Assert.Equal("Finished", reader.GetString(0));
        Assert.Equal(2, reader.GetInt32(1));
        Assert.Equal(2, reader.GetInt32(2));
        Assert.False(reader.IsDBNull(3));
        Assert.Equal("WI06", reader.GetString(4));
        Assert.Equal("fixture-issuer", reader.GetString(5));
        Assert.Equal(Guid.Parse("11111111-1111-4111-8111-111111111111"), reader.GetGuid(6));
        Assert.Equal("fixture-close", reader.GetString(7));
        Assert.Equal(fixture.Version, (byte[])reader[8]);
        Assert.Equal((byte[])reader[10], (byte[])reader[9]);
        Assert.Equal(reader.GetDateTime(3), reader.GetDateTime(11));
    }

    [Fact]
    public async Task Stale_close_does_not_increment_or_append_another_audit()
    {
        await using var fixture = await CreateFixture();
        var writer = new LegacyFormCloseWriter();
        await writer.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key, fixture.Version, new VerificationActor("fixture-issuer", Guid.Parse("11111111-1111-4111-8111-111111111111"), "WI06"), 1, "fixture-close", Guid.NewGuid());
        var replay = await writer.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key, fixture.Version, new VerificationActor("fixture-issuer", Guid.Parse("11111111-1111-4111-8111-111111111111"), "WI06"), 1, "fixture-close", Guid.NewGuid());
        using var query = fixture.Command("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@key");
        var count = await query.ExecuteScalarAsync();
        Assert.Null(replay);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Identical_close_replay_returns_original_version_without_new_audit()
    {
        await using var fixture = await CreateFixture();
        var actor = new VerificationActor("fixture-issuer", Guid.NewGuid(), "WI06");
        var request = Guid.NewGuid();
        var coordinator = new LegacyFormCloseCoordinator(TimeSpan.FromMinutes(5));
        var first = await coordinator.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key,
            fixture.Version, actor, 1, "close", request);
        var replay = await coordinator.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key,
            fixture.Version, actor, 1, "close", request);
        using var query = fixture.Command("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@key");
        var count = await query.ExecuteScalarAsync();
        Assert.Equal("Written", first.Status);
        Assert.Equal("Replayed", replay.Status);
        Assert.Equal(first.Serial, replay.Serial);
        Assert.Equal(first.Version, replay.Version);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Reusing_close_request_with_changed_reason_is_rejected()
    {
        await using var fixture = await CreateFixture();
        var actor = new VerificationActor("fixture-issuer", Guid.NewGuid(), "WI06");
        var request = Guid.NewGuid();
        var coordinator = new LegacyFormCloseCoordinator(TimeSpan.FromMinutes(5));
        await coordinator.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key,
            fixture.Version, actor, 1, "close", request);
        var changed = await coordinator.CloseAsync(fixture.Connection, fixture.Transaction, fixture.Key,
            fixture.Version, actor, 1, "CLOSE ", request);
        Assert.Equal("RequestIdReused", changed.Status);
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
