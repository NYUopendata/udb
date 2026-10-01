using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.studb_suspension_status.importrequest")]
public sealed record StudbSuspensionImportRequest(string FilePath, string? SheetName, int AcademicYear, ReportPersistenceTarget Target = ReportPersistenceTarget.Json, string? OutputPath = null);

[DataContract("student.studb_suspension_status.sourceworkbook")]
public sealed record StudbSuspensionSourceWorkbook(SourceWorkbook Source, int AcademicYear);

[DataContract("student.studb_suspension_status.validatedsource")]
public sealed record StudbSuspensionValidatedSource(StudbSuspensionSourceWorkbook Source, IReadOnlyDictionary<string, int> Headers);

[DataContract("student.studb_suspension_status.counts")]
public sealed record StudbSuspensionCounts(int TotalSuspensionByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree);

[DataContract("student.studb_suspension_status.ruledrow")]
public sealed record StudbSuspensionRuledRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, string EducationSystemId, StudbSuspensionCounts Counts);

[DataContract("student.studb_suspension_status.row")]
public sealed record StudbSuspensionRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, string EducationSystemId, int TotalSuspensionByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree);

[DataContract("student.studb_suspension_status.writerow")]
public sealed record StudbSuspensionWriteRow(int RptSeq, int Year, string DataSource, string UniversityKey, string EducationSystemId, int TotalSuspensionByYear, int OriginalSchool, int OtherSchool, int NotStudying, int OriginalSameDegree, int OriginalDifferentDegree, int OtherSameDegree, int OtherDifferentDegree, string Active, string TransactionUserKey, int TransactionUserSerialKey);

[DataContract("student.studb_suspension_status.writeplan")]
public sealed record StudbSuspensionWritePlan(string TableName, bool DryRun, IReadOnlyList<StudbSuspensionWriteRow> Rows);

[DataContract("student.studb_suspension_status.persistenceresult")]
public sealed record StudbSuspensionPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);

[DataContract("student.studb_suspension_status.commitresult")]
public sealed record StudbSuspensionCommitResult(StudbSuspensionWritePlan WritePlan, StudbSuspensionPersistenceResult Persistence);

[DataContract("student.studb_suspension_status.importoutcome")]
public sealed record StudbSuspensionImportOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, StudbSuspensionPersistenceResult? Persistence);

public interface IStudbSuspensionPersistence
{
    StudbSuspensionPersistenceResult Commit(StudbSuspensionWritePlan plan, StudbSuspensionImportRequest request);
}
