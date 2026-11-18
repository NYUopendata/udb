using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class SchoolProgressReadTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    private static readonly VerificationActor Actor = new("test-issuer", Guid.Parse("11111111-1111-1111-1111-111111111111"), "test-user");

    [Theory]
    [InlineData(0, null, SchoolProgressState.NotStarted)]
    [InlineData(4, null, SchoolProgressState.InProgress)]
    [InlineData(10, null, SchoolProgressState.InProgress)]
    [InlineData(10, 11L, SchoolProgressState.Completed)]
    public async Task Current_complete_school_snapshot_projects_four_school_matrix(int completed, long? signature, SchoolProgressState expected)
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(10, completed, signature);
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolProgressReadOutcome.Success, result.Outcome); var resource = Assert.IsType<SchoolProgressView>(result.Resource);
        Assert.Equal(expected, resource.Progress.State); Assert.Equal(10, resource.Progress.TotalCount); Assert.Equal(completed, resource.Progress.CompletedCount);
        Assert.Equal(10 - completed, resource.Progress.PendingCount); Assert.Equal(School, resource.Name); Assert.Equal(11, resource.RequirementRevision);
        Assert.Equal("school-version", resource.ETag); Assert.Equal(Now, resource.SnapshotTime); Assert.Equal(SchoolPeriodState.Open, resource.PeriodState);
        Assert.Equal(1, f.Source.Calls); Assert.Equal(1, f.Repo.Calls); Assert.Equal(School, f.Repo.LastName);
        Assert.DoesNotContain("reportChecks", JsonSerializer.Serialize(resource));
    }

    [Fact]
    public async Task Individual_three_readable_reports_do_not_reduce_ten_report_school_denominator()
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(10, 9);
        f.Source.Grants = [.. f.Source.Grants, .. Enumerable.Range(1, 3).Select(i => new ResourceGrant(BusinessRole.School, VerificationOperation.ReadReportCheck, School + "/reportChecks/c" + i, true))];
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(new SchoolProgressResult(SchoolProgressState.InProgress, ProgressSignatureState.AwaitingChecks, 10, 9, 1, true, ProgressReason.PendingChecks), result.Resource!.Progress);
        Assert.Equal(new[] { SchoolProgressStatusReason.PendingChecks }, result.Resource.StatusReasons);
        // Repository receives only the school aggregate name, never the caller's three report names.
        Assert.Equal(School, f.Repo.LastName);
    }

    [Fact]
    public async Task Known_zero_assignment_needs_no_signature_and_is_not_a_color()
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(0, 0) with { Facts = Snapshot(0, 0).Facts with { Signature = null } };
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolProgressReadOutcome.Success, result.Outcome); Assert.Equal(SchoolProgressState.NoChecksRequired, result.Resource!.Progress.State);
        Assert.False(result.Resource.Progress.RequiresSignature); Assert.Empty(result.Resource.StatusReasons);
    }

    [Theory]
    [InlineData(0, null, true)]
    [InlineData(10, null, true)]
    [InlineData(10, 11L, false)]
    public async Task At_deadline_completion_is_preserved_and_unfinished_reason_is_added(int completed, long? signature, bool unfinished)
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(10, completed, signature) with { FirstStage = Stage(Now.AddDays(-1), Now) };
        var expected = SchoolProgress.Evaluate(f.Repo.Snapshot.Facts); var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolPeriodState.Ended, result.Resource!.PeriodState); Assert.Equal(expected, result.Resource.Progress);
        Assert.Equal(unfinished, result.Resource.StatusReasons.Contains(SchoolProgressStatusReason.PeriodEndedIncomplete));
        Assert.Equal(completed, result.Resource.Progress.CompletedCount);
    }

    [Fact]
    public async Task Before_open_reports_window_without_discarding_progress()
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(10, 4) with { FirstStage = Stage(Now.AddTicks(1), Now.AddDays(1)) };
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolPeriodState.NotOpen, result.Resource!.PeriodState); Assert.Equal(4, result.Resource.Progress.CompletedCount);
        Assert.Contains(SchoolProgressStatusReason.PeriodNotOpen, result.Resource.StatusReasons);
    }

    [Theory]
    [InlineData("exact-open", SchoolPeriodState.Open)]
    [InlineData("before-close", SchoolPeriodState.Open)]
    [InlineData("after-close", SchoolPeriodState.Ended)]
    public async Task Window_uses_snapshot_instant_and_half_open_period(string variant, SchoolPeriodState expected)
    {
        var f = new Fixture(); f.Repo.Snapshot = f.Repo.Snapshot! with { FirstStage = variant switch
        { "exact-open" => Stage(Now, Now.AddDays(1)), "before-close" => Stage(Now.AddDays(-1), Now.AddTicks(1)), _ => Stage(Now.AddDays(-1), Now.AddTicks(-1)) } };
        Assert.Equal(expected, (await f.Service.GetAsync(Actor, School)).Resource!.PeriodState);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("other-school")]
    [InlineData("other-period")]
    [InlineData("report-only")]
    [InlineData("inactive")]
    [InlineData("ambiguous-school")]
    [InlineData("wrong-actor")]
    public async Task Denial_precedes_lookup_and_does_not_disclose_existence(string variant)
    {
        var f = new Fixture(); var grant = f.Source.Grants[0];
        f.Source.Grants = variant switch
        {
            "none" => [], "other-school" => [grant with { ResourceName = School.Replace("s01", "s02") }],
            "other-period" => [grant with { ResourceName = School.Replace("p115", "p114") }],
            "report-only" => [new(BusinessRole.School, VerificationOperation.ReadReportCheck, School + "/reportChecks/c1", true)], _ => f.Source.Grants
        };
        if (variant == "inactive") f.Source.Active = false;
        if (variant == "ambiguous-school") f.Source.Schools = ["s01", "s02"];
        if (variant == "wrong-actor") f.Source.ActorMutation = x => x with { Subject = Guid.NewGuid() };
        f.Repo.Snapshot = null;
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(SchoolProgressReadOutcome.Denied, result.Outcome); Assert.Null(result.Resource); Assert.Equal(0, f.Repo.Calls);
    }

    [Fact]
    public async Task Each_read_rechecks_current_authorization()
    {
        var f = new Fixture(); Assert.Equal(SchoolProgressReadOutcome.Success, (await f.Service.GetAsync(Actor, School)).Outcome);
        f.Source.Grants = []; Assert.Equal(SchoolProgressReadOutcome.Denied, (await f.Service.GetAsync(Actor, School)).Outcome); Assert.Equal(1, f.Repo.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("verificationPeriods/p115")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/c1")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/c1")]
    public async Task Non_school_names_rejected_before_dependencies(string name)
    { var f = new Fixture(); Assert.Equal(SchoolProgressReadOutcome.InvalidRequest, (await f.Service.GetAsync(Actor, name)).Outcome); Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repo.Calls); }

    [Theory]
    [InlineData("wrong-school")]
    [InlineData("missing-facts")]
    [InlineData("missing-period")]
    [InlineData("invalid-period")]
    [InlineData("missing-etag")]
    [InlineData("missing-stage-etag")]
    [InlineData("partial-reports")]
    [InlineData("unknown-signature")]
    [InlineData("mixed-revision")]
    [InlineData("inconsistent-green")]
    public async Task Incomplete_or_cross_scope_snapshots_never_yield_zero_or_green(string variant)
    {
        var f = new Fixture(); var s = f.Repo.Snapshot!;
        f.Repo.Snapshot = variant switch
        {
            "wrong-school" => s with { Facts = s.Facts with { Name = School.Replace("s01", "s02") } },
            "missing-facts" => s with { Facts = null! }, "missing-period" => s with { FirstStage = null },
            "invalid-period" => s with { FirstStage = Stage(Now, Now) }, "missing-etag" => s with { ETag = " " },
            "missing-stage-etag" => s with { FirstStage = s.FirstStage! with { ETag = "" } },
            "partial-reports" => s with { Facts = s.Facts with { Reports = [] } },
            "unknown-signature" => s with { Facts = s.Facts with { Signature = null } },
            "mixed-revision" => s with { Facts = s.Facts with { RequirementRevision = 12 } },
            _ => Snapshot(10, 4, 11)
        };
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(SchoolProgressReadOutcome.DataUnavailable, result.Outcome); Assert.Equal(SchoolSnapshotProblem.InvalidSnapshot, result.SnapshotProblem); Assert.Null(result.Resource);
    }

    [Theory]
    [InlineData(-101, SchoolSnapshotProblem.SnapshotTooOld)]
    [InlineData(1, SchoolSnapshotProblem.SnapshotFromFuture)]
    public async Task Out_of_policy_snapshot_time_has_no_progress_resource(int ticks, SchoolSnapshotProblem problem)
    {
        var f = new Fixture(); f.Repo.Snapshot = f.Repo.Snapshot! with { SnapshotTime = Now.AddTicks(ticks) };
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(SchoolProgressReadOutcome.DataUnavailable, result.Outcome); Assert.Equal(problem, result.SnapshotProblem); Assert.Null(result.Resource);
    }

    [Theory]
    [InlineData("verificationPeriods/p114/stages/first")]
    [InlineData("verificationPeriods/p115/stages/second")]
    public async Task Stage_scope_must_match_school_period_and_first(string name)
    {
        var f = new Fixture(); f.Repo.Snapshot = f.Repo.Snapshot! with { FirstStage = f.Repo.Snapshot!.FirstStage! with { Name = name } };
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(SchoolProgressReadOutcome.DataUnavailable, result.Outcome); Assert.Null(result.Resource);
    }

    [Fact]
    public async Task Exact_age_limit_and_equivalent_offset_are_accepted_without_claiming_wall_clock_freshness()
    {
        var f = new Fixture(); f.Repo.Snapshot = f.Repo.Snapshot! with { SnapshotTime = Now.AddTicks(-100).ToOffset(TimeSpan.FromHours(8)), FirstStage = Stage(Now.AddDays(-1), Now.AddTicks(-50)) };
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(SchoolProgressReadOutcome.Success, result.Outcome);
        Assert.Equal(Now.AddTicks(-100), result.Resource!.SnapshotTime); Assert.Equal(TimeSpan.Zero, result.Resource.SnapshotTime.Offset);
        Assert.Equal(SchoolPeriodState.Open, result.Resource.PeriodState); // As observed, not permission to write after the actual cutoff.
    }

    [Theory]
    [InlineData("access", SchoolProgressReadOutcome.AccessUnavailable)]
    [InlineData("storage", SchoolProgressReadOutcome.PersistenceUnavailable)]
    [InlineData("absent", SchoolProgressReadOutcome.NotFound)]
    public async Task Distinguishes_dependency_failure_and_known_absence(string variant, SchoolProgressReadOutcome expected)
    {
        var f = new Fixture(); f.Source.Unavailable = variant == "access"; f.Repo.Unavailable = variant == "storage";
        if (variant == "absent") f.Repo.Snapshot = null;
        var result = await f.Service.GetAsync(Actor, School); Assert.Equal(expected, result.Outcome); Assert.Null(result.Resource); Assert.Equal(variant == "access" ? 0 : 1, f.Repo.Calls);
    }

    [Fact]
    public async Task Dependency_duration_counts_toward_snapshot_age()
    {
        var f = new Fixture(); f.Repo.OnRead = () => f.Clock.Value = Now.AddTicks(101);
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolSnapshotProblem.SnapshotTooOld, result.SnapshotProblem); Assert.Null(result.Resource);
    }
    [Fact]
    public async Task Zero_applicability_at_deadline_is_not_incomplete()
    {
        var f = new Fixture(); f.Repo.Snapshot = Snapshot(0, 0) with { FirstStage = Stage(Now.AddDays(-1), Now) };
        var result = await f.Service.GetAsync(Actor, School);
        Assert.Equal(SchoolPeriodState.Ended, result.Resource!.PeriodState); Assert.Equal(SchoolProgressState.NoChecksRequired, result.Resource.Progress.State);
        Assert.Empty(result.Resource.StatusReasons);
    }
    [Fact]
    public async Task Cancellation_precedes_authorization()
    {
        var f = new Fixture(); using var cancel = new CancellationTokenSource(); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.GetAsync(Actor, School, cancel.Token)); Assert.Equal(0, f.Source.Calls); Assert.Equal(0, f.Repo.Calls);
    }
    [Fact]
    public async Task Unexpected_repository_error_is_not_misreported_as_absence_or_success()
    { var f = new Fixture(); f.Repo.Crash = true; await Assert.ThrowsAsync<InvalidOperationException>(() => f.Service.GetAsync(Actor, School)); }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Freshness_threshold_requires_positive_explicit_policy(int ticks)
        => Assert.Throws<ArgumentException>(() => new SchoolProgressReadPolicy(TimeSpan.FromTicks(ticks)));

    private static StageSnapshot Stage(DateTimeOffset open, DateTimeOffset close) => new("verificationPeriods/p115/stages/first", open, close, "stage-version", null);
    private static SchoolProgressReadSnapshot Snapshot(int total, int completed, long? submitted = null)
        => new(new(School, 11, total, Enumerable.Range(1, total).Select(i => new ReportProgressFact(School + "/reportChecks/c" + i, "r" + i, 11, i <= completed ? CheckProgressState.Completed : CheckProgressState.Pending)).ToArray(), new(School, 11, submitted)),
            "school-version", Now, Stage(Now.AddDays(-1), Now.AddDays(1)));
    private sealed class Fixture
    {
        public FakeAccessSource Source { get; } = new() { Grants = [new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, School, true)] };
        public Repo Repo { get; } = new(); public Clock Clock { get; } = new(); public SchoolProgressReadService Service { get; }
        public Fixture() => Service = new(new(Source), Repo, new(TimeSpan.FromTicks(100)), Clock);
    }
    private sealed class Clock : TimeProvider { public DateTimeOffset Value = Now; public override DateTimeOffset GetUtcNow() => Value; }
    private sealed class Repo : ISchoolProgressReadRepository
    {
        public SchoolProgressReadSnapshot? Snapshot = SchoolProgressReadTests.Snapshot(10, 4); public int Calls; public string? LastName; public bool Unavailable; public bool Crash; public Action? OnRead;
        public Task<SchoolProgressReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
        { cancellationToken.ThrowIfCancellationRequested(); Calls++; LastName = name; OnRead?.Invoke(); if (Unavailable) throw new VerificationPersistenceUnavailableException(); if (Crash) throw new InvalidOperationException("fixture error"); return Task.FromResult(Snapshot); }
    }
}
