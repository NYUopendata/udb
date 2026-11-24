using System.Net;
using System.Text.Json;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

// School signature summary on the legacy tables: the summary ETag binds a later signature upload.
public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Http_summary_lists_completed_legacy_results_with_requirement_revision()
    {
        var f = new CheckWriteFixture("SUMMARYDONE");
        var (status, json) = await SummaryHttp(f);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("1", json.GetProperty("signatureRequirementRevision").GetString());
        Assert.StartsWith("\"summary-v1.", json.GetProperty("etag").GetString());
        Assert.Equal("fixture", json.GetProperty("entries")[0].GetProperty("comment").GetString());
        Assert.Equal(f.Name, json.GetProperty("entries")[0].GetProperty("reportCheck").GetString());
    }

    [Fact]
    public async Task Http_summary_rejects_school_with_incomplete_checks()
    {
        var f = new CheckWriteFixture("SUMMARYPENDING");
        var (status, json) = await SummaryHttp(f);
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("CHECKS_INCOMPLETE", Reason(json));
    }

    [Fact]
    public async Task Http_summary_fails_closed_when_assignment_evidence_expects_more_reports()
    {
        var f = new CheckWriteFixture("SUMMARYMISSING");
        var (status, _) = await SummaryHttp(f);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
    }

    [Fact]
    public async Task Changed_response_changes_summary_etag_and_requirement_revision()
    {
        var f = new CheckWriteFixture("SUMMARYCHANGE"); var (_, original) = await SummaryHttp(f);
        await f.Repository().ExecuteAsync(f.Actor, f.Respond(await f.ETag(), "修改後的回覆", Guid.NewGuid()));
        var (status, current) = await SummaryHttp(f);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.NotEqual(original.GetProperty("etag").GetString(), current.GetProperty("etag").GetString());
        Assert.Equal("2", current.GetProperty("signatureRequirementRevision").GetString());
        Assert.Equal("修改後的回覆", current.GetProperty("entries")[0].GetProperty("comment").GetString());
    }

    private static async Task<(HttpStatusCode Status, JsonElement Json)> SummaryHttp(CheckWriteFixture f)
    {
        await using var host = new Host(new Grants(f.ConfigName), new LegacyConsolidatedReportConfigRepository(f.Database, TimeSpan.FromMinutes(5)), f.User, configured: true);
        await using var app = host.WithWebHostBuilder(f.Configure);
        using var client = app.CreateClient(); client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + f.SchoolName + "/summary");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return (response.StatusCode, json.RootElement.Clone());
    }

    private static string? Reason(JsonElement json)
        => json.GetProperty("error").GetProperty("details").EnumerateArray()
            .Select(x => x.TryGetProperty("reason", out var r) ? r.GetString() : null).FirstOrDefault(x => x is not null);
}
