using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_foreign_student_statistics.import_request")]
public sealed record StatForeignStudentStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatForeignStudentStatisticsPersistenceTarget Target = StatForeignStudentStatisticsPersistenceTarget.Json,
    string? OutputPath = null);

[DataContract("student.stat_foreign_student_statistics.persistence_target")]
public enum StatForeignStudentStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_foreign_student_statistics.sheet_kind")]
public enum StatForeignStudentStatisticsSheetKind
{
    CurrentStudents,
    GraduateStudentsByNation,
    StudentsByNationAndGrade,
}

[DataContract("student.stat_foreign_student_statistics.source_workbook")]
public sealed record StatForeignStudentStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatForeignStudentStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_foreign_student_statistics.worksheet_row")]
public sealed record StatForeignStudentStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_foreign_student_statistics.validated_source")]
public sealed record StatForeignStudentStatisticsValidatedSourceWorkbook(
    StatForeignStudentStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatForeignStudentStatisticsField, int> HeaderMap,
    StatForeignStudentStatisticsSheetKind SheetKind);

[DataContract("student.stat_foreign_student_statistics.raw_row")]
public sealed record StatForeignStudentStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string Dns,
    string Level,
    string? Nation,
    string? AreaName,
    string? Admission,
    string? Class,
    string? Grade,
    string? Total,
    string? Male,
    string? Female,
    string? ForeignPercent,
    string? NormalTotal,
    string? Foreign,
    string? ForeignMale,
    string? ForeignFemale,
    string? Overseas,
    string? OverseasMale,
    string? OverseasFemale,
    string? Hk,
    string? HkMale,
    string? HkFemale,
    string? China,
    string? ChinaMale,
    string? ChinaFemale,
    string? Semester = null);

[DataContract("student.stat_foreign_student_statistics.normalized_row")]
public sealed record StatForeignStudentStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string ReportMasterKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Nation,
    string AreaName,
    string IdentityStatus,
    string Admission,
    string? Class,
    decimal ForeignPercent,
    string Grade,
    string Gender,
    int Count,
    string DataType);

[DataContract("student.stat_foreign_student_statistics.batch")]
public sealed record StatForeignStudentStatisticsBatch(
    IReadOnlyList<StatForeignStudentStatisticsRow> Rows,
    string UniversityResolutionMode);

[DataContract("student.stat_foreign_student_statistics.write_plan")]
public sealed record StatForeignStudentStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatForeignStudentStatisticsWritePlanRow> Rows);

[DataContract("student.stat_foreign_student_statistics.write_plan_row")]
public sealed record StatForeignStudentStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryForeignStudentKey,
    int ForeignStudentSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string Nation,
    string AreaName,
    string IdentityStatus,
    string Admission,
    string? Class,
    decimal ForeignPercent,
    string Grade,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string DataType);

[DataContract("student.stat_foreign_student_statistics.commit_input")]
public sealed record StatForeignStudentStatisticsCommitInput(
    StatForeignStudentStatisticsWritePlan WritePlan,
    StatForeignStudentStatisticsImportRequest Request);

[DataContract("student.stat_foreign_student_statistics.commit_result")]
public sealed record StatForeignStudentStatisticsCommitResult(
    StatForeignStudentStatisticsPersistenceResult Persistence,
    StatForeignStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_foreign_student_statistics.persistence_result")]
public sealed record StatForeignStudentStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_foreign_student_statistics.json_artifact")]
public sealed record StatForeignStudentStatisticsJsonArtifact(
    string Schema,
    StatForeignStudentStatisticsPersistenceResult Persistence,
    StatForeignStudentStatisticsWritePlan WritePlan);

[DataContract("student.stat_foreign_student_statistics.import_outcome")]
public sealed record StatForeignStudentStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatForeignStudentStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatForeignStudentStatisticsValidationIssue> Issues,
    StatForeignStudentStatisticsPersistenceResult? Persistence);

public interface IStatForeignStudentStatisticsPersistence
{
    StatForeignStudentStatisticsPersistenceResult Commit(
        StatForeignStudentStatisticsWritePlan writePlan,
        StatForeignStudentStatisticsImportRequest request);
}

[DataContract("student.stat_foreign_student_statistics.stage_trace")]
public sealed record StatForeignStudentStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_foreign_student_statistics.validation_issue")]
public sealed record StatForeignStudentStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_foreign_student_statistics.field")]
public enum StatForeignStudentStatisticsField
{
    Year,
    UniversityId,
    DepartmentId,
    DepartmentName,
    Dns,
    Level,
    Nation,
    AreaName,
    Admission,
    Class,
    Grade,
    Total,
    Male,
    Female,
    ForeignPercent,
    NormalTotal,
    Foreign,
    ForeignMale,
    ForeignFemale,
    Overseas,
    OverseasMale,
    OverseasFemale,
    Hk,
    HkMale,
    HkFemale,
    China,
    ChinaMale,
    ChinaFemale,
    Semester,
}
