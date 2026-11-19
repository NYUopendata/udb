using System.Data;
using System.Net;
using System.Net.Http.Json;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Audit_insert_failure_returns_safe_error_and_rolls_back_the_form()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var catalog = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        var report = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_FAULT_REPORT") ?? throw new InvalidOperationException("Fault catalog required.");
        var reason = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_FAULT_REASON") ?? throw new InvalidOperationException("Guarded fault fixture required.");
        var name = await Seed(database, catalog, report);
        var repository = new LegacyConsolidatedReportConfigRepository(database, TimeSpan.FromMinutes(5));
        var original = await repository.ReadAsync(name) ?? throw new InvalidOperationException("Missing fixture.");
        await using var host = new Host(new Grants(name), repository, catalog);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var failed = await client.PostAsJsonAsync("/v1/" + name + ":close",
            new { etag = original.ETag, reason, requestId = Guid.NewGuid() });
        var body = await failed.Content.ReadAsStringAsync();
        var current = await repository.ReadAsync(name);
        await using var connection = await database.OpenAsync();
        using var count = connection.CreateCommand();
        count.CommandText = """
            SELECT f.QA_OPENDATA_STAT_SERIAL_KEY,COUNT(l.RPT_SEQ)
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.PERIOD_KEY=@period AND f.FORM_KEY=@report
            GROUP BY f.QA_OPENDATA_STAT_SERIAL_KEY
            """;
        count.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = catalog;
        count.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = report;
        await using var reader = await count.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
        Assert.True(failed.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("wi06-sensitive-fault", body);
        Assert.DoesNotContain("QA_OPENDATA_STAT", body);
        Assert.Equal(original, current);
        Assert.True(found);
        Assert.Equal(1, reader.GetInt32(0));
        Assert.Equal(0, reader.GetInt32(1));
    }
}
