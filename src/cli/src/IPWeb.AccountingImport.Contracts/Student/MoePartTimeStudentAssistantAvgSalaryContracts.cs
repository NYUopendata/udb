using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.moe_part_time_student_assistant_avg_salary.import_request")]
public sealed record MoePartTimeStudentAssistantAvgSalaryImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    MoePartTimeStudentAssistantAvgSalaryPersistenceTarget Target = MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.moe_part_time_student_assistant_avg_salary.persistence_target")]
public enum MoePartTimeStudentAssistantAvgSalaryPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.moe_part_time_student_assistant_avg_salary.source_workbook")]
public sealed record MoePartTimeStudentAssistantAvgSalarySourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.moe_part_time_student_assistant_avg_salary.worksheet_row")]
public sealed record MoePartTimeStudentAssistantAvgSalaryWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.moe_part_time_student_assistant_avg_salary.validated_source")]
public sealed record MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook(
    MoePartTimeStudentAssistantAvgSalarySourceWorkbook Source,
    IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> HeaderMap);

[DataContract("student.moe_part_time_student_assistant_avg_salary.raw_row")]
public sealed record MoePartTimeStudentAssistantAvgSalaryRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string WorkingMonth,
    string AwardBelow3000Count,
    string Award3001To6000Count,
    string Award6001To9000Count,
    string Award9001ToHalfBaseCount,
    string AwardHalfBaseToBaseCount,
    string AwardBaseAndAboveCount,
    string LaborBelow3000Count,
    string Labor3001To6000Count,
    string Labor6001To9000Count,
    string Labor9001ToHalfBaseCount,
    string LaborHalfBaseToBaseCount,
    string LaborBaseAndAboveCount);

[DataContract("student.moe_part_time_student_assistant_avg_salary.ruled_row")]
public sealed record MoePartTimeStudentAssistantAvgSalaryRuledRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string WorkingMonth,
    IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> Counts);

[DataContract("student.moe_part_time_student_assistant_avg_salary.normalized_row")]
public sealed record MoePartTimeStudentAssistantAvgSalaryRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string WorkingMonth,
    string AssistantType,
    string SalaryType,
    int Count);

[DataContract("student.moe_part_time_student_assistant_avg_salary.batch")]
public sealed record MoePartTimeStudentAssistantAvgSalaryBatch(
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryRow> Rows,
    string UniversityResolutionMode);

[DataContract("student.moe_part_time_student_assistant_avg_salary.write_plan")]
public sealed record MoePartTimeStudentAssistantAvgSalaryWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryWritePlanRow> Rows)
{
    public IReadOnlyList<NumericZeroWarning> Warnings { get; init; } = [];
}

[DataContract("student.moe_part_time_student_assistant_avg_salary.write_plan_row")]
public sealed record MoePartTimeStudentAssistantAvgSalaryWritePlanRow(
    int RptSeq,
    string TemporaryAssistantImplementationKey,
    int AssistantImplementationSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string WorkingMonth,
    string AssistantType,
    string SalaryType,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.moe_part_time_student_assistant_avg_salary.commit_input")]
public sealed record MoePartTimeStudentAssistantAvgSalaryCommitInput(
    MoePartTimeStudentAssistantAvgSalaryWritePlan WritePlan,
    MoePartTimeStudentAssistantAvgSalaryImportRequest Request);

[DataContract("student.moe_part_time_student_assistant_avg_salary.commit_result")]
public sealed record MoePartTimeStudentAssistantAvgSalaryCommitResult(
    MoePartTimeStudentAssistantAvgSalaryPersistenceResult Persistence,
    MoePartTimeStudentAssistantAvgSalaryWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant_avg_salary.persistence_result")]
public sealed record MoePartTimeStudentAssistantAvgSalaryPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.moe_part_time_student_assistant_avg_salary.json_artifact")]
public sealed record MoePartTimeStudentAssistantAvgSalaryJsonArtifact(
    string Schema,
    MoePartTimeStudentAssistantAvgSalaryPersistenceResult Persistence,
    MoePartTimeStudentAssistantAvgSalaryWritePlan WritePlan);

[DataContract("student.moe_part_time_student_assistant_avg_salary.import_outcome")]
public sealed record MoePartTimeStudentAssistantAvgSalaryImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryStageTrace> StageTraces,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryValidationIssue> Issues,
    MoePartTimeStudentAssistantAvgSalaryPersistenceResult? Persistence)
{
    public IReadOnlyList<NumericZeroWarning> Warnings { get; init; } = [];
}

public interface IMoePartTimeStudentAssistantAvgSalaryPersistence
{
    MoePartTimeStudentAssistantAvgSalaryPersistenceResult Commit(
        MoePartTimeStudentAssistantAvgSalaryWritePlan writePlan,
        MoePartTimeStudentAssistantAvgSalaryImportRequest request);
}

[DataContract("student.moe_part_time_student_assistant_avg_salary.stage_trace")]
public sealed record MoePartTimeStudentAssistantAvgSalaryStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.moe_part_time_student_assistant_avg_salary.validation_issue")]
public sealed record MoePartTimeStudentAssistantAvgSalaryValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.moe_part_time_student_assistant_avg_salary.field")]
public enum MoePartTimeStudentAssistantAvgSalaryField
{
    Year,
    UniversityId,
    WorkingMonth,
    AwardBelow3000Count,
    Award3001To6000Count,
    Award6001To9000Count,
    Award9001ToHalfBaseCount,
    AwardHalfBaseToBaseCount,
    AwardBaseAndAboveCount,
    LaborBelow3000Count,
    Labor3001To6000Count,
    Labor6001To9000Count,
    Labor9001ToHalfBaseCount,
    LaborHalfBaseToBaseCount,
    LaborBaseAndAboveCount,
}
