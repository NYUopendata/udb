using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StudentInternshipSituationImportException(
    IReadOnlyList<StudentInternshipSituationValidationIssue> issues)
    : Exception(issues.Count > 0 ? issues[0].Message : "Student internship situation import failed.")
{
    public IReadOnlyList<StudentInternshipSituationValidationIssue> Issues { get; } = issues;
}

