using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;
public sealed record GraduateCreditStructureCell(int Column, string Value, bool IsBlank = false);
public sealed record GraduateCreditStructureSourceRow(int RowNumber, int AreaOrdinal, IReadOnlyList<GraduateCreditStructureCell> Cells, string UniversityKey, IReadOnlyDictionary<int,string> SystemKeys, IReadOnlyDictionary<int,string> AuditDates);
public sealed record GraduateCreditStructureSource(string OriginalPath, IReadOnlyDictionary<int,string> Headers, IReadOnlyList<GraduateCreditStructureSourceRow> Rows, int AreaAllocationCount);
public sealed record GraduateCreditStructureValidated(GraduateCreditStructureSource Source);
public sealed record GraduateCreditStructureSubject(string Class, string SubjectType, decimal Credits, string AuditDate);
public sealed record GraduateCreditStructureBusinessRow(string? Year, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string DepartmentId, string DepartmentName, string? SystemId, int AreaOrdinal, IReadOnlyList<GraduateCreditStructureSubject> Subjects);
/// <summary>Non-blocking data-quality reminder; the row is still imported.</summary>
public sealed record GraduateCreditStructureDiagnostic(string Code, int SourceRowNumber, string Field, string Message);
public sealed record GraduateCreditStructureRuled(string OriginalPath, int AreaAllocationCount, IReadOnlyList<GraduateCreditStructureBusinessRow> Rows, IReadOnlyList<GraduateCreditStructureDiagnostic>? Diagnostics = null);
public sealed record GraduateCreditStructureTargetRow(string? Year, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string DepartmentId, string DepartmentName, string? SystemId, string Class, string SubjectType, decimal Credits, string AuditDate, int AreaOrdinal);
public sealed record GraduateCreditStructureShaped(string OriginalPath, int AreaAllocationCount, IReadOnlyList<GraduateCreditStructureTargetRow> Rows, IReadOnlyList<GraduateCreditStructureDiagnostic>? Diagnostics = null);
public sealed record GraduateCreditStructurePlanRow(int RptSeq, string CreditStructureKey, int CreditStructureSerialKey, string? Year, string DataSource, string UniversityKey, string? CollageName, string? IscedId, string DepartmentId, string DepartmentName, string? SystemId, string Class, string SubjectType, decimal Credits, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey, string AreaId, int AreaOrdinal);
public sealed record GraduateCreditStructureWritePlan(bool DryRun, string OriginalPath, int AreaAllocationCount, IReadOnlyList<GraduateCreditStructurePlanRow> Rows, IReadOnlyList<GraduateCreditStructureDiagnostic>? Diagnostics = null);
public sealed record GraduateCreditStructurePersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record GraduateCreditStructureCommitResult(GraduateCreditStructurePersistenceResult Persistence, IReadOnlyList<GraduateCreditStructureDiagnostic>? Diagnostics = null);
public sealed record GraduateCreditStructureOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, GraduateCreditStructurePersistenceResult? Persistence, IReadOnlyList<GraduateCreditStructureDiagnostic>? Diagnostics = null);
public interface IGraduateCreditStructurePersistence { GraduateCreditStructurePersistenceResult Commit(GraduateCreditStructureWritePlan plan, ImportRequest request); }
