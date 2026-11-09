using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StatUniversityRegistrationRateStatisticsImportException(
    IReadOnlyList<StatUniversityRegistrationRateStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} student university-registration-rate import validation issues occurred.")
{
    public IReadOnlyList<StatUniversityRegistrationRateStatisticsValidationIssue> Issues { get; } = issues;
}
