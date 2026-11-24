using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Tests;

public sealed class ReportConfigApiTests
{
    private const string Name = "verificationPeriods/p115/reportConfigs/c1";
    private const string Path = "/v1/" + Name + ":close";
    private const string ETag = "\"AAAAAAAAAAE=\"";

    [Theory]
    [InlineData(BusinessRole.SystemAdministrator, 200)]
    [InlineData(BusinessRole.Workgroup, 200)]
    [InlineData(BusinessRole.DataProvider, 200)]
    [InlineData(BusinessRole.School, 403)]
    public async Task Close_requires_explicit_management_grant_and_school_role_cannot_close(BusinessRole role, int expected)
    {
        var source = Source(role); var repo = new ConfigRepositoryProbe();
        await Run(source, repo, Body(), expected);
        Assert.Equal(expected == 200 ? 1 : 0, repo.Calls);
        if (expected == 200)
        {
            Assert.Equal(IdentityTestFactory.Subject, repo.Actor!.Subject.ToString());
            Assert.Equal("legacy-user-1", repo.Actor.LegacyUserKey);
            Assert.Equal(Name, repo.Request!.Name); Assert.Equal("原因", repo.Request.Reason);
        }
    }

    [Theory]
    [InlineData("none")]
    [InlineData("inactive")]
    [InlineData("other-period")]
    [InlineData("other-config")]
    [InlineData("wrong-operation")]
    [InlineData("prefix")]
    public async Task Denial_precedes_body_validation_and_persistence(string variant)
    {
        var source = Source(); var grant = source.Grants[0];
        source.Grants = variant switch
        {
            "none" => [], "inactive" => [grant with { Active = false }],
            "other-period" => [grant with { ResourceName = Name.Replace("p115", "p114") }],
            "other-config" => [grant with { ResourceName = Name.Replace("c1", "c2") }],
            "wrong-operation" => [grant with { Operation = VerificationOperation.ReadReportCheck }],
            _ => [grant with { ResourceName = "verificationPeriods/p115" }]
        };
        var repo = new ConfigRepositoryProbe(); await Run(source, repo, "{bad-json", 403); Assert.Equal(0, repo.Calls);
    }

