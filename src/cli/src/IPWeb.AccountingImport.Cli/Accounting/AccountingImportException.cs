using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class AccountingImportException(IReadOnlyList<ValidationIssue> issues) : Exception(
    issues.Count == 0 ? "Accounting import failed." : issues[0].Message)
{
    public IReadOnlyList<ValidationIssue> Issues { get; } = issues;
}
