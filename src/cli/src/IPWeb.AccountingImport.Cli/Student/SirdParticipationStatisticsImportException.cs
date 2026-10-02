using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdParticipationStatisticsImportException(IReadOnlyList<SirdParticipationStatisticsValidationIssue> issues)
    : Exception(issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} sird participation statistics import validation issues occurred.")
{
    public IReadOnlyList<SirdParticipationStatisticsValidationIssue> Issues { get; } = issues;
}
