using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class SchoolProgressTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const long Revision = 11;

    [Theory]
    [InlineData(0, null, SchoolProgressState.NotStarted, ProgressSignatureState.AwaitingChecks, ProgressReason.PendingChecks)]
    [InlineData(4, null, SchoolProgressState.InProgress, ProgressSignatureState.AwaitingChecks, ProgressReason.PendingChecks)]
    [InlineData(10, null, SchoolProgressState.InProgress, ProgressSignatureState.AwaitingSignature, ProgressReason.AwaitingSignature)]
    [InlineData(10, 11L, SchoolProgressState.Completed, ProgressSignatureState.Submitted, ProgressReason.None)]
    [InlineData(10, 10L, SchoolProgressState.InProgress, ProgressSignatureState.AwaitingSignature, ProgressReason.AwaitingSignature)]
    public void Four_school_acceptance_matrix_and_expired_signature(int completed, long? submitted,
        SchoolProgressState state, ProgressSignatureState signature, ProgressReason reason)
    {
        var result = SchoolProgress.Evaluate(Facts(10, completed, submitted));
        Assert.Equal(new SchoolProgressResult(state, signature, 10, completed, 10 - completed, true, reason), result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(10L)]
    public void Known_zero_applicability_requires_neither_color_nor_signature(long? historicalSubmission)
    {
        var result = SchoolProgress.Evaluate(Facts(0, 0, historicalSubmission));
        Assert.Equal(new SchoolProgressResult(SchoolProgressState.NoChecksRequired, ProgressSignatureState.NotApplicable,
            0, 0, 0, false, ProgressReason.None), result);
    }

    [Fact]
    public void Known_empty_set_does_not_require_signature_lookup()
        => Assert.Equal(SchoolProgressState.NoChecksRequired,
            SchoolProgress.Evaluate(Facts(0, 0) with { Signature = null }).State);

    [Fact]
    public void School_denominator_includes_reports_outside_personal_list()
    {
        var facts = Facts(10, 9);
        Assert.Equal(3, facts.Reports!.Take(3).Count(x => x.State == CheckProgressState.Completed));
        Assert.Equal(new SchoolProgressResult(SchoolProgressState.InProgress, ProgressSignatureState.AwaitingChecks,
            10, 9, 1, true, ProgressReason.PendingChecks), SchoolProgress.Evaluate(facts));
        AssertUnavailable(facts with { Reports = facts.Reports!.Take(3).ToArray() });
    }

    [Fact]
    public void Recheck_and_withdrawn_items_reduce_effective_completion_without_changing_denominator()
    {
        var facts = Facts(10, 10, 10);
        var reports = facts.Reports!.ToArray();
        reports[0] = reports[0] with { State = CheckProgressState.RecheckRequired };
        reports[1] = reports[1] with { State = CheckProgressState.Pending };
        Assert.Equal(new SchoolProgressResult(SchoolProgressState.InProgress, ProgressSignatureState.AwaitingChecks,
            10, 8, 2, true, ProgressReason.PendingChecks), SchoolProgress.Evaluate(facts with { Reports = reports }));
    }

    [Fact]
    public void All_items_requiring_recheck_are_zero_progress_even_if_previously_submitted()
    {
        var facts = Facts(10, 10, 10);
        var reports = facts.Reports!.Select(x => x with { State = CheckProgressState.RecheckRequired }).ToArray();
        var result = SchoolProgress.Evaluate(facts with { Reports = reports });
        Assert.Equal(SchoolProgressState.NotStarted, result.State);
        Assert.Equal(0, result.CompletedCount);
        Assert.Equal(10, result.PendingCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Current_signature_with_incomplete_checks_is_inconsistent(int completed)
        => AssertUnavailable(Facts(10, completed, Revision));

    [Theory]
    [InlineData("verificationPeriods/p115")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/r1")]
    [InlineData("")]
    public void Rejects_non_school_scope(string name) => AssertUnavailable(Facts(10, 10) with { Name = name });

    [Theory]
    [InlineData("verificationPeriods/p114/schoolVerifications/s01/reportChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s02/reportChecks/r1")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/r1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01")]
    public void Rejects_cross_period_school_stage_or_non_check_row(string name)
    {
        var facts = Facts(1, 1);
        AssertUnavailable(facts with { Reports = [facts.Reports![0] with { Name = name }] });
    }

    [Fact]
    public void Duplicate_check_and_duplicate_report_cannot_inflate_completion()
    {
        var facts = Facts(2, 2);
        AssertUnavailable(facts with { Reports = [facts.Reports![0], facts.Reports[0]] });
        AssertUnavailable(facts with { Reports = [facts.Reports[0], facts.Reports[1] with { ReportId = facts.Reports[0].ReportId }] });
    }

    [Fact]
    public void Missing_unknown_and_partial_snapshots_never_become_zero_or_green()
    {
        AssertUnavailable(null);
        AssertUnavailable(Facts(0, 0) with { Reports = null });
        AssertUnavailable(Facts(1, 1) with { Signature = null });
        AssertUnavailable(Facts(1, 1) with { Reports = [] });
        AssertUnavailable(Facts(1, 1) with { ExpectedReportCount = 0 });
        AssertUnavailable(Facts(1, 1) with { ExpectedReportCount = -1 });
        AssertUnavailable(Facts(0, 0) with { RequirementRevision = 0 });
        var facts = Facts(1, 1);
        AssertUnavailable(facts with { Reports = [null!] });
        AssertUnavailable(facts with { Reports = [facts.Reports![0] with { State = (CheckProgressState)99 }] });
        AssertUnavailable(facts with { Reports = [facts.Reports[0] with { ReportId = " " }] });
    }

    [Fact]
    public void Mixed_revision_or_signature_scope_never_becomes_green()
    {
        var facts = Facts(1, 1, Revision);
        AssertUnavailable(facts with { Reports = [facts.Reports![0] with { RequirementRevision = Revision - 1 }] });
        AssertUnavailable(facts with { Signature = facts.Signature! with { ObservedRequirementRevision = Revision - 1 } });
        AssertUnavailable(facts with { Signature = facts.Signature! with { SchoolName = School.Replace("s01", "s02") } });
        AssertUnavailable(facts with { Signature = facts.Signature! with { SubmittedRequirementRevision = Revision + 1 } });
        AssertUnavailable(facts with { Signature = facts.Signature! with { SubmittedRequirementRevision = 0 } });
    }

    [Fact]
    public void Projection_is_repeatable_and_does_not_mutate_input()
    {
        var facts = Facts(10, 4);
        var before = facts.Reports!.ToArray();
        Assert.Equal(SchoolProgress.Evaluate(facts), SchoolProgress.Evaluate(facts));
        Assert.Equal(before, facts.Reports);
    }

    private static SchoolProgressFacts Facts(int total, int completed, long? submitted = null)
        => new(School, Revision, total, Enumerable.Range(1, total).Select(i => new ReportProgressFact(
            $"{School}/reportChecks/r{i}", $"report-{i}", Revision,
            i <= completed ? CheckProgressState.Completed : CheckProgressState.Pending)).ToArray(),
            new SignatureProgressFact(School, Revision, submitted));

    private static void AssertUnavailable(SchoolProgressFacts? facts)
        => Assert.Equal(new SchoolProgressResult(SchoolProgressState.DataUnavailable, ProgressSignatureState.Unknown,
            null, null, null, null, ProgressReason.InvalidSnapshot), SchoolProgress.Evaluate(facts));
}
