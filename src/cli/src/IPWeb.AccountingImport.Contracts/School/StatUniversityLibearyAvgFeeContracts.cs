using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record StatUniversityLibearyAvgFeeCell(int Column, string Value, bool IsBlank = false);
public sealed record StatUniversityLibearyAvgFeeSourceRow(int RowNumber, IReadOnlyList<StatUniversityLibearyAvgFeeCell> Cells, string UniversityKey, string AuditDate);
public sealed record StatUniversityLibearyAvgFeeSource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<StatUniversityLibearyAvgFeeSourceRow> Rows);
public sealed record StatUniversityLibearyAvgFeeValidated(StatUniversityLibearyAvgFeeSource Source);
public sealed record StatUniversityLibearyAvgFeeBusinessRow(int Year, string DataSource, string UniversityKey, decimal CurrentBookFee, int CurrentStudentCount, decimal CurrentStudentAvgFee, decimal Nearly1BookFee, int Nearly1StudentCount, decimal Nearly1StudentAvgFee, decimal Nearly2BookFee, int Nearly2StudentCount, decimal Nearly2StudentAvgFee, decimal Nearly3BookFee, string AuditDate);
public sealed record StatUniversityLibearyAvgFeeTargetRow(int Year, string DataSource, string UniversityKey, decimal CurrentBookFee, int CurrentStudentCount, decimal CurrentStudentAvgFee, decimal Nearly1BookFee, int Nearly1StudentCount, decimal Nearly1StudentAvgFee, decimal Nearly2BookFee, int Nearly2StudentCount, decimal Nearly2StudentAvgFee, decimal Nearly3BookFee, string AuditDate);
public sealed record StatUniversityLibearyAvgFeeRuled(string OriginalPath, IReadOnlyList<StatUniversityLibearyAvgFeeBusinessRow> Rows);
public sealed record StatUniversityLibearyAvgFeeShaped(string OriginalPath, IReadOnlyList<StatUniversityLibearyAvgFeeTargetRow> Rows);
public sealed record StatUniversityLibearyAvgFeePlanRow(int RptSeq, string LibearyAvgFeeKey, int LibearyAvgFeeSerialKey, int Year, string DataSource, string UniversityKey, decimal CurrentBookFee, int CurrentStudentCount, decimal CurrentStudentAvgFee, decimal Nearly1BookFee, int Nearly1StudentCount, decimal Nearly1StudentAvgFee, decimal Nearly2BookFee, int Nearly2StudentCount, decimal Nearly2StudentAvgFee, decimal Nearly3BookFee, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record StatUniversityLibearyAvgFeeWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<StatUniversityLibearyAvgFeePlanRow> Rows);
public sealed record StatUniversityLibearyAvgFeePersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record StatUniversityLibearyAvgFeeCommitResult(StatUniversityLibearyAvgFeePersistenceResult Persistence);
public sealed record StatUniversityLibearyAvgFeeOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, StatUniversityLibearyAvgFeePersistenceResult? Persistence);
public interface IStatUniversityLibearyAvgFeePersistence
{
    StatUniversityLibearyAvgFeePersistenceResult Commit(StatUniversityLibearyAvgFeeWritePlan plan, ImportRequest request);
}
