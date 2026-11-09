using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.School;

[DataContract("school.teacher_teaching_ratio.import_request")]
public sealed record TeacherTeachingRatioImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    TeacherTeachingRatioPersistenceTarget Target = TeacherTeachingRatioPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("school.teacher_teaching_ratio.persistence_target")]
public enum TeacherTeachingRatioPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("school.teacher_teaching_ratio.source_workbook")]
public sealed record TeacherTeachingRatioSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<TeacherTeachingRatioWorksheetRow> Rows,
    string SourceShape,
    int? OriginalSourceRowCount = null);

[DataContract("school.teacher_teaching_ratio.worksheet_row")]
public sealed record TeacherTeachingRatioWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("school.teacher_teaching_ratio.validated_source")]
public sealed record TeacherTeachingRatioValidatedSourceWorkbook(
    TeacherTeachingRatioSourceWorkbook Source,
    IReadOnlyDictionary<TeacherTeachingRatioField, int> HeaderMap);

[DataContract("school.teacher_teaching_ratio.raw_row")]
public sealed record TeacherTeachingRatioRawRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string UniversityId,
    string FullTimeTeacherRequiredCourses,
    string FullTimeTeacherElectiveCourses,
    string PartTimeTeacherRequiredCourses,
    string PartTimeTeacherElectiveCourses,
    string FullTimeTeacherAllocationRatio,
    string PartTimeTeacherAllocationRatio);

[DataContract("school.teacher_teaching_ratio.normalized_row")]
public sealed record TeacherTeachingRatioRow(
    int SourceRowNumber,
    string Year,
    string Semester,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string PeriodKey,
    string Id,
    decimal FullTimeTeacherTeachingRatio,
    decimal PartTimeTeacherTeachingRatio,
    int FullTimeTeacherRequiredCourses,
    int FullTimeTeacherElectiveCourses,
    int PartTimeTeacherRequiredCourses,
    int PartTimeTeacherElectiveCourses);

/// <summary>Non-blocking reminder about a source row handled without failing the batch.</summary>
[DataContract("school.teacher_teaching_ratio.diagnostic")]
public sealed record TeacherTeachingRatioDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("school.teacher_teaching_ratio.batch")]
public sealed record TeacherTeachingRatioBatch(
    IReadOnlyList<TeacherTeachingRatioRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<TeacherTeachingRatioDiagnostic>? Diagnostics = null);

[DataContract("school.teacher_teaching_ratio.write_plan")]
public sealed record TeacherTeachingRatioWritePlan(
    string PrimaryTableName,
    string DetailTableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<TeacherTeachingRatioWritePlanRatioRow> RatioRows,
    IReadOnlyList<TeacherTeachingRatioWritePlanAllocationRow> AllocationRows,
    IReadOnlyList<TeacherTeachingRatioDiagnostic>? Diagnostics = null);

[DataContract("school.teacher_teaching_ratio.write_plan_ratio_row")]
public sealed record TeacherTeachingRatioWritePlanRatioRow(
    int RptSeq,
    int SerialNumber,
    string Id,
    string DataSource,
    string PeriodKey,
    string UniversityKey,
    decimal FullTimeTeacherTeachingRatio,
    decimal PartTimeTeacherTeachingRatio,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("school.teacher_teaching_ratio.write_plan_allocation_row")]
public sealed record TeacherTeachingRatioWritePlanAllocationRow(
    int RptSeq,
    int SerialNumber,
    string TeacherCourseId,
    string TeacherType,
    string CourseType,
    int Allocation,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("school.teacher_teaching_ratio.commit_input")]
public sealed record TeacherTeachingRatioCommitInput(
    TeacherTeachingRatioWritePlan WritePlan,
    TeacherTeachingRatioImportRequest Request);

[DataContract("school.teacher_teaching_ratio.commit_result")]
public sealed record TeacherTeachingRatioCommitResult(
    TeacherTeachingRatioPersistenceResult Persistence,
    TeacherTeachingRatioWritePlan WritePlan);

[DataContract("school.teacher_teaching_ratio.persistence_result")]
public sealed record TeacherTeachingRatioPersistenceResult(
    string Provider,
    string PrimaryTableName,
    string DetailTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("school.teacher_teaching_ratio.json_artifact")]
public sealed record TeacherTeachingRatioJsonArtifact(
    string Schema,
    TeacherTeachingRatioPersistenceResult Persistence,
    TeacherTeachingRatioWritePlan WritePlan);

[DataContract("school.teacher_teaching_ratio.import_outcome")]
public sealed record TeacherTeachingRatioImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<TeacherTeachingRatioStageTrace> StageTraces,
    IReadOnlyList<TeacherTeachingRatioValidationIssue> Issues,
    TeacherTeachingRatioPersistenceResult? Persistence,
    IReadOnlyList<TeacherTeachingRatioDiagnostic>? Diagnostics = null);

public interface ITeacherTeachingRatioPersistence
{
    TeacherTeachingRatioPersistenceResult Commit(
        TeacherTeachingRatioWritePlan writePlan,
        TeacherTeachingRatioImportRequest request);
}

[DataContract("school.teacher_teaching_ratio.stage_trace")]
public sealed record TeacherTeachingRatioStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("school.teacher_teaching_ratio.validation_issue")]
public sealed record TeacherTeachingRatioValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("school.teacher_teaching_ratio.field")]
public enum TeacherTeachingRatioField
{
    Year,
    Semester,
    UniversityId,
    FullTimeTeacherRequiredCourses,
    FullTimeTeacherElectiveCourses,
    PartTimeTeacherRequiredCourses,
    PartTimeTeacherElectiveCourses,
    FullTimeTeacherAllocationRatio,
    PartTimeTeacherAllocationRatio,
}
