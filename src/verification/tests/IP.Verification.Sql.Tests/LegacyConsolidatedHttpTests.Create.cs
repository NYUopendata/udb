using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Concurrent_http_create_replays_one_persisted_resource()
    {
        await using var fixture = CreationFixture("HTTP_CREATE");
        var responses = await Task.WhenAll(fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body),
            fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body));
        using var first = responses[0];
        using var second = responses[1];
        var original = await first.Content.ReadAsStringAsync();
        var replay = await second.Content.ReadAsStringAsync();
        using var get = await fixture.Client.GetAsync("/v1/" + fixture.Name);
        var current = await get.Content.ReadAsStringAsync();
        var facts = await CreationFacts(fixture);
        using var document = JsonDocument.Parse(original);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.Equal(original, replay);
        Assert.Equal(original, current);
        Assert.Equal(fixture.Name, document.RootElement.GetProperty("name").GetString());
        Assert.Equal("OPEN", document.RootElement.GetProperty("state").GetString());
        Assert.Equal(7, document.RootElement.GetProperty("displayOrder").GetInt32());
        Assert.Equal(1, facts.Forms);
        Assert.Equal(1, facts.Audits);
    }

    [Fact]
    public async Task Revoked_create_grant_blocks_http_replay_without_changing_the_saved_resource()
    {
        await using var fixture = CreationFixture("HTTP_REVOKED");
        using var created = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        fixture.Grants.Allowed = false;
        using var denied = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        var facts = await CreationFacts(fixture);
        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(1, facts.Forms);
        Assert.Equal(1, facts.Audits);
    }

    [Fact]
    public async Task Http_create_audit_failure_hides_sql_details_and_rolls_back_allocation_and_rows()
    {
        await using var fixture = CreationFixture("HTTP_FAULT", fault: true);
        var before = await CreationFacts(fixture);
        using var failed = await fixture.Client.PostAsJsonAsync(fixture.Path, fixture.Body);
        var body = await failed.Content.ReadAsStringAsync();
        var after = await CreationFacts(fixture);
        Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
        Assert.True(failed.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("wi06-sensitive-fault", body);
        Assert.DoesNotContain("QA_OPENDATA", body);
        Assert.Equal(before.Sequence, after.Sequence);
        Assert.Equal(0, after.Forms);
        Assert.Equal(0, after.Audits);
    }

    private CreateFixture CreationFixture(string scenario, bool fault = false, bool configured = false)
    {
        var database = new LegacyConsolidatedSqlDatabase(CreationVariable("VERIFICATION_CONSOLIDATED_CONNECTION"), CreationVariable("VERIFICATION_SQL_MACHINE"));
        var period = CreationVariable("VERIFICATION_CONSOLIDATED_PERIOD_" + scenario);
        var ids = new LegacyResourceIdentifier();
        var parent = "verificationPeriods/" + ids.Encode(period);
        var resource = fault ? CreationVariable("VERIFICATION_CONSOLIDATED_FAULT_RESOURCE") : "r" + Guid.NewGuid().ToString("N");
        var name = parent + "/reportConfigs/" + resource;
        var grants = new Grants(name, parent);
        var adapters = new CreationAdapters(new LegacyConsolidatedCreationRepository(database, TimeSpan.FromMinutes(5),
            CreationVariable("VERIFICATION_CONSOLIDATED_SEQUENCE")), new LegacyConsolidatedConfigurationCatalog(database));
        var host = new Host(grants, new LegacyConsolidatedReportConfigRepository(database, TimeSpan.FromMinutes(5)),
            CreationVariable("VERIFICATION_CONSOLIDATED_CATALOG"), configured ? null : adapters, configured: configured);
        var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        var path = "/v1/" + parent + "/reportConfigs?reportConfigId=" + resource + "&requestId=" + Guid.NewGuid().ToString("D");
        return new(database, host, client, grants, period, name, path, configured ? "SEQ_RPT" : CreationVariable("VERIFICATION_CONSOLIDATED_SEQUENCE"),
            new { report = "reports/" + ids.Encode(CreationVariable("VERIFICATION_CONSOLIDATED_CREATION_REPORT")), section = "first", displayOrder = 7 });
    }

    private async Task<CreateFacts> CreationFacts(CreateFixture fixture)
    {
        await using var connection = await fixture.Database.OpenAsync();
        using var query = new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE PERIOD_KEY=@period),
                (SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE PERIOD_KEY=@period),
                (SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID=@sequence)
            """, connection);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = fixture.Period;
        query.Parameters.Add("@sequence", SqlDbType.VarChar, 20).Value = fixture.Sequence;
        await using var reader = await query.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) throw new InvalidOperationException("Fixture facts missing.");
        return new(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt64(2));
    }
    private string CreationVariable(string name) => Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException("Guarded fixture required.");
    private sealed record CreateFacts(int Forms, int Audits, long Sequence);
    private sealed record CreateFixture(LegacyConsolidatedSqlDatabase Database, Host Host, HttpClient Client,
        Grants Grants, string Period, string Name, string Path, string Sequence, object Body) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await Host.DisposeAsync();
        }
    }
}
