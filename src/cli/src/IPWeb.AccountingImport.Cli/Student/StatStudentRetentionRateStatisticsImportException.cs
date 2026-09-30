using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentRetentionRateStatisticsImportException(
    IReadOnlyList<StatStudentRetentionRateStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} student retention-rate import validation issues occurred.")
{
    public IReadOnlyList<StatStudentRetentionRateStatisticsValidationIssue> Issues { get; } = issues;
}
