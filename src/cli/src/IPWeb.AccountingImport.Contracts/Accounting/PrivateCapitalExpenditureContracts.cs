using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.private_capital_expenditure.validated_source")]
public sealed record PrivateCapitalExpenditureValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<PrivateCapitalExpenditureField, int> HeaderMap);

[DataContract("accounting.private_capital_expenditure.raw_row")]
public sealed record PrivateCapitalExpenditureRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string EquipmentAmount,
    string LibearyAmount,
    string IntangibleAmount,
    string LandAmount,
    string BuildingAmount,
    string OtherAmount,
    string TotalAmount);

[DataContract("accounting.private_capital_expenditure.business_row")]
public sealed record PrivateCapitalExpenditureBusinessRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    decimal EquipmentAmount,
    decimal LibearyAmount,
    decimal IntangibleAmount,
    decimal LandAmount,
    decimal BuildingAmount,
    decimal OtherAmount,
    decimal TotalAmount);

[DataContract("accounting.private_capital_expenditure.expanded_row")]
public sealed record PrivateCapitalExpenditureRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CapitalExpenditureType,
    decimal Nt);

[DataContract("accounting.private_capital_expenditure.shaped_batch")]
public sealed record PrivateCapitalExpenditureBatch(IReadOnlyList<PrivateCapitalExpenditureRow> Rows);

[DataContract("accounting.private_capital_expenditure.write_plan")]
public sealed record PrivateCapitalExpenditureWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<PrivateCapitalExpenditureWritePlanRow> Rows);

[DataContract("accounting.private_capital_expenditure.write_plan_row")]
public sealed record PrivateCapitalExpenditureWritePlanRow(
    int RptSeq,
    string TemporaryCapitalExpenditureKey,
    int CapitalExpenditureSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    string CapitalExpenditureType,
    decimal Nt,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.private_capital_expenditure.commit_input")]
public sealed record PrivateCapitalExpenditureCommitInput(
    PrivateCapitalExpenditureWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.private_capital_expenditure.commit_result")]
public sealed record PrivateCapitalExpenditureCommitResult(
    PrivateCapitalExpenditurePersistenceResult Persistence,
    PrivateCapitalExpenditureWritePlan WritePlan);

[DataContract("accounting.private_capital_expenditure.persistence_result")]
public sealed record PrivateCapitalExpenditurePersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.private_capital_expenditure.json_artifact")]
public sealed record PrivateCapitalExpenditureJsonArtifact(
    string Schema,
    PrivateCapitalExpenditurePersistenceResult Persistence,
    PrivateCapitalExpenditureWritePlan WritePlan);

[DataContract("accounting.private_capital_expenditure.import_outcome")]
public sealed record PrivateCapitalExpenditureImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    PrivateCapitalExpenditurePersistenceResult? Persistence);

public interface IPrivateCapitalExpenditurePersistence
{
    PrivateCapitalExpenditurePersistenceResult Commit(PrivateCapitalExpenditureWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.private_capital_expenditure.field")]
public enum PrivateCapitalExpenditureField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    EquipmentAmount,
    LibearyAmount,
    IntangibleAmount,
    LandAmount,
    BuildingAmount,
    OtherAmount,
    TotalAmount,
}
