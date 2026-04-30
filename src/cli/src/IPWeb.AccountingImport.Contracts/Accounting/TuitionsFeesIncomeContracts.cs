using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.tuitions_fees_income.validated_source")]
public sealed record TuitionsFeesIncomeValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<TuitionsFeesIncomeField, int> HeaderMap);

[DataContract("accounting.tuitions_fees_income.raw_row")]
public sealed record TuitionsFeesIncomeRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string TuitionIncome,
    string TotalIncome,
    string IncomePercent,
    bool IncomePercentMultiplyBy100);

[DataContract("accounting.tuitions_fees_income.normalized_row")]
public sealed record TuitionsFeesIncomeRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string? UniversityName,
    decimal TuitionIncome,
    decimal TotalIncome,
    decimal IncomePercent);

[DataContract("accounting.tuitions_fees_income.shaped_batch")]
public sealed record TuitionsFeesIncomeBatch(
    IReadOnlyList<TuitionsFeesIncomeRow> Rows);

[DataContract("accounting.tuitions_fees_income.write_plan")]
public sealed record TuitionsFeesIncomeWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<TuitionsFeesIncomeWritePlanRow> Rows);

[DataContract("accounting.tuitions_fees_income.write_plan_row")]
public sealed record TuitionsFeesIncomeWritePlanRow(
    int RptSeq,
    string TemporaryIncomeKey,
    int IncomeSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    decimal TuitionIncome,
    decimal TotalIncome,
    decimal IncomePercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.tuitions_fees_income.commit_input")]
public sealed record TuitionsFeesIncomeCommitInput(
    TuitionsFeesIncomeWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.tuitions_fees_income.commit_result")]
public sealed record TuitionsFeesIncomeCommitResult(
    TuitionsFeesIncomePersistenceResult Persistence,
    TuitionsFeesIncomeWritePlan WritePlan);

[DataContract("accounting.tuitions_fees_income.persistence_result")]
public sealed record TuitionsFeesIncomePersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.tuitions_fees_income.json_artifact")]
public sealed record TuitionsFeesIncomeJsonArtifact(
    string Schema,
    TuitionsFeesIncomePersistenceResult Persistence,
    TuitionsFeesIncomeWritePlan WritePlan);

[DataContract("accounting.tuitions_fees_income.import_outcome")]
public sealed record TuitionsFeesIncomeImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    TuitionsFeesIncomePersistenceResult? Persistence);

public interface ITuitionsFeesIncomePersistence
{
    TuitionsFeesIncomePersistenceResult Commit(TuitionsFeesIncomeWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.tuitions_fees_income.field")]
public enum TuitionsFeesIncomeField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    TuitionIncome,
    TotalIncome,
    IncomePercent,
}
