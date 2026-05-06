using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.balance_sheet.validated_source")]
public sealed record BalanceSheetValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<BalanceSheetField, int> HeaderMap);

[DataContract("accounting.balance_sheet.raw_row")]
public sealed record BalanceSheetRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string Liabilities,
    string Assets,
    string BalancePercent,
    bool BalancePercentMultiplyBy100);

[DataContract("accounting.balance_sheet.normalized_row")]
public sealed record BalanceSheetRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string? UniversityName,
    decimal Liabilities,
    decimal Assets,
    decimal BalancePercent);

[DataContract("accounting.balance_sheet.shaped_batch")]
public sealed record BalanceSheetBatch(IReadOnlyList<BalanceSheetRow> Rows);

[DataContract("accounting.balance_sheet.write_plan")]
public sealed record BalanceSheetWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<BalanceSheetWritePlanRow> Rows);

[DataContract("accounting.balance_sheet.write_plan_row")]
public sealed record BalanceSheetWritePlanRow(
    int RptSeq,
    string TemporaryBalanceSheetKey,
    int BalanceSheetSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    decimal Liabilities,
    decimal Assets,
    decimal BalancePercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.balance_sheet.commit_input")]
public sealed record BalanceSheetCommitInput(
    BalanceSheetWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.balance_sheet.commit_result")]
public sealed record BalanceSheetCommitResult(
    BalanceSheetPersistenceResult Persistence,
    BalanceSheetWritePlan WritePlan);

[DataContract("accounting.balance_sheet.persistence_result")]
public sealed record BalanceSheetPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.balance_sheet.json_artifact")]
public sealed record BalanceSheetJsonArtifact(
    string Schema,
    BalanceSheetPersistenceResult Persistence,
    BalanceSheetWritePlan WritePlan);

[DataContract("accounting.balance_sheet.import_outcome")]
public sealed record BalanceSheetImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    BalanceSheetPersistenceResult? Persistence);

public interface IBalanceSheetPersistence
{
    BalanceSheetPersistenceResult Commit(BalanceSheetWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.balance_sheet.field")]
public enum BalanceSheetField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    Liabilities,
    Assets,
    BalancePercent,
}
