using IP.Verification.Application.Catalog;

namespace IP.Verification.Api.Tests;

public sealed class SchoolApplicabilityTransitionTests
{
    private readonly SchoolApplicabilityTransition transition = new();

    [Fact]
    public void Adding_a_report_preserves_other_members_and_marks_the_new_report_pending()
    {
        var result = transition.Evaluate(["r1", "r2"], ["r1", "r2"], ["r1", "r2", "r3"]);

        Assert.True(result.Changed);
        Assert.Equal(["r1", "r2"], result.RetainedReportIds);
        Assert.Equal(["r3"], result.NewPendingReportIds);
        Assert.Empty(result.ReintroducedPendingReportIds);
        Assert.Empty(result.RemovedReportIds);
        Assert.Equal(3, result.ExpectedReportCount);
        Assert.True(result.RequiresSignatureRevision);
    }

    [Fact]
    public void Removing_a_report_separates_it_from_retained_members()
    {
        var result = transition.Evaluate(["r1", "r2", "r3"], ["r1", "r2", "r3"], ["r1", "r2"]);

        Assert.True(result.Changed);
        Assert.Equal(["r1", "r2"], result.RetainedReportIds);
        Assert.Equal(["r3"], result.RemovedReportIds);
        Assert.Empty(result.NewPendingReportIds);
        Assert.Equal(2, result.ExpectedReportCount);
        Assert.True(result.RequiresSignatureRevision);
    }

    [Fact]
    public void Removing_all_reports_yields_zero_applicability_and_a_new_signature_requirement()
    {
        var result = transition.Evaluate(["r1"], ["r1"], []);

        Assert.True(result.Changed);
        Assert.Equal(0, result.ExpectedReportCount);
        Assert.Equal(["r1"], result.RemovedReportIds);
        Assert.Empty(result.RetainedReportIds);
        Assert.True(result.RequiresSignatureRevision);
    }

    [Fact]
    public void Reintroduced_report_is_classified_for_a_pending_reset()
    {
        var result = transition.Evaluate(["r1"], ["r1", "r2"], ["r1", "r2"]);

        Assert.True(result.Changed);
        Assert.Equal(["r2"], result.ReintroducedPendingReportIds);
        Assert.Empty(result.NewPendingReportIds);
        Assert.Equal(["r1"], result.RetainedReportIds);
        Assert.True(result.RequiresSignatureRevision);
    }

    [Fact]
    public void Reordering_the_same_members_does_not_create_a_new_applicability_revision()
    {
        var result = transition.Evaluate(["r2", "r1"], ["r1", "r2"], ["r1", "r2"]);

        Assert.False(result.Changed);
        Assert.Equal(["r1", "r2"], result.RetainedReportIds);
        Assert.Empty(result.NewPendingReportIds);
        Assert.Empty(result.ReintroducedPendingReportIds);
        Assert.Empty(result.RemovedReportIds);
        Assert.False(result.RequiresSignatureRevision);
    }

    [Fact]
    public void Current_membership_missing_from_history_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => transition.Evaluate(["r1"], [], ["r1"]));
    }
}
