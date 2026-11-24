using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

// 學11／研8 國際合作與交流 → SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION（網站使用的表；D12）。
// 輸入、請求、結果型別沿用 SirdInternationalUniversityCooperation*；本檔只定義寫入目標的形狀。

[DataContract("student.sird_international_university_collaboration.ruled_source_row")]
public sealed record SirdInternationalUniversityCollaborationRuledRow(
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityId,
    string UniversityKey,
    string NationId,
    int? PartnerCount,
    int? DualDegreeCount,
    int? ExchangeProgrammeCount,
    string? ExchangeProgrammeAmount);

[DataContract("student.sird_international_university_collaboration.write_plan_row")]
public sealed record SirdInternationalUniversityCollaborationWritePlanRow(
    int RptSeq,
    int SourceRowNumber,
    int Year,
    string DataSource,
    string UniversityKey,
    string NationId,
    string CollaborationItem,
    int? Count,
    string? Nt);

[DataContract("student.sird_international_university_collaboration.write_plan")]
public sealed record SirdInternationalUniversityCollaborationWritePlan(
    string TableName,
    bool DryRun,
    string UniversityResolutionMode,
    IReadOnlyList<SirdInternationalUniversityCollaborationWritePlanRow> Rows);

[DataContract("student.sird_international_university_collaboration.json_artifact")]
public sealed record SirdInternationalUniversityCollaborationJsonArtifact(
    string Schema,
    SirdInternationalUniversityCooperationPersistenceResult Persistence,
    SirdInternationalUniversityCollaborationWritePlan WritePlan);

public interface ISirdInternationalUniversityCollaborationPersistence
{
    SirdInternationalUniversityCooperationPersistenceResult Commit(
        SirdInternationalUniversityCollaborationWritePlan writePlan,
        SirdInternationalUniversityCooperationImportRequest request);
}
