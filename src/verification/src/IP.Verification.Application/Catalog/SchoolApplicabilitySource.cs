using IP.Verification.Contracts;

namespace IP.Verification.Application.Catalog;

// Complete, server-owned snapshot for one school's requested target set.
public sealed record SchoolApplicabilityReportSource(string ReportConfigName, string ReportConfigETag,
    string ReportId, string DataRevision);
public sealed record SchoolApplicabilitySourceSnapshot(string SchoolName, string SourceRevision,
    DateTimeOffset ObservedAt, IReadOnlyList<SchoolApplicabilityReportSource> Reports);
public interface ISchoolApplicabilitySource
{
    Task<SchoolApplicabilitySourceSnapshot?> ReadAsync(string schoolName,
        IReadOnlyList<string> desiredReportConfigs, CancellationToken cancellationToken);
}
public sealed class SchoolApplicabilitySourceUnavailableException : Exception
{
    public SchoolApplicabilitySourceUnavailableException() : base("School applicability source is unavailable.") { }
}
public sealed class UnconfiguredSchoolApplicabilitySource : ISchoolApplicabilitySource
{
    public Task<SchoolApplicabilitySourceSnapshot?> ReadAsync(string schoolName,
        IReadOnlyList<string> desiredReportConfigs, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        throw new SchoolApplicabilitySourceUnavailableException();
    }
}
public static class SchoolApplicabilitySourceValidation
{
    public static SchoolApplicabilitySourceSnapshot? CopyValidated(SchoolApplicabilitySourceSnapshot? source,
        string schoolName, IReadOnlyList<string> desiredReportConfigs)
    {
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null
            || school.Check is not null || source is null || source.SchoolName != schoolName
            || string.IsNullOrWhiteSpace(source.SourceRevision) || source.Reports is null
            || source.Reports.Count != desiredReportConfigs.Count) return null;
        var desired = new HashSet<string>(desiredReportConfigs, StringComparer.Ordinal);
        var reports = new HashSet<string>(StringComparer.Ordinal);
        var bindings = new List<SchoolApplicabilityReportSource>();
        foreach (var item in source.Reports)
        {
            if (item is null || !desired.Remove(item.ReportConfigName)
                || !ReportConfigName.TryParse(item.ReportConfigName, out var config)
                || config!.Period != school.Period || string.IsNullOrWhiteSpace(item.ReportConfigETag)
                || !ReportConfigName.TryParse("verificationPeriods/" + school.Period + "/reportConfigs/" + item.ReportId, out _)
                || !reports.Add(item.ReportId) || string.IsNullOrWhiteSpace(item.DataRevision)) return null;
            bindings.Add(item);
        }
        if (desired.Count != 0) return null;
        return source with { Reports = Array.AsReadOnly(bindings.OrderBy(x => x.ReportConfigName, StringComparer.Ordinal).ToArray()),
            ObservedAt = source.ObservedAt.ToUniversalTime() };
    }
}
