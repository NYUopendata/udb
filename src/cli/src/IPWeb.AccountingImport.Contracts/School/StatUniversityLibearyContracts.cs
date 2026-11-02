using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record StatUniversityLibearyCell(int Column, string Value, bool IsBlank = false);
public sealed record StatUniversityLibearySourceRow(int RowNumber, IReadOnlyList<StatUniversityLibearyCell> Cells, string UniversityKey, IReadOnlyDictionary<int, string> AuditDates);
public sealed record StatUniversityLibearySource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<StatUniversityLibearySourceRow> Rows);
public sealed record StatUniversityLibearyValidated(StatUniversityLibearySource Source);
public sealed record StatUniversityLibearyItem(string Midea, int Count, string AuditDate);
public sealed record StatUniversityLibearyBusinessRow(int Year, string DataSource, string UniversityKey, IReadOnlyList<StatUniversityLibearyItem> Items);
public sealed record StatUniversityLibearyRuled(string OriginalPath, IReadOnlyList<StatUniversityLibearyBusinessRow> Rows);
public sealed record StatUniversityLibearyTargetRow(int Year, string DataSource, string UniversityKey, string Midea, int Count, string AuditDate);
public sealed record StatUniversityLibearyShaped(string OriginalPath, IReadOnlyList<StatUniversityLibearyTargetRow> Rows);
public sealed record StatUniversityLibearyPlanRow(int RptSeq, string UniversityLibearyKey, int UniversityLibearySerialKey, int Year, string DataSource, string UniversityKey, string Midea, int Count, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record StatUniversityLibearyWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<StatUniversityLibearyPlanRow> Rows);
public sealed record StatUniversityLibearyPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record StatUniversityLibearyCommitResult(StatUniversityLibearyPersistenceResult Persistence);
public sealed record StatUniversityLibearyOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, StatUniversityLibearyPersistenceResult? Persistence);
public interface IStatUniversityLibearyPersistence
{
    StatUniversityLibearyPersistenceResult Commit(StatUniversityLibearyWritePlan plan, ImportRequest request);
}
