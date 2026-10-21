using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.private_current_expenditure.validated_source")]
public sealed record PrivateCurrentExpenditureValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<PrivateCurrentExpenditureField, int> HeaderMap);

[DataContract("accounting.private_current_expenditure.raw_row")]
public sealed record PrivateCurrentExpenditureRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string PersonnelAmount,
    string PersonnelPercent,
    string AgencyAmount,
    string AgencyPercent,
    string DepreciationAmount,
    string DepreciationPercent,
    string ScholarshipAmount,
    string ScholarshipPercent,
    string SubsidizeAmount,
    string SubsidizePercent,
    string MaintenanceAmount,
    string MaintenancePercent,
    string InterestExpenseAmount,
    string InterestExpensePercent,
    string InvestmentLossAmount,
    string InvestmentLossPercent,
    string OtherAmount,
    string OtherPercent,
    string TotalAmount,
    string TotalPercent);

[DataContract("accounting.private_current_expenditure.business_row")]
public sealed record PrivateCurrentExpenditureBusinessRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    decimal PersonnelAmount,
    decimal PersonnelPercent,
    decimal AgencyAmount,
    decimal AgencyPercent,
    decimal DepreciationAmount,
    decimal DepreciationPercent,
    decimal ScholarshipAmount,
    decimal ScholarshipPercent,
    decimal SubsidizeAmount,
    decimal SubsidizePercent,
    decimal MaintenanceAmount,
    decimal MaintenancePercent,
    decimal InterestExpenseAmount,
    decimal InterestExpensePercent,
    decimal InvestmentLossAmount,
    decimal InvestmentLossPercent,
    decimal OtherAmount,
    decimal OtherPercent,
    decimal TotalAmount,
    decimal TotalPercent);

[DataContract("accounting.private_current_expenditure.expanded_row")]
public sealed record PrivateCurrentExpenditureRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CurrentExpenditureType,
    decimal Nt,
    decimal ExpenditurePercent);

[DataContract("accounting.private_current_expenditure.shaped_batch")]
public sealed record PrivateCurrentExpenditureBatch(IReadOnlyList<PrivateCurrentExpenditureRow> Rows);

[DataContract("accounting.private_current_expenditure.write_plan")]
public sealed record PrivateCurrentExpenditureWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<PrivateCurrentExpenditureWritePlanRow> Rows);

[DataContract("accounting.private_current_expenditure.write_plan_row")]
public sealed record PrivateCurrentExpenditureWritePlanRow(
    int RptSeq,
    string TemporaryCurrentExpenditureKey,
    int CurrentExpenditureSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    string CurrentExpenditureType,
    decimal Nt,
    decimal ExpenditurePercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.private_current_expenditure.commit_input")]
public sealed record PrivateCurrentExpenditureCommitInput(
    PrivateCurrentExpenditureWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.private_current_expenditure.commit_result")]
public sealed record PrivateCurrentExpenditureCommitResult(
    PrivateCurrentExpenditurePersistenceResult Persistence,
    PrivateCurrentExpenditureWritePlan WritePlan);

[DataContract("accounting.private_current_expenditure.persistence_result")]
public sealed record PrivateCurrentExpenditurePersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.private_current_expenditure.json_artifact")]
public sealed record PrivateCurrentExpenditureJsonArtifact(
    string Schema,
    PrivateCurrentExpenditurePersistenceResult Persistence,
    PrivateCurrentExpenditureWritePlan WritePlan);

[DataContract("accounting.private_current_expenditure.import_outcome")]
public sealed record PrivateCurrentExpenditureImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    PrivateCurrentExpenditurePersistenceResult? Persistence);

public interface IPrivateCurrentExpenditurePersistence
{
    PrivateCurrentExpenditurePersistenceResult Commit(PrivateCurrentExpenditureWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.private_current_expenditure.field")]
public enum PrivateCurrentExpenditureField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    PersonnelAmount,
    PersonnelPercent,
    AgencyAmount,
    AgencyPercent,
    DepreciationAmount,
    DepreciationPercent,
    ScholarshipAmount,
    ScholarshipPercent,
    SubsidizeAmount,
    SubsidizePercent,
    MaintenanceAmount,
    MaintenancePercent,
    InterestExpenseAmount,
    InterestExpensePercent,
    InvestmentLossAmount,
    InvestmentLossPercent,
    OtherAmount,
    OtherPercent,
    TotalAmount,
    TotalPercent,
}
