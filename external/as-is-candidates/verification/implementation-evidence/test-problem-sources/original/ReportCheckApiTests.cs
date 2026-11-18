using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ReportCheckApiTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = School + "/reportChecks/c1";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    [Theory]
    [InlineData("current", "COMPLETED")]
    [InlineData("stale", "RECHECK_REQUIRED")]
    [InlineData("withdrawn", "PENDING")]
    public async Task Get_returns_resource_itself_and_only_valid_history_reference(string variant, string state)
    {
        await using var f = new Fixture(); var s = f.Repo.Snapshot!;
        if (variant == "stale") f.Repo.Snapshot = s with { Check = s.Check with { DataRevision = "版:008" } };
        if (variant == "withdrawn") f.Repo.Snapshot = s with { Check = s.Check with { State = "PENDING", CurrentResponseRevision = null }, CurrentResponse = null };
        var data = await f.Get();
        Assert.Equal(Name, data.GetProperty("name").GetString()); Assert.Equal("verificationPeriods/p115/reportConfigs/cfg1", data.GetProperty("reportConfig").GetString());
        Assert.Equal("first", data.GetProperty("section").GetString()); Assert.Equal("7", data.GetProperty("responseRevision").GetString());
        Assert.Equal(f.Repo.Snapshot!.Check.DataRevision, data.GetProperty("dataRevision").GetString()); Assert.Equal(state, data.GetProperty("state").GetString());
        Assert.Equal("\"check-v1\"", data.GetProperty("etag").GetString());
        Assert.Equal("GetReportCheck", Assert.Single(data.GetProperty("allowedActions").EnumerateArray()).GetString());
        if (variant == "current") Assert.Equal(Name + "/responses/7", data.GetProperty("currentResponse").GetString());
        else Assert.False(data.TryGetProperty("currentResponse", out _));
        Assert.Equal(variant == "current" ? 9 : 8, data.EnumerateObject().Count());
        Assert.Equal(3, f.Source.Calls); Assert.Equal(1, f.Repo.Reads); Assert.Equal(Name, f.Repo.LastName);
        Assert.Equal("legacy-user-1", f.Source.LastActor!.LegacyUserKey);
    }
    [Fact]
    public async Task Int64_response_counter_is_not_rounded_to_javascript_number()
    {
        await using var f = new Fixture(); var s = f.Repo.Snapshot!;
        f.Repo.Snapshot = s with { Check = s.Check with { ResponseRevision = long.MaxValue, CurrentResponseRevision = long.MaxValue }, CurrentResponse = s.CurrentResponse! with { ResponseRevision = long.MaxValue } };
        var data = await f.Get(); Assert.Equal("9223372036854775807", data.GetProperty("responseRevision").GetString());
        Assert.Equal(Name + "/responses/9223372036854775807", data.GetProperty("currentResponse").GetString());
    }
    [Theory]
    [InlineData("none")]
    [InlineData("school-only")]
    [InlineData("respond-only")]
    [InlineData("other-school")]
    [InlineData("other-period")]
    [InlineData("inactive")]
    public async Task Read_grant_required_before_storage_and_query_validation(string variant)
    {
        await using var f = new Fixture(); var g = f.Source.Grants[0];
        f.Source.Grants = variant switch
        {
            "none" => [], "school-only" => [g with { ResourceName = School, Operation = VerificationOperation.ReadSchoolProgress }],
            "respond-only" => [g with { Operation = VerificationOperation.RespondReportCheck }],
            "other-school" => [g with { ResourceName = Name.Replace("s01", "s02") }],
            "other-period" => [g with { ResourceName = Name.Replace("p115", "p114") }], _ => [g with { Active = false }]
        };
        await f.Get(query:"?actor=spoof", status:403, reason:"ACCESS_DENIED"); Assert.Equal(0, f.Repo.Reads);
    }
    [Theory]
    [InlineData(BusinessRole.School)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Explicit_role_read_does_not_add_write_actions(BusinessRole role)
    {
        await using var f = new Fixture(); f.Source.Grants = [f.Source.Grants[0] with { Role = role }];
        var data = await f.Get(); Assert.Equal("GetReportCheck", Assert.Single(data.GetProperty("allowedActions").EnumerateArray()).GetString());
    }
    [Theory]
    [InlineData("?actor=spoof&school=s02")]
    [InlineData("?state=COMPLETED")]
    [InlineData("?etag=a&etag=b")]
    public async Task No_query_fields_are_accepted_as_request_overrides(string query)
    { await using var f = new Fixture(); await f.Get(query:query, status:400, reason:"REQUEST_INVALID"); Assert.Equal(0, f.Repo.Reads); }
    [Fact]
    public async Task Invalid_resource_name_rejected_before_source_or_lookup()
    { await using var f = new Fixture(); await f.Get(path:"/v1/" + Name.Replace("p115", "INVALID"), status:400, reason:"REQUEST_INVALID"); Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repo.Reads); }
    [Fact]
    public async Task Unauthenticated_stops_before_source_and_storage()
    { await using var f = new Fixture(); f.Client.DefaultRequestHeaders.Authorization = null; await f.Get(status:401, reason:"IDENTITY_REQUIRED"); Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repo.Reads); }
    [Fact]
    public async Task Revocation_after_filter_stops_application_lookup()
    { await using var f = new Fixture(revoke:true); await f.Get(status:403, reason:"ACCESS_DENIED"); Assert.Equal(0, f.Repo.Reads); }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Revocation_after_lookup_hides_success_and_absence(bool absent)
    {
        await using var f = new Fixture(); if (absent) f.Repo.Snapshot = null; f.Repo.OnRead = () => f.Source.Grants = [];
        await f.Get(status:403, reason:"ACCESS_DENIED"); Assert.Equal(3, f.Source.Calls);
    }
    [Theory]
    [InlineData("access", 503, "ACCESS_SOURCE_UNAVAILABLE")]
    [InlineData("storage", 503, "PERSISTENCE_UNAVAILABLE")]
    [InlineData("missing", 404, "RESOURCE_NOT_FOUND")]
    [InlineData("removed", 404, "RESOURCE_NOT_FOUND")]
    [InlineData("unknown", 503, "REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData("old", 503, "REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData("crash", 500, "INTERNAL_ERROR")]
    public async Task Errors_distinguish_absence_unknown_data_and_dependencies(string variant, int status, string reason)
    {
        await using var f = new Fixture(); var s = f.Repo.Snapshot!;
        if (variant == "access") f.Source.Unavailable = true;
        if (variant == "storage") f.Repo.Unavailable = true;
        if (variant == "crash") f.Repo.Crash = true;
        if (variant == "missing") f.Repo.Snapshot = null;
        if (variant == "removed") f.Repo.Snapshot = s with { Applicability = s.Applicability! with { ContainsCheck = false } };
        if (variant == "unknown") f.Repo.Snapshot = s with { Applicability = null };
        if (variant == "old") f.Repo.Snapshot = s with { SnapshotTime = Now.AddSeconds(-61) };
        var data = await f.Get(status:status, reason:reason); Assert.False(data.TryGetProperty("state", out _)); Assert.False(data.TryGetProperty("currentResponse", out _));
    }
    [Theory]
    [InlineData(false, true, "REPORT_CHECK_UNAVAILABLE")]
    [InlineData(true, false, "PERSISTENCE_UNAVAILABLE")]
    public async Task Unconfigured_policy_or_storage_fails_closed(bool enabled, bool repository, string reason)
    { await using var f = new Fixture(enabled:enabled, repository:repository); await f.Get(status:503, reason:reason); }

    [Fact]
    public async Task Client_cancellation_reaches_repository_and_same_client_can_read_again()
    {
        await using var f = new Fixture(); f.Repo.WaitForCancellation = true;
        using var cancel = new CancellationTokenSource();
        var request = f.Client.GetAsync("/v1/" + Name, cancel.Token);
        await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5)); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);
        await f.Repo.Finished.Task.WaitAsync(TimeSpan.FromSeconds(5));
        f.Repo.WaitForCancellation = false; await f.Get(); Assert.Equal(2, f.Repo.Reads);
    }

    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Repo : IReportCheckReadRepository
    {
        public ReportCheckReadSnapshot? Snapshot = new(new(Name, "r1", "版:007 ' \"", 7, 7, "COMPLETED", "\"check-v1\"", 11),
            new("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-v1", null),
            new("verificationPeriods/p115/reportConfigs/cfg1", "r1", "first", "OPEN", "config-v1", null),
            new(School, 2, 10, 10, true, "set-v2", Now.AddDays(-1)), new(Name, 7, "版:007 ' \"", Now.AddMinutes(-1)), Now);
        public int Reads; public string? LastName; public Action? OnRead; public bool Crash; public bool Unavailable;
        public bool WaitForCancellation;
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Finished { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); Reads++; LastName = name; OnRead?.Invoke();
            if (Crash) throw new InvalidOperationException("secret-sentinel SQL");
            if (Unavailable) throw new VerificationPersistenceUnavailableException();
            if (WaitForCancellation)
            {
                Entered.TrySetResult();
                try { await Task.Delay(Timeout.InfiniteTimeSpan, token); }
                finally { Finished.TrySetResult(); }
            }
            return Snapshot;
        }
    }
    private sealed class SourceWrapper(FakeAccessSource source, bool revoke) : IAccessGrantSource
    { public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token) { if (revoke && source.Calls > 0) source.Grants = []; return source.ReadAsync(actor, token); } }
    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IdentityTestFactory identity = new(); private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source { get; } = new() { Grants = [new(BusinessRole.School, VerificationOperation.ReadReportCheck, Name, true)] };
        public Repo Repo { get; } = new(); public HttpClient Client { get; }
        public Fixture(bool enabled = true, bool repository = true, bool revoke = false)
        {
            factory = identity.WithWebHostBuilder(b =>
            {
                b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?> { ["VerificationProgress:Mode"] = enabled ? "Enabled" : "Unconfigured", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60" }));
                b.ConfigureServices(s =>
                {
                    s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source, revoke));
                    s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(new Clock());
                    if (repository) { s.RemoveAll<IReportCheckReadRepository>(); s.AddSingleton<IReportCheckReadRepository>(Repo); }
                });
            });
            Client = factory.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }
        public async Task<JsonElement> Get(string query = "", int status = 200, string? reason = null, string? path = null)
        {
            using var response = await Client.GetAsync((path ?? "/v1/" + Name) + query); var text = await response.Content.ReadAsStringAsync();
            Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore); Assert.DoesNotContain("secret-sentinel", text);
            using var json = JsonDocument.Parse(text);
            if (reason is not null)
            {
                var error = json.RootElement.GetProperty("error"); Assert.Equal(status, error.GetProperty("code").GetInt32());
                Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
            }
            return json.RootElement.Clone();
        }
        public async ValueTask DisposeAsync() { Client.Dispose(); await factory.DisposeAsync(); await identity.DisposeAsync(); }
    }
}
