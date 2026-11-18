using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class FirstPublicationHandoffTests
{
    private const string Stage = "verificationPeriods/p115/stages/first";
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Signed_school_before_publication_date_remains_scheduled_then_becomes_handoff_candidate()
    {
        var facts = Facts(Now.AddDays(1), Completed(School));
        var early = FirstPublicationHandoff.Evaluate(facts, Now, TimeSpan.FromMinutes(5));
        Assert.Equal(FirstPublicationHandoffState.Scheduled, early.State);
        Assert.Equal(Stage, early.StageName);
        Assert.Equal("stage-v1", early.StageETag);
        Assert.Equal("roster-v1", early.RosterRevision);
        Assert.Single(early.Schools!);

        var due = FirstPublicationHandoff.Evaluate(facts with { SnapshotTime = Now.AddDays(1) },
            Now.AddDays(1), TimeSpan.FromMinutes(5));
        Assert.Equal(FirstPublicationHandoffState.DueCompleteCandidate, due.State);
        Assert.Equal(1, due.CompletedSchools);
        Assert.Equal(0, due.IncompleteSchools);
    }

    [Fact]
    public void Due_date_with_an_unfinished_school_requires_release_policy_and_preserves_its_status()
    {
        var unfinished = Pending("verificationPeriods/p115/schoolVerifications/s02");
        var facts = Facts(Now, Completed(School), unfinished);
        var result = FirstPublicationHandoff.Evaluate(facts, Now, TimeSpan.FromMinutes(5));
        Assert.Equal(FirstPublicationHandoffState.DueIncompletePolicyRequired, result.State);
        Assert.Equal(1, result.IncompleteSchools);
        Assert.Equal(1, result.CompletedSchools);
        Assert.Equal(CheckProgressState.Pending, unfinished.Progress.Reports![0].State);
    }

    [Fact]
    public void Partial_or_cross_period_roster_cannot_produce_a_publication_candidate()
    {
        var facts = Facts(Now, Completed(School));
        Assert.Equal(FirstPublicationHandoffState.DataUnavailable,
            FirstPublicationHandoff.Evaluate(facts with { ExpectedSchoolCount = 2 }, Now, TimeSpan.FromMinutes(5)).State);
        Assert.Equal(FirstPublicationHandoffState.DataUnavailable,
            FirstPublicationHandoff.Evaluate(Facts(Now,
                Completed("verificationPeriods/p114/schoolVerifications/s01")), Now, TimeSpan.FromMinutes(5)).State);
        Assert.Equal(FirstPublicationHandoffState.NoSchoolsPolicyRequired,
            FirstPublicationHandoff.Evaluate(facts with { ExpectedSchoolCount = 0, Schools = [] }, Now, TimeSpan.FromMinutes(5)).State);
    }

    [Fact]
    public void Stale_roster_cannot_become_a_due_handoff_candidate()
    {
        var facts = Facts(Now, Completed(School)) with { SnapshotTime = Now.AddMinutes(-6) };
        Assert.Equal(FirstPublicationHandoffState.DataUnavailable,
            FirstPublicationHandoff.Evaluate(facts, Now, TimeSpan.FromMinutes(5)).State);
    }

    private static FirstPublicationFacts Facts(DateTimeOffset publication, params FirstPublicationSchool[] schools)
        => new(Stage, "stage-v1", publication, "roster-v1", schools.Length, Now, schools);
    private static FirstPublicationSchool Completed(string school)
        => new(school, "school-v1", new(school, 1, 1,
            [new(school + "/reportChecks/r1", "r1", 1, CheckProgressState.Completed)],
            new(school, 1, 1)));
    private static FirstPublicationSchool Pending(string school)
        => new(school, "school-v1", new(school, 1, 1,
            [new(school + "/reportChecks/r1", "r1", 1, CheckProgressState.Pending)],
            new(school, 1, null)));
}
