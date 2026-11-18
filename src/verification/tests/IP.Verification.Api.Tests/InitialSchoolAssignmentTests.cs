using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed partial class InitialSchoolAssignmentTests
{
    private const string Parent = "verificationPeriods/p115";
    private static readonly VerificationActor Actor = new("https://identity.example.invalid", Guid.NewGuid(), "admin");
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 8, 0, 0, TimeSpan.Zero);
    private static readonly InitializeSchoolAssignments Request = new(Parent, Guid.NewGuid());
    private static InitialReportAssignment Report(string id = "r1") => new(Parent + "/reportConfigs/" + id, "\"config-v1\"", id, "source:007");
    private static InitialSchoolAssignment School(string id = "s1") => new(Parent + "/schoolVerifications/" + id, "001", 1, [Report()]);
    private static InitialSchoolAssignmentPlan Plan() => new(Parent, "source-v1", Now, "\"stage-v1\"", 2,
        [School(), new(Parent + "/schoolVerifications/s2", "001", 0, [])]);

    [Theory]
    [InlineData(BusinessRole.SystemAdministrator)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    public async Task Explicit_management_capability_passes_full_source_including_zero_applicable_school(BusinessRole role)
    {
        var f = new Fixture(); f.Access.Grants = [Grant(role)];
        var result = await f.Service.InitializeAsync(Actor, Request);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, result.Outcome);
        Assert.Equal(2, result.Resource!.SchoolCount); Assert.Equal(1, result.Resource.ReportCheckCount);
        Assert.Equal(Actor, f.Repository.Actor); Assert.Equal(Request, f.Repository.Write!.Request);
        Assert.Equal(TimeSpan.FromMinutes(1), f.Repository.Write.MaximumSourceAge);
        var schools = f.Repository.Write.Plan.Schools;
        Assert.Equal(2, schools.Count); Assert.Equal("001", schools[0].StatisticalCode);
        Assert.Empty(schools[1].Reports); Assert.Equal("source:007", schools[0].Reports[0].DataRevision);
        Assert.Equal("\"stage-v1\"", f.Repository.Write.Plan.FirstStageETag);
        Assert.Equal("\"config-v1\"", schools[0].Reports[0].ReportConfigETag);
        Assert.Equal(2, f.Access.Calls); Assert.Equal(1, f.Source.Calls); Assert.Equal(1, f.Repository.Writes);
    }

    [Theory]
    [InlineData("school")]
    [InlineData("missing")]
    [InlineData("inactive")]
    [InlineData("wrong-operation")]
    [InlineData("wrong-period")]
    [InlineData("wrong-actor")]
    [InlineData("inactive-grant")]
    public async Task Denied_callers_never_read_source_or_receipt_even_with_invalid_request_id(string reason)
    {
        var f = new Fixture(); var g = Grant();
        switch (reason)
        {
            case "school": f.Access.Grants = [g with { Role = BusinessRole.School }]; break;
            case "missing": f.Access.Grants = []; break;
            case "inactive": f.Access.Active = false; break;
            case "wrong-operation": f.Access.Grants = [g with { Operation = VerificationOperation.CreateReportConfig }]; break;
            case "wrong-period": f.Access.Grants = [g with { ResourceName = "verificationPeriods/p114" }]; break;
            case "wrong-actor": f.Access.ActorMutation = a => a with { Subject = Guid.NewGuid() }; break;
            case "inactive-grant": f.Access.Grants = [g with { Active = false }]; break;
        }
        var result = await f.Service.InitializeAsync(Actor, Request with { RequestId = Guid.Empty });
        Assert.Equal(InitialSchoolAssignmentOutcome.Denied, result.Outcome);
        Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repository.Reads); Assert.Equal(0, f.Repository.Writes);
    }

    [Theory]
    [InlineData("parent")]
    [InlineData("request-id")]
    [InlineData("null")]
    public async Task Invalid_requests_do_not_reach_dependencies(string field)
    {
        var f = new Fixture(); var request = field switch
        {
            "parent" => Request with { Parent = Parent + "/schoolVerifications/s1" },
            "request-id" => Request with { RequestId = Guid.Empty }, _ => null!
        };
        Assert.Equal(InitialSchoolAssignmentOutcome.InvalidRequest, (await f.Service.InitializeAsync(Actor, request)).Outcome);
        Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repository.Reads);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("unavailable")]
    [InlineData("parent")]
    [InlineData("revision")]
    [InlineData("stage-etag")]
    [InlineData("negative-count")]
    [InlineData("missing-school")]
    [InlineData("null-schools")]
    [InlineData("null-school")]
    [InlineData("duplicate-school")]
    [InlineData("cross-period-school")]
    [InlineData("check-as-school")]
    [InlineData("blank-code")]
    [InlineData("report-count")]
    [InlineData("null-reports")]
    [InlineData("null-report")]
    [InlineData("duplicate-report")]
    [InlineData("duplicate-config")]
    [InlineData("cross-period-config")]
    [InlineData("invalid-config")]
    [InlineData("missing-config-etag")]
    [InlineData("invalid-report-id")]
    [InlineData("invalid-data-revision")]
    [InlineData("conflicting-config-version")]
    [InlineData("conflicting-report-config")]
    [InlineData("conflicting-config-report")]
    [InlineData("old")]
    [InlineData("future")]
    public async Task Unknown_incomplete_or_inconsistent_source_never_writes(string issue)
    {
        var f = new Fixture(); var p = Plan(); var s = School(); var r = Report();
        InitialSchoolAssignmentPlan One(InitialSchoolAssignment school) => p with { ExpectedSchoolCount = 1, Schools = [school] };
        InitialSchoolAssignmentPlan OneReport(InitialReportAssignment report) => One(s with { Reports = [report] });
        f.Source.Plan = issue switch
        {
            "missing" => null, "parent" => p with { Parent = "verificationPeriods/p114" },
            "revision" => p with { SourceRevision = "\u2003" }, "stage-etag" => p with { FirstStageETag = " " },
            "negative-count" => p with { ExpectedSchoolCount = -1 }, "missing-school" => p with { ExpectedSchoolCount = 3 },
            "null-schools" => p with { Schools = null! }, "null-school" => p with { Schools = [null!, s] },
            "duplicate-school" => p with { Schools = [s, s] },
            "cross-period-school" => One(s with { Name = "verificationPeriods/p114/schoolVerifications/s1" }),
            "check-as-school" => One(s with { Name = s.Name + "/reportChecks/r1" }),
            "blank-code" => One(s with { StatisticalCode = "\t" }),
            "report-count" => One(s with { ExpectedReportCount = 2 }), "null-reports" => One(s with { Reports = null! }),
            "null-report" => OneReport(null!),
            "duplicate-report" => One(s with { ExpectedReportCount = 2, Reports = [r, r with { ReportConfigName = Parent + "/reportConfigs/c2" }] }),
            "duplicate-config" => One(s with { ExpectedReportCount = 2, Reports = [r, r with { ReportId = "r2" }] }),
            "cross-period-config" => OneReport(r with { ReportConfigName = "verificationPeriods/p114/reportConfigs/r1" }),
            "invalid-config" => OneReport(r with { ReportConfigName = "reports/r1" }),
            "missing-config-etag" => OneReport(r with { ReportConfigETag = "" }),
            "invalid-report-id" => OneReport(r with { ReportId = "../r1" }),
            "invalid-data-revision" => OneReport(r with { DataRevision = " " }),
            "conflicting-config-version" => p with { Schools = [s, School("s2") with { Reports = [r with { ReportConfigETag = "v2" }] }] },
            "conflicting-report-config" => p with { Schools = [s, School("s2") with { Reports = [r with { ReportConfigName = Parent + "/reportConfigs/other" }] }] },
            "conflicting-config-report" => p with { Schools = [s, School("s2") with { Reports = [r with { ReportId = "other" }] }] },
            "old" => p with { ObservedAt = Now.AddMinutes(-2) }, "future" => p with { ObservedAt = Now.AddTicks(1) }, _ => p
        };
        if (issue == "unavailable") f.Source.Error = new InitialSchoolAssignmentSourceUnavailableException();
        Assert.Equal(InitialSchoolAssignmentOutcome.SourceUnavailable, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal(0, f.Repository.Writes);
    }

    [Fact]
    public async Task Established_empty_roster_is_distinct_from_unknown_source()
    {
        var f = new Fixture(); f.Source.Plan = Plan() with { ExpectedSchoolCount = 0, Schools = [] };
        var result = await f.Service.InitializeAsync(Actor, Request with { RequestId = null });
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, result.Outcome); Assert.Equal(0, result.Resource!.SchoolCount);
        Assert.Equal(0, result.Resource.ReportCheckCount); Assert.Null(f.Repository.Write!.Request.RequestId);
    }

    [Fact]
    public async Task Same_report_can_have_different_school_data_revisions_and_source_age_boundary_is_inclusive()
    {
        var f = new Fixture(); f.Source.Plan = Plan() with { ObservedAt = Now.AddMinutes(-1), Schools = [School(), School("s2") with { Reports = [Report() with { DataRevision = "source:009" }] }] };
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal("source:009", f.Repository.Write!.Plan.Schools[1].Reports[0].DataRevision);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Access_revoked_or_unavailable_while_loading_source_prevents_create(bool unavailable)
    {
        var f = new Fixture(); f.Source.AfterRead = () => { f.Access.Grants = []; f.Access.Unavailable = unavailable; };
        Assert.Equal(unavailable ? InitialSchoolAssignmentOutcome.AccessUnavailable : InitialSchoolAssignmentOutcome.Denied,
            (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal(0, f.Repository.Writes);
    }

    [Fact]
    public async Task Slow_final_authorization_cannot_spend_source_freshness_unnoticed()
    {
        var f = new Fixture(); f.Access.ActorMutation = a => { if (f.Access.Calls == 2) f.Clock.Now = Now.AddMinutes(2); return a; };
        Assert.Equal(InitialSchoolAssignmentOutcome.SourceUnavailable, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal(0, f.Repository.Writes);
    }

    [Fact]
    public async Task Source_collections_are_copied_before_final_authorization_await()
    {
        var f = new Fixture(); var reports = new List<InitialReportAssignment> { Report() }; var schools = new List<InitialSchoolAssignment> { School() with { Reports = reports } };
        f.Source.Plan = Plan() with { ExpectedSchoolCount = 1, Schools = schools };
        f.Access.ActorMutation = a => { if (f.Access.Calls == 2) { reports.Clear(); schools.Clear(); } return a; };
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Single(f.Repository.Write!.Plan.Schools); Assert.Single(f.Repository.Write.Plan.Schools[0].Reports);
        Assert.Throws<NotSupportedException>(() => ((IList<InitialSchoolAssignment>)f.Repository.Write.Plan.Schools).Clear());
    }

    [Fact]
    public async Task Historical_receipt_skips_unavailable_current_source_but_still_requires_current_access()
    {
        var f = new Fixture(); f.Repository.Replay = new(InitialSchoolAssignmentStatus.Replayed, Summary());
        f.Source.Error = new InitialSchoolAssignmentSourceUnavailableException();
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repository.Writes);
        f.Access.Grants = [];
        Assert.Equal(InitialSchoolAssignmentOutcome.Denied, (await f.Service.InitializeAsync(Actor, Request)).Outcome);
        Assert.Equal(1, f.Repository.Reads);
    }

    [Theory]
    [InlineData(InitialSchoolAssignmentStatus.AlreadyInitialized, InitialSchoolAssignmentOutcome.AlreadyInitialized)]
    [InlineData(InitialSchoolAssignmentStatus.StageMissing, InitialSchoolAssignmentOutcome.StageMissing)]
    [InlineData(InitialSchoolAssignmentStatus.PeriodEnded, InitialSchoolAssignmentOutcome.PeriodEnded)]
    [InlineData(InitialSchoolAssignmentStatus.ConfigurationChanged, InitialSchoolAssignmentOutcome.ConfigurationChanged)]
    [InlineData(InitialSchoolAssignmentStatus.SourceExpired, InitialSchoolAssignmentOutcome.SourceExpired)]
    public async Task Atomic_repository_preconditions_are_explicit_failures_without_resource(InitialSchoolAssignmentStatus status, InitialSchoolAssignmentOutcome outcome)
    {
        var f = new Fixture(); f.Repository.Result = new(status);
        var result = await f.Service.InitializeAsync(Actor, Request);
        Assert.Equal(outcome, result.Outcome); Assert.Null(result.Resource);
    }

    [Theory]
    [InlineData("parent")]
    [InlineData("count")]
    [InlineData("report-count")]
    [InlineData("revision")]
    [InlineData("roster-version")]
    [InlineData("etag")]
    [InlineData("time")]
    [InlineData("null")]
    public async Task Invalid_commit_result_cannot_be_reported_success(string issue)
    {
        var f = new Fixture(); var s = Summary();
        f.Repository.Result = new(InitialSchoolAssignmentStatus.Committed, issue switch
        {
            "parent" => s with { Parent = "verificationPeriods/p114" }, "count" => s with { SchoolCount = 1 },
            "report-count" => s with { ReportCheckCount = 2 }, "revision" => s with { SourceRevision = "other" },
            "roster-version" => s with { RosterRevision = 2 }, "etag" => s with { ETag = "" },
            "time" => s with { EstablishedAt = Now.AddDays(-1) }, _ => null
        });
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.InitializeAsync(Actor, Request));
    }

    [Fact]
    public async Task Concurrent_replay_can_return_original_summary_without_matching_new_source()
    {
        var f = new Fixture(); f.Source.Plan = Plan() with { SourceRevision = "new" };
        f.Repository.Result = new(InitialSchoolAssignmentStatus.Replayed, Summary());
        Assert.Equal("source-v1", (await f.Service.InitializeAsync(Actor, Request)).Resource!.SourceRevision);
    }

    [Theory]
    [InlineData("access")]
    [InlineData("receipt")]
    [InlineData("write")]
    public async Task Classified_dependency_failure_is_not_empty_success(string location)
    {
        var f = new Fixture(); f.Access.Unavailable = location == "access";
        if (location != "access") f.Repository.ErrorAt = location;
        Assert.Equal(location == "access" ? InitialSchoolAssignmentOutcome.AccessUnavailable : InitialSchoolAssignmentOutcome.PersistenceUnavailable,
            (await f.Service.InitializeAsync(Actor, Request)).Outcome);
    }

    [Theory]
    [InlineData("before")]
    [InlineData("after-source")]
    public async Task Cancellation_is_propagated_without_create(string location)
    {
        var f = new Fixture(); using var ct = new CancellationTokenSource();
        if (location == "before") ct.Cancel(); else f.Source.AfterRead = ct.Cancel;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.InitializeAsync(Actor, Request, ct.Token));
        Assert.Equal(0, f.Repository.Writes);
    }

    [Fact]
    public async Task Unexpected_source_error_is_not_misclassified_as_persistence_failure()
    {
        var f = new Fixture(); f.Source.Error = new VerificationPersistenceUnavailableException();
        await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => f.Service.InitializeAsync(Actor, Request));
        Assert.Equal(0, f.Repository.Writes);
    }

    [Fact]
    public async Task Unconfigured_source_fails_closed_and_policy_has_no_implicit_age()
    {
        await Assert.ThrowsAsync<InitialSchoolAssignmentSourceUnavailableException>(() => new UnconfiguredInitialSchoolAssignmentSource().ReadAsync(Parent, default));
        Assert.Throws<ArgumentOutOfRangeException>(() => new InitialSchoolAssignmentPolicy(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new InitialSchoolAssignmentPolicy(TimeSpan.FromSeconds(-1)));
    }

    [Theory]
    [InlineData("receipt-status")]
    [InlineData("receipt-parent")]
    [InlineData("replay-without-request-id")]
    [InlineData("failure-resource")]
    [InlineData("unknown-status")]
    public async Task Malformed_repository_protocol_is_never_reported_as_a_success(string issue)
    {
        var f = new Fixture(); var request = Request;
        switch (issue)
        {
            case "receipt-status": f.Repository.Replay = new(InitialSchoolAssignmentStatus.Committed, Summary()); break;
            case "receipt-parent": f.Repository.Replay = new(InitialSchoolAssignmentStatus.Replayed, Summary() with { Parent = "verificationPeriods/p114" }); break;
            case "replay-without-request-id": f.Repository.Replay = new(InitialSchoolAssignmentStatus.Replayed, Summary()); request = request with { RequestId = null }; break;
            case "failure-resource": f.Repository.Result = new(InitialSchoolAssignmentStatus.AlreadyInitialized, Summary()); break;
            default: f.Repository.Result = new((InitialSchoolAssignmentStatus)999); break;
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.InitializeAsync(Actor, request));
    }

    private static ResourceGrant Grant(BusinessRole role = BusinessRole.SystemAdministrator) => new(role, VerificationOperation.InitializeSchoolAssignments, Parent, true);
    private static InitializedSchoolAssignments Summary() => new(Parent, 1, 2, 1, "source-v1", Now, "\"roster-v1\"");
    private sealed class Fixture
    {
        public FakeAccessSource Access { get; } = new() { Grants = [Grant()] };
        public SourceProbe Source { get; } = new(); public RepositoryProbe Repository { get; } = new(); public ClockProbe Clock { get; } = new();
        public InitialSchoolAssignmentService Service => new(new(Access), Source, Repository, new(TimeSpan.FromMinutes(1)), Clock);
    }
    private sealed class ClockProbe : TimeProvider { public DateTimeOffset Now = InitialSchoolAssignmentTests.Now; public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class SourceProbe : IInitialSchoolAssignmentSource
    {
        public InitialSchoolAssignmentPlan? Plan = InitialSchoolAssignmentTests.Plan(); public int Calls; public Exception? Error; public Action? AfterRead;
        public Task<InitialSchoolAssignmentPlan?> ReadAsync(string parent, CancellationToken cancellationToken)
        {
            Calls++; Assert.Equal(Parent, parent); if (Error is not null) throw Error;
            AfterRead?.Invoke(); return Task.FromResult(Plan);
        }
    }
    private sealed class RepositoryProbe : IInitialSchoolAssignmentRepository
    {
        public int Reads, Writes; public InitialSchoolAssignmentWrite? Write; public VerificationActor? Actor;
        public InitialSchoolAssignmentResult? Replay, Result; public string? ErrorAt;
        public Task<InitialSchoolAssignmentResult?> FindReplayAsync(VerificationActor actor, InitializeSchoolAssignments request, CancellationToken cancellationToken)
        { Reads++; if (ErrorAt == "receipt") throw new VerificationPersistenceUnavailableException(); return Task.FromResult(Replay); }
        public Task<InitialSchoolAssignmentResult> CreateAsync(VerificationActor actor, InitialSchoolAssignmentWrite write, CancellationToken cancellationToken)
        {
            Writes++; Actor = actor; Write = write; if (ErrorAt == "write") throw new VerificationPersistenceUnavailableException();
            var p = write.Plan;
            return Task.FromResult(Result ?? new(InitialSchoolAssignmentStatus.Committed,
                new(p.Parent, 1, p.Schools.Count, p.Schools.Sum(s => (long)s.Reports.Count), p.SourceRevision, Now, "\"new\"")));
        }
    }
}
