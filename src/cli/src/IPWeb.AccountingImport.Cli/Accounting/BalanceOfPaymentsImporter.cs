using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class BalanceOfPaymentsImporter(
    BalanceOfPaymentsReadSourceStage readSource,
    BalanceOfPaymentsValidateStage validate,
    BalanceOfPaymentsApplyBusinessRulesStage applyBusinessRules,
    BalanceOfPaymentsShapeTargetStage shapeTarget,
    BalanceOfPaymentsPrepareWriteStage prepareWrite,
    BalanceOfPaymentsCommitStage commit,
    BalanceOfPaymentsProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static BalanceOfPaymentsImporter CreateDefault(
        IBalanceOfPaymentsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new BalanceOfPaymentsReadSourceStage(new OpenXmlWorksheetReader()),
            new BalanceOfPaymentsValidateStage(),
            new BalanceOfPaymentsApplyBusinessRulesStage(universityKeyResolver),
            new BalanceOfPaymentsShapeTargetStage(),
            new BalanceOfPaymentsPrepareWriteStage(),
            new BalanceOfPaymentsCommitStage(persistence),
            new BalanceOfPaymentsProjectResultStage(),
            new TrackedPipelineExecutor());

    public BalanceOfPaymentsImportOutcome Import(ImportRequest request)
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
            var writePlan = executor.Run("PrepareWrite", prepareWrite, new BalanceOfPaymentsPrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json), static input => input.ShapedBatch.Batch.Rows.Count, static output => output.Rows.Count, traces);
            var commitResult = executor.Run("Commit", commit, new BalanceOfPaymentsCommitInput(writePlan, request), static input => input.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count, traces);
            var outcome = executor.Run("ProjectResult", projectResult, new BalanceOfPaymentsProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult), static input => input.CommitResult.WritePlan.Rows.Count, static output => output.PreparedRowCount, traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (CashFlowsImportException ex)
        {
            return new BalanceOfPaymentsImportOutcome(false, "ACCOUNTING_BALANCE_OF_PAYMENTS", sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new BalanceOfPaymentsImportOutcome(
                false,
                "ACCOUNTING_BALANCE_OF_PAYMENTS",
                sourceRowCount,
                0,
                traces,
                [new("UnexpectedImportError", ex.Message, null, null)],
                null);
        }
    }
}
