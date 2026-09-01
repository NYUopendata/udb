using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Evaluation;

[DataContract("evaluation.institutional_evaluation.import_request")]
public sealed record InstitutionalEvaluationImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    InstitutionalEvaluationPersistenceTarget Target = InstitutionalEvaluationPersistenceTarget.Json,
    string? OutputPath = null,
    InstitutionalEvaluationImportProfile Profile = InstitutionalEvaluationImportProfile.HedbCycle3_114H2);

[DataContract("evaluation.institutional_evaluation.import_profile")]
public enum InstitutionalEvaluationImportProfile
{
    HedbCycle3_114H2,
    TvedbCycle2_1150626,
}

[DataContract("evaluation.institutional_evaluation.persistence_target")]
public enum InstitutionalEvaluationPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("evaluation.institutional_evaluation.source_workbook")]
public sealed record InstitutionalEvaluationSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<InstitutionalEvaluationWorksheetRow> Rows);

[DataContract("evaluation.institutional_evaluation.worksheet_row")]
public sealed record InstitutionalEvaluationWorksheetRow(int RowNumber, IReadOnlyList<string> Cells);

[DataContract("evaluation.institutional_evaluation.validated_source")]
public sealed record InstitutionalEvaluationValidatedSourceWorkbook(
    InstitutionalEvaluationSourceWorkbook Source,
    IReadOnlyDictionary<InstitutionalEvaluationField, int> HeaderMap);

[DataContract("evaluation.institutional_evaluation.raw_row")]
public sealed record InstitutionalEvaluationRawRow(
    int SourceRowNumber,
    string CycleSequence,
    string CycleStart,
    string CycleEnd,
    string UniversityId,
    string UniversityName,
    string Category,
    string Value);

[DataContract("evaluation.institutional_evaluation.normalized_row")]
public sealed record InstitutionalEvaluationRow(
    int SourceRowNumber,
    int CycleSequence,
    int CycleStart,
    int CycleEnd,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string UniversityName,
    string Category,
    string Value);

[DataContract("evaluation.institutional_evaluation.shaped_batch")]
public sealed record InstitutionalEvaluationBatch(IReadOnlyList<InstitutionalEvaluationRow> Rows);

[DataContract("evaluation.institutional_evaluation.write_plan")]
public sealed record InstitutionalEvaluationWritePlan(
    string TableName,
    bool DryRun,
    IReadOnlyList<InstitutionalEvaluationWritePlanRow> Rows);

[DataContract("evaluation.institutional_evaluation.write_plan_row")]
public sealed record InstitutionalEvaluationWritePlanRow(
    int RptSeq,
    string TemporaryInstitutionalEvaluationKey,
    int Version,
    int CycleSequence,
    int CycleStart,
    int CycleEnd,
    string DataSource,
    string UniversityKey,
    string Name,
    string Category,
    string Value,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("evaluation.institutional_evaluation.commit_input")]
public sealed record InstitutionalEvaluationCommitInput(
    InstitutionalEvaluationWritePlan WritePlan,
    InstitutionalEvaluationImportRequest Request);

[DataContract("evaluation.institutional_evaluation.commit_result")]
public sealed record InstitutionalEvaluationCommitResult(
    InstitutionalEvaluationPersistenceResult Persistence,
    InstitutionalEvaluationWritePlan WritePlan);

[DataContract("evaluation.institutional_evaluation.persistence_result")]
public sealed record InstitutionalEvaluationPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("evaluation.institutional_evaluation.json_artifact")]
public sealed record InstitutionalEvaluationJsonArtifact(
    string Schema,
    InstitutionalEvaluationPersistenceResult Persistence,
    InstitutionalEvaluationWritePlan WritePlan);

[DataContract("evaluation.institutional_evaluation.import_outcome")]
public sealed record InstitutionalEvaluationImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<InstitutionalEvaluationStageTrace> StageTraces,
    IReadOnlyList<InstitutionalEvaluationValidationIssue> Issues,
    InstitutionalEvaluationPersistenceResult? Persistence);

public interface IInstitutionalEvaluationPersistence
{
    InstitutionalEvaluationPersistenceResult Commit(
        InstitutionalEvaluationWritePlan writePlan,
        InstitutionalEvaluationImportRequest request);
}

[DataContract("evaluation.institutional_evaluation.stage_trace")]
public sealed record InstitutionalEvaluationStageTrace(string Stage, int InputCount, int OutputCount);

[DataContract("evaluation.institutional_evaluation.validation_issue")]
public sealed record InstitutionalEvaluationValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("evaluation.institutional_evaluation.field")]
public enum InstitutionalEvaluationField
{
    CycleSequence,
    CycleStart,
    CycleEnd,
    UniversityId,
    UniversityName,
    Category,
    Value,
}
