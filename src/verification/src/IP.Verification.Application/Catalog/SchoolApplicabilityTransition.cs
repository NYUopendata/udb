using IP.Verification.Contracts;

namespace IP.Verification.Application.Catalog;

// Pure transition over server-resolved report IDs. The transaction owns history, checks and evidence.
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

public sealed class SchoolApplicabilityTransition
{
    public SchoolApplicabilityDelta Evaluate(IReadOnlyCollection<string> currentReportIds,
        IReadOnlyCollection<string> historicalReportIds, IReadOnlyCollection<string> desiredReportIds)
    {
        var current = ValidSet(currentReportIds, nameof(currentReportIds));
        var historical = ValidSet(historicalReportIds, nameof(historicalReportIds));
        var desired = ValidSet(desiredReportIds, nameof(desiredReportIds));
        if (!current.IsSubsetOf(historical))
            throw new ArgumentException("Current report membership is missing from history.", nameof(historicalReportIds));

        return new(
            Sorted(current.Intersect(desired)),
            Sorted(desired.Except(historical)),
            Sorted(desired.Except(current).Intersect(historical)),
            Sorted(current.Except(desired)));
    }

    private static HashSet<string> ValidSet(IReadOnlyCollection<string> source, string parameter)
    {
        ArgumentNullException.ThrowIfNull(source);
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in source)
            if (!ReportConfigName.TryParse("verificationPeriods/validation/reportConfigs/" + id, out _)
                || !result.Add(id))
                throw new ArgumentException("Report IDs must be canonical and unique.", parameter);
        return result;
    }

    private static IReadOnlyList<string> Sorted(IEnumerable<string> values)
        => Array.AsReadOnly(values.Order(StringComparer.Ordinal).ToArray());
}
