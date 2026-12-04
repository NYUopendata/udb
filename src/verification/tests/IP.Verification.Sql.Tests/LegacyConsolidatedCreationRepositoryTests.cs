using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedCreationRepositoryTests
{
    [Fact]
    public async Task Concurrent_identical_creates_commit_once_and_return_the_same_snapshot()
    {
        var database = Database();
        var request = Request();
        var actor = Actor();
        var entry = await new LegacyConsolidatedConfigurationCatalog(database).FindAsync(request.Parent, "reports/" + request.ReportId, default)
            ?? throw new InvalidOperationException("Fixture catalog missing.");
        var first = Repository(database);
        var second = Repository(database);
        var results = await Task.WhenAll(first.CreateAsync(actor, request, entry.Revision, default),
            second.CreateAsync(actor, request, entry.Revision, default));
        var replay = await Repository(database).FindReplayAsync(actor, request, default);
        await using var connection = await database.OpenAsync();
        using var query = new SqlCommand("""
            SELECT COUNT(*),MIN(f.QA_OPENDATA_STAT_SERIAL_KEY),MIN(l.QA_OPENDATA_STAT_SERIAL_KEY),MIN(l.CATALOG_REVISION),MAX(l.CATALOG_REVISION)
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l
                ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.PERIOD_KEY=@period AND f.FORM_KEY=@report AND l.TRX_MODE=N'Add'
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = Required("VERIFICATION_CONSOLIDATED_CATALOG");
        query.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = Required("VERIFICATION_CONSOLIDATED_CREATION_REPORT");
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Contains(results, x => x.Status == ConfigCreateStatus.Committed);
        Assert.Contains(results, x => x.Status == ConfigCreateStatus.Replayed);
        Assert.Equal(results[0].Resource, results[1].Resource);
        Assert.NotNull(replay);
        Assert.Equal(ConfigCreateStatus.Replayed, replay.Status);
        Assert.Equal(results[0].Resource, replay.Resource);
        Assert.True(found);
        Assert.Equal(1, reader.GetInt32(0));
        Assert.Equal(1, reader.GetInt32(1));
        Assert.Equal(1, reader.GetInt32(2));
        // User ruling D4: the creation keeps the catalog revision it was checked against.
        Assert.Equal((entry.Revision, entry.Revision), (reader.GetString(3), reader.GetString(4)));
    }

    [Fact]
    public async Task Catalog_revision_mismatch_rejects_creation_before_any_sequence_allocation()
    {
        var database = Database();
        var request = Request();
        await using var connection = await database.OpenAsync();
        var before = await SequenceValue(connection);
        var error = await Record.ExceptionAsync(() => Repository(database).CreateAsync(Actor(), request, "stale-revision", default));
        var after = await SequenceValue(connection);
        using var query = new SqlCommand("SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE RESOURCE_ID=@resource", connection);
        query.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = request.Name.Split('/')[3];
        var rows = await query.ExecuteScalarAsync();
        Assert.IsType<VerificationPersistenceUnavailableException>(error);
        Assert.Equal(before, after);
        Assert.Equal(0, rows);
    }

    private LegacyConsolidatedCreationRepository Repository(LegacyConsolidatedSqlDatabase database) =>
        new(database, TimeSpan.FromMinutes(5), Required("VERIFICATION_CONSOLIDATED_SEQUENCE"));
    private VerificationActor Actor() => new("fixture-issuer", Guid.NewGuid(), Required("VERIFICATION_CONSOLIDATED_CATALOG"));
    private ReportConfigCreationWrite Request()
    {
        var ids = new LegacyResourceIdentifier();
        var parent = "verificationPeriods/" + ids.Encode(Required("VERIFICATION_CONSOLIDATED_CATALOG"));
        return new(parent + "/reportConfigs/r" + Guid.NewGuid().ToString("N"),
            ids.Encode(Required("VERIFICATION_CONSOLIDATED_CREATION_REPORT")), "first", 7, Guid.NewGuid());
    }
    private string Required(string name) => Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException("Guarded SQL fixture required.");
    private LegacyConsolidatedSqlDatabase Database() => new(Required("VERIFICATION_CONSOLIDATED_CONNECTION"), Required("VERIFICATION_SQL_MACHINE"));
    private async Task<long> SequenceValue(SqlConnection connection)
    {
        using var query = new SqlCommand("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID=@sequence", connection);
        query.Parameters.Add("@sequence", SqlDbType.VarChar, 20).Value = Required("VERIFICATION_CONSOLIDATED_SEQUENCE");
        return (long)(await query.ExecuteScalarAsync())!;
    }
}
