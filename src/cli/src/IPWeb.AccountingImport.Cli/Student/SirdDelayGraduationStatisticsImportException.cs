using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdDelayGraduationStatisticsImportException(
    IReadOnlyList<SirdDelayGraduationStatisticsValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdDelayGraduationStatisticsValidationIssue> Issues { get; } = issues;
}
