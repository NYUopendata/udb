using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.student_internship_institution.import_request")]
public sealed record StudentInternshipInstitutionImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    StudentInternshipInstitutionPersistenceTarget Target = StudentInternshipInstitutionPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceProfile = null,
    string? DataSource = null,
    string? SourceManifestPath = null,
    string? ConfigPath = null);

[DataContract("student.student_internship_institution.persistence_target")]
public enum StudentInternshipInstitutionPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.student_internship_institution.source_workbook")]
public sealed record StudentInternshipInstitutionSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<StudentInternshipInstitutionWorksheetRow> Rows,
    string SourceShape,
    string? SourceProfile = null,
    string? DataSource = null)
{
    public IReadOnlyDictionary<int, StudentInternshipInstitutionOriginalRow> OriginalRows { get; init; } = new Dictionary<int, StudentInternshipInstitutionOriginalRow>();
}

public sealed record StudentInternshipInstitutionOriginalRow(string Path, string Sheet, int RowNumber, IReadOnlyList<string> Cells);

[DataContract("student.student_internship_institution.worksheet_row")]
public sealed record StudentInternshipInstitutionWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.student_internship_institution.validated_source")]
public sealed record StudentInternshipInstitutionValidatedSourceWorkbook(
    StudentInternshipInstitutionSourceWorkbook Source,
    IReadOnlyDictionary<StudentInternshipInstitutionField, int> HeaderMap);

[DataContract("student.student_internship_institution.raw_row")]
public sealed record StudentInternshipInstitutionRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemName,
    string Industry,
    string InstitutionCount,
    string LaborInsurance,
    string InternshipInsurance,
    string BothInsurances,
    string NoInsurance,
    string Salary,
    string Scholarship,
    string Allowance,
    string None);

[DataContract("student.student_internship_institution.equity_count")]
public sealed record StudentInternshipInstitutionEquityCount(
    int ParentIndex,
    string Equity,
    string Item,
    int Count);

[DataContract("student.student_internship_institution.ruled_row")]
public sealed record StudentInternshipInstitutionRuledRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Industry,
    int InstitutionCount,
    string Id,
    int LaborInsurance,
    int InternshipInsurance,
    int BothInsurances,
    int NoInsurance,
    int Salary,
    int Scholarship,
    int Allowance,
    int None);

[DataContract("student.student_internship_institution.normalized_row")]
public sealed record StudentInternshipInstitutionRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Industry,
    int InstitutionCount,
    string Id);

[DataContract("student.student_internship_institution.batch")]
public sealed record StudentInternshipInstitutionBatch(
    IReadOnlyList<StudentInternshipInstitutionRow> Rows,
    IReadOnlyList<StudentInternshipInstitutionEquityCount> EquityRows,
    string UniversityResolutionMode);

[DataContract("student.student_internship_institution.write_plan")]
public sealed record StudentInternshipInstitutionWritePlan(
    string PrimaryTableName,
    string DetailTableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<StudentInternshipInstitutionWritePlanInstitutionRow> InstitutionRows,
    IReadOnlyList<StudentInternshipInstitutionWritePlanEquityRow> EquityRows);

[DataContract("student.student_internship_institution.write_plan_institution_row")]
public sealed record StudentInternshipInstitutionWritePlanInstitutionRow(
    int RptSeq,
    int SerialNumber,
    string Id,
    string Year,
    string DataSource,
    string UniversityKey,
    string DepartmentId,
    string DepartmentName,
    string SchoolSystemId,
    string Industry,
    int Count,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("student.student_internship_institution.write_plan_equity_row")]
public sealed record StudentInternshipInstitutionWritePlanEquityRow(
    int RptSeq,
    int SerialNumber,
    string InternshipId,
    string Equity,
    string Item,
    int Count,
    string Active,
    string TransactionUser,
    int TransactionUserSerialKey);

[DataContract("student.student_internship_institution.commit_input")]
public sealed record StudentInternshipInstitutionCommitInput(
    StudentInternshipInstitutionWritePlan WritePlan,
    StudentInternshipInstitutionImportRequest Request);

[DataContract("student.student_internship_institution.commit_result")]
public sealed record StudentInternshipInstitutionCommitResult(
    StudentInternshipInstitutionPersistenceResult Persistence,
    StudentInternshipInstitutionWritePlan WritePlan);

[DataContract("student.student_internship_institution.persistence_result")]
public sealed record StudentInternshipInstitutionPersistenceResult(
    string Provider,
    string PrimaryTableName,
    string DetailTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.student_internship_institution.json_artifact")]
public sealed record StudentInternshipInstitutionJsonArtifact(
    string Schema,
    StudentInternshipInstitutionPersistenceResult Persistence,
    StudentInternshipInstitutionWritePlan WritePlan);

[DataContract("student.student_internship_institution.import_outcome")]
public sealed record StudentInternshipInstitutionImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<StudentInternshipInstitutionStageTrace> StageTraces,
    IReadOnlyList<StudentInternshipInstitutionValidationIssue> Issues,
    StudentInternshipInstitutionPersistenceResult? Persistence)
{
    public int DiagnosticCount { get; init; }
    public string? DiagnosticArtifactPath { get; init; }
    public IReadOnlyList<StudentInternshipInstitutionSourceGroup> SourceGroups { get; init; } = [];
}

public sealed record StudentInternshipInstitutionSourceGroup(string ParentId, IReadOnlyList<int> SourceRows);
public sealed record StudentInternshipInstitutionDiagnostic(
    int SourceRowNumber, string? Field, string OriginalValue, int? ImportedValue,
    string Reason, string Severity, IReadOnlyList<string> OriginalCells)
{
    public string? OriginalSourcePath { get; init; }
    public string? OriginalSourceSheet { get; init; }
    public int? OriginalSourceRowNumber { get; init; }
    public IReadOnlyList<string>? OriginalSourceCells { get; init; }
}

public interface IStudentInternshipInstitutionPersistence
{
    StudentInternshipInstitutionPersistenceResult Commit(
        StudentInternshipInstitutionWritePlan writePlan,
        StudentInternshipInstitutionImportRequest request);
}

[DataContract("student.student_internship_institution.stage_trace")]
public sealed record StudentInternshipInstitutionStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.student_internship_institution.validation_issue")]
public sealed record StudentInternshipInstitutionValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.student_internship_institution.field")]
public enum StudentInternshipInstitutionField
{
    Year,
    UniversityId,
    DepartmentId,
    DepartmentName,
    EducationSystemName,
    Industry,
    InstitutionCount,
    LaborInsurance,
    InternshipInsurance,
    BothInsurances,
    NoInsurance,
    Salary,
    Scholarship,
    Allowance,
    None,
}
