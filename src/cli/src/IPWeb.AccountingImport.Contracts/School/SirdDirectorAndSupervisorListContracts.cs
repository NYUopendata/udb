using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;

public sealed record SirdDirectorAndSupervisorListCell(int Column, string Value, bool IsBlank = false);
public sealed record SirdDirectorAndSupervisorListSourceRow(int RowNumber, IReadOnlyList<SirdDirectorAndSupervisorListCell> Cells);
public sealed record SirdDirectorAndSupervisorListSource(string OriginalPath, string DataSource, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<SirdDirectorAndSupervisorListSourceRow> Rows)
{
    public bool HasVerifiedStandardProvenance { get; init; }
}
public sealed record SirdDirectorAndSupervisorListValidated(SirdDirectorAndSupervisorListSource Source);
public sealed record SirdDirectorAndSupervisorListDiagnostic(string Code, int SourceRowNumber, string Field);
public sealed record SirdDirectorAndSupervisorListBusinessRow(string Year, string DataSource, string UniversityKey, string CorporateName, string Status, string Gender, string? Name, string Period, string BeginDate, string EndDate);
public sealed record SirdDirectorAndSupervisorListRuled(string OriginalPath, IReadOnlyList<SirdDirectorAndSupervisorListBusinessRow> Rows, IReadOnlyList<SirdDirectorAndSupervisorListDiagnostic> Diagnostics);
public sealed record SirdDirectorAndSupervisorListTargetRow(string Year, string DataSource, string UniversityKey, string CorporateName, string Status, string Gender, string? Name, string Period, string BeginDate, string EndDate);
public sealed record SirdDirectorAndSupervisorListShaped(string OriginalPath, IReadOnlyList<SirdDirectorAndSupervisorListTargetRow> Rows, IReadOnlyList<SirdDirectorAndSupervisorListDiagnostic> Diagnostics);
public sealed record SirdDirectorAndSupervisorListPlanRow(int RptSeq, string DirectorAndSupervisorKey, int DirectorAndSupervisorSerialKey, string Year, string DataSource, string UniversityKey, string CorporateName, string Status, string Gender, string? Name, string Period, string BeginDate, string EndDate, string HaveData, string Active, string TrxUserKey, int TrxUserSerialKey);
public sealed record SirdDirectorAndSupervisorListWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<SirdDirectorAndSupervisorListPlanRow> Rows, IReadOnlyList<SirdDirectorAndSupervisorListDiagnostic> Diagnostics);
public sealed record SirdDirectorAndSupervisorListPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record SirdDirectorAndSupervisorListCommitResult(SirdDirectorAndSupervisorListPersistenceResult Persistence, IReadOnlyList<SirdDirectorAndSupervisorListDiagnostic> Diagnostics);
public sealed record SirdDirectorAndSupervisorListOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, SirdDirectorAndSupervisorListPersistenceResult? Persistence, IReadOnlyList<SirdDirectorAndSupervisorListDiagnostic> Diagnostics);
public interface ISirdDirectorAndSupervisorListPersistence { SirdDirectorAndSupervisorListPersistenceResult Commit(SirdDirectorAndSupervisorListWritePlan plan, ImportRequest request); }
