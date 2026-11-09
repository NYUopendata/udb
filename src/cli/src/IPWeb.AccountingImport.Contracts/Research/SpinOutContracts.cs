using System.Collections.Immutable;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Contracts.Research;
[DataContract("research.spin_out.sourcerow")]
public sealed record SpinOutSourceRow(int RowNumber, ImmutableArray<string> Cells)
{
    public string? OriginalSourceSheet { get; init; }
    public ImmutableArray<string> OriginalSourceCells { get; init; } = [];
}
[DataContract("research.spin_out.university")]
public sealed record SpinOutUniversity(string UniversityId, string UniversityKey, string UniversityName, string? EducationSystem, string? BuildType, bool IsOld, string? State);
[DataContract("research.spin_out.source")]
public sealed record SpinOutSource(string OriginalPath, ImmutableArray<string> Headers, ImmutableArray<SpinOutSourceRow> Rows, ImmutableArray<SpinOutUniversity> Universities, bool SupplementMissingUniversities = true);
[DataContract("research.spin_out.validated")]
public sealed record SpinOutValidated(SpinOutSource Source);
[DataContract("research.spin_out.warning")]
public sealed record SpinOutWarning(string Code, string Message, int SourceRow, int Year, string UniversityCode, string Field, string RawValue)
{
    public ImmutableArray<string> OriginalCells { get; init; } = [];
    public string? OriginalSourcePath { get; init; }
    public string? OriginalSourceSheet { get; init; }
    public int? OriginalSourceRowNumber { get; init; }
    public ImmutableArray<string> OriginalSourceCells { get; init; } = [];
}
[DataContract("research.spin_out.company")]
public sealed record SpinOutCompany(int SourceRow, int Year, string UniversityId, string UniversityKey, int Count, decimal Investment, decimal FeedbackFund, ImmutableArray<int> EmployeeCounts, bool IsZeroFill);
[DataContract("research.spin_out.ruled")]
public sealed record SpinOutRuled(string DataSource, ImmutableArray<SpinOutCompany> Companies, ImmutableArray<SpinOutWarning> Warnings, string OriginalPath);
[DataContract("research.spin_out.mainrow")]
public sealed record SpinOutMainRow(string Id, int Year, string DataSource, string UniversityKey, int Count, decimal Investment, decimal FeedbackFund);
[DataContract("research.spin_out.employeerow")]
public sealed record SpinOutEmployeeRow(string InfoId, string Employees, int Count);
[DataContract("research.spin_out.shaped")]
public sealed record SpinOutShaped(ImmutableArray<SpinOutMainRow> Main, ImmutableArray<SpinOutEmployeeRow> Employees, ImmutableArray<SpinOutWarning> Warnings, string OriginalPath);
[DataContract("research.spin_out.maindatamodel")]
public sealed record SpinOutMainDataModel(int rpt_seq, int serial_number, int year, string id, string data_source, string university_key, int category, int count, decimal investment, decimal feedback_fund, string active, string trx_date, string trx_user, int trx_user_serial_key);
[DataContract("research.spin_out.employeedatamodel")]
public sealed record SpinOutEmployeeDataModel(int rpt_seq, int serial_number, string info_id, string employees, int count, string active, string trx_date, string trx_user, int trx_user_serial_key);
[DataContract("research.spin_out.writeplan")]
public sealed record SpinOutWritePlan(bool DryRun, ImmutableArray<SpinOutMainDataModel> Main, ImmutableArray<SpinOutEmployeeDataModel> Employees, ImmutableArray<SpinOutWarning> Warnings, string OriginalPath);
[DataContract("research.spin_out.persistenceresult")]
public sealed record SpinOutPersistenceResult(string Provider, int PreparedRowCount, int CommittedRowCount, string? ArtifactPath, bool HasDatabaseSideEffects);
[DataContract("research.spin_out.commitresult")]
public sealed record SpinOutCommitResult(SpinOutPersistenceResult Persistence, ImmutableArray<SpinOutWarning> Warnings);
[DataContract("research.spin_out.outcome")]
public sealed record SpinOutOutcome(bool Success, int SourceRowCount, int PreparedRowCount, IReadOnlyList<ValidationIssue> Issues, ImmutableArray<SpinOutWarning> Warnings, IReadOnlyList<StageTrace> StageTraces, SpinOutPersistenceResult? Persistence);
public interface ISpinOutPersistence { SpinOutPersistenceResult Commit(SpinOutWritePlan plan, ImportRequest request); }
