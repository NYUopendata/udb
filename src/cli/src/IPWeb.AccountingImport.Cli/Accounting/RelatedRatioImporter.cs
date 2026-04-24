using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class RelatedRatioImporter(
    RelatedRatioReadSourceStage readSource,
    RelatedRatioValidateStage validate,
    RelatedRatioApplyBusinessRulesStage applyBusinessRules,
    RelatedRatioShapeTargetStage shapeTarget,
    RelatedRatioPrepareWriteStage prepareWrite,
    RelatedRatioCommitStage commit,
    RelatedRatioProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static RelatedRatioImporter CreateDefault(
        IRelatedRatioPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new RelatedRatioReadSourceStage(new OpenXmlWorksheetReader()),
            new RelatedRatioValidateStage(),
            new RelatedRatioApplyBusinessRulesStage(universityKeyResolver),
            new RelatedRatioShapeTargetStage(),
            new RelatedRatioPrepareWriteStage(),
            new RelatedRatioCommitStage(persistence),
            new RelatedRatioProjectResultStage(),
            new TrackedPipelineExecutor());

    public RelatedRatioImportOutcome Import(ImportRequest request)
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
            var writePlan = executor.Run("PrepareWrite", prepareWrite, new RelatedRatioPrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json), static input => input.ShapedBatch.Batch.Rows.Count, static output => output.Rows.Count, traces);
            var commitResult = executor.Run("Commit", commit, new RelatedRatioCommitInput(writePlan, request), static input => input.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count, traces);
            var outcome = executor.Run("ProjectResult", projectResult, new RelatedRatioProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult), static input => input.CommitResult.WritePlan.Rows.Count, static output => output.PreparedRowCount, traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (CashFlowsImportException ex)
        {
            return new RelatedRatioImportOutcome(false, "ACCOUNTING_RELATED_RATIO", sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new RelatedRatioImportOutcome(
                false,
                "ACCOUNTING_RELATED_RATIO",
                sourceRowCount,
                0,
                traces,
                [new("UnexpectedImportError", ex.Message, null, null)],
                null);
        }
    }
}
