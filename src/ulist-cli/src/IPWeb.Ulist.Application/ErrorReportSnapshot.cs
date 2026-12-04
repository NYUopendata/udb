namespace IPWeb.Ulist.Application;

public sealed record ErrorReportRequest(ImportScope Scope, string Source);
public sealed record ErrorReportSchool(string Key, string Provider, string SourceId, string Code, string Name, string Type);
public sealed record ErrorReportDataRow(string Provider, string SchoolKey, string ReportId, IReadOnlyList<string?> Values);
public sealed record ErrorReportSource(string SourceRowId, string Provider, string SourceId, string SourceSheet,
    int SourceRow, string StandardSheet, int? StandardRow, string Disposition);
public sealed record ErrorReportUrlReview(string SourceRowId, string Provider, string Active);
public sealed record ErrorReportSnapshot(ErrorReportRequest Request, string InputFingerprint, string ArchiveHash,
    IReadOnlyList<string> Providers, IReadOnlyList<ErrorReportSchool> Schools,
    IReadOnlyList<ErrorReportSource> Sources, IReadOnlyList<CandidateIssue> Issues,
    IReadOnlyList<ErrorReportDataRow> Rows, ImportUrlInspection? UrlInspection, string ContentHash)
{
    public IReadOnlyList<ErrorReportUrlReview> UrlReviews { get; init; } = [];
}
public interface IErrorReportQueryService
{
    Task<ErrorReportSnapshot> ReadAsync(ErrorReportRequest request, CancellationToken cancellationToken = default);
}
