using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_drop_out_student_statistics.import_request")]
public sealed record StatDropOutStudentStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatDropOutStudentStatisticsPersistenceTarget Target = StatDropOutStudentStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string DataSource = "STAT");

[DataContract("student.stat_drop_out_student_statistics.persistence_target")]
public enum StatDropOutStudentStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_drop_out_student_statistics.source_workbook")]
public sealed record StatDropOutStudentStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatDropOutStudentStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_drop_out_student_statistics.worksheet_row")]
public sealed record StatDropOutStudentStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_drop_out_student_statistics.validated_source")]
public sealed record StatDropOutStudentStatisticsValidatedSourceWorkbook(
    StatDropOutStudentStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> HeaderMap);

[DataContract("student.stat_drop_out_student_statistics.raw_row")]
public sealed record StatDropOutStudentStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string? Dns,
    string? Level,
    string? Class,
    string Gender,
    string StudentTotal,
    string DropOutTotal,
    string StudentInitiatedSubtotal,
    string SelfExpectation,
    string SelfPregnant,
    string SelfParental,
    string SelfInjuries,
    string SelfEconomy,
    string SelfWork,
    string SelfOther,
    string UniversityOrderedSubtotal,
    string OrderedStudies,
    string OrderedConduct,
    string OrderedOverdue,
    string OrderedResumed,
    string OrderedOther,
    string? EducationSystemName = null);

[DataContract("student.stat_drop_out_student_statistics.ruled_row")]
public sealed record StatDropOutStudentStatisticsRuledRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Gender,
    string? Class,
    string PeriodKey,
    IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> Measures);

[DataContract("student.stat_drop_out_student_statistics.normalized_row")]
public sealed record StatDropOutStudentStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Gender,
    string? Class,
    string PeriodKey,
    string Factor,
    string IdentityStatus,
    string DropoutStatus,
    int Count);

[DataContract("student.stat_drop_out_student_statistics.university_row")]
public sealed record StatDropOutStudentStatisticsUniversityRow(
    string PeriodKey,
    string DataSource,
    string UniversityKey,
    string Level,
    string Dns,
    string Factor,
    string IdentityStatus,
    string Gender,
    string DropoutStatus,
    int Count);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_drop_out_student_statistics.diagnostic")]
public sealed record StatDropOutStudentStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_drop_out_student_statistics.batch")]
public sealed record StatDropOutStudentStatisticsBatch(
    IReadOnlyList<StatDropOutStudentStatisticsRow> Rows,
    IReadOnlyList<StatDropOutStudentStatisticsUniversityRow> UniversityRows,
    string UniversityResolutionMode,
    IReadOnlyList<StatDropOutStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_drop_out_student_statistics.write_plan")]
public sealed record StatDropOutStudentStatisticsWritePlan(
    string DetailTableName,
    string UniversityTableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatDropOutStudentStatisticsWritePlanDetailRow> DetailRows,
    IReadOnlyList<StatDropOutStudentStatisticsWritePlanUniversityRow> UniversityRows,
    IReadOnlyList<StatDropOutStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_drop_out_student_statistics.write_plan_detail_row")]
public sealed record StatDropOutStudentStatisticsWritePlanDetailRow(
    int RptSeq,
    string TemporaryDropOutKey,
    int DropOutSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Factor,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string? Class,
    string IdentityStatus,
    string DropoutStatus);

[DataContract("student.stat_drop_out_student_statistics.write_plan_university_row")]
public sealed record StatDropOutStudentStatisticsWritePlanUniversityRow(
    int RptSeq,
    string TemporaryDropOutKey,
    int DropOutSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string Level,
    string Dns,
    string Factor,
    string IdentityStatus,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string DropoutStatus);

[DataContract("student.stat_drop_out_student_statistics.commit_input")]
public sealed record StatDropOutStudentStatisticsCommitInput(
    StatDropOutStudentStatisticsWritePlan WritePlan,
    StatDropOutStudentStatisticsImportRequest Request);

[DataContract("student.stat_drop_out_student_statistics.commit_result")]
public sealed record StatDropOutStudentStatisticsCommitResult(
    StatDropOutStudentStatisticsPersistenceResult Persistence,
    StatDropOutStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_drop_out_student_statistics.persistence_result")]
public sealed record StatDropOutStudentStatisticsPersistenceResult(
    string Provider,
    string DetailTableName,
    string UniversityTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_drop_out_student_statistics.json_artifact")]
public sealed record StatDropOutStudentStatisticsJsonArtifact(
    string Schema,
    StatDropOutStudentStatisticsPersistenceResult Persistence,
    StatDropOutStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_drop_out_student_statistics.import_outcome")]
public sealed record StatDropOutStudentStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatDropOutStudentStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatDropOutStudentStatisticsValidationIssue> Issues,
    StatDropOutStudentStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatDropOutStudentStatisticsDiagnostic>? Diagnostics = null);

public interface IStatDropOutStudentStatisticsPersistence
{
    StatDropOutStudentStatisticsPersistenceResult Commit(
        StatDropOutStudentStatisticsWritePlan writePlan,
        StatDropOutStudentStatisticsImportRequest request);
}

[DataContract("student.stat_drop_out_student_statistics.stage_trace")]
public sealed record StatDropOutStudentStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_drop_out_student_statistics.validation_issue")]
public sealed record StatDropOutStudentStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_drop_out_student_statistics.field")]
public enum StatDropOutStudentStatisticsField
{
    Year,
    Semester,
    UniversityId,
    DepartmentId,
    DepartmentName,
    Dns,
    Level,
    Class,
    Gender,
    StudentTotal,
    DropOutTotal,
    StudentInitiatedSubtotal,
    SelfExpectation,
    SelfPregnant,
    SelfParental,
    SelfInjuries,
    SelfEconomy,
    SelfWork,
    SelfOther,
    UniversityOrderedSubtotal,
    OrderedStudies,
    OrderedConduct,
    OrderedOverdue,
    OrderedResumed,
    OrderedOther,
    EducationSystemName,
}
