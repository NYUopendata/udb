using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Teacher;

[DataContract("teacher.stat_teacher_integration.source_row")]
public sealed record StatTeacherIntegrationSourceRow(int SourceRowNumber, string Year, string BuildType, string SchoolType, string UniversityId, string UniversityName, string DepartmentId, string DepartmentName, string Employment, string NationId, string NationName, string Appointment, string Age, string Education, string TeacherType, string Rank, string Gender, string Count);
[DataContract("teacher.stat_teacher_integration.period")]
public sealed record StatTeacherIntegrationPeriod(string PeriodKey, string Year, string Semester);
[DataContract("teacher.stat_teacher_integration.source")]
public sealed record StatTeacherIntegrationSource(SourceWorkbook Workbook, string OriginalSourcePath, IReadOnlyDictionary<string, string?> UniversityKeys, IReadOnlyList<StatTeacherIntegrationPeriod> Periods);
[DataContract("teacher.stat_teacher_integration.validated")]
public sealed record StatTeacherIntegrationValidatedSource(IReadOnlyList<StatTeacherIntegrationSourceRow> Rows, string OriginalSourcePath, IReadOnlyDictionary<string, string?> UniversityKeys, IReadOnlyList<StatTeacherIntegrationPeriod> Periods);
[DataContract("teacher.stat_teacher_integration.business")]
public sealed record StatTeacherIntegrationBusinessRow(int SourceRowNumber, int Year, string? PeriodKey, string DataSource, string? UniversityKey, string DepartmentId, string DepartmentName, string NationId, string Appointment, int Age, string Employment, string Education, string TeacherType, string Rank, string Gender, int Count);
[DataContract("teacher.stat_teacher_integration.target")]
public sealed record StatTeacherIntegrationTargetRow(string? PeriodKey, string DataSource, string? UniversityKey, string DepartmentId, string DepartmentName, string NationId, string Appointment, int Age, string Employment, string Education, string TeacherType, string Rank, string Gender, int Count);
[DataContract("teacher.stat_teacher_integration.write_row")]
public sealed record StatTeacherIntegrationWriteRow(int RptSeq, string TeacherKey, int Serial, StatTeacherIntegrationTargetRow Data, string HaveData, string Active, string User, int UserSerial);
[DataContract("teacher.stat_teacher_integration.plan")]
public sealed record StatTeacherIntegrationWritePlan(string TableName, bool DryRun, IReadOnlyList<StatTeacherIntegrationWriteRow> Rows);
[DataContract("teacher.stat_teacher_integration.persistence")]
public sealed record StatTeacherIntegrationPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);
[DataContract("teacher.stat_teacher_integration.commit")]
public sealed record StatTeacherIntegrationCommitResult(StatTeacherIntegrationWritePlan WritePlan, StatTeacherIntegrationPersistenceResult Persistence);
[DataContract("teacher.stat_teacher_integration.outcome")]
public sealed record StatTeacherIntegrationImportOutcome(bool Success, string TableName, int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces, IReadOnlyList<ValidationIssue> Issues, StatTeacherIntegrationPersistenceResult? Persistence);
public interface IStatTeacherIntegrationPersistence
{
    StatTeacherIntegrationPersistenceResult Commit(StatTeacherIntegrationWritePlan plan, ImportRequest request);
}
