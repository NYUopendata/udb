using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StudentInternshipInstitutionImportException(IReadOnlyList<StudentInternshipInstitutionValidationIssue> issues)
    : Exception(issues.Count == 1
        ? issues[0].Message
        : $"{issues.Count} student internship institution import validation issues occurred.")
{
    public IReadOnlyList<StudentInternshipInstitutionValidationIssue> Issues { get; } = issues;
}
