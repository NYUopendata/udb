using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;

public sealed record SchoolFeesRawRow(int RowNumber, IReadOnlyList<string> Cells);
public sealed record SchoolFeesWorkbook(string FilePath, IReadOnlyList<string> Headers, IReadOnlyList<SchoolFeesRawRow> Rows, string AuditDate);
public sealed record SchoolFeesResolvedRow(int RowNumber, string RawYear, string UniversityId, string UniversityKey,
    string IscedId, string DepartmentName, string SystemKey, string SchoolFees, string MiscellaneousFees, string Remark);
public sealed record SchoolFeesSource(SchoolFeesWorkbook Workbook, IReadOnlyList<SchoolFeesResolvedRow> Rows);
public sealed record SchoolFeesValidatedSource(string FilePath, IReadOnlyList<SchoolFeesResolvedRow> Rows, string AuditDate = "");
public sealed record SchoolFeesBusinessRow(int Year, string UniversityKey, string IscedId, string DepartmentName,
    string SystemKey, string SchoolFees, string MiscellaneousFees, string Remark, string DataSource);
/// <summary>Non-blocking data-quality reminder; the row is still imported.</summary>
public sealed record SchoolFeesDiagnostic(string Code, int SourceRowNumber, string Field, string Message);
public sealed record SchoolFeesRuledBatch(IReadOnlyList<SchoolFeesBusinessRow> Rows, string AuditDate = "", IReadOnlyList<SchoolFeesDiagnostic>? Diagnostics = null);
public sealed record SchoolFeesTargetRow(string Year, string UniversityKey, string IscedId, string DepartmentName,
    string SystemKey, string SchoolFees, string MiscellaneousFees, string Remark, string DataSource);
public sealed record SchoolFeesBatch(IReadOnlyList<SchoolFeesTargetRow> Rows, string AuditDate = "", IReadOnlyList<SchoolFeesDiagnostic>? Diagnostics = null);
public sealed record SchoolFeesPlanRow(int RptSeq, string ChargesStandardsKey, int ChargesStandardsSerialKey,
    string Year, string DataSource, string UniversityKey, string IscedId, string DepartmentName, string SystemId,
    string SchoolFees, string MiscellaneousFees, string? Remark, string HaveData, string Active,
    string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record SchoolFeesWritePlan(string TableName, bool DryRun, IReadOnlyList<SchoolFeesPlanRow> Rows, IReadOnlyList<SchoolFeesDiagnostic>? Diagnostics = null);
public sealed record SchoolFeesCommitResult(SchoolFeesPersistenceResult Persistence, SchoolFeesWritePlan Plan);
public sealed record SchoolFeesPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount,
    string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record SchoolFeesOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, SchoolFeesPersistenceResult? Persistence,
    IReadOnlyList<SchoolFeesDiagnostic>? Diagnostics = null);
public interface ISchoolFeesPersistence
{
    SchoolFeesPersistenceResult Commit(SchoolFeesWritePlan plan, ImportRequest request);
}
