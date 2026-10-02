using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImportException(
    IReadOnlyList<MoePartTimeStudentAssistantValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<MoePartTimeStudentAssistantValidationIssue> Issues { get; } = issues;
}
