using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Tests;

public sealed class ConfigurationListApiTests
{
    private const string Parent = "verificationPeriods/p115";
    private static string Config(string id) => Parent + "/reportConfigs/" + id;
    private static string Stage(string id) => Parent + "/stages/" + id;

    [Fact]
    public async Task Product_lists_preserve_resources_and_resize_next_page()
    {
        await using var f = new Fixture();
        var first = await f.Get("reportConfigs", "?pageSize=1&actor=spoof&parent=verificationPeriods/other");
        var row = Assert.Single(first.GetProperty("reportConfigs").EnumerateArray());
        Assert.Equal(Config("c1"), row.GetProperty("name").GetString()); Assert.Equal("reports/r1", row.GetProperty("report").GetString());
        Assert.Equal("first", row.GetProperty("section").GetString()); Assert.Equal("OPEN", row.GetProperty("state").GetString());
        Assert.Equal("\"AAAAAAAAAAE=\"", row.GetProperty("etag").GetString());
        var next = first.GetProperty("nextPageToken").GetString(); Assert.False(string.IsNullOrEmpty(next));
        var second = await f.Get("reportConfigs", "?pageSize=3&pageToken=" + next);
        Assert.Equal(new[] { Config("c2"), Config("c3") }, second.GetProperty("reportConfigs").EnumerateArray().Select(x => x.GetProperty("name").GetString()));
        Assert.Equal("", second.GetProperty("nextPageToken").GetString());
        var last = second.GetProperty("reportConfigs")[1]; Assert.False(last.TryGetProperty("displayOrder", out _)); Assert.False(last.TryGetProperty("createTime", out _));
        Assert.Equal("legacy-user-1", f.Source.LastActor!.LegacyUserKey); Assert.Equal(4, f.Source.Calls);
        Assert.DoesNotContain("totalSize", first.ToString());
    }

    [Theory]
    [InlineData("", 2)]
    [InlineData("?pageSize=0", 2)]
    [InlineData("?pageSize=999", 3)]
    public async Task Page_size_defaults_and_caps_are_explicit(string query, int count)
    { await using var f = new Fixture(); Assert.Equal(count, (await f.Get("reportConfigs", query)).GetProperty("reportConfigs").GetArrayLength()); }

    [Fact]
    public async Task Filter_and_order_reach_existing_application()
    {
        await using var f = new Fixture();
        var data = await f.Get("reportConfigs", "?filter=" + Uri.EscapeDataString("section = \"first\" AND state = \"OPEN\"") + "&orderBy=name%20desc");
        Assert.Equal(new[] { Config("c3"), Config("c1") }, data.GetProperty("reportConfigs").EnumerateArray().Select(x => x.GetProperty("name").GetString()));
    }

    [Theory]
    [InlineData("?pageSize=-1")]
    [InlineData("?pageSize=")]
    [InlineData("?pageSize=2147483648")]
    [InlineData("?pageSize=1.5")]
    [InlineData("?pageSize=%201")]
    [InlineData("?pageSize=1&pageSize=2")]
    [InlineData("?pageToken=&pageToken=x")]
    [InlineData("?filter=&filter=x")]
    [InlineData("?orderBy=name&orderBy=name%20desc")]
    [InlineData("?filter=actor%3Dspoof")]
    [InlineData("?orderBy=unknown")]
    [InlineData("?pageToken=invalid-secret-sentinel")]
    public async Task Invalid_or_ambiguous_queries_do_not_read_storage(string query)
    { await using var f = new Fixture(); await f.Get("reportConfigs", query, 400, "REQUEST_INVALID"); Assert.Equal(0, f.Repo.Reads); }

    [Theory]
    [InlineData("none", 403)]
    [InlineData("school", 403)]
    [InlineData("other-period", 403)]
    [InlineData("read-only", 403)]
    [InlineData("outage", 503)]
    [InlineData("inactive", 403)]
    public async Task Authorization_precedes_invalid_query(string variant, int status)
    {
        await using var f = new Fixture();
        f.Source.Grants = variant switch
        {
            "none" => [], "school" => [new(BusinessRole.School, VerificationOperation.ListReportConfigs, Parent, true)],
            "other-period" => [new(BusinessRole.Workgroup, VerificationOperation.ListReportConfigs, "verificationPeriods/other", true)],
            "read-only" => [new(BusinessRole.Workgroup, VerificationOperation.ReadReportConfig, Config("c1"), true)], _ => f.Source.Grants
        };
        f.Source.Unavailable = variant == "outage"; f.Source.Active = variant != "inactive";
        await f.Get("reportConfigs", "?pageSize=invalid", status); Assert.Equal(0, f.Repo.Reads);
    }

