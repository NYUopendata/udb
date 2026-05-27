using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdGraudatedMasterAndDoctorateThesisImportException(
    IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisValidationIssue> issues)
    : Exception(string.Join(Environment.NewLine, issues.Select(static issue => issue.Message)))
{
    public IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisValidationIssue> Issues { get; } = issues;
}
