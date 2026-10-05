using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Contracts.School;

public sealed record MoeTuitionAndMiscellaneousFeesExemptionCell(int Column, string Value, bool IsBlank = false);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionSourceRow(int RowNumber, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionCell> Cells);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionSource(string OriginalPath, string DataSource, IReadOnlyDictionary<int, string> Headers, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionSourceRow> Rows);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionValidated(MoeTuitionAndMiscellaneousFeesExemptionSource Source);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionItem(string Kind, int Count);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionBusinessRow(int SourceRowNumber, string Year, string Semester, string ReportMasterKey, string DataSource, string UniversityKey, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionItem> Items);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionRuled(string OriginalPath, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionBusinessRow> Rows);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionTargetRow(string ReportMasterKey, string DataSource, string UniversityKey, string Kind, int Count);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionShaped(string OriginalPath, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionTargetRow> Rows);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionPlanRow(int RptSeq, string FeesExemptionKey, int FeesExemptionSerialKey, string ReportMasterKey, string DataSource, string UniversityKey, string Kind, int Count, string HaveData, string Active, string TrxUserKey, int TrxUserSerialKey);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionWritePlan(bool DryRun, string OriginalPath, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionPlanRow> Rows);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionCommitResult(MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Persistence);
public sealed record MoeTuitionAndMiscellaneousFeesExemptionOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, IReadOnlyList<StageTrace> StageTraces, MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult? Persistence);
public interface IMoeTuitionAndMiscellaneousFeesExemptionPersistence
{
    MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult Commit(MoeTuitionAndMiscellaneousFeesExemptionWritePlan plan, ImportRequest request);
}
