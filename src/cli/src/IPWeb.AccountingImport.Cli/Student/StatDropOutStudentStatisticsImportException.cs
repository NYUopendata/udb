using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDropOutStudentStatisticsImportException(
    IReadOnlyList<StatDropOutStudentStatisticsValidationIssue> issues)
    : Exception(issues.FirstOrDefault()?.Message ?? "STAT drop-out student statistics import failed.")
{
    public IReadOnlyList<StatDropOutStudentStatisticsValidationIssue> Issues { get; } = issues;
}
