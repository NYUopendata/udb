using IP.Verification.Contracts;

namespace IP.Verification.Application.Progress;

public enum CheckProgressState { Pending, Completed, RecheckRequired }
public enum SchoolProgressState { NoChecksRequired, NotStarted, InProgress, Completed, DataUnavailable }
public enum ProgressSignatureState { NotApplicable, AwaitingChecks, AwaitingSignature, Submitted, Unknown }
public enum ProgressReason { None, PendingChecks, AwaitingSignature, InvalidSnapshot }

// Trusted projection inputs, never request DTOs. Every row and signature must be read at one school revision.
public sealed record ReportProgressFact(string Name, string ReportId, long RequirementRevision, CheckProgressState State);
public sealed record SignatureProgressFact(string SchoolName, long ObservedRequirementRevision, long? SubmittedRequirementRevision);
public sealed record SchoolProgressFacts(string Name, long RequirementRevision, int ExpectedReportCount,
    IReadOnlyList<ReportProgressFact>? Reports, SignatureProgressFact? Signature);
public sealed record SchoolProgressResult(SchoolProgressState State, ProgressSignatureState SignatureState,
    int? TotalCount, int? CompletedCount, int? PendingCount, bool? RequiresSignature, ProgressReason Reason);

public static class SchoolProgress
{
    public static SchoolProgressResult Evaluate(SchoolProgressFacts? facts)
    {
        if (facts is null || facts.RequirementRevision <= 0 || facts.ExpectedReportCount < 0 || facts.Reports is null
            || !VerificationResourceName.TryParse(facts.Name, out var school)
            || school is null || school.School is null || school.Check is not null)
            return Unavailable();

        var reports = facts.Reports.ToArray();
        if (reports.Length != facts.ExpectedReportCount) return Unavailable();

        var names = new HashSet<string>(StringComparer.Ordinal);
        var reportIds = new HashSet<string>(StringComparer.Ordinal);
        var completed = 0;
        foreach (var report in reports)
        {
            if (report is null || report.RequirementRevision != facts.RequirementRevision
                || !Enum.IsDefined(report.State) || string.IsNullOrWhiteSpace(report.ReportId)
                || !VerificationResourceName.TryParse(report.Name, out var check)
                || check is null || check.Check is null || check.Period != school.Period || check.School != school.School
                || !names.Add(report.Name) || !reportIds.Add(report.ReportId))
                return Unavailable();
            if (report.State == CheckProgressState.Completed) completed++;
        }

        // A known empty assignment set has no signature obligation, regardless of historical attachments.
        if (reports.Length == 0)
            return new(SchoolProgressState.NoChecksRequired, ProgressSignatureState.NotApplicable,
                0, 0, 0, false, ProgressReason.None);

        var signature = facts.Signature;
        if (signature is null || signature.SchoolName != school.Name
            || signature.ObservedRequirementRevision != facts.RequirementRevision
            || signature.SubmittedRequirementRevision is <= 0
            || signature.SubmittedRequirementRevision > facts.RequirementRevision)
            return Unavailable();

        var hasCurrentSignature = signature.SubmittedRequirementRevision == facts.RequirementRevision;
        var pending = reports.Length - completed;
        if (hasCurrentSignature && pending != 0) return Unavailable();
        if (hasCurrentSignature)
            return new(SchoolProgressState.Completed, ProgressSignatureState.Submitted,
                reports.Length, completed, pending, true, ProgressReason.None);
        if (pending == 0)
            return new(SchoolProgressState.InProgress, ProgressSignatureState.AwaitingSignature,
                reports.Length, completed, pending, true, ProgressReason.AwaitingSignature);
        return new(completed == 0 ? SchoolProgressState.NotStarted : SchoolProgressState.InProgress,
            ProgressSignatureState.AwaitingChecks, reports.Length, completed, pending, true, ProgressReason.PendingChecks);
    }

    private static SchoolProgressResult Unavailable()
        => new(SchoolProgressState.DataUnavailable, ProgressSignatureState.Unknown,
            null, null, null, null, ProgressReason.InvalidSnapshot);
}
