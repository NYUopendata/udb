using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.student_internship_situation.import_request")]
public sealed record StudentInternshipSituationImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StudentInternshipSituationPersistenceTarget Target = StudentInternshipSituationPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceProfile = null,
    string? SourceManifestPath = null,
    string? ConfigPath = null,
    string? DataSource = null);

[DataContract("student.student_internship_situation.persistence_target")]
public enum StudentInternshipSituationPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.student_internship_situation.source_workbook")]
public sealed record StudentInternshipSituationSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StudentInternshipSituationWorksheetRow> Rows,
    string SourceShape)
{
    public IReadOnlyDictionary<int, StudentInternshipSituationOriginalRow> OriginalRows { get; init; } = new Dictionary<int, StudentInternshipSituationOriginalRow>();
}

public sealed record StudentInternshipSituationOriginalRow(string Path, string Sheet, int RowNumber, IReadOnlyList<string> Cells);
public sealed record StudentInternshipSituationSourceGroup(string Id, IReadOnlyList<int> SourceRows);
public sealed record StudentInternshipSituationDiagnostic(int SourceRowNumber, string? Field, string Reason,
    IReadOnlyList<string> OriginalCells, string? OriginalSourcePath, string? OriginalSourceSheet,
    int? OriginalSourceRowNumber, IReadOnlyList<string>? OriginalSourceCells);

[DataContract("student.student_internship_situation.worksheet_row")]
public sealed record StudentInternshipSituationWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.student_internship_situation.validated_source")]
public sealed record StudentInternshipSituationValidatedSourceWorkbook(
    StudentInternshipSituationSourceWorkbook Source,
    IReadOnlyDictionary<StudentInternshipSituationField, int> HeaderMap);

[DataContract("student.student_internship_situation.raw_row")]
public sealed record StudentInternshipSituationRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemName,
    string WinterMaleCount,
    string WinterFemaleCount,
    string WinterTotalHours,
    string SummerMaleCount,
    string SummerFemaleCount,
    string SummerTotalHours,
    string SemesterMaleCount,
    string SemesterFemaleCount,
    string SemesterTotalHours,
    string InSemesterMaleCount,
    string InSemesterFemaleCount,
    string InSemesterTotalHours,
    string YearMaleCount,
    string YearFemaleCount,
    string YearTotalHours);

[DataContract("student.student_internship_situation.period_stat_count")]
public sealed record StudentInternshipSituationPeriodStatCount(
    int ParentIndex,
    string Internship,
    string Gender,
    int Count);

[DataContract("student.student_internship_situation.period_hour")]
public sealed record StudentInternshipSituationPeriodHour(
    int ParentIndex,
    string Internship,
    decimal TotalHour);

[DataContract("student.student_internship_situation.ruled_row")]
public sealed record StudentInternshipSituationRuledRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Id,
    int WinterMaleCount,
    int WinterFemaleCount,
    int SummerMaleCount,
    int SummerFemaleCount,
    int SemesterMaleCount,
    int SemesterFemaleCount,
    int InSemesterMaleCount,
    int InSemesterFemaleCount,
    int YearMaleCount,
    int YearFemaleCount,
    decimal WinterTotalHours,
    decimal SummerTotalHours,
    decimal SemesterTotalHours,
    decimal InSemesterTotalHours,
    decimal YearTotalHours);

[DataContract("student.student_internship_situation.normalized_row")]
public sealed record StudentInternshipSituationRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Id);

[DataContract("student.student_internship_situation.batch")]
public sealed record StudentInternshipSituationBatch(
    IReadOnlyList<StudentInternshipSituationRow> Rows,
    IReadOnlyList<StudentInternshipSituationPeriodStatCount> StatRows,
    IReadOnlyList<StudentInternshipSituationPeriodHour> HourRows,
    string UniversityResolutionMode);

[DataContract("student.student_internship_situation.write_plan")]
public sealed record StudentInternshipSituationWritePlan(
    string PrimaryTableName,
    string StatsTableName,
    string HoursTableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StudentInternshipSituationWritePlanSituationRow> SituationRows,
    IReadOnlyList<StudentInternshipSituationWritePlanStatRow> StatRows,
    IReadOnlyList<StudentInternshipSituationWritePlanHourRow> HourRows);

[DataContract("student.student_internship_situation.write_plan_situation_row")]
public sealed record StudentInternshipSituationWritePlanSituationRow(
    int RptSeq,
    int SerialNumber,
    string Id,
    string Year,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("student.student_internship_situation.write_plan_stat_row")]
public sealed record StudentInternshipSituationWritePlanStatRow(
    int RptSeq,
    int SerialNumber,
    string SituationId,
    string Internship,
    string Gender,
    int Count,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("student.student_internship_situation.write_plan_hour_row")]
public sealed record StudentInternshipSituationWritePlanHourRow(
    int RptSeq,
    int SerialNumber,
    string SituationId,
    string Internship,
    decimal TotalHour,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("student.student_internship_situation.commit_input")]
public sealed record StudentInternshipSituationCommitInput(
    StudentInternshipSituationWritePlan WritePlan,
    StudentInternshipSituationImportRequest Request);

[DataContract("student.student_internship_situation.commit_result")]
public sealed record StudentInternshipSituationCommitResult(
    StudentInternshipSituationPersistenceResult Persistence,
    StudentInternshipSituationWritePlan WritePlan);

[DataContract("student.student_internship_situation.persistence_result")]
public sealed record StudentInternshipSituationPersistenceResult(
    string Provider,
    string PrimaryTableName,
    string StatsTableName,
    string HoursTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.student_internship_situation.json_artifact")]
public sealed record StudentInternshipSituationJsonArtifact(
    string Schema,
    StudentInternshipSituationPersistenceResult Persistence,
    StudentInternshipSituationWritePlan WritePlan);

[DataContract("student.student_internship_situation.import_outcome")]
public sealed record StudentInternshipSituationImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StudentInternshipSituationStageTrace> StageTraces,
    IReadOnlyList<StudentInternshipSituationValidationIssue> Issues,
    StudentInternshipSituationPersistenceResult? Persistence)
{
    public int DiagnosticCount { get; init; }
    public string? DiagnosticArtifactPath { get; init; }
    public IReadOnlyList<StudentInternshipSituationSourceGroup> SourceGroups { get; init; } = [];
}

public interface IStudentInternshipSituationPersistence
{
    StudentInternshipSituationPersistenceResult Commit(
        StudentInternshipSituationWritePlan writePlan,
        StudentInternshipSituationImportRequest request);
}

[DataContract("student.student_internship_situation.stage_trace")]
public sealed record StudentInternshipSituationStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.student_internship_situation.validation_issue")]
public sealed record StudentInternshipSituationValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.student_internship_situation.field")]
public enum StudentInternshipSituationField
{
    Year,
    UniversityId,
    DepartmentId,
    DepartmentName,
    EducationSystemName,
    WinterMaleCount,
    WinterFemaleCount,
    WinterTotalHours,
    SummerMaleCount,
    SummerFemaleCount,
    SummerTotalHours,
    SemesterMaleCount,
    SemesterFemaleCount,
    SemesterTotalHours,
    InSemesterMaleCount,
    InSemesterFemaleCount,
    InSemesterTotalHours,
    YearMaleCount,
    YearFemaleCount,
    YearTotalHours,
}
