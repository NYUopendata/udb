using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.studb_student_statistics.importrequest")]
public sealed record StudbStudentStatisticsImportRequest(string FilePath, string? SheetName, int AcademicYear, ReportPersistenceTarget Target = ReportPersistenceTarget.Json, string? OutputPath = null);

[DataContract("student.studb_student_statistics.sourceworkbook")]
public sealed record StudbStudentStatisticsSourceWorkbook(SourceWorkbook Source, int AcademicYear);

[DataContract("student.studb_student_statistics.validatedsource")]
public sealed record StudbStudentStatisticsValidatedSource(StudbStudentStatisticsSourceWorkbook Source, IReadOnlyDictionary<string, int> Headers);

[DataContract("student.studb_student_statistics.programcount")]
public sealed record StudbStudentStatisticsProgramCount(string EducationSystemId, int Count);
[DataContract("student.studb_student_statistics.ruledrow")]
public sealed record StudbStudentStatisticsRuledRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, IReadOnlyList<StudbStudentStatisticsProgramCount> Programs);
[DataContract("student.studb_student_statistics.row")]
public sealed record StudbStudentStatisticsRow(int SourceRowNumber, int Year, string DataSource, string UniversityKey, string EducationSystemId, int Count);
[DataContract("student.studb_student_statistics.writerow")]
public sealed record StudbStudentStatisticsWriteRow(int RptSeq, string StudentKey, int StudentSerialKey, int Year, string DataSource, string UniversityKey, string EducationSystemId, int Count, string HaveData, string Active, string TransactionUserKey, int TransactionUserSerialKey);

[DataContract("student.studb_student_statistics.writeplan")]
public sealed record StudbStudentStatisticsWritePlan(string TableName, bool DryRun, IReadOnlyList<StudbStudentStatisticsWriteRow> Rows);

[DataContract("student.studb_student_statistics.persistenceresult")]
public sealed record StudbStudentStatisticsPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);

[DataContract("student.studb_student_statistics.commitresult")]
public sealed record StudbStudentStatisticsCommitResult(StudbStudentStatisticsWritePlan WritePlan, StudbStudentStatisticsPersistenceResult Persistence);

[DataContract("student.studb_student_statistics.importoutcome")]
public sealed record StudbStudentStatisticsImportOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, StudbStudentStatisticsPersistenceResult? Persistence);

public interface IStudbStudentStatisticsPersistence
{
    StudbStudentStatisticsPersistenceResult Commit(StudbStudentStatisticsWritePlan plan, StudbStudentStatisticsImportRequest request);
}
