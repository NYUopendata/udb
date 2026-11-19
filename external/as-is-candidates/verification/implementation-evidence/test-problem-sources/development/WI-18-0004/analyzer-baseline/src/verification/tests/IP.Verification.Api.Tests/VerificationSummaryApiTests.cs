using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class VerificationSummaryApiTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01", Name = School + "/summary";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T12:00:00.1234567Z");

    [Fact]
    public async Task Get_returns_summary_resource_with_precise_versions_comments_and_no_actor_or_file_claim()
    {
        await using var f = new Fixture(); var data = await f.Get();
        Assert.Equal(Name, data.GetProperty("name").GetString()); Assert.Equal("s01", data.GetProperty("school").GetString());
        Assert.Equal("p115", data.GetProperty("period").GetString()); Assert.Equal("9223372036854775807", data.GetProperty("signatureRequirementRevision").GetString());
        Assert.Equal("2026-11-18T12:00:00.1234567Z", data.GetProperty("generatedTime").GetString());
        var entry = Assert.Single(data.GetProperty("entries").EnumerateArray());
        Assert.Equal(School + "/reportChecks/c1", entry.GetProperty("reportCheck").GetString());
        Assert.Equal("verificationPeriods/p115/reportConfigs/cfg1", entry.GetProperty("reportConfig").GetString());
        Assert.Equal("r1", entry.GetProperty("reportId").GetString()); Assert.Equal("資料:007", entry.GetProperty("dataRevision").GetString());
        Assert.Equal("9223372036854775807", entry.GetProperty("responseRevision").GetString()); Assert.Equal(" 問題\r\n😀 ", entry.GetProperty("comment").GetString());
        Assert.False(entry.TryGetProperty("actor", out _)); Assert.False(data.TryGetProperty("downloadUrl", out _));
        Assert.Equal(School, f.Repo.LastName); var etag = data.GetProperty("etag").GetString(); Assert.False(string.IsNullOrWhiteSpace(etag));
        f.Client.DefaultRequestHeaders.TryAddWithoutValidation("If-None-Match", etag);
        Assert.Equal(etag, (await f.Get()).GetProperty("etag").GetString()); // Always reauthorize; no cached304 bypass.
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Identity_and_exact_school_capability_precede_query_validation_and_storage(bool authenticated)
    {
        await using var f = new Fixture();
        if (authenticated) f.Access.Grants = [new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, School, true)];
        else f.Client.DefaultRequestHeaders.Authorization = null;
        await f.Get(query: "?school=s02", status: authenticated ? 403 : 401, reason: authenticated ? "ACCESS_DENIED" : "IDENTITY_REQUIRED");
        Assert.Equal(0, f.Repo.Reads);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Get_rejects_noncanonical_scope_or_query_overrides(bool invalidName)
    {
        await using var f = new Fixture();
        await f.Get(query: invalidName ? "" : "?etag=old&school=s02", path: invalidName ? Name.Replace("p115", "INVALID") : null, status: 400, reason: "REQUEST_INVALID");
        Assert.Equal(0, f.Repo.Reads);
    }

    [Theory]
    [InlineData("pending", 400, "FAILED_PRECONDITION", "CHECKS_INCOMPLETE")]
    [InlineData("empty", 400, "FAILED_PRECONDITION", "SIGNATURE_NOT_APPLICABLE")]
    [InlineData("corrupt", 503, "UNAVAILABLE", "VERIFICATION_SUMMARY_DATA_UNAVAILABLE")]
    [InlineData("missing", 404, "NOT_FOUND", "RESOURCE_NOT_FOUND")]
    [InlineData("storage", 503, "UNAVAILABLE", "PERSISTENCE_UNAVAILABLE")]
    [InlineData("access", 503, "UNAVAILABLE", "ACCESS_SOURCE_UNAVAILABLE")]
    [InlineData("crash", 500, "INTERNAL", "INTERNAL_ERROR")]
    public async Task Distinct_application_outcomes_use_safe_http_status_and_error_contract(string fault, int status, string canonicalStatus, string reason)
    {
        await using var f = new Fixture(); var s = f.Repo.Snapshot!;
        if (fault == "pending") { var row = s.Checks![0]; f.Repo.Snapshot = s with { Checks = [row with { Read = row.Read with { Check = row.Read.Check with { State = "PENDING", CurrentResponseRevision = null }, CurrentResponse = null }, Response = null }] }; }
        if (fault == "empty") f.Repo.Snapshot = s with { ExpectedCount = 0, Checks = [] };
        if (fault == "corrupt") f.Repo.Snapshot = s with { Checks = [] };
        if (fault == "missing") f.Repo.Snapshot = null;
        f.Repo.Unavailable = fault == "storage"; f.Access.Unavailable = fault == "access"; f.Repo.Crash = fault == "crash";
        var body = await f.Get(status: status, reason: reason);
        Assert.Equal(canonicalStatus, body.GetProperty("error").GetProperty("status").GetString()); Assert.False(body.TryGetProperty("entries", out _));
    }

    [Theory]
    [InlineData(false, true, "VERIFICATION_SUMMARY_UNAVAILABLE")]
    [InlineData(true, false, "PERSISTENCE_UNAVAILABLE")]
    public async Task Unconfigured_summary_or_storage_fails_closed(bool enabled, bool repository, string reason)
    { await using var f = new Fixture(enabled, repository); await f.Get(status: 503, reason: reason); }

    [Fact]
    public async Task Cancellation_reaches_repository_and_same_client_can_retry()
    {
        await using var f = new Fixture(); await f.Get(); f.Repo.Wait = true; using var stop = new CancellationTokenSource();
        var pending = f.Client.GetAsync("/v1/" + Name, stop.Token); await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5)); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending); await f.Repo.Finished.Task.WaitAsync(TimeSpan.FromSeconds(5));
        f.Repo.Wait = false; await f.Get();
    }

    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Repo : IVerificationSummaryReadRepository
    {
        public VerificationSummaryReadSnapshot? Snapshot = Create(); public int Reads; public string? LastName; public bool Unavailable, Crash, Wait;
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Finished { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<VerificationSummaryReadSnapshot?> ReadAsync(string name, CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); Reads++; LastName = name;
            if (Unavailable) throw new VerificationPersistenceUnavailableException();
            if (Crash) throw new InvalidOperationException("secret-sentinel SQL");
            if (Wait) { Entered.TrySetResult(); try { await Task.Delay(Timeout.InfiniteTimeSpan, token); } finally { Finished.TrySetResult(); } }
            return Snapshot;
        }
        private static VerificationSummaryReadSnapshot Create()
        {
            var check = School + "/reportChecks/c1"; var history = Now.AddSeconds(-1);
            var stage = new StageSnapshot("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-v1", null);
            return new(School, long.MaxValue, 1, "source-v1", Now.AddDays(-1), 1, stage, Now, [new(
                new(new(check, "r1", "資料:007", long.MaxValue, long.MaxValue, "COMPLETED", "check-v1", long.MaxValue), stage,
                    new("verificationPeriods/p115/reportConfigs/cfg1", "r1", "first", "OPEN", "config-v1", null),
                    new(School, 1, 1, 1, true, "source-v1", Now.AddDays(-1)), new(check, long.MaxValue, "資料:007", history), Now),
                new(check + "/responses/9223372036854775807", " 問題\r\n😀 ", "資料:007", long.MaxValue, new("secret-sentinel", Guid.NewGuid(), "secret-sentinel"), history))]);
        }
    }
    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IdentityTestFactory identity = new(); private readonly WebApplicationFactory<Program> host;
        public FakeAccessSource Access { get; } = new() { Grants = [new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, School, true)] };
        public Repo Repo { get; } = new(); public HttpClient Client { get; }
        public Fixture(bool enabled = true, bool repository = true)
        {
            host = identity.WithWebHostBuilder(b =>
            {
                b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?> { ["VerificationProgress:Mode"] = enabled ? "Enabled" : "Unconfigured", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60" }));
                b.ConfigureServices(s =>
                {
                    s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(Access); s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(new Clock());
                    if (repository) { s.RemoveAll<IVerificationSummaryReadRepository>(); s.AddSingleton<IVerificationSummaryReadRepository>(Repo); }
                });
            });
            Client = host.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }
        public async Task<JsonElement> Get(string query = "", string? path = null, int status = 200, string? reason = null)
        {
            using var response = await Client.GetAsync("/v1/" + (path ?? Name) + query); var text = await response.Content.ReadAsStringAsync();
            Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore); Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
            Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text);
            using var json = JsonDocument.Parse(text);
            if (reason is not null)
            {
                var error = json.RootElement.GetProperty("error"); Assert.Equal(status, error.GetProperty("code").GetInt32());
                var detail = Assert.Single(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo");
                Assert.Equal(reason, detail.GetProperty("reason").GetString()); Assert.Equal("verification.udb", detail.GetProperty("domain").GetString());
            }
            return json.RootElement.Clone();
        }
        public async ValueTask DisposeAsync() { Client.Dispose(); await host.DisposeAsync(); await identity.DisposeAsync(); }
    }
}
