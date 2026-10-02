using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.private_all_incomes.validated_source")]
public sealed record PrivateAllIncomesValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<PrivateAllIncomesField, int> HeaderMap);

[DataContract("accounting.private_all_incomes.raw_row")]
public sealed record PrivateAllIncomesRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string TuitionAmount,
    string TuitionPercent,
    string IndustryAmount,
    string IndustryPercent,
    string GrantsAmount,
    string GrantsPercent,
    string ReceivedAmount,
    string ReceivedPercent,
    string InterestAmount,
    string InterestPercent,
    string InvestAmount,
    string InvestPercent,
    string OtherAmount,
    string OtherPercent,
    string TotalAmount,
    string TotalPercent);

[DataContract("accounting.private_all_incomes.expanded_row")]
public sealed record PrivateAllIncomesRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string IncomesType,
    decimal Nt,
    decimal IncomesPercent);

[DataContract("accounting.private_all_incomes.business_row")]
public sealed record PrivateAllIncomesBusinessRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    decimal TuitionAmount,
    decimal TuitionPercent,
    decimal IndustryAmount,
    decimal IndustryPercent,
    decimal GrantsAmount,
    decimal GrantsPercent,
    decimal ReceivedAmount,
    decimal ReceivedPercent,
    decimal InterestAmount,
    decimal InterestPercent,
    decimal InvestAmount,
    decimal InvestPercent,
    decimal OtherAmount,
    decimal OtherPercent,
    decimal TotalAmount,
    decimal TotalPercent);


[DataContract("accounting.private_all_incomes.shaped_batch")]
public sealed record PrivateAllIncomesBatch(IReadOnlyList<PrivateAllIncomesRow> Rows);

[DataContract("accounting.private_all_incomes.write_plan")]
public sealed record PrivateAllIncomesWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<PrivateAllIncomesWritePlanRow> Rows);

[DataContract("accounting.private_all_incomes.write_plan_row")]
public sealed record PrivateAllIncomesWritePlanRow(
    int RptSeq,
    string TemporaryPrivateAllIncomesKey,
    int PrivateAllIncomesSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    string IncomesType,
    decimal Nt,
    decimal IncomesPercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.private_all_incomes.commit_input")]
public sealed record PrivateAllIncomesCommitInput(
    PrivateAllIncomesWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.private_all_incomes.commit_result")]
public sealed record PrivateAllIncomesCommitResult(
    PrivateAllIncomesPersistenceResult Persistence,
    PrivateAllIncomesWritePlan WritePlan);

[DataContract("accounting.private_all_incomes.persistence_result")]
public sealed record PrivateAllIncomesPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.private_all_incomes.json_artifact")]
public sealed record PrivateAllIncomesJsonArtifact(
    string Schema,
    PrivateAllIncomesPersistenceResult Persistence,
    PrivateAllIncomesWritePlan WritePlan);

[DataContract("accounting.private_all_incomes.import_outcome")]
public sealed record PrivateAllIncomesImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    PrivateAllIncomesPersistenceResult? Persistence);

public interface IPrivateAllIncomesPersistence
{
    PrivateAllIncomesPersistenceResult Commit(PrivateAllIncomesWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.private_all_incomes.field")]
public enum PrivateAllIncomesField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    TuitionAmount,
    TuitionPercent,
    IndustryAmount,
    IndustryPercent,
    GrantsAmount,
    GrantsPercent,
    ReceivedAmount,
    ReceivedPercent,
    InterestAmount,
    InterestPercent,
    InvestAmount,
    InvestPercent,
    OtherAmount,
    OtherPercent,
    TotalAmount,
    TotalPercent,
}
