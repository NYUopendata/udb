using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record CompulsoryCourseCreditsCell(int Column, string Value, bool IsBlank = false);
public sealed record CompulsoryCourseCreditsSourceRow(int RowNumber, IReadOnlyList<CompulsoryCourseCreditsCell> Cells, string UniversityKey, IReadOnlyDictionary<int, string> SystemKeys, string ReportMasterKey, string AuditDate);
public sealed record CompulsoryCourseCreditsSource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<CompulsoryCourseCreditsSourceRow> Rows);
public sealed record CompulsoryCourseCreditsValidated(CompulsoryCourseCreditsSource Source);
public sealed record CompulsoryCourseCreditsBusinessRow(string ReportMasterKey, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string? DepartmentId, string DepartmentName, string? SystemId, decimal CompulsoryCredits, decimal ElectiveCredits, string AuditDate);
public sealed record CompulsoryCourseCreditsRuled(string OriginalPath, IReadOnlyList<CompulsoryCourseCreditsBusinessRow> Rows);
public sealed record CompulsoryCourseCreditsTargetRow(string ReportMasterKey, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string? DepartmentId, string DepartmentName, string? SystemId, decimal CompulsoryCredits, decimal ElectiveCredits, string AuditDate);
public sealed record CompulsoryCourseCreditsShaped(string OriginalPath, IReadOnlyList<CompulsoryCourseCreditsTargetRow> Rows);
public sealed record CompulsoryCourseCreditsPlanRow(int RptSeq, string CourseCreditsKey, int CourseCreditsSerialKey, string ReportMasterKey, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string? DepartmentId, string DepartmentName, string? SystemId, decimal CompulsoryCredits, decimal ElectiveCredits, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record CompulsoryCourseCreditsWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<CompulsoryCourseCreditsPlanRow> Rows);
public sealed record CompulsoryCourseCreditsPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record CompulsoryCourseCreditsCommitResult(CompulsoryCourseCreditsPersistenceResult Persistence);
public sealed record CompulsoryCourseCreditsOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, CompulsoryCourseCreditsPersistenceResult? Persistence);
public interface ICompulsoryCourseCreditsPersistence
{
    CompulsoryCourseCreditsPersistenceResult Commit(CompulsoryCourseCreditsWritePlan plan, ImportRequest request);
}
