using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;

public sealed record SirdOpenDataWebsiteListCell(int Column, string Value, bool IsBlank = false);
public sealed record SirdOpenDataWebsiteListSourceRow(int RowNumber, IReadOnlyList<SirdOpenDataWebsiteListCell> Cells);
public sealed record SirdOpenDataWebsiteListSource(string OriginalPath, string DataSource, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<SirdOpenDataWebsiteListSourceRow> Rows);
public sealed record SirdOpenDataWebsiteListValidated(SirdOpenDataWebsiteListSource Source);
public sealed record SirdOpenDataWebsiteListDiagnostic(string Code, int SourceRowNumber, string Field);
public sealed record SirdOpenDataWebsiteListBusinessRow(string Year, string DataSource, string UniversityKey, string Category, string WebAddress);
public sealed record SirdOpenDataWebsiteListRuled(string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListBusinessRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics);
public sealed record SirdOpenDataWebsiteListTargetRow(int Year, string DataSource, string UniversityKey, string Category, string WebAddress);
public sealed record SirdOpenDataWebsiteListShaped(string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListTargetRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics);
public sealed record SirdOpenDataWebsiteListPlanRow(int RptSeq, string OpenDataWebsiteKey, int OpenDataWebsiteSerialKey, int Year, string DataSource, string UniversityKey, string Category, string WebAddress, string HaveData, string Active, string TrxUserKey, int TrxUserSerialKey);
public sealed record SirdOpenDataWebsiteListWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<SirdOpenDataWebsiteListPlanRow> Rows, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics);
public sealed record SirdOpenDataWebsiteListPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record SirdOpenDataWebsiteListCommitResult(SirdOpenDataWebsiteListPersistenceResult Persistence, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics);
public sealed record SirdOpenDataWebsiteListOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, SirdOpenDataWebsiteListPersistenceResult? Persistence, IReadOnlyList<SirdOpenDataWebsiteListDiagnostic> Diagnostics);
public interface ISirdOpenDataWebsiteListPersistence { SirdOpenDataWebsiteListPersistenceResult Commit(SirdOpenDataWebsiteListWritePlan plan, ImportRequest request); }
