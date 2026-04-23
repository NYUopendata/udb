using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class TuitionsFeesIncomeImporter(
    TuitionsFeesIncomeReadSourceStage readSource,
    TuitionsFeesIncomeValidateStage validate,
    TuitionsFeesIncomeApplyBusinessRulesStage applyBusinessRules,
    TuitionsFeesIncomeShapeTargetStage shapeTarget,
    TuitionsFeesIncomePrepareWriteStage prepareWrite,
    TuitionsFeesIncomeCommitStage commit,
    TuitionsFeesIncomeProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static TuitionsFeesIncomeImporter CreateDefault(
        ITuitionsFeesIncomePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new TuitionsFeesIncomeReadSourceStage(new OpenXmlWorksheetReader()),
            new TuitionsFeesIncomeValidateStage(),
            new TuitionsFeesIncomeApplyBusinessRulesStage(universityKeyResolver),
            new TuitionsFeesIncomeShapeTargetStage(),
            new TuitionsFeesIncomePrepareWriteStage(),
            new TuitionsFeesIncomeCommitStage(persistence),
            new TuitionsFeesIncomeProjectResultStage(),
            new TrackedPipelineExecutor());

    public TuitionsFeesIncomeImportOutcome Import(ImportRequest request)
    {
        var traces = new List<StageTrace>();
        var sourceRowCount = 0;

        try
        {
            var source = executor.Run(
                "ReadSource",
                readSource,
                request,
                static _ => 1,
                static output => output.Rows.Count,
                traces);
            sourceRowCount = source.Rows.Count;

            var validated = executor.Run(
                "Validate",
                validate,
                source,
                static input => input.Rows.Count,
                static output => output.Source.Rows.Count,
                traces);

            var businessRules = executor.Run(
                "ApplyBusinessRules",
                applyBusinessRules,
                validated,
                static input => input.Source.Rows.Count,
                static output => output.Rows.Count,
                traces);

            var shaped = executor.Run(
                "ShapeTarget",
                shapeTarget,
                businessRules,
                static input => input.Rows.Count,
                static output => output.Batch.Rows.Count,
                traces);

            var writePlan = executor.Run(
                "PrepareWrite",
                prepareWrite,
                new TuitionsFeesIncomePrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json),
                static input => input.ShapedBatch.Batch.Rows.Count,
                static output => output.Rows.Count,
                traces);

            var commitResult = executor.Run(
                "Commit",
                commit,
                new TuitionsFeesIncomeCommitInput(writePlan, request),
                static input => input.WritePlan.Rows.Count,
                static output => output.WritePlan.Rows.Count,
                traces);

            var outcome = executor.Run(
                "ProjectResult",
                projectResult,
                new TuitionsFeesIncomeProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult),
                static input => input.CommitResult.WritePlan.Rows.Count,
                static output => output.PreparedRowCount,
                traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (CashFlowsImportException ex)
        {
            return new TuitionsFeesIncomeImportOutcome(
                Success: false,
                TableName: "ACCOUNTING_TUITIONS_FEES_INCOME",
                SourceRowCount: sourceRowCount,
                PreparedRowCount: 0,
                StageTraces: traces,
                Issues: ex.Issues,
                Persistence: null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new TuitionsFeesIncomeImportOutcome(
                Success: false,
                TableName: "ACCOUNTING_TUITIONS_FEES_INCOME",
                SourceRowCount: sourceRowCount,
                PreparedRowCount: 0,
                StageTraces: traces,
                Issues:
                [
                    new("UnexpectedImportError", ex.Message, null, null),
                ],
                Persistence: null);
        }
    }
}
