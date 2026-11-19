using System.Data;
using System.Net;
using System.Net.Http.Json;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Concurrent_http_close_requests_return_the_same_response_and_write_one_audit()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var catalog = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        var report = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONCURRENT_REPORT") ?? throw new InvalidOperationException("Concurrent catalog required.");
        var name = await Seed(database, catalog, report);
        var repository = new LegacyConsolidatedReportConfigRepository(database, TimeSpan.FromMinutes(5));
        var original = await repository.ReadAsync(name) ?? throw new InvalidOperationException("Missing fixture.");
        await using var host = new Host(new Grants(name), repository, catalog);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        var body = new { etag = original.ETag, reason = "concurrent close", requestId = Guid.NewGuid() };
        var responses = await Task.WhenAll(client.PostAsJsonAsync("/v1/" + name + ":close", body),
            client.PostAsJsonAsync("/v1/" + name + ":close", body));
        using var first = responses[0];
        using var second = responses[1];
        var firstBody = await first.Content.ReadAsStringAsync();
        var secondBody = await second.Content.ReadAsStringAsync();
        await using var connection = await database.OpenAsync();
        using var count = connection.CreateCommand();
        count.CommandText = """
            SELECT f.QA_OPENDATA_STAT_SERIAL_KEY,COUNT(l.RPT_SEQ)
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM f
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG l ON l.QA_OPENDATA_STAT_KEY=f.QA_OPENDATA_STAT_KEY
            WHERE f.PERIOD_KEY=@period AND f.FORM_KEY=@report
            GROUP BY f.QA_OPENDATA_STAT_SERIAL_KEY
            """;
        count.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = catalog;
        count.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = report;
        await using var reader = await count.ExecuteReaderAsync();
        var found = await reader.ReadAsync();
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(firstBody, secondBody);
        Assert.True(found);
        Assert.Equal(2, reader.GetInt32(0));
        Assert.Equal(1, reader.GetInt32(1));
    }
}
