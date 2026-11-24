using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_graudated_master_and_doctorate_thesis.import_request")]
public sealed record SirdGraudatedMasterAndDoctorateThesisImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdGraudatedMasterAndDoctorateThesisPersistenceTarget Target = SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.persistence_target")]
public enum SirdGraudatedMasterAndDoctorateThesisPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_graudated_master_and_doctorate_thesis.source_workbook")]
public sealed record SirdGraudatedMasterAndDoctorateThesisSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.worksheet_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.validated_source")]
public sealed record SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook(
    SirdGraudatedMasterAndDoctorateThesisSourceWorkbook Source,
    IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, int> HeaderMap);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.raw_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemCode,
    string EducationSystemName,
    string Grouping,
    string GraudatedCount,
    string AcademicResearchEthicsEducationA1,
    string AcademicResearchEthicsEducationA2,
    string AcademicResearchEthicsEducationA3,
    string AcademicResearchEthicsEducationB,
    string ThesisC1,
    string ThesisC2,
    string ThesisC3,
    string ThesisD,
    string ExaminationCommitteeE,
    string ExaminationCommitteeF,
    string ExaminationCommitteeG,
    string ExaminationCommitteeH);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.ruled_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisRuledRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string Grouping,
    decimal GraudatedCount,
    decimal AcademicResearchEthicsEducationA1,
    decimal AcademicResearchEthicsEducationA2,
    decimal AcademicResearchEthicsEducationA3,
    decimal AcademicResearchEthicsEducationB,
    decimal ThesisC1,
    decimal ThesisC2,
    decimal ThesisC3,
    decimal ThesisD,
    decimal ExaminationCommitteeE,
    decimal ExaminationCommitteeF,
    decimal ExaminationCommitteeG,
    decimal ExaminationCommitteeH);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.detail_value")]
public sealed record SirdGraudatedMasterAndDoctorateThesisDetailValue(
    int ParentIndex,
    string DataType,
    string DataItem,
    decimal Value);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.normalized_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisRow(
    int SourceRowNumber,
    string Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string Grouping);

/// <summary>Non-blocking reminder about a source row; the row is still imported.</summary>
[DataContract("student.sird_graudated_master_and_doctorate_thesis.diagnostic")]
public sealed record SirdGraudatedMasterAndDoctorateThesisDiagnostic(string Code, int SourceRowNumber, string Field, string Message);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.batch")]
public sealed record SirdGraudatedMasterAndDoctorateThesisBatch(
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisRow> Rows,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDetailValue> DetailRows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDiagnostic>? Diagnostics = null);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.write_plan")]
public sealed record SirdGraudatedMasterAndDoctorateThesisWritePlan(
    string PrimaryTableName,
    string DetailTableName,
    bool DryRun,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisWritePlanMasterRow> MasterRows,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisWritePlanDetailRow> DetailRows,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDiagnostic>? Diagnostics = null);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.write_plan_master_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisWritePlanMasterRow(
    int RptSeq,
    string TemporaryMasterKey,
    int GraudatedThesisMasterSerialKey,
    string Year,
    string DataSource,
    string UniversityKey,
    string CollegeName,
    string DepartmentId,
    string DepartmentName,
    string EducationSystemId,
    string Grouping,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.write_plan_detail_row")]
public sealed record SirdGraudatedMasterAndDoctorateThesisWritePlanDetailRow(
    int RptSeq,
    string TemporaryDetailKey,
    int GraudatedThesisDetailSerialKey,
    string TemporaryMasterKey,
    string DataType,
    string DataItem,
    decimal Value);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.commit_input")]
public sealed record SirdGraudatedMasterAndDoctorateThesisCommitInput(
    SirdGraudatedMasterAndDoctorateThesisWritePlan WritePlan,
    SirdGraudatedMasterAndDoctorateThesisImportRequest Request);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.commit_result")]
public sealed record SirdGraudatedMasterAndDoctorateThesisCommitResult(
    SirdGraudatedMasterAndDoctorateThesisPersistenceResult Persistence,
    SirdGraudatedMasterAndDoctorateThesisWritePlan WritePlan);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.persistence_result")]
public sealed record SirdGraudatedMasterAndDoctorateThesisPersistenceResult(
    string Provider,
    string PrimaryTableName,
    string DetailTableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.json_artifact")]
public sealed record SirdGraudatedMasterAndDoctorateThesisJsonArtifact(
    string Schema,
    SirdGraudatedMasterAndDoctorateThesisPersistenceResult Persistence,
    SirdGraudatedMasterAndDoctorateThesisWritePlan WritePlan);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.import_outcome")]
public sealed record SirdGraudatedMasterAndDoctorateThesisImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisStageTrace> StageTraces,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisValidationIssue> Issues,
    SirdGraudatedMasterAndDoctorateThesisPersistenceResult? Persistence,
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisDiagnostic>? Diagnostics = null);

public interface ISirdGraudatedMasterAndDoctorateThesisPersistence
{
    SirdGraudatedMasterAndDoctorateThesisPersistenceResult Commit(
        SirdGraudatedMasterAndDoctorateThesisWritePlan writePlan,
        SirdGraudatedMasterAndDoctorateThesisImportRequest request);
}

[DataContract("student.sird_graudated_master_and_doctorate_thesis.stage_trace")]
public sealed record SirdGraudatedMasterAndDoctorateThesisStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.validation_issue")]
public sealed record SirdGraudatedMasterAndDoctorateThesisValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_graudated_master_and_doctorate_thesis.field")]
public enum SirdGraudatedMasterAndDoctorateThesisField
{
    Year,
    UniversityId,
    CollegeName,
    DepartmentId,
    DepartmentName,
    EducationSystemCode,
    EducationSystemName,
    Grouping,
    GraudatedCount,
    AcademicResearchEthicsEducationA1,
    AcademicResearchEthicsEducationA2,
    AcademicResearchEthicsEducationA3,
    AcademicResearchEthicsEducationB,
    ThesisC1,
    ThesisC2,
    ThesisC3,
    ThesisD,
    ExaminationCommitteeE,
    ExaminationCommitteeF,
    ExaminationCommitteeG,
    ExaminationCommitteeH,
}
