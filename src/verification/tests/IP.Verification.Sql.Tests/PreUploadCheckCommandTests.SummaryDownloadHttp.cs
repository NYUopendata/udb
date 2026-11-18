using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task ProductSummaryDownload_http_renders_complete_sql_content_without_mutating_school_facts()
    {
        await using var f = await Fixture.Create(); await SummaryRespond(f, "c1", " 第一張\r\n😀 "); await SummaryRespond(f, "c2", "第二張");
        var parent = SummaryParent(f); var access = new CommandAccess(parent) { Operation = VerificationOperation.DownloadSignatureSummary };
        var document = new SummaryHttpDocument(); await using var original = new HistoryHttpHost(f, access);
        await using var host = SummaryDownloadHost(original, document); using var identity = original.Client(); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = identity.DefaultRequestHeaders.Authorization;
        var summary = await HistoryHttp(client, parent + "/summary"); var before = await f.Facts();
        using var response = await client.GetAsync(SummaryDownloadUrl(parent, summary.GetProperty("etag").GetString()!));
        Assert.Equal(200, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
        using var content = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync());
        var entries = content.RootElement.EnumerateArray().ToArray(); Assert.Equal(2, entries.Length);
        Assert.Equal(parent + "/reportChecks/c1", entries[0].GetProperty("name").GetString()); Assert.Equal(" 第一張\r\n😀 ", entries[0].GetProperty("comment").GetString());
        Assert.Equal(parent + "/reportChecks/c2", entries[1].GetProperty("name").GetString()); Assert.Equal("第二張", entries[1].GetProperty("comment").GetString());
        Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task ProductSummaryDownload_http_rereads_sql_after_render_and_rejects_withdrawn_or_old_summary()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f); var parent = SummaryParent(f);
        var access = new CommandAccess(parent) { Operation = VerificationOperation.DownloadSignatureSummary };
        var document = new SummaryHttpDocument(); await using var original = new HistoryHttpHost(f, access);
        await using var host = SummaryDownloadHost(original, document); using var identity = original.Client(); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = identity.DefaultRequestHeaders.Authorization;
        var first = await HistoryHttp(client, parent + "/summary"); var old = first.GetProperty("etag").GetString()!;
        document.DuringRender = async () =>
        {
            document.DuringRender = null;
            Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
        };
        await HistoryHttp(client, parent + "/summary:download?etag=" + Uri.EscapeDataString(old), 400, "CHECKS_INCOMPLETE");
        await SummaryRespond(f, "c1", "重新確認");
        await HistoryHttp(client, parent + "/summary:download?etag=" + Uri.EscapeDataString(old), 409, "ETAG_MISMATCH");
        var current = await HistoryHttp(client, parent + "/summary");
        using var response = await client.GetAsync(SummaryDownloadUrl(parent, current.GetProperty("etag").GetString()!));
        Assert.Equal(200, (int)response.StatusCode); Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
        using var content = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync());
        Assert.Equal("重新確認", content.RootElement[0].GetProperty("comment").GetString());
        Assert.Equal(3, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }

    private static string SummaryDownloadUrl(string parent, string etag) => "/v1/" + parent + "/summary:download?etag=" + Uri.EscapeDataString(etag);
    private static WebApplicationFactory<Program> SummaryDownloadHost(HistoryHttpHost original, SummaryHttpDocument document)
        => original.WithWebHostBuilder(b =>
        {
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            { ["VerificationSummaryDownload:Mode"] = "Enabled", ["VerificationSummaryDownload:MaximumDocumentBytes"] = "50000" }));
            b.ConfigureServices(s => s.AddSingleton<IVerificationSummaryDocumentProvider>(document));
        });

    // Synthetic JSON serialization proves the real SQL-to-HTTP boundary, not a formal print layout.
    private sealed class SummaryHttpDocument : IVerificationSummaryDocumentProvider
    {
        public Func<Task>? DuringRender;
        public async Task<VerificationSummaryDocument?> CreateAsync(VerificationSummaryView summary, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var bytes = JsonSerializer.SerializeToUtf8Bytes(summary.Entries.Select(x => new { name = x.ReportCheck, comment = x.Comment }));
            if (DuringRender is not null) await DuringRender();
            return new(summary.Name, summary.ETag, "synthetic-json-v1", "application/json", Convert.ToHexString(SHA256.HashData(bytes)), bytes);
        }
        public Task<bool> IsCurrentAsync(VerificationSummaryView summary, string version, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); return Task.FromResult(version == "synthetic-json-v1"); }
    }
}
