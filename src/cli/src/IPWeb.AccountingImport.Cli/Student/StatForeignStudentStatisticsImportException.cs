using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatForeignStudentStatisticsImportException(
    IReadOnlyList<StatForeignStudentStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1 ? issues[0].Message : $"{issues.Count} student STAT import validation issues occurred.")
{
    public IReadOnlyList<StatForeignStudentStatisticsValidationIssue> Issues { get; } = issues;
}
