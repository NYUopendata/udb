using System.Text;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ReportConfigUpdateApiTests
{
    private const string Name = "verificationPeriods/p115/reportConfigs/c1";
    private const string Path = "/v1/" + Name;
    private const string ETag = "\"AAAAAAAAAAE=\"";
    private static FakeAccessSource Source(BusinessRole role = BusinessRole.SystemAdministrator)
        => new() { Grants = [new(role, VerificationOperation.UpdateReportConfig, Name, true)] };
    private static string Body(string fields = "") => "{\"etag\":" + JsonSerializer.Serialize(ETag) + fields + "}";

    [Theory]
    [InlineData(null, ",\"displayOrder\":0", 0)]
    [InlineData(null, "", null)]
    [InlineData("", ",\"displayOrder\":99,\"report\":\"bad\",\"section\":\"bad\"", null)]
    [InlineData("displayOrder", "", 0)]
    [InlineData("displayOrder", ",\"displayOrder\":null", 0)]
    [InlineData("displayOrder", ",\"displayOrder\":-2147483648", int.MinValue)]
    [InlineData("displayOrder", ",\"displayOrder\":2147483647", int.MaxValue)]
    [InlineData("displayOrder,displayOrder", ",\"displayOrder\":9", 9)]
    [InlineData("*", "", 0)]
    [InlineData("*", ",\"displayOrder\":9,\"report\":\"reports/r1\",\"section\":\"first\"", 9)]
    [InlineData("state,createTime,updateTime,name,etag", ",\"displayOrder\":9,\"state\":\"CLOSED\",\"actor\":\"spoof\",\"name\":\"other\",\"updateTime\":\"2000-01-01\"", null)]
    [InlineData(null, ",\"updateMask\":[],\"displayOrder\":9", 9)]
    public async Task Query_mask_presence_and_resource_body_reach_application_without_losing_zero(string? mask, string fields, int? order)
    {
        var repo = new Probe(); using var response = await Run(Source(), repo, Body(fields), Query(mask));
        await AssertResponse(response, 200); Assert.Equal(order, repo.Request!.DisplayOrder); Assert.Equal(Name, repo.Request.Name);
        Assert.Equal(ETag, repo.Request.ETag); Assert.Equal(IdentityTestFactory.Subject, repo.Actor!.Subject.ToString()); Assert.Equal("legacy-user-1", repo.Actor.LegacyUserKey);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); Assert.Equal(Name, json.RootElement.GetProperty("name").GetString());
        Assert.Equal("OPEN", json.RootElement.GetProperty("state").GetString()); Assert.False(json.RootElement.TryGetProperty("actor", out _));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("report,section")]
    [InlineData("*")]
    public async Task Immutable_fields_become_current_binding_assertions(string? mask)
    {
        var repo = new Probe(); using var response = await Run(Source(), repo, Body(",\"report\":\"reports/r1\",\"section\":\"first\""), Query(mask));
        await AssertResponse(response, 200); Assert.Equal("r1", repo.Request!.ExpectedReportId); Assert.Equal("first", repo.Request.ExpectedSection);
    }

    [Theory]
    [InlineData("?updateMask=unknown")]
    [InlineData("?updateMask=DisplayOrder")]
    [InlineData("?updateMask=displayOrder.x")]
    [InlineData("?updateMask=%20displayOrder")]
    [InlineData("?updateMask=displayOrder,")]
    [InlineData("?updateMask=,displayOrder")]
    [InlineData("?updateMask=*,displayOrder")]
    [InlineData("?updateMask=displayOrder&updateMask=displayOrder")]
    [InlineData("?updateMask=&updateMask=displayOrder")]
    [InlineData("?UpdateMask=displayOrder")]
    [InlineData("?actor=spoof")]
    [InlineData("?allowMissing=true")]
    [InlineData("?requestId=11111111-1111-4111-8111-111111111111")]
    public async Task Invalid_query_does_not_call_repository(string query)
    {
        var repo = new Probe(); using var response = await Run(Source(), repo, Body(",\"displayOrder\":2"), query);
        await AssertResponse(response, 400, "REQUEST_INVALID"); Assert.Equal(0, repo.Calls);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{bad-json")]
    [InlineData("{\"etag\":\"bad\"}")]
    [InlineData("{\"etag\":1}")]
    [InlineData("{\"etag\":null}")]
    public async Task Invalid_body_rejected_without_storage(string body)
    { var repo = new Probe(); using var response = await Run(Source(), repo, body); await AssertResponse(response, 400, "REQUEST_INVALID"); Assert.Equal(0, repo.Calls); }

    [Theory]
    [InlineData("\"3\"")]
    [InlineData("false")]
    [InlineData("3.5")]
    [InlineData("2147483648")]
    [InlineData("[]")]
    public async Task Display_order_requires_json_int32_or_null(string value)
    { var repo = new Probe(); using var response = await Run(Source(), repo, Body(",\"displayOrder\":" + value)); await AssertResponse(response, 400); Assert.Equal(0, repo.Calls); }

    [Theory]
    [InlineData(BusinessRole.SystemAdministrator, 200)]
    [InlineData(BusinessRole.Workgroup, 200)]
    [InlineData(BusinessRole.DataProvider, 200)]
    [InlineData(BusinessRole.School, 403)]
    public async Task Only_explicit_non_school_update_capability_is_accepted(BusinessRole role, int code)
    { var repo = new Probe(); using var response = await Run(Source(role), repo, Body()); await AssertResponse(response, code); Assert.Equal(code == 200 ? 1 : 0, repo.Calls); }

    [Theory]
    [InlineData("none")]
    [InlineData("inactive")]
    [InlineData("period")]
    [InlineData("config")]
    [InlineData("parent")]
    [InlineData("read")]
    [InlineData("close")]
    [InlineData("create")]
    public async Task Denial_precedes_body_query_and_repository(string variant)
    {
        var source = Source(); var grant = source.Grants[0]; source.Grants = variant switch
        {
            "none" => [], "inactive" => [grant with { Active = false }], "period" => [grant with { ResourceName = Name.Replace("p115", "p114") }],
            "config" => [grant with { ResourceName = Name.Replace("c1", "c2") }], "parent" => [grant with { ResourceName = "verificationPeriods/p115" }],
            "read" => [grant with { Operation = VerificationOperation.ReadReportConfig }], "close" => [grant with { Operation = VerificationOperation.CloseReportConfig }],
            _ => [grant with { Operation = VerificationOperation.CreateReportConfig }]
        };
        var repo = new Probe(); using var response = await Run(source, repo, "{bad-json", "?unknown=true"); await AssertResponse(response, 403, "ACCESS_DENIED"); Assert.Equal(0, repo.Calls);
    }

    [Theory]
    [InlineData(ConfigUpdateStatus.Updated, 200, null)]
    [InlineData(ConfigUpdateStatus.Unchanged, 200, null)]
    [InlineData(ConfigUpdateStatus.NotFound, 404, "RESOURCE_NOT_FOUND")]
    [InlineData(ConfigUpdateStatus.VersionConflict, 409, "ETAG_MISMATCH")]
    [InlineData(ConfigUpdateStatus.ImmutableConflict, 400, "REQUEST_INVALID")]
    public async Task Storage_statuses_map_to_resource_or_safe_error(ConfigUpdateStatus status, int code, string? reason)
    { using var response = await Run(Source(), new Probe { Status = status }, Body()); await AssertResponse(response, code, reason); }

    [Theory]
    [InlineData("unconfigured", 503, "PERSISTENCE_UNAVAILABLE")]
    [InlineData("persistence", 503, "PERSISTENCE_UNAVAILABLE")]
    [InlineData("unexpected", 500, "INTERNAL_ERROR")]
    [InlineData("access", 503, "ACCESS_SOURCE_UNAVAILABLE")]
    [InlineData("no-token", 401, null)]
    public async Task Dependencies_and_identity_fail_closed(string fault, int code, string? reason)
    {
        var source = Source(); source.Unavailable = fault == "access"; var repo = fault == "unconfigured" ? null : new Probe { Fault = fault };
        using var response = await Run(source, repo, Body(), authenticated: fault != "no-token"); await AssertResponse(response, code, reason);
        if (fault is "access" or "no-token") Assert.Equal(0, repo!.Calls);
    }

    private static string Query(string? mask) => mask is null ? "" : "?updateMask=" + Uri.EscapeDataString(mask);
    private static async Task<HttpResponseMessage> Run(FakeAccessSource source, Probe? repo, string body, string query = "", bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        { s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source); if (repo is not null) { s.RemoveAll<IReportConfigUpdateRepository>(); s.AddSingleton<IReportConfigUpdateRepository>(repo); } }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        var response = await client.PatchAsync(Path + query, new StringContent(body, Encoding.UTF8, "application/json"));
        await response.Content.LoadIntoBufferAsync(); return response;
    }
    private static async Task AssertResponse(HttpResponseMessage response, int code, string? reason = null)
    {
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(code, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text);
        if (code == 200) return;
        using var json = JsonDocument.Parse(text); var error = json.RootElement.GetProperty("error"); Assert.Equal(code, error.GetProperty("code").GetInt32());
        if (reason is not null) Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.TryGetProperty("reason", out var value) && value.GetString() == reason);
    }
    private sealed class Probe : IReportConfigUpdateRepository
    {
        public int Calls; public VerificationActor? Actor; public ReportConfigUpdateWrite? Request;
        public string? Fault; public ConfigUpdateStatus Status = ConfigUpdateStatus.Updated;
        public Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor, ReportConfigUpdateWrite request, CancellationToken cancellationToken)
        {
            Calls++; Actor = actor; Request = request;
            if (Fault == "persistence") throw new VerificationPersistenceUnavailableException();
            if (Fault == "unexpected") throw new InvalidOperationException("secret-sentinel");
            return Task.FromResult(new ConfigUpdateResult(Status, Status is ConfigUpdateStatus.Updated or ConfigUpdateStatus.Unchanged
                ? new(Name, "r1", "first", "OPEN", Status == ConfigUpdateStatus.Updated ? "\"AAAAAAAAAAI=\"" : ETag, null, request.DisplayOrder ?? 5, null, DateTimeOffset.Parse("2026-11-18T01:00:00Z")) : null));
        }
    }
}
