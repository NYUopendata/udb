using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdInternationalUniversityCooperationImportException(
    IReadOnlyList<SirdInternationalUniversityCooperationValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdInternationalUniversityCooperationValidationIssue> Issues { get; } = issues;
}
