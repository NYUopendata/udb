using IP.Verification.Domain;

namespace IP.Verification.Api.Tests;

public sealed class VerificationWorkApplicabilityTests
{
    private readonly DateTimeOffset now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Reintroducing_a_report_resets_only_that_check_and_invalidates_the_school_signature()
    {
        var school = new SchoolState("s", 4, true,
            [new("a", "va", "d", 1, 1, true, false, "a"), new("b", "vb", "old", 2, 2, true, false, "b", false)],
            1, 4, 3, true);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var result = work.ChangeApplicability("s", [new("a", "d"), new("b", "new")], now);
        var state = work.ObserveSchool("s");
        Assert.Equal(ApplicabilityDecision.Changed, result.Decision);
        Assert.True(result.InvalidateSignature);
        Assert.Equal(5, state.RequirementRevision);
        Assert.Equal(4, state.ApplicabilityRevision);
        Assert.Null(state.SubmittedRequirementRevision);
        Assert.True(state.Checks[0].Completed);
        Assert.False(state.Checks[1].Completed);
        Assert.Null(state.Checks[1].CurrentResponseRevision);
        Assert.Equal(2, state.Checks[1].ResponseRevision);
        Assert.Equal("new", state.Checks[1].DataRevision);
    }

    [Fact]
    public void Removing_all_reports_preserves_history_but_no_longer_requires_a_signature()
    {
        var school = new SchoolState("s", 4, true, [new("a", "va", "d", 1, 1, true, false, "a")], 1, 4, 3, true);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        work.ChangeApplicability("s", [], now);
        var state = work.ObserveSchool("s");
        var eligibility = work.PrepareSignature("s");
        Assert.Equal(0, state.ExpectedCheckCount);
        Assert.True(state.Checks[0].Completed);
        Assert.False(state.Checks[0].Applicable);
        Assert.Equal(SignatureDecision.NotApplicable, eligibility);
        Assert.Null(state.SubmittedRequirementRevision);
    }

    [Fact]
    public void An_unchanged_set_keeps_the_signature_and_versions()
    {
        var school = new SchoolState("s", 4, true, [new("a", "va", "d", 1, 1, true, false, "a")], 1, 4, 3, true);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var result = work.ChangeApplicability("s", [new("a", "d")], now);
        var state = work.ObserveSchool("s");
        Assert.Equal(ApplicabilityDecision.Unchanged, result.Decision);
        Assert.Equal(4, state.RequirementRevision);
        Assert.Equal(3, state.ApplicabilityRevision);
        Assert.Equal(4, state.SubmittedRequirementRevision);
    }

    [Fact]
    public void Adding_a_new_report_prevents_signature_completion_until_its_check_is_saved_and_completed()
    {
        var school = new SchoolState("s", 4, false, [], 0, null, 3, true);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        work.ChangeApplicability("s", [new("a", "d")], now);
        var state = work.ObserveSchool("s");
        var eligibility = work.PrepareSignature("s");
        Assert.Equal(1, state.ExpectedCheckCount);
        Assert.False(state.Checks[0].Completed);
        Assert.Null(state.Checks[0].Version);
        Assert.Equal(SignatureDecision.ChecksIncomplete, eligibility);
    }
}
