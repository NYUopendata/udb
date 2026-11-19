using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedDurableCloseTests
{
    [Fact]
    public async Task New_connection_replays_committed_close_from_log()
    {
        var fixture = await Seed();
        var first = await Close(fixture);
        var replay = await Close(fixture);
        var count = await AuditCount(fixture.Key);
        Assert.Equal("Written", first.Status);
        Assert.Equal("Replayed", replay.Status);
        Assert.Equal(first.Version, replay.Version);
        Assert.Equal(first.Serial, replay.Serial);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Concurrent_identical_closes_commit_one_audit()
    {
        var fixture = await Seed();
        var results = await Task.WhenAll(Close(fixture), Close(fixture));
        var count = await AuditCount(fixture.Key);
        Assert.Contains(results, result => result.Status == "Written");
        Assert.Contains(results, result => result.Status == "Replayed");
        Assert.Equal(results[0].Version, results[1].Version);
        Assert.Equal(1, count);
    }

    private LegacyConsolidatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));

    private async Task<Fixture> Seed()
    {
        var run = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_RUN")
            ?? throw new InvalidOperationException("Use the guarded test runner for committed fixtures.");
        var key = Guid.NewGuid().ToString("N")[..12];
        await using var connection = await Database().OpenAsync();
        using var seed = connection.CreateCommand();
        seed.CommandText = """
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            OUTPUT INSERTED.ROW_VERSION VALUES(@key,1,@key,N'First',@run,N'Processing',N'Y',
                N'2026/11/19 00:00:00',N'WI06',1)
            """;
        seed.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        seed.Parameters.Add("@run", SqlDbType.NVarChar, 100).Value = run;
        var version = (byte[])(await seed.ExecuteScalarAsync())!;
        return new(key, version, new("fixture-issuer", Guid.NewGuid(), "WI06"), Guid.NewGuid());
    }

    private async Task<LegacyCloseOutcome> Close(Fixture fixture)
    {
        await using var connection = await Database().OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);
        var result = await new LegacyFormCloseCoordinator(TimeSpan.FromMinutes(5)).CloseAsync(
            connection, transaction, fixture.Key, fixture.Version, fixture.Actor, 1, "durable-close", fixture.Request);
        await transaction.CommitAsync();
        return result;
    }

    private async Task<int> AuditCount(string key)
    {
        await using var connection = await Database().OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=@key";
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        return (int)(await command.ExecuteScalarAsync())!;
    }

    private sealed record Fixture(string Key, byte[] Version, VerificationActor Actor, Guid Request);
}
