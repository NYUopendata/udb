using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.balance_of_payments.validated_source")]
public sealed record BalanceOfPaymentsValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<BalanceOfPaymentsField, int> HeaderMap);

[DataContract("accounting.balance_of_payments.raw_row")]
public sealed record BalanceOfPaymentsRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string Income,
    string Expenditure,
    string SurplusOrDeficit,
    string AccumulatedProfitAndLoss);

[DataContract("accounting.balance_of_payments.normalized_row")]
public sealed record BalanceOfPaymentsRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    decimal Income,
    decimal Expenditure,
    decimal SurplusOrDeficit,
    decimal AccumulatedProfitAndLoss);

[DataContract("accounting.balance_of_payments.shaped_batch")]
public sealed record BalanceOfPaymentsBatch(IReadOnlyList<BalanceOfPaymentsRow> Rows);

[DataContract("accounting.balance_of_payments.write_plan")]
public sealed record BalanceOfPaymentsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<BalanceOfPaymentsWritePlanRow> Rows);

[DataContract("accounting.balance_of_payments.write_plan_row")]
public sealed record BalanceOfPaymentsWritePlanRow(
    int RptSeq,
    string TemporaryBalancePaymentsKey,
    int BalancePaymentsSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    decimal Income,
    decimal Expenditure,
    decimal SurplusOrDeficit,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    decimal AccumulatedProfitAndLoss);

[DataContract("accounting.balance_of_payments.commit_input")]
public sealed record BalanceOfPaymentsCommitInput(
    BalanceOfPaymentsWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.balance_of_payments.commit_result")]
public sealed record BalanceOfPaymentsCommitResult(
    BalanceOfPaymentsPersistenceResult Persistence,
    BalanceOfPaymentsWritePlan WritePlan);

[DataContract("accounting.balance_of_payments.persistence_result")]
public sealed record BalanceOfPaymentsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.balance_of_payments.json_artifact")]
public sealed record BalanceOfPaymentsJsonArtifact(
    string Schema,
    BalanceOfPaymentsPersistenceResult Persistence,
    BalanceOfPaymentsWritePlan WritePlan);

[DataContract("accounting.balance_of_payments.import_outcome")]
public sealed record BalanceOfPaymentsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    BalanceOfPaymentsPersistenceResult? Persistence);

public interface IBalanceOfPaymentsPersistence
{
    BalanceOfPaymentsPersistenceResult Commit(BalanceOfPaymentsWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.balance_of_payments.field")]
public enum BalanceOfPaymentsField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    Income,
    Expenditure,
    SurplusOrDeficit,
    AccumulatedProfitAndLoss,
}
