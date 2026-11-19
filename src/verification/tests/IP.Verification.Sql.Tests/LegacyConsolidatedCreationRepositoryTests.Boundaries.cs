using System.Data;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedCreationRepositoryTests
{
    [Fact]
    public async Task Early_closed_stage_rejects_create_without_allocating_or_writing()
    {
        var result = await AttemptGuardedCreate("CLOSED");
        Assert.Equal(ConfigCreateStatus.PeriodClosed, result.Status);
        Assert.Equal(result.Before, result.After);
        Assert.Equal(0, result.Rows);
    }

    [Fact]
    public async Task Expired_stage_rejects_create_without_allocating_or_writing()
    {
        var result = await AttemptGuardedCreate("EXPIRED");
        Assert.Equal(ConfigCreateStatus.PeriodClosed, result.Status);
        Assert.Equal(result.Before, result.After);
        Assert.Equal(0, result.Rows);
    }

    [Fact]
    public async Task Missing_stage_rejects_create_without_allocating_or_writing()
    {
        var result = await AttemptGuardedCreate("MISSING");
        Assert.Equal(ConfigCreateStatus.StageMissing, result.Status);
        Assert.Equal(result.Before, result.After);
        Assert.Equal(0, result.Rows);
    }

    [Fact]
    public async Task Different_requests_for_the_same_business_form_create_only_one_configuration()
    {
        var database = Database();
        var first = GuardRequest("RACE");
        var second = GuardRequest("RACE");
        var actor = Actor();
        var entry = await new LegacyConsolidatedConfigurationCatalog(database).FindAsync(first.Parent, "reports/" + first.ReportId, default)
            ?? throw new InvalidOperationException("Fixture catalog missing.");
        var results = await Task.WhenAll(Repository(database).CreateAsync(actor, first, entry.Revision, default),
            Repository(database).CreateAsync(actor, second, entry.Revision, default));
        await using var connection = await database.OpenAsync();
        using var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=@period),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period AND TRX_MODE=N'Add')
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = Required("VERIFICATION_CONSOLIDATED_PERIOD_RACE");
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Contains(results, x => x.Status == ConfigCreateStatus.Committed);
        Assert.Contains(results, x => x.Status == ConfigCreateStatus.AlreadyExists);
        Assert.Equal(results[0].Resource, results[1].Resource);
        Assert.True(found);
        Assert.Equal(1, reader.GetInt32(0));
        Assert.Equal(1, reader.GetInt32(1));
    }

    private ReportConfigCreationWrite GuardRequest(string scenario)
    {
        var request = Request();
        var period = new LegacyResourceIdentifier().Encode(Required("VERIFICATION_CONSOLIDATED_PERIOD_" + scenario));
        return request with { Name = "verificationPeriods/" + period + "/reportConfigs/r" + Guid.NewGuid().ToString("N") };
    }

    private async Task<GuardResult> AttemptGuardedCreate(string scenario)
    {
        var database = Database();
        var request = GuardRequest(scenario);
        var entry = await new LegacyConsolidatedConfigurationCatalog(database).FindAsync(request.Parent, "reports/" + request.ReportId, default)
            ?? throw new InvalidOperationException("Fixture catalog missing.");
        await using var connection = await database.OpenAsync();
        var before = await SequenceValue(connection);
        var result = await Repository(database).CreateAsync(Actor(), request, entry.Revision, default);
        var after = await SequenceValue(connection);
        using var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=@period)
                +(SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period)
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = Required("VERIFICATION_CONSOLIDATED_PERIOD_" + scenario);
        var rows = (int)(await query.ExecuteScalarAsync())!;
        return new(result.Status, before, after, rows);
    }
    private sealed record GuardResult(ConfigCreateStatus Status, long Before, long After, int Rows);
}
