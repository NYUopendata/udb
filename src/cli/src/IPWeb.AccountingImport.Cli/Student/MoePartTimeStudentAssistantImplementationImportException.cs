using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImplementationImportException(
    IReadOnlyList<MoePartTimeStudentAssistantImplementationValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<MoePartTimeStudentAssistantImplementationValidationIssue> Issues { get; } = issues;
}
