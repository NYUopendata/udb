using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_participation_statistics.import_request")]
public sealed record SirdParticipationStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdParticipationStatisticsPersistenceTarget Target = SirdParticipationStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_participation_statistics.persistence_target")]
public enum SirdParticipationStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_participation_statistics.source_workbook")]
public sealed record SirdParticipationStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdParticipationStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_participation_statistics.worksheet_row")]
public sealed record SirdParticipationStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_participation_statistics.validated_source")]
public sealed record SirdParticipationStatisticsValidatedSourceWorkbook(
    SirdParticipationStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<SirdParticipationStatisticsField, int> HeaderMap);

[DataContract("student.sird_participation_statistics.raw_row")]
public sealed record SirdParticipationStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string InSchool,
    string CompetitionCount,
    string ThesisArticlesCount,
    string ThesisPublishingCount,
    string InternationalConferenceCount);

[DataContract("student.sird_participation_statistics.ruled_source_row")]
public sealed record SirdParticipationStatisticsRuledRow(
    int SourceRowNumber,
    int Year,
    string ReportMasterKey,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string InSchool,
    int CompetitionCount,
    int ThesisArticlesCount,
    int ThesisPublishingCount,
    int InternationalConferenceCount);

[DataContract("student.sird_participation_statistics.normalized_row")]
public sealed record SirdParticipationStatisticsRow(
    int SourceRowNumber,
    int Year,
    string ReportMasterKey,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string InSchool,
    string Item,
    string Area,
    string Articles,
    int Count);

[DataContract("student.sird_participation_statistics.batch")]
public sealed record SirdParticipationStatisticsBatch(
    IReadOnlyList<SirdParticipationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

[DataContract("student.sird_participation_statistics.write_plan")]
public sealed record SirdParticipationStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode,
    IReadOnlyList<SirdParticipationStatisticsWritePlanRow> Rows);

[DataContract("student.sird_participation_statistics.write_plan_row")]
public sealed record SirdParticipationStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryStudentParticipateKey,
    int StudentParticipateSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string InSchool,
    string Item,
    string Area,
    string Articles,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_participation_statistics.commit_input")]
public sealed record SirdParticipationStatisticsCommitInput(
    SirdParticipationStatisticsWritePlan WritePlan,
    SirdParticipationStatisticsImportRequest Request);

[DataContract("student.sird_participation_statistics.commit_result")]
public sealed record SirdParticipationStatisticsCommitResult(
    SirdParticipationStatisticsPersistenceResult Persistence,
    SirdParticipationStatisticsWritePlan WritePlan);

[DataContract("student.sird_participation_statistics.persistence_result")]
public sealed record SirdParticipationStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_participation_statistics.json_artifact")]
public sealed record SirdParticipationStatisticsJsonArtifact(
    string Schema,
    SirdParticipationStatisticsPersistenceResult Persistence,
    SirdParticipationStatisticsWritePlan WritePlan);

[DataContract("student.sird_participation_statistics.import_outcome")]
public sealed record SirdParticipationStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdParticipationStatisticsStageTrace> StageTraces,
    IReadOnlyList<SirdParticipationStatisticsValidationIssue> Issues,
    SirdParticipationStatisticsPersistenceResult? Persistence);

public interface ISirdParticipationStatisticsPersistence
{
    SirdParticipationStatisticsPersistenceResult Commit(
        SirdParticipationStatisticsWritePlan writePlan,
        SirdParticipationStatisticsImportRequest request);
}

[DataContract("student.sird_participation_statistics.stage_trace")]
public sealed record SirdParticipationStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_participation_statistics.validation_issue")]
public sealed record SirdParticipationStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_participation_statistics.field")]
public enum SirdParticipationStatisticsField
{
    Year,
    UniversityId,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    InSchool,
    CompetitionCount,
    ThesisArticlesCount,
    ThesisPublishingCount,
    InternationalConferenceCount,
}
