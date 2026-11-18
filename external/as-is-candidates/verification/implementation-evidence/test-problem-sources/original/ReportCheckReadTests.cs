using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class ReportCheckReadTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = School + "/reportChecks/c1";
    private const string Config = "verificationPeriods/p115/reportConfigs/config1";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    private static readonly VerificationActor Actor = new("test-issuer", Guid.Parse("11111111-1111-1111-1111-111111111111"), "test-user");

    [Theory]
    [InlineData(false, false, CheckProgressState.Completed)]
    [InlineData(true, false, CheckProgressState.Pending)]
    [InlineData(false, true, CheckProgressState.RecheckRequired)]
    public async Task Current_response_requires_matching_data_and_immutable_history(bool pending, bool stale, CheckProgressState state)
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!;
        if (pending) s = s with { Check = s.Check with { State = "PENDING", CurrentResponseRevision = null }, CurrentResponse = null };
        if (stale) s = s with { Check = s.Check with { DataRevision = "new data revision" } };
        f.Repo.Snapshot = s;
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(new ReportCheckView(Name, Config, s.Check.DataRevision, 7, state,
            state == CheckProgressState.Completed ? Name + "/responses/7" : null, "check-version"), result.Resource);
        Assert.Equal(2, f.Access.Calls); Assert.Equal(1, f.Repo.Calls); Assert.Equal(Name, f.Repo.LastName);
        Assert.Equal(s, f.Repo.Snapshot); // Read never rewrites completion, history, signature or the school denominator.
    }

    [Fact]
    public async Task Initial_pending_zero_response_counter_is_readable_without_signature_evidence()
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!;
        f.Repo.Snapshot = s with { Check = s.Check with { State = "PENDING", ResponseRevision = 0, CurrentResponseRevision = null }, CurrentResponse = null };
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(CheckProgressState.Pending, result.Resource!.State); Assert.Null(result.Resource.CurrentResponse);
    }

    [Theory]
    [InlineData("not-open")]
    [InlineData("deadline")]
    [InlineData("ended")]
    [InlineData("closed")]
    public async Task Time_window_and_early_close_do_not_rewrite_check_completion(string variant)
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!;
        f.Repo.Snapshot = variant switch
        {
            "not-open" => s with { FirstStage = s.FirstStage! with { OpenTime = Now.AddHours(1) } },
            "deadline" => s with { FirstStage = s.FirstStage! with { CloseTime = Now } },
            "ended" => s with { FirstStage = s.FirstStage! with { CloseTime = Now.AddTicks(-1) } },
            _ => s with { Config = s.Config! with { State = "CLOSED", ClosedAt = Now } }
        };
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(CheckProgressState.Completed, result.Resource!.State); Assert.Equal(Name + "/responses/7", result.Resource.CurrentResponse);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public async Task Known_removed_check_is_absent_from_current_work_but_history_is_preserved(int remaining)
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!;
        f.Repo.Snapshot = s with { Applicability = s.Applicability! with { ContainsCheck = false, ExpectedCount = remaining, ActualCount = remaining } };
        var before = f.Repo.Snapshot; var result = await f.Get();
        Assert.Equal(ReportCheckReadOutcome.NotFound, result.Outcome); Assert.Null(result.Resource);
        Assert.Equal(before, f.Repo.Snapshot); Assert.NotNull(f.Repo.Snapshot.CurrentResponse); Assert.Equal(2, f.Access.Calls);
    }

    [Theory]
    [InlineData("no-grant")]
    [InlineData("school-progress-only")]
    [InlineData("respond-only")]
    [InlineData("wrong-school")]
    [InlineData("wrong-period")]
    [InlineData("inactive-account")]
    [InlineData("inactive-grant")]
    [InlineData("ambiguous-school")]
    [InlineData("wrong-actor")]
    public async Task Exact_read_scope_is_required_before_existence_lookup(string variant)
    {
        var f = new Fixture(); var g = f.Access.Grants[0];
        f.Access.Grants = variant switch
        {
            "no-grant" => [], "school-progress-only" => [g with { Operation = VerificationOperation.ReadSchoolProgress, ResourceName = School }],
            "respond-only" => [g with { Operation = VerificationOperation.RespondReportCheck }],
            "wrong-school" => [g with { ResourceName = Name.Replace("s01", "s02") }],
            "wrong-period" => [g with { ResourceName = Name.Replace("p115", "p114") }],
            "inactive-grant" => [g with { Active = false }], _ => f.Access.Grants
        };
        if (variant == "inactive-account") f.Access.Active = false;
        if (variant == "ambiguous-school") f.Access.Schools = ["s01", "s02"];
        if (variant == "wrong-actor") f.Access.ActorMutation = a => a with { LegacyUserKey = "someone-else" };
        f.Repo.Snapshot = null;
        Assert.Equal(ReportCheckReadOutcome.Denied, (await f.Get()).Outcome); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData(BusinessRole.School)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Existing_role_rules_allow_explicit_read_grants_without_granting_write(BusinessRole role)
    {
        var f = new Fixture(); f.Access.Grants = [f.Access.Grants[0] with { Role = role }];
        if (role != BusinessRole.School) f.Access.Schools = [];
        Assert.Equal(ReportCheckReadOutcome.Success, (await f.Get()).Outcome);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Revocation_or_outage_during_read_prevents_success_and_absence_disclosure(bool absent, bool unavailable)
    {
        var f = new Fixture(); if (absent) f.Repo.Snapshot = null;
        f.Repo.OnRead = () => { f.Access.Grants = []; f.Access.Unavailable = unavailable; };
        var result = await f.Get(); Assert.Equal(unavailable ? ReportCheckReadOutcome.AccessUnavailable : ReportCheckReadOutcome.Denied, result.Outcome);
        Assert.Null(result.Resource); Assert.Equal(2, f.Access.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("verificationPeriods/p115")]
    [InlineData(School)]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/c1")]
    [InlineData(Name + "/responses/7")]
    public async Task Other_resource_shapes_fail_before_dependencies(string name)
    {
        var f = new Fixture(); Assert.Equal(ReportCheckReadOutcome.InvalidRequest, (await f.Service.GetAsync(Actor, name)).Outcome);
        Assert.Equal(0, f.Access.Calls); Assert.Equal(0, f.Repo.Calls);
    }

    [Theory]
    [InlineData("missing-check")]
    [InlineData("cross-school")]
    [InlineData("cross-period")]
    [InlineData("empty-report")]
    [InlineData("empty-data")]
    [InlineData("empty-etag")]
    [InlineData("zero-requirement")]
    [InlineData("negative-response")]
    [InlineData("unknown-state")]
    [InlineData("missing-stage")]
    [InlineData("second-stage")]
    [InlineData("cross-stage-period")]
    [InlineData("empty-stage-etag")]
    [InlineData("inverted-window")]
    [InlineData("missing-config")]
    [InlineData("cross-config-period")]
    [InlineData("wrong-config-shape")]
    [InlineData("second-config")]
    [InlineData("wrong-report")]
    [InlineData("empty-config-etag")]
    [InlineData("unknown-config-state")]
    [InlineData("closed-without-time")]
    [InlineData("open-with-close-time")]
    [InlineData("future-close")]
    [InlineData("missing-applicability")]
    [InlineData("cross-applicability-school")]
    [InlineData("zero-applicability-revision")]
    [InlineData("partial-members")]
    [InlineData("too-many-members")]
    [InlineData("negative-members")]
    [InlineData("impossible-member")]
    [InlineData("empty-source")]
    [InlineData("future-applicability")]
    [InlineData("missing-history")]
    [InlineData("cross-history")]
    [InlineData("wrong-history-revision")]
    [InlineData("empty-history-data")]
    [InlineData("future-history")]
    [InlineData("missing-current-pointer")]
    [InlineData("wrong-current-pointer")]
    [InlineData("pending-with-history")]
    public async Task Unknown_incomplete_or_inconsistent_snapshot_is_not_current_completion(string variant)
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!; var c = s.Check; var a = s.Applicability!;
        f.Repo.Snapshot = variant switch
        {
            "missing-check" => s with { Check = null! },
            "cross-school" => s with { Check = c with { Name = Name.Replace("s01", "s02") } },
            "cross-period" => s with { Check = c with { Name = Name.Replace("p115", "p114") } },
            "empty-report" => s with { Check = c with { ReportId = " " } },
            "empty-data" => s with { Check = c with { DataRevision = " " } },
            "empty-etag" => s with { Check = c with { ETag = " " } },
            "zero-requirement" => s with { Check = c with { RequirementRevision = 0 } },
            "negative-response" => s with { Check = c with { ResponseRevision = -1 } },
            "unknown-state" => s with { Check = c with { State = "COMPLETE" } },
            "missing-stage" => s with { FirstStage = null },
            "second-stage" => s with { FirstStage = s.FirstStage! with { Name = "verificationPeriods/p115/stages/second" } },
            "cross-stage-period" => s with { FirstStage = s.FirstStage! with { Name = "verificationPeriods/p114/stages/first" } },
            "empty-stage-etag" => s with { FirstStage = s.FirstStage! with { ETag = " " } },
            "inverted-window" => s with { FirstStage = s.FirstStage! with { OpenTime = Now.AddDays(2) } },
            "missing-config" => s with { Config = null },
            "cross-config-period" => s with { Config = s.Config! with { Name = Config.Replace("p115", "p114") } },
            "wrong-config-shape" => s with { Config = s.Config! with { Name = School } },
            "second-config" => s with { Config = s.Config! with { Stage = "second" } },
            "wrong-report" => s with { Config = s.Config! with { ReportId = "r2" } },
            "empty-config-etag" => s with { Config = s.Config! with { ETag = "" } },
            "unknown-config-state" => s with { Config = s.Config! with { State = "REMOVED" } },
            "closed-without-time" => s with { Config = s.Config! with { State = "CLOSED" } },
            "open-with-close-time" => s with { Config = s.Config! with { ClosedAt = Now } },
            "future-close" => s with { Config = s.Config! with { State = "CLOSED", ClosedAt = Now.AddTicks(1) } },
            "missing-applicability" => s with { Applicability = null },
            "cross-applicability-school" => s with { Applicability = a with { SchoolName = School.Replace("s01", "s02") } },
            "zero-applicability-revision" => s with { Applicability = a with { Revision = 0 } },
            "partial-members" => s with { Applicability = a with { ActualCount = 9 } },
            "too-many-members" => s with { Applicability = a with { ActualCount = 11 } },
            "negative-members" => s with { Applicability = a with { ActualCount = -1, ExpectedCount = -1 } },
            "impossible-member" => s with { Applicability = a with { ActualCount = 0, ExpectedCount = 0 } },
            "empty-source" => s with { Applicability = a with { SourceRevision = " " } },
            "future-applicability" => s with { Applicability = a with { EstablishedAt = Now.AddTicks(1) } },
            "missing-history" => s with { CurrentResponse = null },
            "cross-history" => s with { CurrentResponse = s.CurrentResponse! with { CheckName = Name.Replace("s01", "s02") } },
            "wrong-history-revision" => s with { CurrentResponse = s.CurrentResponse! with { ResponseRevision = 6 } },
            "empty-history-data" => s with { CurrentResponse = s.CurrentResponse! with { DataRevision = " " } },
            "future-history" => s with { CurrentResponse = s.CurrentResponse! with { CreateTime = Now.AddTicks(1) } },
            "missing-current-pointer" => s with { Check = c with { CurrentResponseRevision = null } },
            "wrong-current-pointer" => s with { Check = c with { CurrentResponseRevision = 6 } },
            _ => s with { Check = c with { State = "PENDING" } }
        };
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.DataUnavailable, result.Outcome);
        Assert.Null(result.Resource); Assert.Equal(SchoolSnapshotProblem.InvalidSnapshot, result.SnapshotProblem);
    }

    [Theory]
    [InlineData(-101, SchoolSnapshotProblem.SnapshotTooOld)]
    [InlineData(1, SchoolSnapshotProblem.SnapshotFromFuture)]
    public async Task Snapshot_age_is_explicit_and_checked_after_dependency(int ticks, SchoolSnapshotProblem expected)
    {
        var f = new Fixture(); f.Repo.Snapshot = f.Repo.Snapshot! with { SnapshotTime = Now.AddTicks(ticks) };
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.DataUnavailable, result.Outcome); Assert.Equal(expected, result.SnapshotProblem);
    }
    [Fact]
    public async Task Exactly_maximum_age_and_opaque_revision_preserved()
    {
        var f = new Fixture(); f.Clock.Value = Now.AddTicks(100).ToOffset(TimeSpan.FromHours(8));
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal("版:007 ' \"", result.Resource!.DataRevision);
    }
    [Fact]
    public async Task Slow_read_cannot_reuse_expired_snapshot()
    {
        var f = new Fixture(); f.Repo.OnRead = () => f.Clock.Value = Now.AddTicks(101);
        Assert.Equal(SchoolSnapshotProblem.SnapshotTooOld, (await f.Get()).SnapshotProblem);
    }
    [Theory]
    [InlineData("access", ReportCheckReadOutcome.AccessUnavailable)]
    [InlineData("storage", ReportCheckReadOutcome.PersistenceUnavailable)]
    [InlineData("absent", ReportCheckReadOutcome.NotFound)]
    public async Task Failure_categories_do_not_become_successful_empty_data(string variant, ReportCheckReadOutcome outcome)
    {
        var f = new Fixture(); f.Access.Unavailable = variant == "access"; f.Repo.Unavailable = variant == "storage";
        if (variant == "absent") f.Repo.Snapshot = null;
        var result = await f.Get(); Assert.Equal(outcome, result.Outcome); Assert.Null(result.Resource);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Unexpected_errors_are_not_translated_to_known_absence_or_dependency_failure(bool access)
    {
        var f = new Fixture(); f.Access.Crash = access; f.Repo.Crash = !access;
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Get());
    }
    [Theory]
    [InlineData("before")]
    [InlineData("after-read")]
    [InlineData("storage-fault")]
    public async Task Cancellation_wins_over_read_success_and_dependency_failure(string point)
    {
        var f = new Fixture(); using var cancel = new CancellationTokenSource();
        if (point == "before") cancel.Cancel(); else f.Repo.OnRead = cancel.Cancel;
        f.Repo.Unavailable = point == "storage-fault";
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.GetAsync(Actor, Name, cancel.Token));
        if (point == "before") { Assert.Equal(0, f.Access.Calls); Assert.Equal(0, f.Repo.Calls); }
    }

    private sealed class Fixture
    {
        public FakeAccessSource Access { get; } = new() { Grants = [new(BusinessRole.School, VerificationOperation.ReadReportCheck, Name, true)] };
        public Repo Repo { get; } = new(); public Clock Clock { get; } = new(); public ReportCheckReadService Service { get; }
        public Fixture() => Service = new(new(Access), Repo, new(TimeSpan.FromTicks(100)), Clock);
        public Task<ReportCheckReadResult> Get() => Service.GetAsync(Actor, Name);
    }
    private sealed class Clock : TimeProvider { public DateTimeOffset Value = Now; public override DateTimeOffset GetUtcNow() => Value; }
    private sealed class Repo : IReportCheckReadRepository
    {
        public ReportCheckReadSnapshot? Snapshot = new(new(Name, "r1", "版:007 ' \"", 7, 7, "COMPLETED", "check-version", 11),
            new("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-version", null),
            new(Config, "r1", "first", "OPEN", "config-version", null),
            new(School, 2, 10, 10, true, "assignment-source", Now.AddDays(-1)),
            new(Name, 7, "版:007 ' \"", Now.AddMinutes(-1)), Now);
        public int Calls; public string? LastName; public bool Unavailable; public bool Crash; public Action? OnRead;
        public Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested(); Calls++; LastName = name; OnRead?.Invoke();
            if (Unavailable) throw new VerificationPersistenceUnavailableException();
            if (Crash) throw new InvalidOperationException("fixture fault");
            return Task.FromResult(Snapshot);
        }
    }
}
