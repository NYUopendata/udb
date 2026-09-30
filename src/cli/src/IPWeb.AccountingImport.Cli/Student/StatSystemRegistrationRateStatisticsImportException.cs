using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatSystemRegistrationRateStatisticsImportException(
    IReadOnlyList<StatSystemRegistrationRateStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} student system-registration-rate import validation issues occurred.")
{
    public IReadOnlyList<StatSystemRegistrationRateStatisticsValidationIssue> Issues { get; } = issues;
}
