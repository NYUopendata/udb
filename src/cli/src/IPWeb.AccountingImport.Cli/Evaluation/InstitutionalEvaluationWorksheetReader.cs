using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

/// <summary>
/// Reuses the established read-only Open XML adapter while retaining an evaluation-specific contract.
/// </summary>
public sealed class InstitutionalEvaluationWorksheetReader(OpenXmlWorksheetReader? reader = null)
{
    private readonly OpenXmlWorksheetReader _reader = reader ?? new OpenXmlWorksheetReader();

    public InstitutionalEvaluationSourceWorkbook Read(InstitutionalEvaluationImportRequest request)
    {
        try
        {
            var workbook = _reader.Read(new ImportRequest(
                request.FilePath,
                request.SheetName,
                request.DryRun,
                request.OutputFormat,
                null));
            return new InstitutionalEvaluationSourceWorkbook(
                workbook.FilePath,
                workbook.SheetName,
                workbook.Headers,
                workbook.Rows.Select(row => new InstitutionalEvaluationWorksheetRow(row.RowNumber, row.Cells)).ToArray());
        }
        catch (AccountingImportException ex)
        {
            throw new InstitutionalEvaluationImportException(ex.Issues.Select(issue =>
                new InstitutionalEvaluationValidationIssue(issue.Code, issue.Message, issue.SourceRowNumber, issue.Field)).ToArray());
        }
    }
}
