using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class LegacyConsolidatedConfigRepositoryTests
{
    [Fact]
    public async Task Replay_returns_original_committed_snapshot_after_form_changes()
    {
        var fixture = await Seed();
        var repository = new LegacyConsolidatedReportConfigRepository(Database(), TimeSpan.FromMinutes(5));
        var before = await repository.ReadAsync(fixture.Name) ?? throw new InvalidOperationException("Missing fixture.");
        var actor = new VerificationActor("fixture-issuer", Guid.NewGuid(), fixture.Catalog);
        var request = new CloseReportConfig(fixture.Name, before.ETag, "close", Guid.NewGuid());
        var first = await repository.CloseAsync(actor, request);
        await ChangeComment(fixture.Key);
        var replay = await repository.CloseAsync(actor, request);
        var current = await repository.ReadAsync(fixture.Name);
        Assert.Equal(ConfigCloseStatus.Committed, first.Status);
        Assert.Equal(ConfigCloseStatus.Replayed, replay.Status);
        Assert.NotNull(first.Response);
        Assert.Equal(first.Response, replay.Response);
        Assert.NotNull(current);
        Assert.NotEqual(first.Response.Config.ETag, current.ETag);
        Assert.Equal("CLOSED", replay.Response!.Config.State);
        Assert.Equal(fixture.Name, replay.Response.Config.Name);
        Assert.Equal(7, replay.Response.Config.DisplayOrder);
        Assert.Equal(99, current.DisplayOrder);
        Assert.Equal(before.CreateTime, replay.Response.Config.CreateTime);
        Assert.Equal(replay.Response.Config.ClosedAt, replay.Response.Config.UpdateTime);
    }

    private LegacyConsolidatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));

    private async Task<Fixture> Seed()
    {
        var catalog = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG")
            ?? throw new InvalidOperationException("Guarded catalog fixture required.");
        var key = Guid.NewGuid().ToString("N")[..12];
        var resourceId = "r" + Guid.NewGuid().ToString("N") + new string('a', 30);
        await using var connection = await Database().OpenAsync();
        using var seed = connection.CreateCommand();
        seed.CommandText = """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC)
                VALUES(@catalog,N'Second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESOURCE_ID,DISPLAY_ORDER)
                VALUES(@key,1,@catalog,N'Second',@catalog,N'Processing',N'Y',N'2026/11/19 00:00:00',@catalog,7,@resource,7);
            COMMIT;
            """;
        seed.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resourceId;
        seed.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        seed.Parameters.Add("@catalog", SqlDbType.NVarChar, 12).Value = catalog;
        await seed.ExecuteNonQueryAsync();
        var identifiers = new LegacyResourceIdentifier();
        return new(key, catalog, $"verificationPeriods/{identifiers.Encode(catalog)}/reportConfigs/{resourceId}");
    }

    private async Task ChangeComment(string key)
    {
        await using var connection = await Database().OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET COMMENT=N'later change',DISPLAY_ORDER=99,UPDATED_AT_UTC=DATEADD(minute,1,SYSUTCDATETIME()),QA_OPENDATA_STAT_SERIAL_KEY=QA_OPENDATA_STAT_SERIAL_KEY+1 WHERE QA_OPENDATA_STAT_KEY=@key";
        command.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        await command.ExecuteNonQueryAsync();
    }

    private sealed record Fixture(string Key, string Catalog, string Name);
}
