using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

// Real product HTTP/DI with synthetic identity, snapshot and document bytes; no formal print sample.
public sealed class VerificationSummaryDownloadApiTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01", Name = School + "/summary";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T14:00:00Z");

    [Fact]
    public async Task Download_returns_exact_attachment_bytes_without_cache_or_range_bypass()
    {
        await using var f = new Fixture(); var etag = await f.Etag();
        f.Client.DefaultRequestHeaders.TryAddWithoutValidation("If-None-Match", etag);
        f.Client.DefaultRequestHeaders.Range = new RangeHeaderValue(0, 0);
        using var response = await f.Client.GetAsync(Url(etag));
        var documentBytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(200, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Equal(Provider.Bytes, documentBytes);
        Assert.Equal("application/octet-stream", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal("verification-summary", response.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Null(response.Headers.ETag); Assert.Null(response.Content.Headers.ContentRange);
        Assert.Equal(Name, f.Provider.Seen!.Name); Assert.Equal(etag, f.Provider.Seen.ETag); Assert.Equal(2, f.Provider.Seen.Entries.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?etag=")]
    [InlineData("?etag=x&etag=y")]
    [InlineData("?etag=x&school=s02")]
    [InlineData("?ETAG=x")]
    public async Task Query_requires_one_exact_nonblank_etag_and_no_overrides(string query)
    {
        await using var f = new Fixture(); await f.Error(query, 400, "REQUEST_INVALID");
        Assert.Equal(0, f.Repo.Reads); Assert.Null(f.Provider.Seen);
    }

    [Fact]
    public async Task Download_does_not_accept_a_request_body()
    {
        await using var f = new Fixture(); using var request = new HttpRequestMessage(HttpMethod.Get, Url("x")) { Content = new StringContent("{}") };
        using var response = await f.Client.SendAsync(request); await Error(response, 400, "REQUEST_INVALID");
        Assert.Equal(0, f.Repo.Reads); Assert.Null(f.Provider.Seen);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Identity_and_exact_school_scope_precede_query_and_provider(bool authenticated)
    {
        await using var f = new Fixture();
        if (authenticated) f.Access.Grants = [f.Access.Grants[0] with { ResourceName = School.Replace("s01", "s02") }];
        else f.Client.DefaultRequestHeaders.Authorization = null;
        await f.Error("?school=s02", authenticated ? 403 : 401, authenticated ? "ACCESS_DENIED" : "IDENTITY_REQUIRED");
        Assert.Equal(0, f.Repo.Reads); Assert.Null(f.Provider.Seen);
    }

    [Fact]
    public async Task Stale_query_etag_returns_conflict_without_rendering()
    {
        await using var f = new Fixture(); await f.Error("?etag=old", 409, "ETAG_MISMATCH"); Assert.Null(f.Provider.Seen);
    }

    [Fact]
    public async Task One_incomplete_school_report_prevents_download()
    {
        await using var f = new Fixture(); var etag = await f.Etag(); f.Repo.WithdrawLast();
        await f.Error(Query(etag), 400, "CHECKS_INCOMPLETE"); Assert.Null(f.Provider.Seen);
    }

    [Fact]
    public async Task Revocation_during_render_returns_json_error_without_file()
    {
        await using var f = new Fixture(); var etag = await f.Etag(); f.Provider.DuringRender = () => f.Access.Grants = [];
        await f.Error(Query(etag), 403, "ACCESS_DENIED");
    }

    [Theory]
    [InlineData("checksum", 503, "SUMMARY_DOCUMENT_INVALID")]
    [InlineData("version", 400, "SUMMARY_OUTDATED")]
    [InlineData("unavailable", 503, "SUMMARY_DOCUMENT_UNAVAILABLE")]
    [InlineData("crash", 500, "INTERNAL_ERROR")]
    public async Task Document_failures_have_safe_json_errors_not_attachment_responses(string fault, int status, string reason)
    {
        await using var f = new Fixture(); var etag = await f.Etag(); f.Provider.Fault = fault;
        await f.Error(Query(etag), status, reason);
    }

    [Theory]
    [InlineData(false, true, true, "SUMMARY_DOWNLOAD_UNAVAILABLE")]
    [InlineData(true, false, true, "SUMMARY_DOWNLOAD_UNAVAILABLE")]
    [InlineData(true, true, false, "SUMMARY_DOCUMENT_UNAVAILABLE")]
    public async Task Unconfigured_download_progress_or_document_provider_fails_closed(bool enabled, bool progress, bool provider, string reason)
    {
        await using var f = new Fixture(enabled, progress, provider);
        var etag = progress ? await f.Etag() : "unused";
        await f.Error(Query(etag), 503, reason); Assert.Null(f.Provider.Seen);
    }

    [Fact]
    public async Task Http_cancellation_reaches_document_provider_and_next_request_can_succeed()
    {
        await using var f = new Fixture(); var etag = await f.Etag();
        f.Provider.Wait = true; using var stop = new CancellationTokenSource();
        var pending = f.Client.GetAsync(Url(etag), stop.Token);
        await f.Provider.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5)); stop.Cancel();
        var canceled = false;
        try { using var unexpectedResponse = await pending; }
        catch (OperationCanceledException) { canceled = true; }
        await f.Provider.Finished.Task.WaitAsync(TimeSpan.FromSeconds(5));
        f.Provider.Wait = false; using var response = await f.Client.GetAsync(Url(etag));
        Assert.True(canceled, "取消 HTTP 要求時，文件產生器應觀察到取消。");
        Assert.Equal(200, (int)response.StatusCode);
    }

    private static string Query(string etag) => "?etag=" + Uri.EscapeDataString(etag);
    private static string Url(string etag) => "/v1/" + Name + ":download" + Query(etag);
    private static async Task Error(HttpResponseMessage response, int status, string reason)
    {
        Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Null(response.Content.Headers.ContentDisposition); Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var text = await response.Content.ReadAsStringAsync(); Assert.DoesNotContain("secret-sentinel", text);
        using var json = JsonDocument.Parse(text); var error = json.RootElement.GetProperty("error");
        Assert.Equal(status, error.GetProperty("code").GetInt32());
        var detail = Assert.Single(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo");
        Assert.Equal(reason, detail.GetProperty("reason").GetString()); Assert.Equal("verification.udb", detail.GetProperty("domain").GetString());
    }

    private sealed class Provider : IVerificationSummaryDocumentProvider
    {
        public static readonly byte[] Bytes = [7, 0, 255, 1];
        public VerificationSummaryView? Seen; public string? Fault; public Action? DuringRender; public bool Wait;
        public TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously), Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<VerificationSummaryDocument?> CreateAsync(VerificationSummaryView summary, CancellationToken ct)
        {
            Seen = summary; DuringRender?.Invoke();
            if (Fault == "unavailable") throw new VerificationSummaryDocumentUnavailableException();
            if (Fault == "crash") throw new InvalidOperationException("secret-sentinel renderer");
            if (Wait) { Entered.TrySetResult(); try { await Task.Delay(Timeout.InfiniteTimeSpan, ct); } finally { Finished.TrySetResult(); } }
            return new(summary.Name, summary.ETag, "fixture-layout-v1", "application/octet-stream",
                Fault == "checksum" ? "wrong" : Convert.ToHexString(SHA256.HashData(Bytes)), Bytes);
        }
        public Task<bool> IsCurrentAsync(VerificationSummaryView summary, string version, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); return Task.FromResult(Fault != "version"); }
    }
    private sealed class Repo : IVerificationSummaryReadRepository
    {
        public VerificationSummaryReadSnapshot Snapshot = Create(); public int Reads;
        public Task<VerificationSummaryReadSnapshot?> ReadAsync(string name, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); Reads++; Assert.Equal(School, name); return Task.FromResult<VerificationSummaryReadSnapshot?>(Snapshot); }
        public void WithdrawLast()
        {
            var row = Snapshot.Checks![1];
            Snapshot = Snapshot with { Checks = [Snapshot.Checks[0], row with { Read = row.Read with { Check = row.Read.Check with { State = "PENDING", CurrentResponseRevision = null }, CurrentResponse = null }, Response = null }] };
        }
        private static VerificationSummaryReadSnapshot Create()
        {
            var stage = new StageSnapshot("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-v1", null);
            var rows = Enumerable.Range(1, 2).Select(i =>
            {
                var name = School + "/reportChecks/c" + i;
                var read = new ReportCheckReadSnapshot(new(name, "r" + i, "data-v1", 1, 1, "COMPLETED", "row-v1", 1), stage,
                    new("verificationPeriods/p115/reportConfigs/r" + i, "r" + i, "first", "OPEN", "config-v1", null),
                    new(School, 1, 2, 2, true, "assignment-v1", Now.AddDays(-1)), new(name, 1, "data-v1", Now.AddMinutes(-1)), Now);
                return new SummaryCheckSnapshot(read, new(name + "/responses/1", "原備註" + i, "data-v1", 1, new("fixture", Guid.NewGuid(), "fixture"), Now.AddMinutes(-1)));
            }).ToArray();
            return new(School, 1, 1, "assignment-v1", Now.AddDays(-1), 2, stage, Now, rows);
        }
    }
    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IdentityTestFactory identity = new(); private readonly WebApplicationFactory<Program> host;
        public FakeAccessSource Access = new() { Grants = [new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, School, true)] };
        public Repo Repo = new(); public Provider Provider = new(); public HttpClient Client;
        public Fixture(bool enabled = true, bool progress = true, bool provider = true)
        {
            host = identity.WithWebHostBuilder(b =>
            {
                b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["VerificationProgress:Mode"] = progress ? "Enabled" : "Unconfigured", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60",
                    ["VerificationSummaryDownload:Mode"] = enabled ? "Enabled" : "Unconfigured", ["VerificationSummaryDownload:MaximumDocumentBytes"] = "4"
                }));
                b.ConfigureServices(s =>
                {
                    s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(Access);
                    s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(new Clock());
                    s.RemoveAll<IVerificationSummaryReadRepository>(); s.AddSingleton<IVerificationSummaryReadRepository>(Repo);
                    if (provider) { s.RemoveAll<IVerificationSummaryDocumentProvider>(); s.AddSingleton<IVerificationSummaryDocumentProvider>(Provider); }
                });
            });
            Client = host.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }
        public async Task<string> Etag()
        {
            using var response = await Client.GetAsync("/v1/" + Name); Assert.Equal(200, (int)response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); return json.RootElement.GetProperty("etag").GetString()!;
        }
        public async Task Error(string query, int status, string reason)
        { using var response = await Client.GetAsync("/v1/" + Name + ":download" + query); await VerificationSummaryDownloadApiTests.Error(response, status, reason); }
        public async ValueTask DisposeAsync() { Client.Dispose(); await host.DisposeAsync(); await identity.DisposeAsync(); }
    }
}
