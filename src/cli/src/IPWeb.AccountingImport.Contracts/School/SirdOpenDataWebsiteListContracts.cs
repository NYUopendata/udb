using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;

public sealed record SirdOpenDataWebsiteListCell(int Column, string Value, bool IsBlank = false);
public sealed record SirdOpenDataWebsiteListSourceRow(int RowNumber, IReadOnlyList<SirdOpenDataWebsiteListCell> Cells);
public sealed record SirdOpenDataWebsiteListSource(string OriginalPath, string DataSource, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<SirdOpenDataWebsiteListSourceRow> Rows, IReadOnlyList<string>? OriginalReportHeaders = null, IReadOnlyList<SirdOpenDataWebsiteListOriginalReportRow>? OriginalReportRows = null);
public sealed record SirdOpenDataWebsiteListOriginalReportRow(int RowNumber, IReadOnlyList<string> Values);
public sealed record SirdOpenDataWebsiteListValidated(SirdOpenDataWebsiteListSource Source);
public sealed record SirdOpenDataWebsiteListDiagnostic(string Code, int SourceRowNumber, string Field);
public sealed record SirdOpenDataWebsiteListBusinessRow(string Year, string DataSource, string UniversityKey, string Category, string WebAddress);
public sealed record SirdOpenDataWebsiteListRuled(string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListBusinessRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics, SirdOpenDataWebsiteListReportContext? ReportContext = null);
public sealed record SirdOpenDataWebsiteListTargetRow(int Year, string DataSource, string UniversityKey, string Category, string WebAddress);
public sealed record SirdOpenDataWebsiteListShaped(string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListTargetRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics, SirdOpenDataWebsiteListReportContext? ReportContext = null);
public sealed record SirdOpenDataWebsiteListPlanRow(int RptSeq, string OpenDataWebsiteKey, int OpenDataWebsiteSerialKey, int Year, string DataSource, string UniversityKey, string Category, string WebAddress, string HaveData, string Active, string TrxUserKey, int TrxUserSerialKey);
public sealed record SirdOpenDataWebsiteListWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListPlanRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics, SirdOpenDataWebsiteListReportContext? ReportContext = null);
public sealed record SirdOpenDataWebsiteListPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record SirdOpenDataWebsiteListCommitResult(SirdOpenDataWebsiteListPersistenceResult Persistence, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics, SirdOpenDataWebsiteListReportContext? ReportContext = null);
public sealed record SirdOpenDataWebsiteListOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, SirdOpenDataWebsiteListPersistenceResult? Persistence, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics, SirdOpenDataWebsiteListReportResult? Report = null);
public interface ISirdOpenDataWebsiteListPersistence { SirdOpenDataWebsiteListPersistenceResult Commit(SirdOpenDataWebsiteListWritePlan plan, ImportRequest request); }

public sealed record SirdOpenDataWebsiteListReportOptions(string? ReportOutput = null, bool SkipUrlChecks = false, int TimeoutMilliseconds = 15000, int MaxConcurrency = 10, int RetryCount = 1);
public sealed record SirdOpenDataWebsiteListUrlRequest(int SourceRowNumber, string Year, string SchoolId, string SchoolName, string Field, string Category, string RawUrl);
public sealed record SirdOpenDataWebsiteListUrlCheck(SirdOpenDataWebsiteListUrlRequest Request, string RequestUrl, string Result, int? HttpStatus, string Reason, string? FinalUrl, DateTimeOffset CheckedAtUtc, long DurationMilliseconds, bool IsProblem);
public sealed record SirdOpenDataWebsiteListReportContext(SirdOpenDataWebsiteListSource Source, IReadOnlyList<SirdOpenDataWebsiteListUrlCheck> Checks);
public sealed record SirdOpenDataWebsiteListReportResult(bool Success, string? ArtifactPath, int ProblemRowCount, int UrlCount, string? Error);
public interface ISirdOpenDataWebsiteListUrlChecker { IReadOnlyList<SirdOpenDataWebsiteListUrlCheck> Check(IReadOnlyList<SirdOpenDataWebsiteListUrlRequest> requests, SirdOpenDataWebsiteListReportOptions options); }
public interface ISirdOpenDataWebsiteListReportExporter { SirdOpenDataWebsiteListReportResult Export(SirdOpenDataWebsiteListReportContext report, ImportRequest request, SirdOpenDataWebsiteListReportOptions options); }
