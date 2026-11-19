using IP.Verification.Domain;

namespace IP.Verification.Api.Tests;

public sealed class VerificationWorkSignatureDeletionTests
{
    private readonly DateTimeOffset now = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);
    private readonly Guid submission = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private readonly Guid attachment = Guid.Parse("22222222-2222-4222-8222-222222222222");

    [Fact]
    public void Deleting_a_required_attachment_invalidates_submission_without_changing_check_requirements()
    {
        var group = new SignatureGroupState(submission, 4, [new(attachment, false)]);
        var school = new SchoolState("s", 4, true, [], SubmittedRequirementRevision: 4, SignatureGroup: group);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var result = work.DeleteSignatureAttachment("s", submission, attachment, now);
        var state = work.ObserveSchool("s");
        Assert.Equal(SignatureDeletionDecision.Deleted, result);
        Assert.Null(state.SubmittedRequirementRevision);
        Assert.Equal(4, state.RequirementRevision);
        Assert.True(state.SignatureGroup!.Attachments[0].Deleted);
    }

    [Fact]
    public void Deleting_from_an_old_group_does_not_invalidate_the_current_submission()
    {
        var group = new SignatureGroupState(submission, 4, [new(attachment, false)]);
        var school = new SchoolState("s", 4, true, [], SubmittedRequirementRevision: 4, SignatureGroup: group);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var result = work.DeleteSignatureAttachment("s", Guid.Empty, attachment, now);
        var state = work.ObserveSchool("s");
        Assert.Equal(SignatureDeletionDecision.NotCurrent, result);
        Assert.Equal(4, state.SubmittedRequirementRevision);
        Assert.False(state.SignatureGroup!.Attachments[0].Deleted);
    }

    [Fact]
    public void At_the_deadline_the_current_signature_and_content_intent_remain_unchanged()
    {
        var group = new SignatureGroupState(submission, 4, [new(attachment, false)]);
        var school = new SchoolState("s", 4, true, [], SubmittedRequirementRevision: 4, SignatureGroup: group);
        var work = new VerificationWork("p", now.AddDays(-1), now, [school]);
        var result = work.DeleteSignatureAttachment("s", submission, attachment, now);
        var state = work.ObserveSchool("s");
        Assert.Equal(SignatureDeletionDecision.Closed, result);
        Assert.Equal(4, state.SubmittedRequirementRevision);
        Assert.False(state.SignatureGroup!.Attachments[0].Deleted);
    }
    [Fact]
    public void Reupload_replaces_the_group_so_an_old_attachment_cannot_invalidate_new_completion()
    {
        var oldGroup = new SignatureGroupState(submission, 4, [new(attachment, false)]);
        var school = new SchoolState("s", 4, true, [new("c", "v", "d", 1, 1, true, false)],
            1, 4, SignatureGroup: oldGroup);
        var work = new VerificationWork("p", now.AddDays(-1), now.AddDays(1), [school]);
        var replacementId = Guid.Parse("33333333-3333-4333-8333-333333333333");
        work.UploadSignature("s", new SignatureGroupState(replacementId, 4, [new(attachment, false)]), 1, now);
        var result = work.DeleteSignatureAttachment("s", submission, attachment, now);
        var state = work.ObserveSchool("s");
        Assert.Equal(SignatureDeletionDecision.NotCurrent, result);
        Assert.Equal(replacementId, state.SignatureGroup!.Id);
        Assert.Equal(4, state.SubmittedRequirementRevision);
    }

}
