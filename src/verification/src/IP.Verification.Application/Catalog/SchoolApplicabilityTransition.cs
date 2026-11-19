using IP.Verification.Domain;
using IP.Verification.Contracts;

namespace IP.Verification.Application.Catalog;

public sealed class SchoolApplicabilityTransition
{
    public SchoolApplicabilityDelta Evaluate(IReadOnlyCollection<string> currentReportIds,
        IReadOnlyCollection<string> historicalReportIds, IReadOnlyCollection<string> desiredReportIds)
    {
        var current = ValidSet(currentReportIds, nameof(currentReportIds));
        var historical = ValidSet(historicalReportIds, nameof(historicalReportIds));
        var desired = ValidSet(desiredReportIds, nameof(desiredReportIds));
        return new ReportMembership().Evaluate(current, historical, desired);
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

}
