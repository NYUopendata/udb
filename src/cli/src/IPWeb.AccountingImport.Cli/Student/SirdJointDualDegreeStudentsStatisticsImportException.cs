using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdJointDualDegreeStudentsStatisticsImportException(
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdJointDualDegreeStudentsStatisticsValidationIssue> Issues { get; } = issues;
}
