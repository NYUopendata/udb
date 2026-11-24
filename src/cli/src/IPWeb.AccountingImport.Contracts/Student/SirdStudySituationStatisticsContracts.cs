using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_study_situation_statistics.import_request")]
public sealed record SirdStudySituationStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdStudySituationStatisticsPersistenceTarget Target = SirdStudySituationStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_study_situation_statistics.persistence_target")]
public enum SirdStudySituationStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_study_situation_statistics.source_workbook")]
public sealed record SirdStudySituationStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdStudySituationStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_study_situation_statistics.worksheet_row")]
public sealed record SirdStudySituationStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_study_situation_statistics.validated_source")]
public sealed record SirdStudySituationStatisticsValidatedSourceWorkbook(
    SirdStudySituationStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<SirdStudySituationStatisticsField, int> HeaderMap);

[DataContract("student.sird_study_situation_statistics.raw_row")]
public sealed record SirdStudySituationStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string Gender,
    string InterscholasticCount,
    string MinorCount,
    string DoubleMajorCount,
    string CourseCount,
    string UnitCategory);

[DataContract("student.sird_study_situation_statistics.normalized_row")]
public sealed record SirdStudySituationStatisticsRow(
    int SourceRowNumber,
    int Year,
    int Semester,
    string ReportMasterKey,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string Gender,
    int InterscholasticCount,
    int MinorCount,
    int DoubleMajorCount,
    int CourseCount);

[DataContract("student.sird_study_situation_statistics.batch")]
public sealed record SirdStudySituationStatisticsBatch(
    IReadOnlyList<SirdStudySituationStatisticsBatchRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

[DataContract("student.sird_study_situation_statistics.batch_row")]
public sealed record SirdStudySituationStatisticsBatchRow(
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string IscedId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string StudyKind,
    string Gender,
    int Count)
{
    public string ExternalDepartmentId { get; init; } = string.Empty;
}

[DataContract("student.sird_study_situation_statistics.write_plan")]
public sealed record SirdStudySituationStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode,
    IReadOnlyList<SirdStudySituationStatisticsWritePlanRow> Rows);

[DataContract("student.sird_study_situation_statistics.write_plan_row")]
public sealed record SirdStudySituationStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryStudySituationKey,
    int StudySituationSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string IscedId,
    string ExternalDepartmentId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string StudyKind,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_study_situation_statistics.commit_input")]
public sealed record SirdStudySituationStatisticsCommitInput(
    SirdStudySituationStatisticsWritePlan WritePlan,
    SirdStudySituationStatisticsImportRequest Request);

[DataContract("student.sird_study_situation_statistics.commit_result")]
public sealed record SirdStudySituationStatisticsCommitResult(
    SirdStudySituationStatisticsPersistenceResult Persistence,
    SirdStudySituationStatisticsWritePlan WritePlan);

[DataContract("student.sird_study_situation_statistics.persistence_result")]
public sealed record SirdStudySituationStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_study_situation_statistics.json_artifact")]
public sealed record SirdStudySituationStatisticsJsonArtifact(
    string Schema,
    SirdStudySituationStatisticsPersistenceResult Persistence,
    SirdStudySituationStatisticsWritePlan WritePlan);

[DataContract("student.sird_study_situation_statistics.import_outcome")]
public sealed record SirdStudySituationStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdStudySituationStatisticsStageTrace> StageTraces,
    IReadOnlyList<SirdStudySituationStatisticsValidationIssue> Issues,
    SirdStudySituationStatisticsPersistenceResult? Persistence);

public interface ISirdStudySituationStatisticsPersistence
{
    SirdStudySituationStatisticsPersistenceResult Commit(
        SirdStudySituationStatisticsWritePlan writePlan,
        SirdStudySituationStatisticsImportRequest request);
}

[DataContract("student.sird_study_situation_statistics.stage_trace")]
public sealed record SirdStudySituationStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_study_situation_statistics.validation_issue")]
public sealed record SirdStudySituationStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_study_situation_statistics.field")]
public enum SirdStudySituationStatisticsField
{
    Year,
    Semester,
    UniversityId,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    Gender,
    InterscholasticCount,
    MinorCount,
    DoubleMajorCount,
    CourseCount,
    UnitCategory,
}