    [Fact]
    public async Task Application_reauthorizes_after_http_filter()
    {
        await using var f = new Fixture(revokeAfterFirst: true);
        await f.Get("reportConfigs", "", 403, "ACCESS_DENIED"); Assert.Equal(2, f.Source.Calls); Assert.Equal(0, f.Repo.Reads);
    }

    [Theory]
    [InlineData(BusinessRole.School, 1)]
    [InlineData(BusinessRole.Workgroup, 2)]
    public async Task Stage_list_enforces_participation_and_resource_shape(BusinessRole role, int count)
    {
        await using var f = new Fixture(); f.Source.Grants = f.Source.Grants.Select(x => x with { Role = role }).ToArray();
        var data = await f.Get("stages"); var rows = data.GetProperty("verificationStages"); Assert.Equal(count, rows.GetArrayLength());
        Assert.Equal(Stage("first"), rows[0].GetProperty("name").GetString()); Assert.Equal("SCHOOL", rows[0].GetProperty("audience").GetString());
        Assert.True(rows[0].GetProperty("requiresSignature").GetBoolean()); Assert.Equal("2027-01-01T00:00:00Z", rows[0].GetProperty("openTime").GetString());
        if (count == 2) { Assert.Equal("INTERNAL", rows[1].GetProperty("audience").GetString()); Assert.False(rows[1].GetProperty("requiresSignature").GetBoolean()); }
    }

    [Fact]
    public async Task Collection_permission_does_not_grant_any_rows()
    { await using var f = new Fixture(); f.Source.Grants = f.Source.Grants.Where(x => x.Operation == VerificationOperation.ListReportConfigs).ToArray(); Assert.Empty((await f.Get("reportConfigs")).GetProperty("reportConfigs").EnumerateArray()); }

    [Theory]
    [InlineData("scope", 400)]
    [InlineData("query", 400)]
    [InlineData("collection", 400)]
    [InlineData("revoked", 403)]
    public async Task Token_never_bypasses_current_context(string variant, int expected)
    {
        await using var f = new Fixture(); var token = (await f.Get("reportConfigs", "?pageSize=1")).GetProperty("nextPageToken").GetString();
        if (variant == "scope") f.Source.Grants = f.Source.Grants.Where(x => x.ResourceName != Config("c3")).ToArray();
        if (variant == "revoked") f.Source.Grants = [];
        await f.Get(variant == "collection" ? "stages" : "reportConfigs", "?pageToken=" + token + (variant == "query" ? "&orderBy=name%20desc" : ""), expected);
        Assert.Equal(1, f.Repo.Reads);
    }

    [Theory]
    [InlineData("pagination", "CONFIGURATION_LIST_UNAVAILABLE")]
    [InlineData("storage", "PERSISTENCE_UNAVAILABLE")]
    public async Task Unconfigured_dependencies_are_not_an_empty_success(string variant, string reason)
    { await using var f = new Fixture(enabled: variant != "pagination", repository: variant != "storage"); await f.Get("reportConfigs", "", 503, reason); }
    [Fact]
    public async Task Missing_identity_stops_before_repository()
    { await using var f = new Fixture(); f.Client.DefaultRequestHeaders.Authorization = null; await f.Get("reportConfigs", "?pageSize=x", 401, "IDENTITY_REQUIRED"); Assert.Equal(0, f.Repo.Reads); }
    [Fact]
    public async Task Unexpected_storage_failure_is_sanitized()
    { await using var f = new Fixture(); f.Repo.Crash = true; await f.Get("reportConfigs", "", 500, "INTERNAL_ERROR"); }

    [Theory]
    [InlineData("Mode", "Other")]
    [InlineData("DefaultPageSize", "0")]
    [InlineData("MaximumPageSize", "1")]
    [InlineData("TokenLifetimeSeconds", "0")]
    [InlineData("TokenKeyBase64", "secret-sentinel")]
    [InlineData("TokenKeyBase64", "")]
    [InlineData("TokenKeyBase64", "AQ==")]
    public void Invalid_enabled_configuration_fails_startup(string field, string value)
    {
        var error = Assert.Throws<OptionsValidationException>(() => { using var f = new Fixture(setting: new(field, value)); });
        Assert.DoesNotContain("secret-sentinel", error.Message);
    }

