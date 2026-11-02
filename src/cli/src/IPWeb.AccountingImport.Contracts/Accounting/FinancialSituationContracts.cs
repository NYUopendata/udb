using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.financial_situation.validated_source")]
public sealed record FinancialSituationValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<FinancialSituationField, int> HeaderMap,
    FinancialSituationSourceProfile SourceProfile);

[DataContract("accounting.financial_situation.raw_row")]
public sealed record FinancialSituationRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string AuditRange,
    string? NoneCount,
    string? ImproveCount,
    string? ReviseCount,
    string? RecoverCount,
    string? InquiryCount,
    string? OtherCount,
    string? TraceFactor,
    string? Result,
    string? Comment);

[DataContract("accounting.financial_situation.business_row")]
public sealed record FinancialSituationBusinessRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string AuditRange,
    int? NoneCount,
    int? ImproveCount,
    int? ReviseCount,
    int? RecoverCount,
    int? InquiryCount,
    int? OtherCount,
    bool HasTrace,
    string? TraceFactor,
    string? Result,
    string? Comment);

[DataContract("accounting.financial_situation.normalized_row")]
public sealed record FinancialSituationRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string AuditRange,
    string Situation,
    string? Factor,
    int Count,
    string? Result,
    string? Comment);

[DataContract("accounting.financial_situation.shaped_batch")]
public sealed record FinancialSituationBatch(
    IReadOnlyList<FinancialSituationRow> Rows);

[DataContract("accounting.financial_situation.write_plan")]
public sealed record FinancialSituationWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<FinancialSituationWritePlanRow> Rows);

[DataContract("accounting.financial_situation.write_plan_row")]
public sealed record FinancialSituationWritePlanRow(
    int RptSeq,
    string TemporaryFinancialSituationKey,
    int FinancialSituationSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string AuditRange,
    string Situation,
    string? Factor,
    int Count,
    string? Result,
    string? Comment,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.financial_situation.commit_input")]
public sealed record FinancialSituationCommitInput(
    FinancialSituationWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.financial_situation.commit_result")]
public sealed record FinancialSituationCommitResult(
    FinancialSituationPersistenceResult Persistence,
    FinancialSituationWritePlan WritePlan);

[DataContract("accounting.financial_situation.existing_record")]
public sealed record FinancialSituationExistingRecord(
    string FinancialSituationKey,
    int SerialKey,
    int RptSeq,
    int Year,
    string DataSource,
    string UniversityKey,
    string AuditRange,
    string Situation,
    string? Factor,
    int Count,
    string? Result,
    string? Comment,
    string HaveData,
    string Active,
    string TrxDate,
    string TrxUserKey,
    int TrxUserSerialKey);

[DataContract("accounting.financial_situation.persistence_result")]
public sealed record FinancialSituationPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects,
    int InsertedRowCount = 0,
    int UpdatedRowCount = 0);

[DataContract("accounting.financial_situation.json_artifact")]
public sealed record FinancialSituationJsonArtifact(
    string Schema,
    FinancialSituationPersistenceResult Persistence,
    FinancialSituationWritePlan WritePlan);

[DataContract("accounting.financial_situation.import_outcome")]
public sealed record FinancialSituationImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    FinancialSituationPersistenceResult? Persistence);

public interface IFinancialSituationPersistence
{
    FinancialSituationPersistenceResult Commit(FinancialSituationWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.financial_situation.field")]
public enum FinancialSituationField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    AuditRange,
    NoneCount,
    ImproveCount,
    ReviseCount,
    RecoverCount,
    InquiryCount,
    OtherCount,
    TraceFactor,
    Result,
    Comment,
    TrackingDetail,
    TrackingTotalCount,
}

[DataContract("accounting.financial_situation.source_profile")]
public enum FinancialSituationSourceProfile
{
    PublicFinancialSituation,
    PrivateCpaAudit,
}
