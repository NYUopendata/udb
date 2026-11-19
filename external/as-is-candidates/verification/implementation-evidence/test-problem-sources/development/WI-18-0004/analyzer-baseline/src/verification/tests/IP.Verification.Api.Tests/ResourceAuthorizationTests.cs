using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using IP.Verification.Api.Security;
using IP.Verification.Application.Authorization;
using IP.Verification.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ResourceAuthorizationTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Report = School + "/reportChecks/r1";
    private const string Internal = "verificationPeriods/p115/stages/second/internalChecks/r1";

    [Theory]
    [InlineData(BusinessRole.School, "read", 200)]
    [InlineData(BusinessRole.School, "respond", 200)]
    [InlineData(BusinessRole.School, "withdraw", 200)]
    [InlineData(BusinessRole.School, "summary", 200)]
    [InlineData(BusinessRole.School, "upload", 200)]
    [InlineData(BusinessRole.School, "progress", 200)]
    [InlineData(BusinessRole.SystemAdministrator, "respond", 403)]
    [InlineData(BusinessRole.DataProvider, "respond", 403)]
    [InlineData(BusinessRole.Workgroup, "respond", 403)]
    [InlineData(BusinessRole.SystemAdministrator, "withdraw", 403)]
    [InlineData(BusinessRole.SystemAdministrator, "summary", 403)]
    [InlineData(BusinessRole.SystemAdministrator, "upload", 403)]
    [InlineData(BusinessRole.Workgroup, "internal", 200)]
    [InlineData(BusinessRole.School, "internal", 403)]
    [InlineData(BusinessRole.DataProvider, "internal", 403)]
    [InlineData(BusinessRole.SystemAdministrator, "internal", 403)]
    public async Task Enforces_business_responsibility_even_when_source_grants_the_operation(BusinessRole role, string action, int expected)
    {
        var (operation, target, path) = Operation(action);
        var source = new FakeAccessSource { Grants = [new(role, operation, target, true)] };
        await Run(source, path, expected);
    }

    [Theory]
    [InlineData("other-school")]
    [InlineData("other-period")]
    [InlineData("other-report")]
    [InlineData("prefix-only")]
    [InlineData("missing-school")]
    [InlineData("ambiguous-school")]
    [InlineData("disabled-account")]
    [InlineData("disabled-grant")]
    [InlineData("read-only")]
    [InlineData("other-subject")]
    [InlineData("other-issuer")]
    [InlineData("other-user-key")]
    [InlineData("mixed-grants")]
    [InlineData("mixed-roles")]
    [InlineData("unknown-role")]
    [InlineData("no-grants")]
    [InlineData("no-account")]
    public async Task Exact_active_actor_operation_and_resource_are_all_required(string variant)
    {
        var source = new FakeAccessSource
        {
            Grants = [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Report, true)]
        };
        var grant = source.Grants[0];
        switch (variant)
        {
            case "other-school": source.Schools = ["s02"]; break;
            case "other-period": source.Grants = [grant with { ResourceName = Report.Replace("p115", "p114") }]; break;
            case "other-report": source.Grants = [grant with { ResourceName = Report.Replace("r1", "r2") }]; break;
            case "prefix-only": source.Grants = [grant with { ResourceName = School }]; break;
            case "missing-school": source.Schools = []; break;
            case "ambiguous-school": source.Schools = ["s01", "s02"]; break;
            case "disabled-account": source.Active = false; break;
            case "disabled-grant": source.Grants = [grant with { Active = false }]; break;
            case "read-only": source.Grants = [grant with { Operation = VerificationOperation.ReadReportCheck }]; break;
            case "other-subject": source.ActorMutation = a => a with { Subject = Guid.NewGuid() }; break;
            case "other-issuer": source.ActorMutation = a => a with { Issuer = "https://other.example.invalid" }; break;
            case "other-user-key": source.ActorMutation = a => a with { LegacyUserKey = "another-user" }; break;
            case "mixed-grants": source.Grants = [grant with { Operation = VerificationOperation.ReadReportCheck }, grant with { ResourceName = Report.Replace("r1", "r2") }]; break;
            case "mixed-roles": source.Grants = [grant with { Operation = VerificationOperation.ReadReportCheck }, grant with { Role = BusinessRole.SystemAdministrator }]; break;
            case "unknown-role": source.Grants = [grant with { Role = (BusinessRole)999 }]; break;
            case "no-grants": source.Grants = []; break;
            case "no-account": source.Missing = true; break;
        }
        await Run(source, "/__access/p115/s01/r1/respond?school=s02&actor=spoof&role=School", 403);
    }

    [Fact]
    public async Task Cross_school_request_cannot_override_route_scope_with_query_or_body()
    {
        var source = new FakeAccessSource { Grants = [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Report, true)] };
        await Run(source, "/__access/p115/s02/r1/respond?school=s01&actor=legacy-user-1", 403);
    }

    [Theory]
    [InlineData("p114", "r1")]
    [InlineData("p115", "r2")]
    public async Task Workgroup_must_hold_the_exact_internal_task(string period, string check)
    {
        var source = new FakeAccessSource { Grants = [new(BusinessRole.Workgroup, VerificationOperation.RespondInternalCheck, Internal, true)] };
        await Run(source, $"/__access/{period}/internal/{check}", 403);
    }

    [Fact]
    public async Task Duplicate_equivalent_assignments_do_not_require_arbitrary_selection()
    {
        var grant = new ResourceGrant(BusinessRole.School, VerificationOperation.RespondReportCheck, Report, true);
        await Run(new FakeAccessSource { Schools = ["s01", "s01"], Grants = [grant, grant] }, "/__access/p115/s01/r1/respond", 200);
    }

    [Theory]
    [InlineData(false, 503)]
    [InlineData(true, 500)]
    public async Task Source_failure_denies_before_action_and_is_not_an_empty_success(bool unexpected, int expected)
    {
        await Run(new FakeAccessSource { Unavailable = !unexpected, Crash = unexpected }, "/__access/p115/s01/r1/respond", expected);
    }

    [Fact]
    public async Task Unconfigured_real_source_refuses_access()
    {
        await using var identity = new IdentityTestFactory(true);
        var probe = new AccessProbe();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s => s.AddSingleton(probe)));
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.PostAsJsonAsync("/__access/p115/s01/r1/respond", new ClientActor("spoof", "s02"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(0, probe.Actions);
    }

    [Fact]
    public async Task Revoked_assignment_is_rechecked_on_next_request()
    {
        var source = new FakeAccessSource { Grants = [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Report, true)] };
        await using var identity = new IdentityTestFactory(true);
        var probe = new AccessProbe();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source); s.AddSingleton(probe);
        }));
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var first = await client.PostAsJsonAsync("/__access/p115/s01/r1/respond", new ClientActor("spoof", "s02"));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        source.Grants = [];
        using var second = await client.PostAsJsonAsync("/__access/p115/s01/r1/respond", new ClientActor("spoof", "s02"));
        Assert.Equal(HttpStatusCode.Forbidden, second.StatusCode);
        Assert.Equal(1, probe.Actions);
        Assert.Equal(2, source.Calls);
    }

    [Fact]
    public async Task Missing_token_stops_before_access_source()
    {
        var source = new FakeAccessSource();
        await Run(source, "/__access/p115/s01/r1/respond", 401, authenticated: false);
        Assert.Equal(0, source.Calls);
    }

    [Theory]
    [InlineData("P115")]
    [InlineData("p115%2Fother")]
    [InlineData("p115%252Fother")]
    public async Task Invalid_scopes_never_reach_access_source(string period)
    {
        var source = new FakeAccessSource();
        await Run(source, $"/__access/{period}/s01/r1/respond", 400);
        Assert.Equal(0, source.Calls);
    }

    [Fact]
    public async Task Authorization_denial_precedes_body_validation_and_action()
    {
        await Run(new FakeAccessSource(), "/__access/p115/s01/r1/respond", 403, malformedBody: true);
    }

    [Theory]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1", true)]
    [InlineData("verificationPeriods/p115/stages/first/internalChecks/r1", false)]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1", false)]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1/extra", false)]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/%2f", false)]
    public void Internal_names_do_not_reuse_school_completion_identity(string name, bool expected)
    {
        Assert.Equal(expected, InternalCheckName.TryParse(name, out var resource));
        if (expected) { Assert.Equal("p115", resource!.Period); Assert.Equal("r1", resource.Check); }
        else Assert.Null(resource);
    }

    [Theory]
    [InlineData(VerificationOperation.RespondReportCheck, Internal)]
    [InlineData(VerificationOperation.RespondInternalCheck, Report)]
    [InlineData(VerificationOperation.UploadSignature, Report)]
    [InlineData((VerificationOperation)999, Report)]
    public async Task Application_boundary_rejects_operation_target_mismatch_without_source_lookup(VerificationOperation operation, string name)
    {
        var source = new FakeAccessSource();
        Assert.True(VerificationTarget.TryParse(name, out var target));
        var actor = new VerificationActor("https://identity.example.invalid", Guid.Parse(IdentityTestFactory.Subject), "legacy-user-1");
        var decision = await new ResourceAuthorizer(source).AuthorizeAsync(actor, operation, target!, CancellationToken.None);
        Assert.Equal(AccessStatus.Denied, decision.Status);
        Assert.Null(decision.Actor);
        Assert.Equal(0, source.Calls);
    }

    private static (VerificationOperation Operation, string Resource, string Path) Operation(string action) => action switch
    {
        "progress" => (VerificationOperation.ReadSchoolProgress, School, "/__access/p115/s01/progress"),
        "summary" => (VerificationOperation.DownloadSignatureSummary, School, "/__access/p115/s01/summary"),
        "upload" => (VerificationOperation.UploadSignature, School, "/__access/p115/s01/upload"),
        "internal" => (VerificationOperation.RespondInternalCheck, Internal, "/__access/p115/internal/r1"),
        "read" => (VerificationOperation.ReadReportCheck, Report, "/__access/p115/s01/r1/read"),
        "withdraw" => (VerificationOperation.WithdrawReportCheck, Report, "/__access/p115/s01/r1/withdraw"),
        _ => (VerificationOperation.RespondReportCheck, Report, "/__access/p115/s01/r1/respond")
    };

    private static async Task Run(FakeAccessSource source, string path, int expected, bool authenticated = true, bool malformedBody = false)
    {
        await using var identity = new IdentityTestFactory(true);
        var probe = new AccessProbe();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source); s.AddSingleton(probe);
        }));
        using var client = factory.CreateClient();
        if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = await client.PostAsync(path, malformedBody
            ? new StringContent("{bad-json", Encoding.UTF8, "application/json")
            : JsonContent.Create(new ClientActor("spoof", "s02")));
        Assert.Equal(expected, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Equal(expected == 200 ? 1 : 0, probe.Actions);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("secret-sentinel", body);
        using var json = JsonDocument.Parse(body);
        if (expected == 200)
        {
            Assert.Equal(IdentityTestFactory.Subject, json.RootElement.GetProperty("subject").GetString());
            Assert.Equal("legacy-user-1", json.RootElement.GetProperty("legacyUserKey").GetString());
            Assert.NotNull(source.LastActor);
            Assert.Equal("legacy-user-1", source.LastActor.LegacyUserKey);
        }
        else Assert.Equal(expected, json.RootElement.GetProperty("error").GetProperty("code").GetInt32());
    }
}

