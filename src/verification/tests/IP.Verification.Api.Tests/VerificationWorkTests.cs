using IP.Verification.Domain;

namespace IP.Verification.Api.Tests;

public sealed class VerificationWorkTests
{
    private readonly DateTimeOffset now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Revising_one_school_check_invalidates_its_signature_without_changing_another_school()
    {
        var first = new SchoolState("a", 4, true, [new("r", "v", "d", 2, 2, true, false)]);
        var second = new SchoolState("b", 8, true, [new("r", "v", "d", 1, 1, true, false)]);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [first, second]);
        var result = work.Respond("a", "r", "v", "d", "已確認", now);
        var current = work.ObserveSchool("a");
        var untouched = work.ObserveSchool("b");
        Assert.Equal(CheckDecision.Applied, result.Decision);
        Assert.True(result.Change!.InvalidateSignature);
        Assert.Equal(5, current.RequirementRevision);
        Assert.Equal(3, current.Checks.Single().ResponseRevision);
        Assert.Equal(second.RequirementRevision, untouched.RequirementRevision);
        Assert.Equal(second.Checks, untouched.Checks);
    }

    [Fact]
    public void Withdrawal_clears_completion_and_invalidates_signature_in_one_aggregate_operation()
    {
        var school = new SchoolState("a", 4, true, [new("r", "v", "d", 2, 2, true, false)]);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var result = work.Withdraw("a", "r", "v", now);
        var current = work.ObserveSchool("a");
        Assert.Equal(CheckDecision.Applied, result.Decision);
        Assert.True(result.Change!.InvalidateSignature);
        Assert.False(current.Checks.Single().Completed);
        Assert.Null(current.Checks.Single().CurrentResponseRevision);
        Assert.Equal(5, current.RequirementRevision);
    }

    [Fact]
    public void Deadline_rejection_preserves_check_and_signature_requirement()
    {
        var school = new SchoolState("a", 4, true, [new("r", "v", "d", 2, 2, true, false)]);
        var work = new VerificationWork("p", now.AddDays(-1), now, [school]);
        var result = work.Withdraw("a", "r", "v", now);
        var current = work.ObserveSchool("a");
        Assert.Equal(CheckDecision.Closed, result.Decision);
        Assert.Null(result.Change);
        Assert.Equal(school.RequirementRevision, current.RequirementRevision);
        Assert.Equal(school.Checks, current.Checks);
    }
}