    [Theory]
    [InlineData(ConfigCloseStatus.Committed, 200, null)]
    [InlineData(ConfigCloseStatus.Replayed, 200, null)]
    [InlineData(ConfigCloseStatus.NotFound, 404, "RESOURCE_NOT_FOUND")]
    [InlineData(ConfigCloseStatus.VersionConflict, 409, "ETAG_MISMATCH")]
    [InlineData(ConfigCloseStatus.AlreadyClosed, 400, "REPORT_CONFIG_CLOSED")]
    [InlineData(ConfigCloseStatus.RequestIdReused, 400, "REQUEST_ID_REUSED")]
    public async Task Repository_results_use_resource_or_standard_error(ConfigCloseStatus status, int expected, string? reason)
        => await Run(Source(), new ConfigRepositoryProbe { Status = status }, Body(), expected, reason);

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"etag\":\"bad\",\"reason\":\"r\"}")]
    [InlineData("{\"etag\":\"\\\"AAAAAAAAAAE=\\\"\",\"reason\":\" \"}")]
    [InlineData("{\"etag\":\"\\\"AAAAAAAAAAE=\\\"\",\"reason\":\"r\",\"requestId\":\"00000000-0000-0000-0000-000000000000\"}")]
    [InlineData("{\"etag\":false,\"reason\":\"r\"}")]
    [InlineData("{bad-json")]
    public async Task Invalid_input_has_no_repository_call(string body)
    {
        var repo = new ConfigRepositoryProbe(); await Run(Source(), repo, body, 400); Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Access_source_failure_does_not_touch_repository()
    {
        var source = Source(); source.Unavailable = true; var repo = new ConfigRepositoryProbe();
        await Run(source, repo, Body(), 503, "ACCESS_SOURCE_UNAVAILABLE"); Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Missing_token_stops_before_grant_source_and_repository()
    {
        var source = Source(); var repo = new ConfigRepositoryProbe();
        await Run(source, repo, Body(), 401, authenticated: false); Assert.Equal(0, source.Calls); Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Unconfigured_persistence_returns_safe_unavailable()
        => await Run(Source(), null, Body(), 503, "PERSISTENCE_UNAVAILABLE");

    [Fact]
    public async Task Repository_failure_is_safe_and_not_success()
        => await Run(Source(), new ConfigRepositoryProbe { Crash = true }, Body(), 500, "INTERNAL_ERROR");

    // Business rule (2026-11-24): administrator reasons must not contain emoji. Written as escapes.
    [Fact]
    public async Task Close_reason_with_emoji_is_rejected_without_writing()
    {
        var repo = new ConfigRepositoryProbe();
        await Run(Source(), repo, JsonSerializer.Serialize(new { etag = ETag, reason = "\u539F\u56E0\U0001F600" }), 400, "REQUEST_INVALID");
        Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task Application_rechecks_access_when_called_without_http_filter()
    {
        var source = new FakeAccessSource(); var repo = new ConfigRepositoryProbe();
        var result = await new ReportConfigurationService(new(source), repo)
            .CloseAsync(new("https://identity.example.invalid", Guid.NewGuid(), "user"), new(Name, ETag, "r", null));
        Assert.Equal(ConfigurationCommandStatus.Denied, result.Status); Assert.Equal(0, repo.Calls);
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("IsolatedSql")]
    public async Task Unknown_or_incomplete_sql_mode_refuses_startup_without_exposing_configuration(string mode)
    {
        await using var identity = new IdentityTestFactory { OverrideKey = "VerificationPersistence:Mode", OverrideValue = mode };
        var error = Assert.Throws<OptionsValidationException>(() => identity.CreateClient());
        Assert.Contains("Invalid isolated verification persistence configuration", error.Message);
        Assert.DoesNotContain("Password", error.Message);
    }

    private static FakeAccessSource Source(BusinessRole role = BusinessRole.SystemAdministrator)
        => new() { Grants = [new(role, VerificationOperation.CloseReportConfig, Name, true)] };

    private static string Body() => JsonSerializer.Serialize(new
    {
        etag = ETag, reason = "原因", requestId = Guid.NewGuid(), name = "verificationPeriods/other/reportConfigs/other",
        actor = "spoof", state = "OPEN", section = "second", closedAt = "2000-01-01T00:00:00Z"
    });

    private static async Task Run(FakeAccessSource source, ConfigRepositoryProbe? repository, string body, int expected,
        string? reason = null, bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source);
            if (repository is not null) { s.RemoveAll<IReportConfigRepository>(); s.AddSingleton<IReportConfigRepository>(repository); }
        }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.PostAsync(Path + "?actor=spoof&name=other", new StringContent(body, Encoding.UTF8, "application/json"));
        var text = await response.Content.ReadAsStringAsync();
        Assert.Equal(expected, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text);
        using var json = JsonDocument.Parse(text);
        if (expected == 200)
        {
            Assert.Equal(Name, json.RootElement.GetProperty("name").GetString());
            Assert.Equal("CLOSED", json.RootElement.GetProperty("state").GetString());
            Assert.Equal("first", json.RootElement.GetProperty("section").GetString());
            Assert.False(json.RootElement.TryGetProperty("actor", out _));
            Assert.False(json.RootElement.TryGetProperty("success", out _));
        }
        else
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(expected, error.GetProperty("code").GetInt32());
            if (reason is not null) Assert.Contains(error.GetProperty("details").EnumerateArray(), d =>
                d.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && d.GetProperty("reason").GetString() == reason);
        }
    }
}

internal sealed class ConfigRepositoryProbe : IReportConfigRepository
{
    public int Calls;
    public ConfigCloseStatus Status { get; init; } = ConfigCloseStatus.Committed;
    public bool Crash { get; init; }
    public VerificationActor? Actor;
    public CloseReportConfig? Request;
    public Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request, CancellationToken cancellationToken = default)
    {
        Calls++; Actor = actor; Request = request;
        if (Crash) throw new InvalidOperationException("secret-sentinel database configuration");
        return Task.FromResult(new ConfigCloseResult(Status, Status is ConfigCloseStatus.Committed or ConfigCloseStatus.Replayed
            ? new(new(request.Name, "r1", "first", "CLOSED", "\"AAAAAAAAAAI=\"", DateTimeOffset.Parse("2026-11-18T01:00:00Z")), actor, request.Reason) : null));
    }
}
