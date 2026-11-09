using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StatSuspendStudentStatisticsImportException(
    IReadOnlyList<StatSuspendStudentStatisticsValidationIssue> issues)
    : Exception(issues.FirstOrDefault()?.Message ?? "STAT suspend student statistics import failed.")
{
    public IReadOnlyList<StatSuspendStudentStatisticsValidationIssue> Issues { get; } = issues;
}
