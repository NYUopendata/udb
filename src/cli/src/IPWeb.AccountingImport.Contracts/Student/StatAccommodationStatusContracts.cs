using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.stat_accommodation_status.importrequest")]
public sealed record StatAccommodationStatusImportRequest(IReadOnlyList<StatAccommodationStatusSourceFile> Files, ReportPersistenceTarget Target = ReportPersistenceTarget.Json, string? OutputPath = null);

[DataContract("student.stat_accommodation_status.sourcefile")]
public sealed record StatAccommodationStatusSourceFile(string FilePath, string? SheetName, string Grade, string Semester = "1", string? SourceManifestPath = null);

[DataContract("student.stat_accommodation_status.sourceworkbook")]
public sealed record StatAccommodationStatusSourceWorkbook(SourceWorkbook Source, string Grade, string Semester);

[DataContract("student.stat_accommodation_status.validatedsource")]
public sealed record StatAccommodationStatusValidatedSource(StatAccommodationStatusSourceWorkbook Source, IReadOnlyDictionary<string, int> Headers);

[DataContract("student.stat_accommodation_status.values")]
public sealed record StatAccommodationStatusValues(int NumberOfApplicants, int OwnersResidenceMale, int OwnersResidenceFemale, int RentResidenceMale, int RentResidenceFemale, int OutsideResidenceMale, int OutsideResidenceFemale, decimal ResidencePercent);

[DataContract("student.stat_accommodation_status.ruledrow")]
public sealed record StatAccommodationStatusRuledRow(int SourceRowNumber, string ReportMasterKey, string DataSource, string UniversityKey, string CountyId, string Grade, StatAccommodationStatusValues Values);

[DataContract("student.stat_accommodation_status.row")]
public sealed record StatAccommodationStatusRow(int SourceRowNumber, string ReportMasterKey, string DataSource, string UniversityKey, string CountyId, string Grade, int NumberOfApplicants, int OwnersResidenceMale, int OwnersResidenceFemale, int RentResidenceMale, int RentResidenceFemale, int OutsideResidenceMale, int OutsideResidenceFemale, decimal ResidencePercent);

[DataContract("student.stat_accommodation_status.writerow")]
public sealed record StatAccommodationStatusWriteRow(int RptSeq, string TemporaryKey, int SerialKey, string ReportMasterKey, string DataSource, string UniversityKey, string CountyId, string Grade, int NumberOfApplicants, int OwnersResidenceMale, int OwnersResidenceFemale, int RentResidenceMale, int RentResidenceFemale, int OutsideResidenceMale, int OutsideResidenceFemale, decimal ResidencePercent, string HaveData, string Active, string TransactionUserKey, int TransactionUserSerialKey);

[DataContract("student.stat_accommodation_status.writeplan")]
public sealed record StatAccommodationStatusWritePlan(string TableName, bool DryRun, IReadOnlyList<StatAccommodationStatusWriteRow> Rows);

[DataContract("student.stat_accommodation_status.persistenceresult")]
public sealed record StatAccommodationStatusPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);

[DataContract("student.stat_accommodation_status.commitresult")]
public sealed record StatAccommodationStatusCommitResult(StatAccommodationStatusWritePlan WritePlan, StatAccommodationStatusPersistenceResult Persistence);

[DataContract("student.stat_accommodation_status.importoutcome")]
public sealed record StatAccommodationStatusImportOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, StatAccommodationStatusPersistenceResult? Persistence);

public interface IStatAccommodationStatusPersistence
{
    StatAccommodationStatusPersistenceResult Commit(StatAccommodationStatusWritePlan plan, StatAccommodationStatusImportRequest request);
}
