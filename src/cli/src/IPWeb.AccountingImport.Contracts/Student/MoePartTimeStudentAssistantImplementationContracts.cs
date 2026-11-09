using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.moe_part_time_student_assistant_implementation.import_request")]
public sealed record MoePartTimeStudentAssistantImplementationImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    MoePartTimeStudentAssistantImplementationPersistenceTarget Target = MoePartTimeStudentAssistantImplementationPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceProfile = null,
    string? DataSource = null,
    string? SourceManifestPath = null);

[DataContract("student.moe_part_time_student_assistant_implementation.persistence_target")]
public enum MoePartTimeStudentAssistantImplementationPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.moe_part_time_student_assistant_implementation.source_workbook")]
public sealed record MoePartTimeStudentAssistantImplementationSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationWorksheetRow> Rows,
    string SourceShape,
    string? SourceProfile = null,
    string? DataSource = null);

[DataContract("student.moe_part_time_student_assistant_implementation.worksheet_row")]
public sealed record MoePartTimeStudentAssistantImplementationWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.moe_part_time_student_assistant_implementation.validated_source")]
public sealed record MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook(
    MoePartTimeStudentAssistantImplementationSourceWorkbook Source,
    IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> HeaderMap);

[DataContract("student.moe_part_time_student_assistant_implementation.raw_row")]
public sealed record MoePartTimeStudentAssistantImplementationRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string WorkStudyPureAssistanceCount,
    string WorkStudyPureAssistanceAmount,
    string WorkStudyPureAssistanceHour,
    string WorkStudyLaborEmploymentCount,
    string WorkStudyLaborEmploymentAmount,
    string WorkStudyLaborEmploymentHour,
    string WorkStudyServiceObligationCount,
    string WorkStudyServiceObligationAmount,
    string WorkStudyServiceObligationHour,
    string LivingPureAssistanceCount,
    string LivingPureAssistanceAmount,
    string LivingPureAssistanceHour,
    string LivingServiceObligationCount,
    string LivingServiceObligationAmount,
    string LivingServiceObligationHour);

[DataContract("student.moe_part_time_student_assistant_implementation.long_raw_row")]
public sealed record MoePartTimeStudentAssistantImplementationLongRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string Category,
    string Type,
    string Count,
    string Amount,
    string Hour);

[DataContract("student.moe_part_time_student_assistant_implementation.ruled_row")]
public sealed record MoePartTimeStudentAssistantImplementationRuledRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationDetail> Details);

[DataContract("student.moe_part_time_student_assistant_implementation.detail")]
public sealed record MoePartTimeStudentAssistantImplementationDetail(
    string Category,
    string Type,
    MoePartTimeStudentAssistantImplementationMetrics Metrics);

[DataContract("student.moe_part_time_student_assistant_implementation.metrics")]
public sealed record MoePartTimeStudentAssistantImplementationMetrics(int Count, decimal NT, decimal Hour);

[DataContract("student.moe_part_time_student_assistant_implementation.normalized_row")]
public sealed record MoePartTimeStudentAssistantImplementationRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string Category,
    string Type,
    int Count,
    decimal NT,
    decimal Hour);

[DataContract("student.moe_part_time_student_assistant_implementation.batch")]
public sealed record MoePartTimeStudentAssistantImplementationBatch(
    IReadOnlyList<MoePartTimeStudentAssistantImplementationRow> Rows,
    string UniversityResolutionMode);

[DataContract("student.moe_part_time_student_assistant_implementation.write_plan")]
public sealed record MoePartTimeStudentAssistantImplementationWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationWritePlanRow> Rows);

[DataContract("student.moe_part_time_student_assistant_implementation.write_plan_row")]
public sealed record MoePartTimeStudentAssistantImplementationWritePlanRow(
    int RptSeq,
    string TemporaryAssistantImplementationKey,
    int AssistantImplementationSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string Category,
    string Type,
    int Count,
    decimal NT,
    decimal Hour,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.moe_part_time_student_assistant_implementation.commit_input")]
public sealed record MoePartTimeStudentAssistantImplementationCommitInput(
    MoePartTimeStudentAssistantImplementationWritePlan WritePlan,
    MoePartTimeStudentAssistantImplementationImportRequest Request);

[DataContract("student.moe_part_time_student_assistant_implementation.commit_result")]
public sealed record MoePartTimeStudentAssistantImplementationCommitResult(
    MoePartTimeStudentAssistantImplementationPersistenceResult Persistence,
    MoePartTimeStudentAssistantImplementationWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant_implementation.persistence_result")]
public sealed record MoePartTimeStudentAssistantImplementationPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.moe_part_time_student_assistant_implementation.json_artifact")]
public sealed record MoePartTimeStudentAssistantImplementationJsonArtifact(
    string Schema,
    MoePartTimeStudentAssistantImplementationPersistenceResult Persistence,
    MoePartTimeStudentAssistantImplementationWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant_implementation.import_outcome")]
public sealed record MoePartTimeStudentAssistantImplementationImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationStageTrace> StageTraces,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationValidationIssue> Issues,
    MoePartTimeStudentAssistantImplementationPersistenceResult? Persistence);

public interface IMoePartTimeStudentAssistantImplementationPersistence
{
    MoePartTimeStudentAssistantImplementationPersistenceResult Commit(
        MoePartTimeStudentAssistantImplementationWritePlan writePlan,
        MoePartTimeStudentAssistantImplementationImportRequest request);
}

[DataContract("student.moe_part_time_student_assistant_implementation.stage_trace")]
public sealed record MoePartTimeStudentAssistantImplementationStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.moe_part_time_student_assistant_implementation.validation_issue")]
public sealed record MoePartTimeStudentAssistantImplementationValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.moe_part_time_student_assistant_implementation.field")]
public enum MoePartTimeStudentAssistantImplementationField
{
    Year,
    UniversityId,
    Category,
    Type,
    Count,
    Amount,
    Hour,
    WorkStudyPureAssistanceCount,
    WorkStudyPureAssistanceAmount,
    WorkStudyPureAssistanceHour,
    WorkStudyLaborEmploymentCount,
    WorkStudyLaborEmploymentAmount,
    WorkStudyLaborEmploymentHour,
    WorkStudyServiceObligationCount,
    WorkStudyServiceObligationAmount,
    WorkStudyServiceObligationHour,
    LivingPureAssistanceCount,
    LivingPureAssistanceAmount,
    LivingPureAssistanceHour,
    LivingServiceObligationCount,
    LivingServiceObligationAmount,
    LivingServiceObligationHour,
}
