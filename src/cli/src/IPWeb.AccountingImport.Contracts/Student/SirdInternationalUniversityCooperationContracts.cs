using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_international_university_cooperation.import_request")]
public sealed record SirdInternationalUniversityCooperationImportRequest(
    string FilePath,
    string? SheetName,
    bool DryRun,
    string OutputFormat,
    SirdInternationalUniversityCooperationPersistenceTarget Target = SirdInternationalUniversityCooperationPersistenceTarget.Json,
    string? OutputPath = null,
    string? SourceManifestPath = null);

[DataContract("student.sird_international_university_cooperation.persistence_target")]
public enum SirdInternationalUniversityCooperationPersistenceTarget
{
    Json,
    Mssql,
}

[DataContract("student.sird_international_university_cooperation.source_workbook")]
public sealed record SirdInternationalUniversityCooperationSourceWorkbook(
    string FilePath,
    string SheetName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<SirdInternationalUniversityCooperationWorksheetRow> Rows,
    string SourceShape);

[DataContract("student.sird_international_university_cooperation.worksheet_row")]
public sealed record SirdInternationalUniversityCooperationWorksheetRow(
    int RowNumber,
    IReadOnlyList<string> Cells);

[DataContract("student.sird_international_university_cooperation.validated_source")]
public sealed record SirdInternationalUniversityCooperationValidatedSourceWorkbook(
    SirdInternationalUniversityCooperationSourceWorkbook Source,
    IReadOnlyDictionary<SirdInternationalUniversityCooperationField, int> HeaderMap);

[DataContract("student.sird_international_university_cooperation.raw_row")]
public sealed record SirdInternationalUniversityCooperationRawRow(
    int SourceRowNumber,
    string Year,
    string UniversityId,
    string UniversityName,
    string NationId,
    string NationName,
    string PartnerCount,
    string DualDegreeCount,
    string ExchangeProgrammeCount,
    string ExchangeProgrammeAmount);

[DataContract("student.sird_international_university_cooperation.ruled_source_row")]
public sealed record SirdInternationalUniversityCooperationRuledRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string NationId,
    int PartnerCount,
    int DualDegreeCount,
    int ExchangeProgrammeCount,
    int ExchangeProgrammeAmount);

[DataContract("student.sird_international_university_cooperation.normalized_row")]
public sealed record SirdInternationalUniversityCooperationRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string NationId,
    string ItemType,
    int Count);

[DataContract("student.sird_international_university_cooperation.batch")]
public sealed record SirdInternationalUniversityCooperationBatch(
    IReadOnlyList<SirdInternationalUniversityCooperationRow> Rows,
    string UniversityResolutionMode);

[DataContract("student.sird_international_university_cooperation.write_plan")]
public sealed record SirdInternationalUniversityCooperationWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<SirdInternationalUniversityCooperationWritePlanRow> Rows);

[DataContract("student.sird_international_university_cooperation.write_plan_row")]
public sealed record SirdInternationalUniversityCooperationWritePlanRow(
    int RptSeq,
    string TemporaryCooperationKey,
    int CooperationSerialKey,
    int Year,
    string DataSource,
    string UniversityKey,
    string NationId,
    int Count,
    string HaveData,
    string Active,
    string TransactionUserKey,
    int TransactionUserSerialKey,
    string ItemType);

[DataContract("student.sird_international_university_cooperation.commit_input")]
public sealed record SirdInternationalUniversityCooperationCommitInput(
    SirdInternationalUniversityCooperationWritePlan WritePlan,
    SirdInternationalUniversityCooperationImportRequest Request);

[DataContract("student.sird_international_university_cooperation.commit_result")]
public sealed record SirdInternationalUniversityCooperationCommitResult(
    SirdInternationalUniversityCooperationPersistenceResult Persistence,
    SirdInternationalUniversityCooperationWritePlan WritePlan);

[DataContract("student.sird_international_university_cooperation.persistence_result")]
public sealed record SirdInternationalUniversityCooperationPersistenceResult(
    string Provider,
    string TableName,
    int PreparedRowCount,
    int CommittedRowCount,
    string? ArtifactPath,
    bool HasDatabaseSideEffects);

[DataContract("student.sird_international_university_cooperation.json_artifact")]
public sealed record SirdInternationalUniversityCooperationJsonArtifact(
    string Schema,
    SirdInternationalUniversityCooperationPersistenceResult Persistence,
    SirdInternationalUniversityCooperationWritePlan WritePlan);

[DataContract("student.sird_international_university_cooperation.import_outcome")]
public sealed record SirdInternationalUniversityCooperationImportOutcome(
    bool Success,
    string TableName,
    int SourceRowCount,
    int PreparedRowCount,
    IReadOnlyList<SirdInternationalUniversityCooperationStageTrace> StageTraces,
    IReadOnlyList<SirdInternationalUniversityCooperationValidationIssue> Issues,
    SirdInternationalUniversityCooperationPersistenceResult? Persistence);

public interface ISirdInternationalUniversityCooperationPersistence
{
    SirdInternationalUniversityCooperationPersistenceResult Commit(
        SirdInternationalUniversityCooperationWritePlan writePlan,
        SirdInternationalUniversityCooperationImportRequest request);
}

[DataContract("student.sird_international_university_cooperation.stage_trace")]
public sealed record SirdInternationalUniversityCooperationStageTrace(
    string Stage,
    int InputCount,
    int OutputCount);

[DataContract("student.sird_international_university_cooperation.validation_issue")]
public sealed record SirdInternationalUniversityCooperationValidationIssue(
    string Code,
    string Message,
    int? SourceRowNumber,
    string? Field);

[DataContract("student.sird_international_university_cooperation.field")]
public enum SirdInternationalUniversityCooperationField
{
    Year,
    UniversityId,
    UniversityName,
    NationId,
    NationName,
    PartnerCount,
    DualDegreeCount,
    ExchangeProgrammeCount,
    ExchangeProgrammeAmount,
}
