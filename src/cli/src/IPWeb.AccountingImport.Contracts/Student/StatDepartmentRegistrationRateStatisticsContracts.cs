using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_department_registration_rate_statistics.import_request")]
public sealed record StatDepartmentRegistrationRateStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatDepartmentRegistrationRateStatisticsPersistenceTarget Target = StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.stat_department_registration_rate_statistics.persistence_target")]
public enum StatDepartmentRegistrationRateStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_department_registration_rate_statistics.source_workbook")]
public sealed record StatDepartmentRegistrationRateStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_department_registration_rate_statistics.worksheet_row")]
public sealed record StatDepartmentRegistrationRateStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_department_registration_rate_statistics.validated_source")]
public sealed record StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook(
    StatDepartmentRegistrationRateStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, int> HeaderMap);

[DataContract("student.stat_department_registration_rate_statistics.raw_row")]
public sealed record StatDepartmentRegistrationRateStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string? Semester,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string Dns,
    string Level,
    string? RegisterPercent,
    string? Features,
    string? Website,
    string? AllowedStudent,
    string? KeepQualification,
    string? RegisterCount,
    string? Published,
    string? ForeignRegisterCount);

[DataContract("student.stat_department_registration_rate_statistics.normalized_row")]
public sealed record StatDepartmentRegistrationRateStatisticsRow(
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
    string? Features,
    string? Website,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    int ForeignRegisterCount);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_department_registration_rate_statistics.diagnostic")]
public sealed record StatDepartmentRegistrationRateStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_department_registration_rate_statistics.batch")]
public sealed record StatDepartmentRegistrationRateStatisticsBatch(
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_department_registration_rate_statistics.write_plan")]
public sealed record StatDepartmentRegistrationRateStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsWritePlanRow> Rows,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_department_registration_rate_statistics.write_plan_row")]
public sealed record StatDepartmentRegistrationRateStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryDepartmentRegistrationKey,
    int DepartmentRegistrationSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string Level,
    string Dns,
    string? Features,
    string? Website,
    int NewStudentAllowedCount,
    int KeepQualificationCount,
    int RegisterCount,
    decimal RegisterPercent,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    int ForeignRegisterCount);

[DataContract("student.stat_department_registration_rate_statistics.commit_input")]
public sealed record StatDepartmentRegistrationRateStatisticsCommitInput(
    StatDepartmentRegistrationRateStatisticsWritePlan WritePlan,
    StatDepartmentRegistrationRateStatisticsImportRequest Request);

[DataContract("student.stat_department_registration_rate_statistics.commit_result")]
public sealed record StatDepartmentRegistrationRateStatisticsCommitResult(
    StatDepartmentRegistrationRateStatisticsPersistenceResult Persistence,
    StatDepartmentRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_department_registration_rate_statistics.persistence_result")]
public sealed record StatDepartmentRegistrationRateStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_department_registration_rate_statistics.json_artifact")]
public sealed record StatDepartmentRegistrationRateStatisticsJsonArtifact(
    string Schema,
    StatDepartmentRegistrationRateStatisticsPersistenceResult Persistence,
    StatDepartmentRegistrationRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_department_registration_rate_statistics.import_outcome")]
public sealed record StatDepartmentRegistrationRateStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsValidationIssue> Issues,
    StatDepartmentRegistrationRateStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

public interface IStatDepartmentRegistrationRateStatisticsPersistence
{
    StatDepartmentRegistrationRateStatisticsPersistenceResult Commit(
        StatDepartmentRegistrationRateStatisticsWritePlan writePlan,
        StatDepartmentRegistrationRateStatisticsImportRequest request);
}

[DataContract("student.stat_department_registration_rate_statistics.stage_trace")]
public sealed record StatDepartmentRegistrationRateStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_department_registration_rate_statistics.validation_issue")]
public sealed record StatDepartmentRegistrationRateStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_department_registration_rate_statistics.field")]
public enum StatDepartmentRegistrationRateStatisticsField
{
    Year,
    Semester,
    UniversityId,
    DepartmentId,
    DepartmentName,
    Dns,
    Level,
    RegisterPercent,
    Features,
    Website,
    AllowedStudent,
    KeepQualification,
    RegisterCount,
    Published,
    ForeignRegisterCount,
}
