using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_university_registration_rate_statistics.import_request")]
public sealed record StatUniversityRegistrationRateStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatUniversityRegistrationRateStatisticsPersistenceTarget Target = StatUniversityRegistrationRateStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.stat_university_registration_rate_statistics.persistence_target")]
public enum StatUniversityRegistrationRateStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_university_registration_rate_statistics.source_workbook")]
public sealed record StatUniversityRegistrationRateStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_university_registration_rate_statistics.worksheet_row")]
public sealed record StatUniversityRegistrationRateStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_university_registration_rate_statistics.validated_source")]
public sealed record StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook(
    StatUniversityRegistrationRateStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, int> HeaderMap);

[DataContract("student.stat_university_registration_rate_statistics.raw_row")]
public sealed record StatUniversityRegistrationRateStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string? Semester,
    string UniversityId,
    string? RegisterPercent,
    string? Features,
    string? AllowedStudent,
    string? KeepQualification,
    string? RegisterCount,
    string? ForeignRegisterCount);

[DataContract("student.stat_university_registration_rate_statistics.normalized_row")]
public sealed record StatUniversityRegistrationRateStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    string? Features,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    int? ForeignRegisterCount);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_university_registration_rate_statistics.diagnostic")]
public sealed record StatUniversityRegistrationRateStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_university_registration_rate_statistics.batch")]
public sealed record StatUniversityRegistrationRateStatisticsBatch(
    IReadOnlyList<StatUniversityRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_university_registration_rate_statistics.write_plan")]
public sealed record StatUniversityRegistrationRateStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsWritePlanRow> Rows,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_university_registration_rate_statistics.write_plan_row")]
public sealed record StatUniversityRegistrationRateStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryUniversityRegistrationKey,
    int UniversityRegistrationSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string? Features,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    int? ForeignRegisterCount);

[DataContract("student.stat_university_registration_rate_statistics.commit_input")]
public sealed record StatUniversityRegistrationRateStatisticsCommitInput(
    StatUniversityRegistrationRateStatisticsWritePlan WritePlan,
    StatUniversityRegistrationRateStatisticsImportRequest Request);

[DataContract("student.stat_university_registration_rate_statistics.commit_result")]
public sealed record StatUniversityRegistrationRateStatisticsCommitResult(
    StatUniversityRegistrationRateStatisticsPersistenceResult Persistence,
    StatUniversityRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_university_registration_rate_statistics.persistence_result")]
public sealed record StatUniversityRegistrationRateStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_university_registration_rate_statistics.json_artifact")]
public sealed record StatUniversityRegistrationRateStatisticsJsonArtifact(
    string Schema,
    StatUniversityRegistrationRateStatisticsPersistenceResult Persistence,
    StatUniversityRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_university_registration_rate_statistics.import_outcome")]
public sealed record StatUniversityRegistrationRateStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsValidationIssue> Issues,
    StatUniversityRegistrationRateStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

public interface IStatUniversityRegistrationRateStatisticsPersistence
{
    StatUniversityRegistrationRateStatisticsPersistenceResult Commit(
        StatUniversityRegistrationRateStatisticsWritePlan writePlan,
        StatUniversityRegistrationRateStatisticsImportRequest request);
}

[DataContract("student.stat_university_registration_rate_statistics.stage_trace")]
public sealed record StatUniversityRegistrationRateStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_university_registration_rate_statistics.validation_issue")]
public sealed record StatUniversityRegistrationRateStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_university_registration_rate_statistics.field")]
public enum StatUniversityRegistrationRateStatisticsField
{
    Year,
    Semester,
    UniversityId,
    RegisterPercent,
    Features,
    AllowedStudent,
    KeepQualification,
    RegisterCount,
    ForeignRegisterCount,
}
