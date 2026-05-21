using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class SchoolImportException(IReadOnlyList<TeacherTeachingRatioValidationIssue> issues) : Exception(
    issues.Count == 1 ? issues[0].Message : $"{issues.Count} school import validation issues occurred.")
{
    public IReadOnlyList<TeacherTeachingRatioValidationIssue> Issues { get; } = issues;
}
