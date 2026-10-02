using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
    IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue> Issues { get; } = issues;
}
