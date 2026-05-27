using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue> Issues { get; } = issues;
}
