using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentStatisticsImportException(
    IReadOnlyList<StatStudentStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1 ? issues[0].Message : $"{issues.Count} student STAT import validation issues occurred.")
{
    public IReadOnlyList<StatStudentStatisticsValidationIssue> Issues { get; } = issues;
}
