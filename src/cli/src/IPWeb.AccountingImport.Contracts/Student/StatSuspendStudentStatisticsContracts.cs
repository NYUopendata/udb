using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_suspend_student_statistics.import_request")]
public sealed record StatSuspendStudentStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatSuspendStudentStatisticsPersistenceTarget Target = StatSuspendStudentStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string DataSource = "STAT");

[DataContract("student.stat_suspend_student_statistics.persistence_target")]
public enum StatSuspendStudentStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_suspend_student_statistics.source_workbook")]
public sealed record StatSuspendStudentStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatSuspendStudentStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_suspend_student_statistics.worksheet_row")]
public sealed record StatSuspendStudentStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_suspend_student_statistics.validated_source")]
public sealed record StatSuspendStudentStatisticsValidatedSourceWorkbook(
    StatSuspendStudentStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> HeaderMap);

[DataContract("student.stat_suspend_student_statistics.raw_row")]
public sealed record StatSuspendStudentStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string? Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string? Dns,
    string? Level,
    string Gender,
    string StudentTotal,
    string SuspendTotal,
    string SelfInjuries,
    string SelfEconomy,
    string SelfExpectation,
    string SelfStudies,
    string SelfWork,
    string SelfPregnant,
    string SelfParental,
    string SelfConscript,
    string SelfAbroad,
    string SelfDissertation,
    string SelfEnvironment,
    string SelfFamily,
    string SelfExam,
    string SelfOther,
    string OrderedViolate,
    string OrderedOther,
    string? EducationSystemName = null);

[DataContract("student.stat_suspend_student_statistics.ruled_row")]
public sealed record StatSuspendStudentStatisticsRuledRow(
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
    IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> Measures);

[DataContract("student.stat_suspend_student_statistics.normalized_row")]
public sealed record StatSuspendStudentStatisticsRow(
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
    string Term,
    string Factor,
    string IdentityStatus,
    string SuspendStatus,
    int Count);

[DataContract("student.stat_suspend_student_statistics.university_row")]
public sealed record StatSuspendStudentStatisticsUniversityRow(
    string PeriodKey,
    string DataSource,
    string UniversityKey,
    string Level,
    string Dns,
    string Term,
    string Factor,
    string IdentityStatus,
    string Gender,
    string SuspendStatus,
    int Count);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_suspend_student_statistics.diagnostic")]
public sealed record StatSuspendStudentStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_suspend_student_statistics.batch")]
public sealed record StatSuspendStudentStatisticsBatch(
    IReadOnlyList<StatSuspendStudentStatisticsRow> Rows,
    IReadOnlyList<StatSuspendStudentStatisticsUniversityRow> UniversityRows,
    string UniversityResolutionMode,
    IReadOnlyList<StatSuspendStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_suspend_student_statistics.write_plan")]
public sealed record StatSuspendStudentStatisticsWritePlan(
    string DetailTableName,
    string UniversityTableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatSuspendStudentStatisticsWritePlanDetailRow> DetailRows,
    IReadOnlyList<StatSuspendStudentStatisticsWritePlanUniversityRow> UniversityRows,
    IReadOnlyList<StatSuspendStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_suspend_student_statistics.write_plan_detail_row")]
public sealed record StatSuspendStudentStatisticsWritePlanDetailRow(
    int RptSeq,
    string TemporarySuspendKey,
    int SuspendSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Term,
    string Factor,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string? Class,
    string IdentityStatus,
    string SuspendStatus);

[DataContract("student.stat_suspend_student_statistics.write_plan_university_row")]
public sealed record StatSuspendStudentStatisticsWritePlanUniversityRow(
    int RptSeq,
    string TemporarySuspendKey,
    int SuspendSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string Level,
    string Dns,
    string Term,
    string Factor,
    string IdentityStatus,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string SuspendStatus);

[DataContract("student.stat_suspend_student_statistics.commit_input")]
public sealed record StatSuspendStudentStatisticsCommitInput(
    StatSuspendStudentStatisticsWritePlan WritePlan,
    StatSuspendStudentStatisticsImportRequest Request);

[DataContract("student.stat_suspend_student_statistics.commit_result")]
public sealed record StatSuspendStudentStatisticsCommitResult(
    StatSuspendStudentStatisticsPersistenceResult Persistence,
    StatSuspendStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_suspend_student_statistics.persistence_result")]
public sealed record StatSuspendStudentStatisticsPersistenceResult(
    string Provider,
    string DetailTableName,
    string UniversityTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_suspend_student_statistics.json_artifact")]
public sealed record StatSuspendStudentStatisticsJsonArtifact(
    string Schema,
    StatSuspendStudentStatisticsPersistenceResult Persistence,
    StatSuspendStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_suspend_student_statistics.import_outcome")]
public sealed record StatSuspendStudentStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatSuspendStudentStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatSuspendStudentStatisticsValidationIssue> Issues,
    StatSuspendStudentStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatSuspendStudentStatisticsDiagnostic>? Diagnostics = null);

public interface IStatSuspendStudentStatisticsPersistence
{
    StatSuspendStudentStatisticsPersistenceResult Commit(
        StatSuspendStudentStatisticsWritePlan writePlan,
        StatSuspendStudentStatisticsImportRequest request);
}

[DataContract("student.stat_suspend_student_statistics.stage_trace")]
public sealed record StatSuspendStudentStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_suspend_student_statistics.validation_issue")]
public sealed record StatSuspendStudentStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_suspend_student_statistics.field")]
public enum StatSuspendStudentStatisticsField
{
    Year,
    Semester,
    UniversityId,
    DepartmentId,
    DepartmentName,
    Dns,
    Level,
    Gender,
    StudentTotal,
    SuspendTotal,
    SelfInjuries,
    SelfEconomy,
    SelfExpectation,
    SelfStudies,
    SelfWork,
    SelfPregnant,
    SelfParental,
    SelfConscript,
    SelfAbroad,
    SelfDissertation,
    SelfEnvironment,
    SelfFamily,
    SelfExam,
    SelfOther,
    OrderedViolate,
    OrderedOther,
    EducationSystemName,
}
