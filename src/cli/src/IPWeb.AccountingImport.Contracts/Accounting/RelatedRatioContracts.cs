using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.related_ratio.validated_source")]
public sealed record RelatedRatioValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<RelatedRatioField, int> HeaderMap);

[DataContract("accounting.related_ratio.raw_row")]
public sealed record RelatedRatioRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? FundName,
    string TotalIncomePercent,
    string DebtsPercent,
    string QuickPercent,
    string CashFlowPercent,
    bool TotalIncomeMultiplyBy100,
    bool DebtsMultiplyBy100,
    bool QuickMultiplyBy100,
    bool CashFlowMultiplyBy100);

[DataContract("accounting.related_ratio.expanded_row")]
public sealed record RelatedRatioRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string RatioType,
    decimal AccountingPercent);

[DataContract("accounting.related_ratio.business_row")]
public sealed record RelatedRatioBusinessRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    decimal TotalIncomePercent,
    decimal DebtsPercent,
    decimal QuickPercent,
    decimal CashFlowPercent);

[DataContract("accounting.related_ratio.shaped_batch")]
public sealed record RelatedRatioBatch(IReadOnlyList<RelatedRatioRow> Rows);

[DataContract("accounting.related_ratio.write_plan")]
public sealed record RelatedRatioWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<RelatedRatioWritePlanRow> Rows);

[DataContract("accounting.related_ratio.write_plan_row")]
public sealed record RelatedRatioWritePlanRow(
    int RptSeq,
    string TemporaryRelatedRatioKey,
    int RelatedRatioSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string RatioType,
    decimal AccountingPercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.related_ratio.commit_input")]
public sealed record RelatedRatioCommitInput(
    RelatedRatioWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.related_ratio.commit_result")]
public sealed record RelatedRatioCommitResult(
    RelatedRatioPersistenceResult Persistence,
    RelatedRatioWritePlan WritePlan);

[DataContract("accounting.related_ratio.persistence_result")]
public sealed record RelatedRatioPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.related_ratio.json_artifact")]
public sealed record RelatedRatioJsonArtifact(
    string Schema,
    RelatedRatioPersistenceResult Persistence,
    RelatedRatioWritePlan WritePlan);

[DataContract("accounting.related_ratio.import_outcome")]
public sealed record RelatedRatioImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    RelatedRatioPersistenceResult? Persistence);

public interface IRelatedRatioPersistence
{
    RelatedRatioPersistenceResult Commit(RelatedRatioWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.related_ratio.field")]
public enum RelatedRatioField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    FundName,
    TotalIncomePercent,
    DebtsPercent,
    QuickPercent,
    CashFlowPercent,
}
