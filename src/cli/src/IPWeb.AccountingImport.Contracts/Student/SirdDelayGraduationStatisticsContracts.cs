using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_delay_graduation_statistics.import_request")]
public sealed record SirdDelayGraduationStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdDelayGraduationStatisticsPersistenceTarget Target = SirdDelayGraduationStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_delay_graduation_statistics.persistence_target")]
public enum SirdDelayGraduationStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_delay_graduation_statistics.source_workbook")]
public sealed record SirdDelayGraduationStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdDelayGraduationStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_delay_graduation_statistics.worksheet_row")]
public sealed record SirdDelayGraduationStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_delay_graduation_statistics.validated_source")]
public sealed record SirdDelayGraduationStatisticsValidatedSourceWorkbook(
    SirdDelayGraduationStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> HeaderMap);

[DataContract("student.sird_delay_graduation_statistics.raw_row")]
public sealed record SirdDelayGraduationStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string UniversityName,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string Gender,
    string Status,
    string DelayTime,
    string SubTotal,
    string NotEnough,
    string DoNotPass,
    string DoubleMajor,
    string Minor,
    string CrossSchool,
    string StudyAbroad,
    string TeacherEducationProgram,
    string Sick,
    string Personal,
    string Other,
    string UnitCategory);

[DataContract("student.sird_delay_graduation_statistics.normalized_row")]
public sealed record SirdDelayGraduationStatisticsRow(
    int SourceRowNumber,
    int Year,
    int Semester,
    string ReportMasterKey,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string Gender,
    string Status,
    int DelayTime,
    int NotEnough,
    int DoNotPass,
    int DoubleMajor,
    int Minor,
    int CrossSchool,
    int StudyAbroad,
    int TeacherEducationProgram,
    int Sick,
    int Personal,
    int Other);

[DataContract("student.sird_delay_graduation_statistics.batch")]
public sealed record SirdDelayGraduationStatisticsBatch(
    IReadOnlyList<SirdDelayGraduationStatisticsBatchRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

[DataContract("student.sird_delay_graduation_statistics.batch_row")]
public sealed record SirdDelayGraduationStatisticsBatchRow(
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string IscedId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Gender,
    string Status,
    int DelayTime,
    string Factor,
    int Count);

[DataContract("student.sird_delay_graduation_statistics.write_plan")]
public sealed record SirdDelayGraduationStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode,
    IReadOnlyList<SirdDelayGraduationStatisticsWritePlanRow> Rows);

[DataContract("student.sird_delay_graduation_statistics.write_plan_row")]
public sealed record SirdDelayGraduationStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryDelayGraduationKey,
    int DelayGraduationSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string IscedId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Gender,
    string Status,
    int DelayTime,
    string Factor,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_delay_graduation_statistics.commit_input")]
public sealed record SirdDelayGraduationStatisticsCommitInput(
    SirdDelayGraduationStatisticsWritePlan WritePlan,
    SirdDelayGraduationStatisticsImportRequest Request);

[DataContract("student.sird_delay_graduation_statistics.commit_result")]
public sealed record SirdDelayGraduationStatisticsCommitResult(
    SirdDelayGraduationStatisticsPersistenceResult Persistence,
    SirdDelayGraduationStatisticsWritePlan WritePlan);

[DataContract("student.sird_delay_graduation_statistics.persistence_result")]
public sealed record SirdDelayGraduationStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_delay_graduation_statistics.json_artifact")]
public sealed record SirdDelayGraduationStatisticsJsonArtifact(
    string Schema,
    SirdDelayGraduationStatisticsPersistenceResult Persistence,
    SirdDelayGraduationStatisticsWritePlan WritePlan);

[DataContract("student.sird_delay_graduation_statistics.import_outcome")]
public sealed record SirdDelayGraduationStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdDelayGraduationStatisticsStageTrace> StageTraces,
    IReadOnlyList<SirdDelayGraduationStatisticsValidationIssue> Issues,
    SirdDelayGraduationStatisticsPersistenceResult? Persistence);

public interface ISirdDelayGraduationStatisticsPersistence
{
    SirdDelayGraduationStatisticsPersistenceResult Commit(
        SirdDelayGraduationStatisticsWritePlan writePlan,
        SirdDelayGraduationStatisticsImportRequest request);
}

[DataContract("student.sird_delay_graduation_statistics.stage_trace")]
public sealed record SirdDelayGraduationStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_delay_graduation_statistics.validation_issue")]
public sealed record SirdDelayGraduationStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_delay_graduation_statistics.field")]
public enum SirdDelayGraduationStatisticsField
{
    Year,
    Semester,
    UniversityId,
    UniversityName,
    CollegeName,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    Gender,
    Status,
    DelayTime,
    SubTotal,
    NotEnough,
    DoNotPass,
    DoubleMajor,
    Minor,
    CrossSchool,
    StudyAbroad,
    TeacherEducationProgram,
    Sick,
    Personal,
    Other,
    UnitCategory,
}
