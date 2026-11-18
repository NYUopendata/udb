using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class GetReportConfigTests
{
    private const string Name = "verificationPeriods/p115/reportConfigs/c1";
    private const string Tag = "\"AAAAAAAAAAE=\"";

    [Theory]
    [InlineData("first", "OPEN")]
    [InlineData("second", "OPEN")]
    [InlineData("first", "CLOSED")]
    [InlineData("second", "CLOSED")]
    public async Task Get_returns_current_resource_and_version_without_manufacturing_update_time(string stage, string state)
    {
        var repo = new ReadProbe { Snapshot = new(Name, "r1", stage, state, Tag,
            state == "CLOSED" ? DateTimeOffset.Parse("2026-11-18T00:00:00Z") : null) };
        var json = await Run(Source(), repo, 200);
        Assert.Equal(Name, json.GetProperty("name").GetString()); Assert.Equal(Tag, json.GetProperty("etag").GetString());
        Assert.Equal("reports/r1", json.GetProperty("report").GetString()); Assert.Equal(stage, json.GetProperty("section").GetString());
        Assert.Equal(state, json.GetProperty("state").GetString());
        Assert.Equal(state == "CLOSED", json.TryGetProperty("updateTime", out var updated));
        if (state == "CLOSED") Assert.Equal(repo.Snapshot.ClosedAt, updated.GetDateTimeOffset());
        Assert.False(json.TryGetProperty("actor", out _)); Assert.False(json.TryGetProperty("success", out _));
        Assert.Equal(1, repo.Reads); Assert.Equal(Name, repo.LastName); Assert.Equal(0, repo.Writes);
    }

    [Fact]
    public async Task Created_configuration_exposes_known_creation_metadata_without_guessing_old_rows()
    {
        var created = DateTimeOffset.Parse("2026-11-18T02:00:00Z");
        var json = await Run(Source(), new ReadProbe { Snapshot = new(Name, "r1", "first", "OPEN", Tag, null, 7, created) }, 200);
        Assert.Equal(7, json.GetProperty("displayOrder").GetInt32());
        Assert.Equal(created, json.GetProperty("createTime").GetDateTimeOffset());
        Assert.Equal(created, json.GetProperty("updateTime").GetDateTimeOffset());
    }

    [Theory]
    [InlineData("close-only")]
    [InlineData("school")]
    [InlineData("inactive")]
    [InlineData("other-period")]
    [InlineData("other-config")]
    [InlineData("parent")]
    [InlineData("no-grant")]
    public async Task Get_requires_its_own_exact_effective_grant_before_existence_lookup(string scenario)
    {
        var source = Source(); var grant = source.Grants[0];
        source.Grants = scenario switch
        {
            "close-only" => [grant with { Operation = VerificationOperation.CloseReportConfig }],
            "school" => [grant with { Role = BusinessRole.School }],
            "inactive" => [grant with { Active = false }],
            "other-period" => [grant with { ResourceName = Name.Replace("p115", "p114") }],
            "other-config" => [grant with { ResourceName = Name.Replace("c1", "c2") }],
            "parent" => [grant with { ResourceName = "verificationPeriods/p115" }],
            _ => []
        };
        var repo = new ReadProbe(); await Run(source, repo, 403, "ACCESS_DENIED"); Assert.Equal(0, repo.Reads);
    }

    [Theory]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Non_school_classification_still_requires_explicit_read_capability(BusinessRole role)
    {
        var source = Source(); source.Grants = [source.Grants[0] with { Role = role }];
        await Run(source, new ReadProbe(), 404, "RESOURCE_NOT_FOUND");
    }

    [Fact]
    public async Task Absent_identity_stops_before_source_and_repository()
    {
        var source = Source(); var repo = new ReadProbe(); await Run(source, repo, 401, authenticated: false);
        Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Reads);
    }

    [Fact]
    public async Task Unavailable_access_source_does_not_probe_existence()
    {
        var source = Source(); source.Unavailable = true; var repo = new ReadProbe();
        await Run(source, repo, 503, "ACCESS_SOURCE_UNAVAILABLE"); Assert.Equal(0, repo.Reads);
    }

    [Fact]
    public async Task Unconfigured_persistence_returns_unavailable()
        => await Run(Source(), null, 503, "PERSISTENCE_UNAVAILABLE");

    [Fact]
    public async Task Unexpected_repository_failure_is_safe()
        => await Run(Source(), new ReadProbe { Crash = true }, 500, "INTERNAL_ERROR");

    [Fact]
    public async Task Get_rechecks_grants_between_http_filter_and_application()
    {
        var source = Source(); var count = 0;
        source.ActorMutation = actor => ++count == 1 ? actor : actor with { LegacyUserKey = "revoked" };
        var repo = new ReadProbe(); await Run(source, repo, 403); Assert.Equal(0, repo.Reads);
    }

    [Fact]
    public async Task Read_permission_does_not_authorize_close()
    {
        var source = Source(); var repo = new ReadProbe();
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source);
            s.RemoveAll<IReportConfigRepository>(); s.AddSingleton<IReportConfigRepository>(repo);
        }));
        using var client = factory.CreateClient(); client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.PostAsJsonAsync("/v1/" + Name + ":close", new { etag = Tag, reason = "r" });
        Assert.Equal(403, (int)response.StatusCode); Assert.Equal(0, repo.Writes); Assert.Equal(0, repo.Reads);
    }

    [Theory]
    [InlineData("verificationPeriods/p115/reportConfigs/c1", ConfigurationCommandStatus.Denied)]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/c1", ConfigurationCommandStatus.InvalidRequest)]
    [InlineData("verificationPeriods/P115/reportConfigs/c1", ConfigurationCommandStatus.InvalidRequest)]
    public async Task Direct_application_get_cannot_bypass_scope_or_authorization(string name, ConfigurationCommandStatus expected)
    {
        var source = new FakeAccessSource(); var repo = new ReadProbe();
        var result = await new ReportConfigurationService(new(source), repo)
            .GetAsync(new("https://identity.example.invalid", Guid.NewGuid(), "user"), name);
        Assert.Equal(expected, result.Status); Assert.Equal(0, repo.Reads);
    }

    private static FakeAccessSource Source() => new()
    { Grants = [new(BusinessRole.SystemAdministrator, VerificationOperation.ReadReportConfig, Name, true)] };

    private static async Task<JsonElement> Run(FakeAccessSource source, ReadProbe? repo, int expected, string? reason = null, bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source);
            if (repo is not null) { s.RemoveAll<IReportConfigRepository>(); s.AddSingleton<IReportConfigRepository>(repo); }
        }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.GetAsync("/v1/" + Name + "?name=other&actor=spoof&etag=spoof");
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(expected, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore); Assert.DoesNotContain("secret-sentinel", text);
        using var json = JsonDocument.Parse(text);
        if (expected != 200)
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(expected, error.GetProperty("code").GetInt32());
            if (reason is not null) Assert.Contains(error.GetProperty("details").EnumerateArray(), d =>
                d.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && d.GetProperty("reason").GetString() == reason);
        }
        return json.RootElement.Clone();
    }

    private sealed class ReadProbe : IReportConfigRepository
    {
        public int Reads; public int Writes; public string? LastName;
        public bool Crash { get; init; }
        public ReportConfigSnapshot? Snapshot { get; init; }
        public Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
        {
            Reads++; LastName = name;
            if (Crash) throw new InvalidOperationException("secret-sentinel");
            return Task.FromResult(Snapshot);
        }
        public Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request, CancellationToken cancellationToken = default)
        { Writes++; throw new InvalidOperationException("Must not write on GET or without Close capability."); }
    }
}
