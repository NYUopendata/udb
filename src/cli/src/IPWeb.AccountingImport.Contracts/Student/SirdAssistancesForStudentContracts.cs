using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Contracts.Student;

[DataContract("student.sird_assistances_for_student.request")]
public sealed record SirdAssistancesForStudentImportRequest(string FilePath, string? SheetName,
    string DataSource, ReportPersistenceTarget Target = ReportPersistenceTarget.Json, string? OutputPath = null, string? SourceProfile = null, string? SourceManifestPath = null);

[DataContract("student.sird_assistances_for_student.validated_source")]
public sealed record SirdAssistancesForStudentValidatedSource(SourceWorkbook Source, IReadOnlyDictionary<string, int> Headers);

[DataContract("student.sird_assistances_for_student.values")]
public sealed record SirdAssistancesForStudentValues(int Count, decimal MoeDollar, decimal SchoolDollar);

[DataContract("student.sird_assistances_for_student.ruled_row")]
public sealed record SirdAssistancesForStudentRuledRow(int SourceRowNumber, string ReportMasterKey,
    string DataSource, string UniversityKey, string MeasuresKind,
    SirdAssistancesForStudentValues Male, SirdAssistancesForStudentValues Female, int? PeriodYear = null, int? PeriodSemester = null);

[DataContract("student.sird_assistances_for_student.target_row")]
public sealed record SirdAssistancesForStudentRow(int SourceRowNumber, string ReportMasterKey,
    string DataSource, string UniversityKey, string MeasuresKind, string Gender, int Count, decimal MoeDollar, decimal SchoolDollar, int? PeriodYear = null, int? PeriodSemester = null);

[DataContract("student.sird_assistances_for_student.write_row")]
public sealed record SirdAssistancesForStudentWriteRow(int RptSeq, string TemporaryKey, int SerialKey,
    string ReportMasterKey, string DataSource, string UniversityKey, string MeasuresKind,
    string Gender, int Count, decimal MoeDollar, decimal SchoolDollar,
    string HaveData, string Active, string TransactionUserKey, int TransactionUserSerialKey, int? PeriodYear = null, int? PeriodSemester = null);

[DataContract("student.sird_assistances_for_student.write_plan")]
public sealed record SirdAssistancesForStudentWritePlan(string TableName, bool DryRun,
    IReadOnlyList<SirdAssistancesForStudentWriteRow> Rows);

[DataContract("student.sird_assistances_for_student.persistence_result")]
public sealed record SirdAssistancesForStudentPersistenceResult(string Provider, int PreparedRowCount,
    int CommittedRowCount, bool HasDatabaseSideEffects, string? ArtifactPath = null);

[DataContract("student.sird_assistances_for_student.commit_result")]
public sealed record SirdAssistancesForStudentCommitResult(SirdAssistancesForStudentWritePlan WritePlan,
    SirdAssistancesForStudentPersistenceResult Persistence);

[DataContract("student.sird_assistances_for_student.outcome")]
public sealed record SirdAssistancesForStudentImportOutcome(bool Success, string TableName,
    int SourceRowCount, int PreparedRowCount, IReadOnlyList<StageTrace> StageTraces,
    IReadOnlyList<ValidationIssue> Issues, SirdAssistancesForStudentPersistenceResult? Persistence);

public interface ISirdAssistancesForStudentPersistence
{
    SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request);
}
