using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.moe_part_time_student_assistant.import_request")]
public sealed record MoePartTimeStudentAssistantImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    MoePartTimeStudentAssistantPersistenceTarget Target = MoePartTimeStudentAssistantPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceProfile = null,
    string? DataSource = null,
    string? SourceManifestPath = null);

[DataContract("student.moe_part_time_student_assistant.persistence_target")]
public enum MoePartTimeStudentAssistantPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.moe_part_time_student_assistant.source_workbook")]
public sealed record MoePartTimeStudentAssistantSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<MoePartTimeStudentAssistantWorksheetRow> Rows,
    string SourceShape)
{
    public string? SourceProfile { get; init; }
    public string? DataSource { get; init; }
    public string? OriginalPath { get; init; }
    public string? OriginalSheet { get; init; }
    public IReadOnlyList<IReadOnlyList<string>> OriginalHeaderRows { get; init; } = [];
    public IReadOnlyList<MoePartTimeStudentAssistantSourceRowEvidence> OriginalRows { get; init; } = [];
}

[DataContract("student.moe_part_time_student_assistant.worksheet_row")]
public sealed record MoePartTimeStudentAssistantWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells)
{
    public int? SourceColumnNumber { get; init; }
    public int? NormalizedRowNumber { get; init; }
    public IReadOnlyList<string> OriginalValues { get; init; } = [];
}

[DataContract("student.moe_part_time_student_assistant.validated_source")]
public sealed record MoePartTimeStudentAssistantValidatedSourceWorkbook(
    MoePartTimeStudentAssistantSourceWorkbook Source,
    IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> HeaderMap);

[DataContract("student.moe_part_time_student_assistant.raw_row")]
public sealed record MoePartTimeStudentAssistantRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string AwardCount,
    string LaborCount);

[DataContract("student.moe_part_time_student_assistant.ruled_row")]
public sealed record MoePartTimeStudentAssistantRuledRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    int AwardCount,
    int LaborCount);

[DataContract("student.moe_part_time_student_assistant.normalized_row")]
public sealed record MoePartTimeStudentAssistantRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string AssistantType,
    int Count);

[DataContract("student.moe_part_time_student_assistant.batch")]
public sealed record MoePartTimeStudentAssistantBatch(
    IReadOnlyList<MoePartTimeStudentAssistantRow> Rows,
    string UniversityResolutionMode);

[DataContract("student.moe_part_time_student_assistant.write_plan")]
public sealed record MoePartTimeStudentAssistantWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<MoePartTimeStudentAssistantWritePlanRow> Rows)
{
    public IReadOnlyList<NumericZeroWarning> Warnings { get; init; } = [];
    public IReadOnlyList<MoePartTimeStudentAssistantGroupSource> GroupSources { get; init; } = [];
}

[DataContract("student.moe_part_time_student_assistant.write_plan_row")]
public sealed record MoePartTimeStudentAssistantWritePlanRow(
    int RptSeq,
    string TemporaryStudentAssistantKey,
    int StudentAssistantSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string AssistantType,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.moe_part_time_student_assistant.commit_input")]
public sealed record MoePartTimeStudentAssistantCommitInput(
    MoePartTimeStudentAssistantWritePlan WritePlan,
    MoePartTimeStudentAssistantImportRequest Request);

[DataContract("student.moe_part_time_student_assistant.commit_result")]
public sealed record MoePartTimeStudentAssistantCommitResult(
    MoePartTimeStudentAssistantPersistenceResult Persistence,
    MoePartTimeStudentAssistantWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant.persistence_result")]
public sealed record MoePartTimeStudentAssistantPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.moe_part_time_student_assistant.json_artifact")]
public sealed record MoePartTimeStudentAssistantJsonArtifact(
    string Schema,
    MoePartTimeStudentAssistantPersistenceResult Persistence,
    MoePartTimeStudentAssistantWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant.import_outcome")]
public sealed record MoePartTimeStudentAssistantImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantStageTrace> StageTraces,
    IReadOnlyList<MoePartTimeStudentAssistantValidationIssue> Issues,
    MoePartTimeStudentAssistantPersistenceResult? Persistence)
{
    public IReadOnlyList<NumericZeroWarning> Warnings { get; init; } = [];
    public string? ErrorRowsPath { get; init; }
    public int ErrorRowCount { get; init; }
    public int OriginalSourceRowCount { get; init; }
}

public interface IMoePartTimeStudentAssistantPersistence
{
    MoePartTimeStudentAssistantPersistenceResult Commit(
        MoePartTimeStudentAssistantWritePlan writePlan,
        MoePartTimeStudentAssistantImportRequest request);
}

[DataContract("student.moe_part_time_student_assistant.stage_trace")]
public sealed record MoePartTimeStudentAssistantStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.moe_part_time_student_assistant.validation_issue")]
public sealed record MoePartTimeStudentAssistantValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.moe_part_time_student_assistant.field")]
public enum MoePartTimeStudentAssistantField
{
    Year,
    UniversityId,
    AwardCount,
    LaborCount,
}

public sealed record MoePartTimeStudentAssistantGroupSource(int Year, string UniversityId, IReadOnlyList<int> SourceRows);

public sealed record MoePartTimeStudentAssistantSourceRowEvidence(int SourceRowNumber, IReadOnlyList<string> OriginalValues);