    private sealed class Fixture : IAsyncDisposable, IDisposable
    {
        private readonly IdentityTestFactory identity = new(); private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source { get; } = new(); public Repo Repo { get; } = new(); public HttpClient Client { get; }
        public Fixture(bool enabled = true, bool repository = true, bool revokeAfterFirst = false, KeyValuePair<string,string>? setting = null)
        {
            Source.Grants = [new(BusinessRole.Workgroup, VerificationOperation.ListReportConfigs, Parent, true), new(BusinessRole.Workgroup, VerificationOperation.ListVerificationStages, Parent, true),
                .. new[] { "c1", "c2", "c3" }.Select(x => new ResourceGrant(BusinessRole.Workgroup, VerificationOperation.ReadReportConfig, Config(x), true)),
                .. new[] { "first", "second" }.Select(x => new ResourceGrant(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Stage(x), true))];
            var config = new Dictionary<string,string?> { ["VerificationLists:Mode"] = enabled ? "Enabled" : "Unconfigured", ["VerificationLists:DefaultPageSize"] = "2", ["VerificationLists:MaximumPageSize"] = "3", ["VerificationLists:TokenLifetimeSeconds"] = "300", ["VerificationLists:TokenKeyBase64"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)) };
            if (setting is { } s) config["VerificationLists:" + s.Key] = s.Value;
            factory = identity.WithWebHostBuilder(b => { b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(config)); b.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source, revokeAfterFirst));
                if (repository) { s.RemoveAll<IConfigurationListRepository>(); s.AddSingleton<IConfigurationListRepository>(Repo); }
            }); });
            try { Client = factory.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token()); }
            catch { factory.Dispose(); identity.Dispose(); throw; }
        }
        public async Task<JsonElement> Get(string collection, string query = "", int status = 200, string? reason = null)
        {
            using var response = await Client.GetAsync("/v1/" + Parent + "/" + collection + query);
            var text = await response.Content.ReadAsStringAsync(); Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore); Assert.DoesNotContain("secret-sentinel", text);
            using var json = JsonDocument.Parse(text);
            if (reason is not null) Assert.Contains(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
            return json.RootElement.Clone();
        }
        public void Dispose() { Client.Dispose(); factory.Dispose(); identity.Dispose(); }
        public async ValueTask DisposeAsync() { Client.Dispose(); await factory.DisposeAsync(); await identity.DisposeAsync(); }
    }
    private sealed class SourceWrapper(FakeAccessSource source, bool revoke) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
        { if (revoke && source.Calls > 0) source.Grants = []; return source.ReadAsync(actor, token); }
    }
    private sealed class Repo : IConfigurationListRepository
    {
        public int Reads; public bool Crash;
        public Task<IReadOnlyList<ReportConfigSnapshot>> ReadConfigsAsync(string parent, IReadOnlyList<string> names, CancellationToken token)
        {
            Reads++; if (Crash) throw new InvalidOperationException("secret-sentinel SQL details");
            return Task.FromResult<IReadOnlyList<ReportConfigSnapshot>>(Enumerable.Range(1,3).Select(i => new ReportConfigSnapshot(Config("c" + i), "r" + i, i == 2 ? "second" : "first", "OPEN", "\"AAAAAAAAAAE=\"", null, i == 3 ? null : i, i == 3 ? null : DateTimeOffset.Parse("2026-11-18T00:00:00Z", CultureInfo.InvariantCulture))).Where(x => names.Contains(x.Name)).ToArray());
        }
        public Task<IReadOnlyList<StageSnapshot>> ReadStagesAsync(string parent, IReadOnlyList<string> names, CancellationToken token)
        { Reads++; return Task.FromResult<IReadOnlyList<StageSnapshot>>(new[] { "first", "second" }.Select(x => new StageSnapshot(Stage(x), DateTimeOffset.Parse("2027-01-01T00:00:00Z"), DateTimeOffset.Parse("2027-02-01T00:00:00Z"), "\"AAAAAAAAAAE=\"", null)).Where(x => names.Contains(x.Name)).ToArray()); }
    }
}
