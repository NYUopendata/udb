using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdStudySituationStatisticsImportException(
    IReadOnlyList<SirdStudySituationStatisticsValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdStudySituationStatisticsValidationIssue> Issues { get; } = issues;
}
