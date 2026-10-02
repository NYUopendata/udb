using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDepartmentRegistrationRateStatisticsImportException(
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsValidationIssue> issues) : Exception(
    issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} student department-registration-rate import validation issues occurred.")
{
    public IReadOnlyList<StatDepartmentRegistrationRateStatisticsValidationIssue> Issues { get; } = issues;
}
