using IP.Verification.Domain;

namespace IP.Verification.Api.Tests;

public sealed class VerificationWorkSignatureTests
{
    private readonly DateTimeOffset now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_completed_loaded_check_does_not_authorize_printing_for_an_incomplete_school_scope()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 2);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var decision = work.PrepareSignature("a");
        Assert.Equal(SignatureDecision.IncompleteScope, decision);
    }

    [Fact]
    public void Printing_eligibility_does_not_mark_the_school_as_having_submitted()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var decision = work.PrepareSignature("a");
        var current = work.ObserveSchool("a");
        Assert.Equal(SignatureDecision.Ready, decision);
        Assert.Null(current.SubmittedRequirementRevision);
        Assert.False(current.HasSignatureHistory);
    }

    [Fact]
    public void Uploading_verified_complete_files_records_completion_at_the_current_requirement()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var decision = work.UploadSignature("a", 4, 2, 2, now);
        var current = work.ObserveSchool("a");
        Assert.Equal(SignatureDecision.Submitted, decision);
        Assert.Equal(4, current.SubmittedRequirementRevision);
        Assert.True(current.HasSignatureHistory);
    }

    [Fact]
    public void Upload_finishing_at_the_deadline_does_not_mark_the_school_complete()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now, [school]);
        var decision = work.UploadSignature("a", 4, 1, 1, now);
        var current = work.ObserveSchool("a");
        Assert.Equal(SignatureDecision.Closed, decision);
        Assert.Null(current.SubmittedRequirementRevision);
    }
    [Fact]
    public void Changing_a_check_after_upload_invalidates_the_submitted_requirement()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        work.UploadSignature("a", 4, 1, 1, now);
        var result = work.Respond("a", "r", "v", "d", "修正", now);
        var current = work.ObserveSchool("a");
        Assert.Equal(CheckDecision.Applied, result.Decision);
        Assert.True(result.Change!.InvalidateSignature);
        Assert.Null(current.SubmittedRequirementRevision);
        Assert.Equal(5, current.RequirementRevision);
    }

    [Fact]
    public void Missing_required_files_does_not_mark_the_school_complete()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var decision = work.UploadSignature("a", 4, 2, 1, now);
        var current = work.ObserveSchool("a");
        Assert.Equal(SignatureDecision.FilesIncomplete, decision);
        Assert.Null(current.SubmittedRequirementRevision);
    }

    [Fact]
    public void Second_stage_does_not_require_a_school_signature()
    {
        var school = new SchoolState("a", 4, false, [new("r", "v", "d", 1, 1, true, false)], 1);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school], VerificationStage.Second);
        var decision = work.PrepareSignature("a");
        Assert.Equal(SignatureDecision.NotApplicable, decision);
    }

}
