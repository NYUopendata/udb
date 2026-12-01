using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_student_retention_rate_statistics.import_request")]
public sealed record StatStudentRetentionRateStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StatStudentRetentionRateStatisticsPersistenceTarget Target = StatStudentRetentionRateStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.stat_student_retention_rate_statistics.persistence_target")]
public enum StatStudentRetentionRateStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.stat_student_retention_rate_statistics.source_workbook")]
public sealed record StatStudentRetentionRateStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StatStudentRetentionRateStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.stat_student_retention_rate_statistics.worksheet_row")]
public sealed record StatStudentRetentionRateStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.stat_student_retention_rate_statistics.validated_source")]
public sealed record StatStudentRetentionRateStatisticsValidatedSourceWorkbook(
    StatStudentRetentionRateStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, int> HeaderMap);

[DataContract("student.stat_student_retention_rate_statistics.raw_row")]
public sealed record StatStudentRetentionRateStatisticsRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string? RetentionRateBachelorDay,
    string? RetentionRateBachelorNight,
    string? RetentionRateAssociateDay,
    string? RetentionRateAssociateNight,
    string? RetentionRateFiveYear,
    string? ExFreshmanBachelorDay,
    string? ExFreshmanBachelorNight,
    string? ExFreshmanAssociateDay,
    string? ExFreshmanAssociateNight,
    string? ExFreshmanFiveYear,
    string? CurrentSophomoreBachelorDay,
    string? CurrentSophomoreBachelorNight,
    string? CurrentSophomoreAssociateDay,
    string? CurrentSophomoreAssociateNight,
    string? CurrentSophomoreFiveYear);

[DataContract("student.stat_student_retention_rate_statistics.system_kind")]
public enum StatStudentRetentionSystemKind
{
    BachelorDay,
    BachelorNight,
    AssociateDay,
    AssociateNight,
    FiveYear,
}

[DataContract("student.stat_student_retention_rate_statistics.system_metrics")]
public sealed record StatStudentRetentionSystemMetrics(
    StatStudentRetentionSystemKind Kind,
    int ExFreshman,
    int CurrentSophomore,
    decimal RetentionPercent);

[DataContract("student.stat_student_retention_rate_statistics.ruled_row")]
public sealed record StatStudentRetentionRateStatisticsRuledRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    IReadOnlyList<StatStudentRetentionSystemMetrics> Systems);

[DataContract("student.stat_student_retention_rate_statistics.normalized_row")]
public sealed record StatStudentRetentionRateStatisticsRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    string Dns,
    string Level,
    string SystemId,
    int ExFreshman,
    int CurrentSophomore,
    decimal ExRetentionRate);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("student.stat_student_retention_rate_statistics.diagnostic")]
public sealed record StatStudentRetentionRateStatisticsDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.stat_student_retention_rate_statistics.batch")]
public sealed record StatStudentRetentionRateStatisticsBatch(
    IReadOnlyList<StatStudentRetentionRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatStudentRetentionRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_student_retention_rate_statistics.write_plan")]
public sealed record StatStudentRetentionRateStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StatStudentRetentionRateStatisticsWritePlanRow> Rows,
    IReadOnlyList<StatStudentRetentionRateStatisticsDiagnostic>? Diagnostics = null);

[DataContract("student.stat_student_retention_rate_statistics.write_plan_row")]
public sealed record StatStudentRetentionRateStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryStudentRetentionRateKey,
    int StudentRetentionRateSerialKey,
    string RptMstKey,
    string DataSource,
    string UniversityKey,
    string Dns,
    string Level,
    string SystemId,
    int ExFreshman,
    int CurrentSophomore,
    decimal ExRetentionRate,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.stat_student_retention_rate_statistics.commit_input")]
public sealed record StatStudentRetentionRateStatisticsCommitInput(
    StatStudentRetentionRateStatisticsWritePlan WritePlan,
    StatStudentRetentionRateStatisticsImportRequest Request);

[DataContract("student.stat_student_retention_rate_statistics.commit_result")]
public sealed record StatStudentRetentionRateStatisticsCommitResult(
    StatStudentRetentionRateStatisticsPersistenceResult Persistence,
    StatStudentRetentionRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_student_retention_rate_statistics.persistence_result")]
public sealed record StatStudentRetentionRateStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.stat_student_retention_rate_statistics.json_artifact")]
public sealed record StatStudentRetentionRateStatisticsJsonArtifact(
    string Schema,
    StatStudentRetentionRateStatisticsPersistenceResult Persistence,
    StatStudentRetentionRateStatisticsWritePlan WritePlan);

[DataContract("student.stat_student_retention_rate_statistics.import_outcome")]
public sealed record StatStudentRetentionRateStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StatStudentRetentionRateStatisticsStageTrace> StageTraces,
    IReadOnlyList<StatStudentRetentionRateStatisticsValidationIssue> Issues,
    StatStudentRetentionRateStatisticsPersistenceResult? Persistence,
    IReadOnlyList<StatStudentRetentionRateStatisticsDiagnostic>? Diagnostics = null);

public interface IStatStudentRetentionRateStatisticsPersistence
{
    StatStudentRetentionRateStatisticsPersistenceResult Commit(
        StatStudentRetentionRateStatisticsWritePlan writePlan,
        StatStudentRetentionRateStatisticsImportRequest request);
}

[DataContract("student.stat_student_retention_rate_statistics.stage_trace")]
public sealed record StatStudentRetentionRateStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.stat_student_retention_rate_statistics.validation_issue")]
public sealed record StatStudentRetentionRateStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.stat_student_retention_rate_statistics.field")]
public enum StatStudentRetentionRateStatisticsField
{
    Year,
    Semester,
    UniversityId,
    RetentionRateBachelorDay,
    RetentionRateBachelorNight,
    RetentionRateAssociateDay,
    RetentionRateAssociateNight,
    RetentionRateFiveYear,
    ExFreshmanBachelorDay,
    ExFreshmanBachelorNight,
    ExFreshmanAssociateDay,
    ExFreshmanAssociateNight,
    ExFreshmanFiveYear,
    CurrentSophomoreBachelorDay,
    CurrentSophomoreBachelorNight,
    CurrentSophomoreAssociateDay,
    CurrentSophomoreAssociateNight,
    CurrentSophomoreFiveYear,
}
