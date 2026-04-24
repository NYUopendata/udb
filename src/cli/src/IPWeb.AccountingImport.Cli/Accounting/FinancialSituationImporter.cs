using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class FinancialSituationImporter(
    FinancialSituationReadSourceStage readSource,
    FinancialSituationValidateStage validate,
    FinancialSituationApplyBusinessRulesStage applyBusinessRules,
    FinancialSituationShapeTargetStage shapeTarget,
    FinancialSituationPrepareWriteStage prepareWrite,
    FinancialSituationCommitStage commit,
    FinancialSituationProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static FinancialSituationImporter CreateDefault(
        IFinancialSituationPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new FinancialSituationReadSourceStage(new OpenXmlWorksheetReader()),
            new FinancialSituationValidateStage(),
            new FinancialSituationApplyBusinessRulesStage(universityKeyResolver),
            new FinancialSituationShapeTargetStage(),
            new FinancialSituationPrepareWriteStage(),
            new FinancialSituationCommitStage(persistence),
            new FinancialSituationProjectResultStage(),
            new TrackedPipelineExecutor());

    public FinancialSituationImportOutcome Import(ImportRequest request)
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
            var writePlan = executor.Run("PrepareWrite", prepareWrite, new FinancialSituationPrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json), static input => input.ShapedBatch.Batch.Rows.Count, static output => output.Rows.Count, traces);
            var commitResult = executor.Run("Commit", commit, new FinancialSituationCommitInput(writePlan, request), static input => input.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count, traces);
            var outcome = executor.Run("ProjectResult", projectResult, new FinancialSituationProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult), static input => input.CommitResult.WritePlan.Rows.Count, static output => output.PreparedRowCount, traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (CashFlowsImportException ex)
        {
            return new FinancialSituationImportOutcome(false, "ACCOUNTING_FINANCIAL_SITUATION", sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new FinancialSituationImportOutcome(
                false,
                "ACCOUNTING_FINANCIAL_SITUATION",
                sourceRowCount,
                0,
                traces,
                [new("UnexpectedImportError", ex.Message, null, null)],
                null);
        }
    }
}
