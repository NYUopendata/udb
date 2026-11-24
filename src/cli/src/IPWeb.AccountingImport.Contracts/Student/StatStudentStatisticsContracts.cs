using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_student_statistics.import_request")]
public sealed record StatStudentStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatStudentStatisticsPersistenceTarget Target = StatStudentStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string DataSource = "STAT",
    string? SourceManifestPath = null);

[DataContract("student.stat_student_statistics.persistence_target")]
public enum StatStudentStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_student_statistics.source_workbook")]
public sealed record StatStudentStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatStudentStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_student_statistics.worksheet_row")]
public sealed record StatStudentStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_student_statistics.validated_source")]
public sealed record StatStudentStatisticsValidatedSourceWorkbook(
    StatStudentStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatStudentStatisticsField, int> HeaderMap,
    StatStudentStatisticsSliceMode SliceMode);

[DataContract("student.stat_student_statistics.raw_row")]
public sealed record StatStudentStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string? Dns,
    string? Level,
    string? Class,
    string? CountyName,
    string? Total,
    string Male,
    string Female,
    string? EducationSystemName = null);

[DataContract("student.stat_student_statistics.graduate_raw_row")]
public sealed record StatStudentStatisticsGraduateRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string? Dns,
    string? Level,
    string? Class,
    string? CountyName,
    string? GraduateTotal,
    string GraduateMale,
    string GraduateFemale,
    string? MinorGraduateTotal,
    string MinorGraduateMale,
    string MinorGraduateFemale,
    string? DoubleMajorGraduateTotal,
    string DoubleMajorGraduateMale,
    string DoubleMajorGraduateFemale,
    string? EducationSystemName = null);

[DataContract("student.stat_student_statistics.count_kind")]
public enum StatStudentStatisticsCountKind { Normal, Graduate, Minor, DoubleMajor }

[DataContract("student.stat_student_statistics.gender_counts")]
public sealed record StatStudentStatisticsGenderCounts(StatStudentStatisticsCountKind Kind, int Male, int Female);

[DataContract("student.stat_student_statistics.ruled_row")]
public sealed record StatStudentStatisticsRuledRow(
    int SourceRowNumber, string Year, string Semester, string UniversityId, string UniversityKey,
    string PeriodKey, string DepartmentId, string DepartmentName, string Level, string Dns,
    IReadOnlyList<StatStudentStatisticsGenderCounts> Counts, string? Class);

[DataContract("student.stat_student_statistics.normalized_row")]
public sealed record StatStudentStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Status,
    int Grade,
    string Gender,
    string CountyId,
    int Count,
    string? Class);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_student_statistics.diagnostic")]
public sealed record StatStudentStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_student_statistics.batch")]
public sealed record StatStudentStatisticsBatch(
    IReadOnlyList<StatStudentStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_student_statistics.write_plan")]
public sealed record StatStudentStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatStudentStatisticsWritePlanRow> Rows,
    IReadOnlyList<StatStudentStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_student_statistics.write_plan_row")]
public sealed record StatStudentStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryStatStudentKey,
    int StatStudentSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Status,
    int Grade,
    string Gender,
    string CountyId,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string? Class);

[DataContract("student.stat_student_statistics.commit_input")]
public sealed record StatStudentStatisticsCommitInput(
    StatStudentStatisticsWritePlan WritePlan,
    StatStudentStatisticsImportRequest Request);

[DataContract("student.stat_student_statistics.commit_result")]
public sealed record StatStudentStatisticsCommitResult(
    StatStudentStatisticsPersistenceResult Persistence,
    StatStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_student_statistics.persistence_result")]
public sealed record StatStudentStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_student_statistics.json_artifact")]
public sealed record StatStudentStatisticsJsonArtifact(
    string Schema,
    StatStudentStatisticsPersistenceResult Persistence,
    StatStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_student_statistics.import_outcome")]
public sealed record StatStudentStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatStudentStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatStudentStatisticsValidationIssue> Issues,
    StatStudentStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatStudentStatisticsDiagnostic>? Diagnostics = null);

public interface IStatStudentStatisticsPersistence
{
    StatStudentStatisticsPersistenceResult Commit(
        StatStudentStatisticsWritePlan writePlan,
        StatStudentStatisticsImportRequest request);
}

[DataContract("student.stat_student_statistics.stage_trace")]
public sealed record StatStudentStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_student_statistics.validation_issue")]
public sealed record StatStudentStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_student_statistics.field")]
public enum StatStudentStatisticsField
{
    Year,
    Semester,
    UniversityId,
    DepartmentId,
    DepartmentName,
    Dns,
    Level,
    Class,
    CountyName,
    Total,
    Male,
    Female,
    GraduateTotal,
    GraduateMale,
    GraduateFemale,
    MinorGraduateTotal,
    MinorGraduateMale,
    MinorGraduateFemale,
    DoubleMajorGraduateTotal,
    DoubleMajorGraduateMale,
    DoubleMajorGraduateFemale,
    EducationSystemName,
}

[DataContract("student.stat_student_statistics.slice_mode")]
public enum StatStudentStatisticsSliceMode
{
    Normal,
    Graduate,
}
