using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.web_address.validated_source")]
public sealed record WebAddressValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<WebAddressField, int> HeaderMap);

[DataContract("accounting.web_address.raw_row")]
public sealed record WebAddressRawRow(
    int SourceRowNumber,
    string? Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string WebAddress);

[DataContract("accounting.web_address.normalized_row")]
public sealed record WebAddressRow(
    int SourceRowNumber,
    int? Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string? UniversityName,
    string WebAddress);

[DataContract("accounting.web_address.shaped_batch")]
public sealed record WebAddressBatch(IReadOnlyList<WebAddressRow> Rows);

[DataContract("accounting.web_address.write_plan")]
public sealed record WebAddressWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<WebAddressWritePlanRow> Rows);

[DataContract("accounting.web_address.write_plan_row")]
public sealed record WebAddressWritePlanRow(
    int RptSeq,
    string TemporaryWebAddressKey,
    int WebAddressSerialKey,
    int? Year,
    string DataSource,
    string UniversityKey,
    string WebAddress,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.web_address.commit_input")]
public sealed record WebAddressCommitInput(
    WebAddressWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.web_address.commit_result")]
public sealed record WebAddressCommitResult(
    WebAddressPersistenceResult Persistence,
    WebAddressWritePlan WritePlan);

[DataContract("accounting.web_address.persistence_result")]
public sealed record WebAddressPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.web_address.json_artifact")]
public sealed record WebAddressJsonArtifact(
    string Schema,
    WebAddressPersistenceResult Persistence,
    WebAddressWritePlan WritePlan);

[DataContract("accounting.web_address.import_outcome")]
public sealed record WebAddressImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    WebAddressPersistenceResult? Persistence);

public interface IWebAddressPersistence
{
    WebAddressPersistenceResult Commit(WebAddressWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.web_address.field")]
public enum WebAddressField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    WebAddress,
}
