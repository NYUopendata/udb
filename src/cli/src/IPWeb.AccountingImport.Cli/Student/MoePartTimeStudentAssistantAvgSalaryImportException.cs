using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantAvgSalaryImportException(
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryValidationIssue> Issues { get; } = issues;
}
