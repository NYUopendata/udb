using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record StatUniversityAreaOfLandCell(int Column, string Value, bool IsBlank = false);
public sealed record StatUniversityAreaOfLandSourceRow(int RowNumber, IReadOnlyList<StatUniversityAreaOfLandCell> Cells, string UniversityKey, string CountyId, IReadOnlyDictionary<int, string> AuditDates);
public sealed record StatUniversityAreaOfLandSource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<StatUniversityAreaOfLandSourceRow> Rows);
public sealed record StatUniversityAreaOfLandValidated(StatUniversityAreaOfLandSource Source);
public sealed record StatUniversityAreaOfLandItem(string ArchitectureType, int Area, string AuditDate);
public sealed record StatUniversityAreaOfLandBusinessRow(int Year, string DataSource, string UniversityKey, string CountyId, IReadOnlyList<StatUniversityAreaOfLandItem> Items);
public sealed record StatUniversityAreaOfLandRuled(string OriginalPath, IReadOnlyList<StatUniversityAreaOfLandBusinessRow> Rows);
public sealed record StatUniversityAreaOfLandTargetRow(int Year, string DataSource, string UniversityKey, string CountyId, string ArchitectureType, int Area, string AuditDate);
public sealed record StatUniversityAreaOfLandShaped(string OriginalPath, IReadOnlyList<StatUniversityAreaOfLandTargetRow> Rows);
public sealed record StatUniversityAreaOfLandPlanRow(int RptSeq, string LandKey, int LandSerialKey, int Year, string DataSource, string UniversityKey, string CountyId, string ArchitectureType, int Area, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record StatUniversityAreaOfLandWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<StatUniversityAreaOfLandPlanRow> Rows);
public sealed record StatUniversityAreaOfLandPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record StatUniversityAreaOfLandCommitResult(StatUniversityAreaOfLandPersistenceResult Persistence);
public sealed record StatUniversityAreaOfLandOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, StatUniversityAreaOfLandPersistenceResult? Persistence);
public interface IStatUniversityAreaOfLandPersistence
{
    StatUniversityAreaOfLandPersistenceResult Commit(StatUniversityAreaOfLandWritePlan plan, ImportRequest request);
}