internal sealed class FakeAccessSource : IAccessGrantSource
{
    public IReadOnlyList<ResourceGrant> Grants { get; set; } = [];
    public IReadOnlyList<string> Schools { get; set; } = ["s01"];
    public bool Active { get; set; } = true;
    public bool Missing { get; set; }
    public bool Unavailable { get; set; }
    public bool Crash { get; set; }
    public Func<VerificationActor, VerificationActor>? ActorMutation { get; set; }
    public int Calls;
    public VerificationActor? LastActor;
    public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Calls); LastActor = actor;
        if (Unavailable) throw new AccessSourceUnavailableException();
        if (Crash) throw new InvalidOperationException("secret-sentinel access source details");
        return Task.FromResult(Missing ? null : new AccessSnapshot(ActorMutation?.Invoke(actor) ?? actor, Active, Schools, Grants));
    }
}

public sealed class AccessProbe { public int Actions; }
public sealed record ClientActor(string Actor, string School);

// Only injected by test factories. This controller has no product business behavior or database.
[ApiController]
public sealed class ResourceAccessProbeController(AccessProbe probe) : ControllerBase
{
    [HttpPost("/__access/{period}/{school}/{check}/respond")]
    [VerificationAccess(VerificationOperation.RespondReportCheck)]
    public IActionResult Respond(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/{school}/{check}/withdraw")]
    [VerificationAccess(VerificationOperation.WithdrawReportCheck)]
    public IActionResult Withdraw(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/{school}/{check}/read")]
    [VerificationAccess(VerificationOperation.ReadReportCheck)]
    public IActionResult Read(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/{school}/progress")]
    [VerificationAccess(VerificationOperation.ReadSchoolProgress)]
    public IActionResult Progress(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/{school}/summary")]
    [VerificationAccess(VerificationOperation.DownloadSignatureSummary)]
    public IActionResult Summary(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/{school}/upload")]
    [VerificationAccess(VerificationOperation.UploadSignature)]
    public IActionResult Upload(ClientActor input) => Executed();
    [HttpPost("/__access/{period}/internal/{check}")]
    [VerificationAccess(VerificationOperation.RespondInternalCheck)]
    public IActionResult Internal(ClientActor input) => Executed();
    private IActionResult Executed()
    {
        Interlocked.Increment(ref probe.Actions);
        return Ok(HttpContext.Features.Get<VerificationActor>());
    }
}
