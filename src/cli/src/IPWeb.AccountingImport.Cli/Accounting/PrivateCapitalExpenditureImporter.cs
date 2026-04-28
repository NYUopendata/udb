using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateCapitalExpenditureImporter(
    PrivateCapitalExpenditureReadSourceStage readSource,
    PrivateCapitalExpenditureValidateStage validate,
    PrivateCapitalExpenditureApplyBusinessRulesStage applyBusinessRules,
    PrivateCapitalExpenditureShapeTargetStage shapeTarget,
    PrivateCapitalExpenditurePrepareWriteStage prepareWrite,
    PrivateCapitalExpenditureCommitStage commit,
    PrivateCapitalExpenditureProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static PrivateCapitalExpenditureImporter CreateDefault(
        IPrivateCapitalExpenditurePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new PrivateCapitalExpenditureReadSourceStage(new OpenXmlWorksheetReader()),
            new PrivateCapitalExpenditureValidateStage(),
            new PrivateCapitalExpenditureApplyBusinessRulesStage(universityKeyResolver),
            new PrivateCapitalExpenditureShapeTargetStage(),
            new PrivateCapitalExpenditurePrepareWriteStage(),
            new PrivateCapitalExpenditureCommitStage(persistence),
            new PrivateCapitalExpenditureProjectResultStage(),
            new TrackedPipelineExecutor());

    public PrivateCapitalExpenditureImportOutcome Import(ImportRequest request)
    {
        var traces = new List<StageTrace>();
        var sourceRowCount = 0;

        try
        {
            var source = executor.Run("ReadSource", readSource, request, static _ => 1, static output => output.Rows.Count, traces);
            sourceRowCount = source.Rows.Count;
            var validated = executor.Run("Validate", validate, source, static input => input.Rows.Count, static output => output.Source.Rows.Count, traces);
            var businessRules = executor.Run("ApplyBusinessRules", applyBusinessRules, validated, static input => input.Source.Rows.Count, static output => output.Rows.Count, traces);
            var shaped = executor.Run("ShapeTarget", shapeTarget, businessRules, static input => input.Rows.Count, static output => output.Batch.Rows.Count, traces);
            var writePlan = executor.Run("PrepareWrite", prepareWrite, new PrivateCapitalExpenditurePrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json), static input => input.ShapedBatch.Batch.Rows.Count, static output => output.Rows.Count, traces);
            var commitResult = executor.Run("Commit", commit, new PrivateCapitalExpenditureCommitInput(writePlan, request), static input => input.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count, traces);
            var outcome = executor.Run("ProjectResult", projectResult, new PrivateCapitalExpenditureProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult), static input => input.CommitResult.WritePlan.Rows.Count, static output => output.PreparedRowCount, traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (AccountingImportException ex)
        {
            return new PrivateCapitalExpenditureImportOutcome(false, "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE", sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new PrivateCapitalExpenditureImportOutcome(
                false,
                "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE",
                sourceRowCount,
                0,
                traces,
                [new("UnexpectedImportError", ex.Message, null, null)],
                null);
        }
    }
}
