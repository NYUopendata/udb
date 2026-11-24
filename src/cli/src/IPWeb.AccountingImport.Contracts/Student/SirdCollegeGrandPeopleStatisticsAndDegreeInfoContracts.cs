using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.import_request")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget Target = SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.persistence_target")]
public enum SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.source_workbook")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.worksheet_row")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.validated_source")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook Source,
    IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> HeaderMap);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.raw_row")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string DepartmentGroup,
    string DegreeChineseName,
    string DegreeEnglishName,
    string DegreeEnglishShortName,
    string MaleCount,
    string FemaleCount);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.normalized_row")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string DepartmentGroup,
    string DegreeChineseName,
    string DegreeEnglishName,
    string DegreeEnglishShortName,
    int MaleCount,
    int FemaleCount);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.batch")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch(
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic>? Diagnostics = null);

/// <summary>Non-blocking reminder about a row that was handled (e.g. excluded duplicate) without failing the batch.</summary>
[DataContract("student.sird_college_grand_people_statistics_and_degree_info.diagnostic")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic(
    string Code,
    int SourceRowNumber,
    string Field,
    string Message);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.write_plan")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow> Rows,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic>? Diagnostics = null);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.write_plan_row")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow(
    int RptSeq,
    int Year,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string DepartmentGroup,
    string DegreeChineseName,
    string DegreeEnglishName,
    string DegreeEnglishShortName,
    int GraduationMaleCount,
    int GraduationFemaleCount,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.commit_input")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitInput(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan WritePlan,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest Request);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.commit_result")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Persistence,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan WritePlan);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.persistence_result")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.json_artifact")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoJsonArtifact(
    string Schema,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Persistence,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan WritePlan);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.import_outcome")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace> StageTraces,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue> Issues,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult? Persistence,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic>? Diagnostics = null);

public interface ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
{
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan writePlan,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request);
}

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.stage_trace")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.validation_issue")]
public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_college_grand_people_statistics_and_degree_info.field")]
public enum SirdCollegeGrandPeopleStatisticsAndDegreeInfoField
{
    Year,
    UniversityId,
    UniversityName,
    CollegeName,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    DepartmentGroup,
    DegreeChineseName,
    DegreeEnglishName,
    DegreeEnglishShortName,
    MaleCount,
    FemaleCount,
}
