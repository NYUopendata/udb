using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_joint_dual_degree_students_statistics.import_request")]
public sealed record SirdJointDualDegreeStudentsStatisticsImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdJointDualDegreeStudentsStatisticsPersistenceTarget Target = SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_joint_dual_degree_students_statistics.persistence_target")]
public enum SirdJointDualDegreeStudentsStatisticsPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_joint_dual_degree_students_statistics.source_workbook")]
public sealed record SirdJointDualDegreeStudentsStatisticsSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_joint_dual_degree_students_statistics.worksheet_row")]
public sealed record SirdJointDualDegreeStudentsStatisticsWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_joint_dual_degree_students_statistics.validated_source")]
public sealed record SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook(
    SirdJointDualDegreeStudentsStatisticsSourceWorkbook Source,
    IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, int> HeaderMap);

[DataContract("student.sird_joint_dual_degree_students_statistics.raw_row")]
public sealed record SirdJointDualDegreeStudentsStatisticsRawRow(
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
    string Degree,
    string NativeMaleCount,
    string NativeFemaleCount,
    string OppositeMaleCount,
    string OppositeFemaleCount,
    string TotalNativeMaleCount,
    string TotalNativeFemaleCount,
    string TotalOppositeMaleCount,
    string TotalOppositeFemaleCount,
    string UnitCategory);

[DataContract("student.sird_joint_dual_degree_students_statistics.normalized_row")]
public sealed record SirdJointDualDegreeStudentsStatisticsRow(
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
    string Area,
    string CooperationName,
    string CooperationEnglishName,
    string Degree,
    int NativeMaleCount,
    int NativeFemaleCount,
    int OppositeMaleCount,
    int OppositeFemaleCount,
    int TotalNativeMaleCount,
    int TotalNativeFemaleCount,
    int TotalOppositeMaleCount,
    int TotalOppositeFemaleCount);

[DataContract("student.sird_joint_dual_degree_students_statistics.batch")]
public sealed record SirdJointDualDegreeStudentsStatisticsBatch(
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsBatchRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

[DataContract("student.sird_joint_dual_degree_students_statistics.batch_row")]
public sealed record SirdJointDualDegreeStudentsStatisticsBatchRow(
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Area,
    string CooperationName,
    string CooperationEnglishName,
    string Degree,
    string Gender,
    int NativeCount,
    int OppositeCount,
    int TotalNativeCount,
    int TotalOppositeCount)
{
    public string IscedId { get; init; } = string.Empty;
    public string ExternalDepartmentId { get; init; } = string.Empty;
}

[DataContract("student.sird_joint_dual_degree_students_statistics.write_plan")]
public sealed record SirdJointDualDegreeStudentsStatisticsWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode,
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsWritePlanRow> Rows);

[DataContract("student.sird_joint_dual_degree_students_statistics.write_plan_row")]
public sealed record SirdJointDualDegreeStudentsStatisticsWritePlanRow(
    int RptSeq,
    string TemporaryJointDualKey,
    int JointDualSerialKey,
    string ReportMasterKey,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string IscedId,
    string ExternalDepartmentId,
    string DepartmentId,
    string DepartmentName,
    string SystemId,
    string Area,
    string CooperationName,
    string CooperationEnglishName,
    string Degree,
    string Gender,
    int NativeCount,
    int OppositeCount,
    int TotalNativeCount,
    int TotalOppositeCount,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_joint_dual_degree_students_statistics.commit_input")]
public sealed record SirdJointDualDegreeStudentsStatisticsCommitInput(
    SirdJointDualDegreeStudentsStatisticsWritePlan WritePlan,
    SirdJointDualDegreeStudentsStatisticsImportRequest Request);

[DataContract("student.sird_joint_dual_degree_students_statistics.commit_result")]
public sealed record SirdJointDualDegreeStudentsStatisticsCommitResult(
    SirdJointDualDegreeStudentsStatisticsPersistenceResult Persistence,
    SirdJointDualDegreeStudentsStatisticsWritePlan WritePlan);

[DataContract("student.sird_joint_dual_degree_students_statistics.persistence_result")]
public sealed record SirdJointDualDegreeStudentsStatisticsPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_joint_dual_degree_students_statistics.json_artifact")]
public sealed record SirdJointDualDegreeStudentsStatisticsJsonArtifact(
    string Schema,
    SirdJointDualDegreeStudentsStatisticsPersistenceResult Persistence,
    SirdJointDualDegreeStudentsStatisticsWritePlan WritePlan);

[DataContract("student.sird_joint_dual_degree_students_statistics.import_outcome")]
public sealed record SirdJointDualDegreeStudentsStatisticsImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsStageTrace> StageTraces,
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsValidationIssue> Issues,
    SirdJointDualDegreeStudentsStatisticsPersistenceResult? Persistence);

public interface ISirdJointDualDegreeStudentsStatisticsPersistence
{
    SirdJointDualDegreeStudentsStatisticsPersistenceResult Commit(
        SirdJointDualDegreeStudentsStatisticsWritePlan writePlan,
        SirdJointDualDegreeStudentsStatisticsImportRequest request);
}

[DataContract("student.sird_joint_dual_degree_students_statistics.stage_trace")]
public sealed record SirdJointDualDegreeStudentsStatisticsStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_joint_dual_degree_students_statistics.validation_issue")]
public sealed record SirdJointDualDegreeStudentsStatisticsValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_joint_dual_degree_students_statistics.field")]
public enum SirdJointDualDegreeStudentsStatisticsField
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
    Degree,
    NativeMaleCount,
    NativeFemaleCount,
    OppositeMaleCount,
    OppositeFemaleCount,
    TotalNativeMaleCount,
    TotalNativeFemaleCount,
    TotalOppositeMaleCount,
    TotalOppositeFemaleCount,
    UnitCategory,
}
