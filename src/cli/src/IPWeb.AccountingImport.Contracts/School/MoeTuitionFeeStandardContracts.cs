using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Contracts.School;
public sealed record MoeTuitionFeeStandardCell(int Column, string Value, bool IsBlank = false);
public sealed record MoeTuitionFeeStandardSourceRow(int RowNumber, IReadOnlyList<MoeTuitionFeeStandardCell> Cells, string UniversityKey);
public sealed record MoeTuitionFeeStandardSource(string OriginalPath, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<MoeTuitionFeeStandardSourceRow> Rows, string AuditDate);
public sealed record MoeTuitionFeeStandardValidated(MoeTuitionFeeStandardSource Source);
public sealed record MoeTuitionFeeStandardBusinessRow(int Year, string UniversityKey, IReadOnlyList<KeyValuePair<string, string>> Fees);
public sealed record MoeTuitionFeeStandardRuled(string OriginalPath, string DataSource, string AuditDate, IReadOnlyList<MoeTuitionFeeStandardBusinessRow> Rows);
public sealed record MoeTuitionFeeStandardTargetRow(int Year, string DataSource, string UniversityKey, string Classification, string Fee);
public sealed record MoeTuitionFeeStandardShaped(string OriginalPath, string AuditDate, IReadOnlyList<MoeTuitionFeeStandardTargetRow> Rows);
public sealed record MoeTuitionFeeStandardPlanRow(int RptSeq, string TuitionFeeStandardKey, int TuitionFeeStandardSerialKey, int Year, string DataSource, string UniversityKey, string Classification, string? Fee, string HaveData, string Active, string TrxDate, string TrxUserKey, int TrxUserSerialKey);
public sealed record MoeTuitionFeeStandardWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<MoeTuitionFeeStandardPlanRow> Rows);
public sealed record MoeTuitionFeeStandardPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record MoeTuitionFeeStandardCommitResult(MoeTuitionFeeStandardPersistenceResult Persistence);
public sealed record MoeTuitionFeeStandardOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, MoeTuitionFeeStandardPersistenceResult? Persistence);
public interface IMoeTuitionFeeStandardPersistence
{
    MoeTuitionFeeStandardPersistenceResult Commit(MoeTuitionFeeStandardWritePlan plan, ImportRequest request);
}
