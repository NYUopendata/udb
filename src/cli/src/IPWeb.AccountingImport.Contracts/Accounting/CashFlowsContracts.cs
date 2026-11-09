using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Accounting;

[DataContract("accounting.cash_flows.import_request")]
public sealed record ImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    string? SourceManifestPath,
    ReportPersistenceTarget Target = ReportPersistenceTarget.Json,
    string? OutputPath = null);

[DataContract("accounting.report_persistence.target")]
public enum ReportPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("accounting.cash_flows.source_workbook")]
public sealed record SourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<WorksheetRow> Rows,
    string? SourceManifestPath);

[DataContract("accounting.cash_flows.worksheet_row")]
public sealed record WorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourcePath { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSheet { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalSourceSha256 { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? OriginalSourceRowNumber { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? OriginalSourceCells { get; init; }
}


[DataContract("accounting.cash_flows.validated_source")]
public sealed record ValidatedSourceWorkbook(
    SourceWorkbook Source,
    IReadOnlyDictionary<CashFlowsField, int> HeaderMap);

[DataContract("accounting.cash_flows.raw_row")]
public sealed record CashFlowsRawRow(
    int SourceRowNumber,
    string Year,
    string? EstablishmentType,
    string? SchoolCategory,
    string UniversityId,
    string? UniversityName,
    string AvailableFunds,
    string Business,
    string Investment,
    string Financing,
    string RemittanceSpread,
    string Total);

[DataContract("accounting.cash_flows.normalized_row")]
public sealed record CashFlowsRow(
    int SourceRowNumber,
    int Year,
    string YearType,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string? UniversityName,
    decimal AvailableFunds,
    decimal Business,
    decimal Investment,
    decimal Financing,
    decimal RemittanceSpread,
    decimal Total);

[DataContract("accounting.cash_flows.shaped_batch")]
public sealed record CashFlowsBatch(
    IReadOnlyList<CashFlowsRow> Rows);

[DataContract("accounting.cash_flows.write_plan")]
public sealed record CashFlowsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<CashFlowsWritePlanRow> Rows);

[DataContract("accounting.cash_flows.write_plan_row")]
public sealed record CashFlowsWritePlanRow(
    int RptSeq,
    string TemporaryCashFlowsKey,
    int CashFlowsSerialKey,
    int Year,
    string YearType,
    string DataSource,
    string UniversityKey,
    decimal AvailableFunds,
    decimal Business,
    decimal Investment,
    decimal Financing,
    decimal RemittanceSpread,
    decimal Total,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("accounting.cash_flows.commit_input")]
public sealed record CashFlowsCommitInput(
    CashFlowsWritePlan WritePlan,
    ImportRequest Request);

[DataContract("accounting.cash_flows.commit_result")]
public sealed record CommitResult(
    CashFlowsPersistenceResult Persistence,
    CashFlowsWritePlan WritePlan);

[DataContract("accounting.cash_flows.persistence_result")]
public sealed record CashFlowsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("accounting.cash_flows.json_artifact")]
public sealed record CashFlowsJsonArtifact(
    string Schema,
    CashFlowsPersistenceResult Persistence,
    CashFlowsWritePlan WritePlan);

[DataContract("accounting.cash_flows.import_outcome")]
public sealed record ImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues,
    CashFlowsPersistenceResult? Persistence);

public interface ICashFlowsPersistence
{
    CashFlowsPersistenceResult Commit(CashFlowsWritePlan writePlan, ImportRequest request);
}

[DataContract("accounting.cash_flows.stage_trace")]
public sealed record StageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("accounting.cash_flows.validation_issue")]
public sealed record ValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("accounting.cash_flows.field")]
public enum CashFlowsField
{
    Year,
    EstablishmentType,
    SchoolCategory,
    UniversityId,
    UniversityName,
    AvailableFunds,
    Business,
    Investment,
    Financing,
    RemittanceSpread,
    Total,
}
