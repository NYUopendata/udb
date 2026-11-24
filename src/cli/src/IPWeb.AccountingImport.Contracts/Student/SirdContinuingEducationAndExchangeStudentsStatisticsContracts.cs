using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.import_request")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget Target = SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.persistence_target")]
public enum SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.source_workbook")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.worksheet_row")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.validated_source")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsValidatedSourceWorkbook(
    SirdContinuingEducationAndExchangeStudentsStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<SirdContinuingEducationAndExchangeStudentsStatisticsField, int> HeaderMap);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.raw_row")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string NationId,
    string NationName,
    string CooperationName,
    string CooperationEnglishName,
    string DateType,
    string LearnChinese,
    string MaleCount,
    string FemaleCount,
    string UnitCategory);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.normalized_row")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsRow(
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
    string NationId,
    string CooperationName,
    string CooperationEnglishName,
    string DateType,
    string LearnChinese,
    int MaleCount,
    int FemaleCount);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.batch")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsBatch(
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsBatchRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.batch_row")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsBatchRow(
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Nation,
    string CooperationName,
    string CooperationEnglishName,
    string DateType,
    string LearnChinese,
    string Gender,
    int Count)
{
    public string IscedId { get; init; } = string.Empty;
    public string ExternalDepartmentId { get; init; } = string.Empty;
}

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.write_plan")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode,
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsWritePlanRow> Rows);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.write_plan_row")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryExchangeStudentsKey,
    int ExchangeStudentsSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string IscedId,
    string ExternalDepartmentId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Nation,
    string CooperationName,
    string CooperationEnglishName,
    string DateType,
    string LearnChinese,
    string Gender,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.commit_input")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsCommitInput(
    SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan WritePlan,
    SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest Request);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.commit_result")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsCommitResult(
    SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Persistence,
    SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan WritePlan);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.persistence_result")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.json_artifact")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsJsonArtifact(
    string Schema,
    SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Persistence,
    SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan WritePlan);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.import_outcome")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace> StageTraces,
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue> Issues,
    SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult? Persistence);

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence
{
    SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Commit(
        SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan writePlan,
        SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request);
}

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.stage_trace")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.validation_issue")]
public sealed record SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_continuing_education_and_exchange_students_statistics.field")]
public enum SirdContinuingEducationAndExchangeStudentsStatisticsField
{
    Year,
    Semester,
    UniversityId,
    CollegeName,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    NationId,
    NationName,
    CooperationName,
    CooperationEnglishName,
    DateType,
    LearnChinese,
    MaleCount,
    FemaleCount,
    UnitCategory,
}
