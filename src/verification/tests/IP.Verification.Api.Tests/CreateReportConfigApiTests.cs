using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class CreateReportConfigApiTests
{
    private const string Parent = "verificationPeriods/p115";
    private const string Name = Parent + "/reportConfigs/c1";
    private static string Body(string stage = "first") => JsonSerializer.Serialize(new
    { report = "reports/r1", section = stage, displayOrder = 7, name = "verificationPeriods/other/reportConfigs/spoof", actor = "spoof", state = "CLOSED", createTime = "2000-01-01T00:00:00Z", requestId = "body-ignored" });

    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Create_uses_route_parent_query_identity_and_server_actor_then_returns_resource(string stage)
    {
        var repo = new CreationProbe(); var catalog = new CatalogProbe(); var id = Guid.NewGuid();
        var json = await Run(Source(), repo, catalog, Body(stage), 200, query: "reportConfigId=c1&requestId=" + id);
        Assert.Equal(Name, json.GetProperty("name").GetString()); Assert.Equal("OPEN", json.GetProperty("state").GetString());
        Assert.Equal(stage, json.GetProperty("section").GetString()); Assert.Equal(7, json.GetProperty("displayOrder").GetInt32());
        Assert.Equal(json.GetProperty("createTime").GetString(), json.GetProperty("updateTime").GetString());
        Assert.Equal(id, repo.Request!.RequestId); Assert.Equal("legacy-user-1", repo.Actor!.LegacyUserKey);
        Assert.Equal(IdentityTestFactory.Subject, repo.Actor.Subject.ToString()); Assert.False(json.TryGetProperty("actor", out _));
        Assert.False(json.TryGetProperty("requestId", out _)); Assert.False(json.TryGetProperty("success", out _));
        Assert.Equal(1, catalog.Calls); Assert.Equal(1, repo.Writes);
    }

    [Theory]
    [InlineData("no-grant")]
    [InlineData("school")]
    [InlineData("other-period")]
    [InlineData("close-only")]
    [InlineData("inactive")]
    public async Task Denied_request_does_not_validate_body_or_probe_dependencies(string variant)
    {
        var source = Source(); var grant = source.Grants[0];
        source.Grants = variant switch
        {
            "school" => [grant with { Role = BusinessRole.School }],
            "other-period" => [grant with { ResourceName = "verificationPeriods/p114" }],
            "close-only" => [grant with { Operation = VerificationOperation.CloseReportConfig, ResourceName = Name }],
            "inactive" => [grant with { Active = false }], _ => []
        };
        var repo = new CreationProbe(); var catalog = new CatalogProbe();
        await Run(source, repo, catalog, "{bad-json", 403, "ACCESS_DENIED");
        Assert.Equal(0, repo.Reads); Assert.Equal(0, repo.Writes); Assert.Equal(0, catalog.Calls);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"report\":\"reports/r1\",\"section\":\"first\"}")]
    [InlineData("{\"report\":\"reports/r1\",\"section\":\"third\",\"displayOrder\":0}")]
    [InlineData("{\"report\":\"reports/../r1\",\"section\":\"first\",\"displayOrder\":0}")]
    [InlineData("{\"report\":\"reports/r1\",\"section\":\"first\",\"displayOrder\":2147483648}")]
    [InlineData("{bad-json")]
    public async Task Invalid_resource_body_never_writes(string body)
    {
        var repo = new CreationProbe(); var catalog = new CatalogProbe();
        await Run(Source(), repo, catalog, body, 400, "REQUEST_INVALID"); Assert.Equal(0, repo.Writes); Assert.Equal(0, catalog.Calls);
    }

    [Theory]
    [InlineData("reportConfigId=")]
    [InlineData("reportConfigId=C1")]
    [InlineData("reportConfigId=c1&reportConfigId=c2")]
    [InlineData("requestId=")]
    [InlineData("requestId=00000000-0000-0000-0000-000000000000")]
    [InlineData("requestId=11111111111141118111111111111111")]
    [InlineData("requestId=%2011111111-1111-4111-8111-111111111111")]
    [InlineData("requestId=11111111-1111-4111-8111-111111111111&requestId=22222222-2222-4222-8222-222222222222")]
    public async Task Query_id_format_and_ambiguity_are_rejected(string query)
    {
        var repo = new CreationProbe(); await Run(Source(), repo, new(), Body(), 400, "REQUEST_INVALID", query);
        Assert.Equal(0, repo.Writes);
    }

    [Fact]
    public async Task Omitted_id_is_generated_and_request_id_in_resource_body_is_not_authority()
    {
        var repo = new CreationProbe(); var json = await Run(Source(), repo, new(), Body(), 200, query: "");
        Assert.StartsWith(Parent + "/reportConfigs/", json.GetProperty("name").GetString()); Assert.Null(repo.Request!.RequestId);
    }

    [Theory]
    [InlineData(ConfigCreateStatus.StageMissing, 400, "FAILED_PRECONDITION", "STAGE_NOT_CONFIGURED")]
    [InlineData(ConfigCreateStatus.PeriodClosed, 400, "FAILED_PRECONDITION", "PERIOD_CLOSED")]
    [InlineData(ConfigCreateStatus.UnboundChecks, 400, "FAILED_PRECONDITION", "UNBOUND_CHECKS")]
    [InlineData(ConfigCreateStatus.RequestIdReused, 400, "INVALID_ARGUMENT", "REQUEST_ID_REUSED")]
    public async Task Repository_outcomes_are_standard_errors(ConfigCreateStatus status, int code, string canonical, string reason)
    {
        var json = await Run(Source(), new() { Status = status }, new(), Body(), code, reason);
        Assert.Equal(canonical, json.GetProperty("error").GetProperty("status").GetString());
    }

    [Theory]
    [InlineData(false, 403, "ACCESS_DENIED")]
    [InlineData(true, 409, "REPORT_CONFIG_EXISTS")]
    public async Task Duplicate_config_is_disclosed_only_with_read_permission(bool readable, int code, string reason)
    {
        var source = Source(); if (readable) source.Grants = [.. source.Grants, new(BusinessRole.SystemAdministrator, VerificationOperation.ReadReportConfig, Name, true)];
        var json = await Run(source, new() { Status = ConfigCreateStatus.AlreadyExists }, new(), Body(), code, reason);
        Assert.Equal(readable ? "ALREADY_EXISTS" : "PERMISSION_DENIED", json.GetProperty("error").GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("missing", 404, "CATALOG_REFERENCE_NOT_FOUND")]
    [InlineData("inactive", 400, "CATALOG_NOT_ELIGIBLE")]
    [InlineData("unavailable", 503, "CATALOG_UNAVAILABLE")]
    public async Task Catalog_errors_are_safe_and_have_no_write(string variant, int code, string reason)
    {
        var repo = new CreationProbe(); await Run(Source(), repo, new() { Variant = variant }, Body(), code, reason); Assert.Equal(0, repo.Writes);
    }

    [Fact]
    public async Task Default_catalog_refuses_create_when_other_dependencies_are_supplied()
        => await Run(Source(), new(), null, Body(), 503, "CATALOG_UNAVAILABLE");
    [Fact]
    public async Task Default_persistence_refuses_create()
        => await Run(Source(), null, new(), Body(), 503, "PERSISTENCE_UNAVAILABLE");
    [Fact]
    public async Task Unexpected_repository_failure_is_safe()
        => await Run(Source(), new() { Crash = true }, new(), Body(), 500, "INTERNAL_ERROR");
    [Fact]
    public async Task No_token_never_reads_source_or_repository()
    {
        var source = Source(); var repo = new CreationProbe(); await Run(source, repo, new(), Body(), 401, authenticated: false);
        Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Reads);
    }

    private static FakeAccessSource Source() => new()
    { Grants = [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateReportConfig, Parent, true)] };
    private static async Task<JsonElement> Run(FakeAccessSource source, CreationProbe? repo, CatalogProbe? catalog, string body,
        int expected, string? reason = null, string query = "reportConfigId=c1", bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source);
            if (repo is not null) { s.RemoveAll<IReportConfigCreationRepository>(); s.AddSingleton<IReportConfigCreationRepository>(repo); }
            if (catalog is not null) { s.RemoveAll<IConfigurationCatalog>(); s.AddSingleton<IConfigurationCatalog>(catalog); }
        }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.PostAsync("/v1/" + Parent + "/reportConfigs?" + query, new StringContent(body, Encoding.UTF8, "application/json"));
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(expected, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore); Assert.DoesNotContain("secret-sentinel", text);
        using var json = JsonDocument.Parse(text);
        if (expected != 200)
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(expected, error.GetProperty("code").GetInt32());
            if (reason is not null) Assert.Contains(error.GetProperty("details").EnumerateArray(), x =>
                x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
        }
        return json.RootElement.Clone();
    }
    private sealed class CreationProbe : IReportConfigCreationRepository
    {
        public int Reads; public int Writes; public bool Crash;
        public ConfigCreateStatus Status = ConfigCreateStatus.Committed;
        public VerificationActor? Actor; public ReportConfigCreationWrite? Request;
        public Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
        { Reads++; return Task.FromResult<ConfigCreateResult?>(null); }
        public Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request, string revision, CancellationToken cancellationToken)
        {
            Writes++; Actor = actor; Request = request;
            if (Crash) throw new InvalidOperationException("secret-sentinel");
            return Task.FromResult(new ConfigCreateResult(Status, new(request.Name, request.ReportId, request.Section, "OPEN", "\"AAAAAAAAAAE=\"", null, request.DisplayOrder, DateTimeOffset.Parse("2026-11-18T00:00:00Z"))));
        }
    }
    private sealed class CatalogProbe : IConfigurationCatalog
    {
        public int Calls; public string Variant = "ok";
        public Task<ConfigurationCatalogEntry?> FindAsync(string period, string report, CancellationToken cancellationToken)
        {
            Calls++; if (Variant == "unavailable") throw new CatalogUnavailableException();
            return Task.FromResult<ConfigurationCatalogEntry?>(Variant == "missing" ? null : new(period, report, "v1", Variant != "inactive", true, ["first", "second"]));
        }
    }
}
