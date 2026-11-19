namespace IP.Verification.Domain;

public sealed record DesiredReport(string ReportId, string DataRevision);
public enum ApplicabilityDecision { Changed, Unchanged, IncompleteScope, InvalidRequest, DataRevisionConflict, RevisionExhausted, NotOpen, Closed }
public sealed record ApplicabilityResult(ApplicabilityDecision Decision, SchoolApplicabilityDelta? Delta = null, bool InvalidateSignature = false);

public sealed record SchoolApplicabilityDelta(
    IReadOnlyList<string> RetainedReportIds,
    IReadOnlyList<string> NewPendingReportIds,
    IReadOnlyList<string> ReintroducedPendingReportIds,
    IReadOnlyList<string> RemovedReportIds)
{
    public bool Changed => NewPendingReportIds.Count != 0 || ReintroducedPendingReportIds.Count != 0
        || RemovedReportIds.Count != 0;

    public bool RequiresSignatureRevision => Changed;

    public int ExpectedReportCount => RetainedReportIds.Count + NewPendingReportIds.Count
        + ReintroducedPendingReportIds.Count;
}

public sealed class ReportMembership
{
    public SchoolApplicabilityDelta Evaluate(IReadOnlyCollection<string> currentReportIds,
        IReadOnlyCollection<string> historicalReportIds, IReadOnlyCollection<string> desiredReportIds)
    {
        var current = Set(currentReportIds);
        var historical = Set(historicalReportIds);
        var desired = Set(desiredReportIds);
        if (!current.IsSubsetOf(historical)) throw new ArgumentException("Current membership missing from history.");
        return new(Sorted(current.Intersect(desired)), Sorted(desired.Except(historical)),
            Sorted(desired.Except(current).Intersect(historical)), Sorted(current.Except(desired)));
    }
    private HashSet<string> Set(IReadOnlyCollection<string> values)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (var value in values)
            if (string.IsNullOrWhiteSpace(value) || !result.Add(value)) throw new ArgumentException("Membership must be unique and nonempty.");
        return result;
    }
    private IReadOnlyList<string> Sorted(IEnumerable<string> values) => Array.AsReadOnly(values.Order(StringComparer.Ordinal).ToArray());
}
