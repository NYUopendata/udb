using IP.Verification.Application.Authorization;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class SecondStageProgressTests
{
    private const string Stage = "verificationPeriods/p115/stages/second";
    private static readonly VerificationActor Worker = new("identity-issuer", Guid.Parse("2a0b6e86-46c8-4e21-bca2-4ac8f9c6d922"), "workgroup-user");
    private static readonly DateTimeOffset Observed = new(2026, 11, 19, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Last_internal_task_completes_readiness_without_signature_or_publication()
    {
        var facts = Facts();
        var pending = SecondStageProgress.Evaluate(facts);
        Assert.Equal(new SecondStageProgressResult(SecondStageProgressState.InProgress,
            PublicationReadiness.NotReady, 2, 1, 1, false), pending);

        var final = facts.Tasks![1] with { State = InternalTaskProgressState.Completed,
            CompletedBy = Worker, CompletedAt = Observed.AddMinutes(-1) };
        var complete = SecondStageProgress.Evaluate(facts with { Tasks = [facts.Tasks[0], final] });
        Assert.Equal(new SecondStageProgressResult(SecondStageProgressState.ReadyForPublication,
            PublicationReadiness.ReadyForPublication, 2, 2, 0, false), complete);
        Assert.Equal(InternalTaskProgressState.Pending, facts.Tasks[1].State);
    }

    [Fact]
    public void Incomplete_or_cross_stage_snapshot_cannot_become_ready()
    {
        var facts = Facts();
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0]] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0], facts.Tasks[0]] });
        AssertUnavailable(facts with { StageName = "verificationPeriods/p115/stages/first" });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0], facts.Tasks[1] with {
            Name = "verificationPeriods/p115/schoolVerifications/s01/reportChecks/r2" }] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0], facts.Tasks[1] with {
            Name = "verificationPeriods/p114/stages/second/internalChecks/r2" }] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0], facts.Tasks[1] with { AssignmentRevision = 6 }] });
        AssertUnavailable(facts with { Tasks = null });
    }

    [Fact]
    public void Completed_task_requires_real_actor_and_time_and_empty_set_is_not_publication_permission()
    {
        var facts = Facts();
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0] with { CompletedBy = null }, facts.Tasks[1]] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0] with { CompletedAt = Observed.AddMinutes(1) }, facts.Tasks[1]] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0] with { CompletedBy = Worker with { Subject = Guid.Empty } }, facts.Tasks[1]] });
        AssertUnavailable(facts with { Tasks = [facts.Tasks![0], facts.Tasks[1] with { DataRevision = "" }] });
        Assert.Equal(new SecondStageProgressResult(SecondStageProgressState.NoTasks,
            PublicationReadiness.NotReady, 0, 0, 0, false),
            SecondStageProgress.Evaluate(facts with { ExpectedTaskCount = 0, Tasks = [] }));
    }

    private static SecondStageProgressFacts Facts() => new(Stage, 5, 2, Observed,
        [new($"{Stage}/internalChecks/r1", 5, "data:1", InternalTaskProgressState.Completed,
            Worker, Observed.AddMinutes(-2)),
         new($"{Stage}/internalChecks/r2", 5, "data:1", InternalTaskProgressState.Pending, null, null)]);

    private static void AssertUnavailable(SecondStageProgressFacts facts)
        => Assert.Equal(new SecondStageProgressResult(SecondStageProgressState.DataUnavailable,
            PublicationReadiness.Unknown, null, null, null, null), SecondStageProgress.Evaluate(facts));
}
