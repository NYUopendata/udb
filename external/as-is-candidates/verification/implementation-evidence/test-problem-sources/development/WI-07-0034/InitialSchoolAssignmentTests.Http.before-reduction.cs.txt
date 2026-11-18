using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed partial class InitialSchoolAssignmentTests
{
    [Theory]
    [InlineData(BusinessRole.SystemAdministrator)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    public async Task Http_initialize_returns_original_summary_with_server_actor_and_body_request_id(BusinessRole role)
    {
        await using var f = new HttpFixture(); f.Core.Access.Grants = [Grant(role)]; var id = Guid.NewGuid();
        var body = await f.Post(JsonSerializer.Serialize(new { requestId = id })); var summary = body.GetProperty("initialization");
        Assert.Equal(Parent, summary.GetProperty("parent").GetString()); Assert.Equal("1", summary.GetProperty("rosterRevision").GetString());
        Assert.Equal(2, summary.GetProperty("schoolCount").GetInt32()); Assert.Equal("1", summary.GetProperty("reportCheckCount").GetString());
        Assert.Equal("source-v1", summary.GetProperty("sourceRevision").GetString()); Assert.NotEmpty(summary.GetProperty("etag").GetString()!);
        Assert.Equal(Now, summary.GetProperty("createTime").GetDateTimeOffset()); Assert.Equal(id, f.Core.Repository.Write!.Request.RequestId);
        Assert.Equal("legacy-user-1", f.Core.Repository.Actor!.LegacyUserKey); Assert.Equal(IdentityTestFactory.Subject, f.Core.Repository.Actor.Subject.ToString());
        Assert.Equal(3, f.Core.Access.Calls); Assert.DoesNotContain("completedCount", body.ToString()); Assert.DoesNotContain("signature", body.ToString());
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"requestId\":null}")]
    public async Task Http_optional_request_id_does_not_create_a_client_identity(string body)
    { await using var f = new HttpFixture(); await f.Post(body); Assert.Null(f.Core.Repository.Write!.Request.RequestId); }

    [Theory]
    [InlineData("")]
    [InlineData("{bad-json")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{\"requestId\":3}")]
    [InlineData("{\"requestId\":\"\"}")]
    [InlineData("{\"requestId\":\"00000000-0000-0000-0000-000000000000\"}")]
    [InlineData("{\"requestId\":\"11111111111141118111111111111111\"}")]
    [InlineData("{\"requestId\":\"11111111-1111-1111-8111-111111111111\"}")]
    [InlineData("{\"requestId\":null,\"requestId\":null}")]
    [InlineData("{\"parent\":\"verificationPeriods/other\"}")]
    [InlineData("{\"actor\":\"spoof\"}")]
    [InlineData("{\"schools\":[]}")]
    [InlineData("{\"unlock\":true}")]
    [InlineData("{\"completed\":true}")]
    public async Task Http_invalid_ambiguous_or_extra_body_fields_never_probe_source_or_storage(string body)
    {
        await using var f = new HttpFixture(); await f.Post(body, 400, "REQUEST_INVALID");
        Assert.Equal(0, f.Core.Repository.Reads); Assert.Equal(0, f.Core.Repository.Writes); Assert.Equal(0, f.Core.Source.Calls);
    }

    [Fact]
    public async Task Http_query_cannot_replace_body_request_id_or_route_scope()
    {
        await using var f = new HttpFixture(); await f.Post("{}", 400, "REQUEST_INVALID", "?requestId=" + Guid.NewGuid());
        Assert.Equal(0, f.Core.Repository.Reads);
    }

    [Theory]
    [InlineData("none", 403)]
    [InlineData("school", 403)]
    [InlineData("other-period", 403)]
    [InlineData("config-capability", 403)]
    [InlineData("inactive", 403)]
    [InlineData("outage", 503)]
    public async Task Http_authorization_precedes_malformed_body_and_any_dependency(string variant, int status)
    {
        await using var f = new HttpFixture(); var g = Grant();
        f.Core.Access.Grants = variant switch
        {
            "none" => [], "school" => [g with { Role = BusinessRole.School }],
            "other-period" => [g with { ResourceName = "verificationPeriods/other" }],
            "config-capability" => [g with { Operation = VerificationOperation.CreateReportConfig }], _ => [g]
        };
        f.Core.Access.Active = variant != "inactive"; f.Core.Access.Unavailable = variant == "outage";
        await f.Post("{bad-json", status, status == 503 ? "ACCESS_SOURCE_UNAVAILABLE" : "ACCESS_DENIED");
        Assert.Equal(0, f.Core.Repository.Reads); Assert.Equal(0, f.Core.Source.Calls);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public async Task Http_revocation_between_filter_source_and_write_is_rechecked(int call)
    {
        await using var f = new HttpFixture();
        f.Core.Access.ActorMutation = a => { if (f.Core.Access.Calls == call) f.Core.Access.Grants = []; return a; };
        await f.Post("{}", 403, "ACCESS_DENIED"); Assert.Equal(0, f.Core.Repository.Writes);
        Assert.Equal(call == 2 ? 0 : 1, f.Core.Source.Calls);
    }

    [Theory]
    [InlineData(InitialSchoolAssignmentStatus.AlreadyInitialized, 409, "ALREADY_EXISTS", "INITIAL_ASSIGNMENTS_EXIST")]
    [InlineData(InitialSchoolAssignmentStatus.StageMissing, 400, "FAILED_PRECONDITION", "STAGE_NOT_CONFIGURED")]
    [InlineData(InitialSchoolAssignmentStatus.PeriodEnded, 400, "FAILED_PRECONDITION", "PERIOD_CLOSED")]
    [InlineData(InitialSchoolAssignmentStatus.ConfigurationChanged, 409, "ABORTED", "INITIAL_ASSIGNMENT_CONFIG_CHANGED")]
    [InlineData(InitialSchoolAssignmentStatus.SourceExpired, 409, "ABORTED", "INITIAL_ASSIGNMENT_SOURCE_EXPIRED")]
    public async Task Http_initialization_preconditions_have_safe_canonical_errors(InitialSchoolAssignmentStatus status, int code, string canonical, string reason)
    {
        await using var f = new HttpFixture(); f.Core.Repository.Result = new(status);
        var json = await f.Post("{}", code, reason); Assert.Equal(canonical, json.GetProperty("error").GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("old")]
    [InlineData("incomplete")]
    [InlineData("outage")]
    public async Task Http_unverified_source_is_unavailable_without_writes(string reason)
    {
        await using var f = new HttpFixture(); f.Core.Source.Plan = reason switch
        { "unknown" => null, "old" => Plan() with { ObservedAt = Now.AddMinutes(-2) }, "incomplete" => Plan() with { ExpectedSchoolCount = 3 }, _ => Plan() };
        if (reason == "outage") f.Core.Source.Error = new InitialSchoolAssignmentSourceUnavailableException();
        await f.Post("{}", 503, "INITIAL_ASSIGNMENT_SOURCE_UNAVAILABLE"); Assert.Equal(0, f.Core.Repository.Writes);
    }

    [Theory]
    [InlineData("policy", "INITIAL_ASSIGNMENT_UNAVAILABLE")]
    [InlineData("source", "INITIAL_ASSIGNMENT_SOURCE_UNAVAILABLE")]
    [InlineData("storage", "PERSISTENCE_UNAVAILABLE")]
    public async Task Http_unconfigured_dependencies_fail_closed(string missing, string reason)
    { await using var f = new HttpFixture(missing); await f.Post("{}", 503, reason); Assert.Equal(0, f.Core.Repository.Writes); }

    [Fact]
    public async Task Http_replay_returns_original_summary_even_when_source_is_unavailable()
    {
        await using var f = new HttpFixture(); f.Core.Repository.Replay = new(InitialSchoolAssignmentStatus.Replayed, Summary());
        f.Core.Source.Error = new InitialSchoolAssignmentSourceUnavailableException();
        await f.Post(JsonSerializer.Serialize(new { requestId = Guid.NewGuid() })); Assert.Equal(0, f.Core.Source.Calls); Assert.Equal(0, f.Core.Repository.Writes);
    }
    [Fact]
    public async Task Http_unexpected_source_error_is_sanitized()
    { await using var f = new HttpFixture(); f.Core.Source.Error = new InvalidOperationException("secret-sentinel"); await f.Post("{}", 500, "INTERNAL_ERROR"); }
    [Fact]
    public async Task Http_unauthenticated_request_never_looks_up_authorization_or_source()
    { await using var f = new HttpFixture(); f.Client.DefaultRequestHeaders.Authorization = null; await f.Post("{}", 401, "IDENTITY_REQUIRED"); Assert.Equal(0, f.Core.Access.Calls); Assert.Equal(0, f.Core.Source.Calls); }
    [Fact]
    public async Task Http_invalid_period_is_rejected_before_permission_lookup()
    { await using var f = new HttpFixture(); await f.Post("{}", 400, "REQUEST_INVALID", parent: "verificationPeriods/INVALID"); Assert.Equal(0, f.Core.Access.Calls); }

    [Theory]
    [InlineData("Enabled", "0")]
    [InlineData("Unexpected", "60")]
    public async Task Http_invalid_initialization_configuration_prevents_startup(string mode, string age)
    {
        await using var identity = new IdentityTestFactory();
        await using var host = identity.WithWebHostBuilder(b => b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(
            new Dictionary<string, string?> { ["VerificationInitialization:Mode"] = mode, ["VerificationInitialization:MaximumSourceAgeSeconds"] = age })));
        var error = Assert.Throws<Microsoft.Extensions.Options.OptionsValidationException>(() => host.CreateClient());
        Assert.Contains("Invalid initial school assignment configuration", error.Message);
    }

    private sealed class HttpFixture : IAsyncDisposable
    {
        public Fixture Core { get; } = new(); public HttpClient Client { get; }
        private readonly IdentityTestFactory identity = new(); private readonly WebApplicationFactory<Program> factory;
        public HttpFixture(string missing = "")
        {
            factory = identity.WithWebHostBuilder(b =>
            {
                b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
                { ["VerificationInitialization:Mode"] = missing == "policy" ? "Unconfigured" : "Enabled", ["VerificationInitialization:MaximumSourceAgeSeconds"] = "60" }));
                b.ConfigureServices(s =>
                {
                    s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(Core.Access);
                    s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(Core.Clock);
                    if (missing != "source") { s.RemoveAll<IInitialSchoolAssignmentSource>(); s.AddSingleton<IInitialSchoolAssignmentSource>(Core.Source); }
                    if (missing != "storage") { s.RemoveAll<IInitialSchoolAssignmentRepository>(); s.AddSingleton<IInitialSchoolAssignmentRepository>(Core.Repository); }
                });
            });
            Client = factory.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        }
        public async Task<JsonElement> Post(string body, int status = 200, string? reason = null, string query = "", string parent = Parent)
        {
            using var response = await Client.PostAsync("/v1/" + parent + "/schoolVerifications:initialize" + query, new StringContent(body, Encoding.UTF8, "application/json"));
            var text = await response.Content.ReadAsStringAsync(); Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
            Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); using var json = JsonDocument.Parse(text);
            if (reason is not null)
            {
                var e = json.RootElement.GetProperty("error"); Assert.Equal(status, e.GetProperty("code").GetInt32());
                Assert.Contains(e.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
                Assert.False(json.RootElement.TryGetProperty("initialization", out _));
            }
            return json.RootElement.Clone();
        }
        public async ValueTask DisposeAsync() { Client.Dispose(); await factory.DisposeAsync(); await identity.DisposeAsync(); }
    }
}
