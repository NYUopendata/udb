using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateAllIncomesImporter(
    PrivateAllIncomesReadSourceStage readSource,
    PrivateAllIncomesValidateStage validate,
    PrivateAllIncomesApplyBusinessRulesStage applyBusinessRules,
    PrivateAllIncomesShapeTargetStage shapeTarget,
    PrivateAllIncomesPrepareWriteStage prepareWrite,
    PrivateAllIncomesCommitStage commit,
    PrivateAllIncomesProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static PrivateAllIncomesImporter CreateDefault(
        IPrivateAllIncomesPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new PrivateAllIncomesReadSourceStage(new OpenXmlWorksheetReader()),
            new PrivateAllIncomesValidateStage(),
            new PrivateAllIncomesApplyBusinessRulesStage(universityKeyResolver),
            new PrivateAllIncomesShapeTargetStage(),
            new PrivateAllIncomesPrepareWriteStage(),
            new PrivateAllIncomesCommitStage(persistence),
            new PrivateAllIncomesProjectResultStage(),
            new TrackedPipelineExecutor());

    public PrivateAllIncomesImportOutcome Import(ImportRequest request)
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
            var writePlan = executor.Run("PrepareWrite", prepareWrite, new PrivateAllIncomesPrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json), static input => input.ShapedBatch.Batch.Rows.Count, static output => output.Rows.Count, traces);
            var commitResult = executor.Run("Commit", commit, new PrivateAllIncomesCommitInput(writePlan, request), static input => input.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count, traces);
            var outcome = executor.Run("ProjectResult", projectResult, new PrivateAllIncomesProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult), static input => input.CommitResult.WritePlan.Rows.Count, static output => output.PreparedRowCount, traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (AccountingImportException ex)
        {
            return new PrivateAllIncomesImportOutcome(false, "ACCOUNTING_PRIVATE_ALL_INCOMES", sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new PrivateAllIncomesImportOutcome(
                false,
                "ACCOUNTING_PRIVATE_ALL_INCOMES",
                sourceRowCount,
                0,
                traces,
                [new("UnexpectedImportError", ex.Message, null, null)],
                null);
        }
    }
}
