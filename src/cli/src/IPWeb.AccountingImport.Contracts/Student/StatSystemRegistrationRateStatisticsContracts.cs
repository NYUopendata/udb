using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_system_registration_rate_statistics.import_request")]
public sealed record StatSystemRegistrationRateStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatSystemRegistrationRateStatisticsPersistenceTarget Target = StatSystemRegistrationRateStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.stat_system_registration_rate_statistics.persistence_target")]
public enum StatSystemRegistrationRateStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_system_registration_rate_statistics.source_workbook")]
public sealed record StatSystemRegistrationRateStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatSystemRegistrationRateStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_system_registration_rate_statistics.worksheet_row")]
public sealed record StatSystemRegistrationRateStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_system_registration_rate_statistics.validated_source")]
public sealed record StatSystemRegistrationRateStatisticsValidatedSourceWorkbook(
    StatSystemRegistrationRateStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, int> HeaderMap);

[DataContract("student.stat_system_registration_rate_statistics.raw_row")]
public sealed record StatSystemRegistrationRateStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string? Semester,
    string UniversityId,
    string Dns,
    string Level,
    string? RegisterPercent,
    string? Features,
    string? AllowedStudent,
    string? KeepQualification,
    string? RegisterCount,
    string? ForeignRegisterCount);

[DataContract("student.stat_system_registration_rate_statistics.normalized_row")]
public sealed record StatSystemRegistrationRateStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    string Level,
    string Dns,
    string Features,
    string Website,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    int ForeignRegisterCount);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_system_registration_rate_statistics.diagnostic")]
public sealed record StatSystemRegistrationRateStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_system_registration_rate_statistics.batch")]
public sealed record StatSystemRegistrationRateStatisticsBatch(
    IReadOnlyList<StatSystemRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatSystemRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_system_registration_rate_statistics.write_plan")]
public sealed record StatSystemRegistrationRateStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatSystemRegistrationRateStatisticsWritePlanRow> Rows,
    IReadOnlyList<StatSystemRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_system_registration_rate_statistics.write_plan_row")]
public sealed record StatSystemRegistrationRateStatisticsWritePlanRow(
    int RptSeq,
    string TemporarySystemRegistrationKey,
    int SystemRegistrationSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string Level,
    string Dns,
    string Features,
    string Website,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    int ForeignRegisterCount);

[DataContract("student.stat_system_registration_rate_statistics.commit_input")]
public sealed record StatSystemRegistrationRateStatisticsCommitInput(
    StatSystemRegistrationRateStatisticsWritePlan WritePlan,
    StatSystemRegistrationRateStatisticsImportRequest Request);

[DataContract("student.stat_system_registration_rate_statistics.commit_result")]
public sealed record StatSystemRegistrationRateStatisticsCommitResult(
    StatSystemRegistrationRateStatisticsPersistenceResult Persistence,
    StatSystemRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_system_registration_rate_statistics.persistence_result")]
public sealed record StatSystemRegistrationRateStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_system_registration_rate_statistics.json_artifact")]
public sealed record StatSystemRegistrationRateStatisticsJsonArtifact(
    string Schema,
    StatSystemRegistrationRateStatisticsPersistenceResult Persistence,
    StatSystemRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_system_registration_rate_statistics.import_outcome")]
public sealed record StatSystemRegistrationRateStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatSystemRegistrationRateStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatSystemRegistrationRateStatisticsValidationIssue> Issues,
    StatSystemRegistrationRateStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatSystemRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

public interface IStatSystemRegistrationRateStatisticsPersistence
{
    StatSystemRegistrationRateStatisticsPersistenceResult Commit(
        StatSystemRegistrationRateStatisticsWritePlan writePlan,
        StatSystemRegistrationRateStatisticsImportRequest request);
}

[DataContract("student.stat_system_registration_rate_statistics.stage_trace")]
public sealed record StatSystemRegistrationRateStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_system_registration_rate_statistics.validation_issue")]
public sealed record StatSystemRegistrationRateStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_system_registration_rate_statistics.field")]
public enum StatSystemRegistrationRateStatisticsField
{
    Year,
    Semester,
    UniversityId,
    Dns,
    Level,
    RegisterPercent,
    Features,
    AllowedStudent,
    KeepQualification,
    RegisterCount,
    ForeignRegisterCount,
}
