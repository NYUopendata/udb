using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public sealed class InstitutionalEvaluationImportException(
    IReadOnlyList<InstitutionalEvaluationValidationIssue> issues) : Exception(
        issues.Count == 0 ? "Institutional evaluation import failed." : issues[0].Message)
{
    public IReadOnlyList<InstitutionalEvaluationValidationIssue> Issues { get; } = issues;
}
