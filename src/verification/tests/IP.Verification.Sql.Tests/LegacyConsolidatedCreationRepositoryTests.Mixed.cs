using System.Data;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedCreationRepositoryTests
{
    [Fact]
    public async Task Closing_one_form_while_creating_another_preserves_both_audit_histories()
    {
        var database = Database();
        var actor = Actor();
        var newRequest = GuardRequest("MIXED");
        var oldRequest = GuardRequest("MIXED") with
        {
            ReportId = new LegacyResourceIdentifier().Encode(Required("VERIFICATION_CONSOLIDATED_CATALOG"))
        };
        var catalog = new LegacyConsolidatedConfigurationCatalog(database);
        var oldEntry = await catalog.FindAsync(oldRequest.Parent, "reports/" + oldRequest.ReportId, default)
            ?? throw new InvalidOperationException("Fixture catalog missing.");
        var created = await Repository(database).CreateAsync(actor, oldRequest, oldEntry.Revision, default);
        var original = created.Resource ?? throw new InvalidOperationException("Original configuration missing.");
        var entry = await catalog.FindAsync(newRequest.Parent, "reports/" + newRequest.ReportId, default)
            ?? throw new InvalidOperationException("Fixture catalog missing.");
        var closeRepository = new LegacyConsolidatedReportConfigRepository(database, TimeSpan.FromMinutes(5));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var closing = closeRepository.CloseAsync(actor, new(original.Name, original.ETag, "mixed close", Guid.NewGuid()), timeout.Token);
        var creating = Repository(database).CreateAsync(actor, newRequest, entry.Revision, timeout.Token);
        await Task.WhenAll(closing, creating);
        var closed = await closing;
        var added = await creating;
        var originalNow = await closeRepository.ReadAsync(original.Name);
        var newNow = await closeRepository.ReadAsync(newRequest.Name);
        await using var connection = await database.OpenAsync();
        using var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=@period),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period AND TRX_MODE='Add'),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period AND TRX_MODE='Update'),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
                    JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
                        AND l.QA_OPENDATA_STAT_SERIAL_KEY=f.QA_OPENDATA_STAT_SERIAL_KEY
                    WHERE f.PERIOD_KEY=@period AND l.AFTER_VERSION=f.ROW_VERSION AND l.CHECK_STATUS=f.CHECK_STATUS)
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = Required("VERIFICATION_CONSOLIDATED_PERIOD_MIXED");
        await using var reader = await query.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Equal(ConfigCloseStatus.Committed, closed.Status);
        Assert.Equal(ConfigCreateStatus.Committed, added.Status);
        Assert.NotNull(originalNow);
        Assert.NotNull(newNow);
        Assert.Equal("CLOSED", originalNow.State);
        Assert.Equal("OPEN", newNow.State);
        Assert.Equal(closed.Response!.Config, originalNow);
        Assert.Equal(added.Resource, newNow);
        Assert.True(found);
        Assert.Equal(2, reader.GetInt32(0));
        Assert.Equal(2, reader.GetInt32(1));
        Assert.Equal(1, reader.GetInt32(2));
        Assert.Equal(2, reader.GetInt32(3));
    }
}
