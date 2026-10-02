using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.studb_dropout_status.importrequest")]
public sealed record StudbDropoutImportRequest(string FilePath, string? SheetName, int AcademicYear, ReportPersistenceTarget Target = ReportPersistenceTarget.Json, string? OutputPath = null);

[DataContract("student.studb_dropout_status.sourceworkbook")]
public sealed record StudbDropoutSourceWorkbook(SourceWorkbook Source, int AcademicYear);

[DataContract("student.studb_dropout_status.validatedsource")]
public sealed record StudbDropoutValidatedSource(StudbDropoutSourceWorkbook Source, IReadOnlyDictionary<string, int> Headers);

[DataContract("student.studb_dropout_status.counts")]
public sealed record StudbDropoutCounts(int TotalDropOutByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree);

[DataContract("student.studb_dropout_status.ruledrow")]
public sealed record StudbDropoutRuledRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, string EducationSystemId, StudbDropoutCounts Counts);

[DataContract("student.studb_dropout_status.row")]
public sealed record StudbDropoutRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, string EducationSystemId, int TotalDropOutByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree);

[DataContract("student.studb_dropout_status.writerow")]
public sealed record StudbDropoutWriteRow(int RptSeq, int Year, string DataSource, string UniversityKey, string EducationSystemId, int TotalDropOutByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree, string Active, string TransactionUserKey, int TransactionUserSerialKey);

[DataContract("student.studb_dropout_status.writeplan")]
public sealed record StudbDropoutWritePlan(string TableName, bool DryRun, IReadOnlyList<StudbDropoutWriteRow> Rows);

[DataContract("student.studb_dropout_status.persistenceresult")]
public sealed record StudbDropoutPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);

[DataContract("student.studb_dropout_status.commitresult")]
public sealed record StudbDropoutCommitResult(StudbDropoutWritePlan WritePlan, StudbDropoutPersistenceResult Persistence);

[DataContract("student.studb_dropout_status.importoutcome")]
public sealed record StudbDropoutImportOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, StudbDropoutPersistenceResult? Persistence);

public interface IStudbDropoutPersistence
{
    StudbDropoutPersistenceResult Commit(StudbDropoutWritePlan plan, StudbDropoutImportRequest request);
}
