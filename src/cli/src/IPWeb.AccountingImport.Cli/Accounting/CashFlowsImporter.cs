using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class CashFlowsImporter(
    ReadSourceStage readSource,
    ValidateStage validate,
    ApplyBusinessRulesStage applyBusinessRules,
    ShapeTargetStage shapeTarget,
    PrepareWriteStage prepareWrite,
    CommitStage commit,
    ProjectResultStage projectResult,
    TrackedPipelineExecutor executor)
{
    public static CashFlowsImporter CreateDefault(
        ICashFlowsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new ReadSourceStage(new OpenXmlWorksheetReader()),
            new ValidateStage(),
            new ApplyBusinessRulesStage(universityKeyResolver),
            new ShapeTargetStage(),
            new PrepareWriteStage(),
            new CommitStage(persistence),
            new ProjectResultStage(),
            new TrackedPipelineExecutor());

    public ImportOutcome Import(ImportRequest request)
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
                new PrepareWriteInput(shaped, request.Target == ReportPersistenceTarget.Json),
                static input => input.ShapedBatch.Batch.Rows.Count,
                static output => output.Rows.Count,
                traces);

            var commitResult = executor.Run(
                "Commit",
                commit,
                new CashFlowsCommitInput(writePlan, request),
                static input => input.WritePlan.Rows.Count,
                static output => output.WritePlan.Rows.Count,
                traces);

            var outcome = executor.Run(
                "ProjectResult",
                projectResult,
                new ProjectResultInput(source.Rows.Count, traces.ToArray(), commitResult),
                static input => input.CommitResult.WritePlan.Rows.Count,
                static output => output.PreparedRowCount,
                traces);

            return outcome with { StageTraces = traces.ToArray() };
        }
        catch (CashFlowsImportException ex)
        {
            return new ImportOutcome(
                Success: false,
                TableName: "ACCOUNTING_CASH_FLOWS_STATEMENT",
                SourceRowCount: sourceRowCount,
                PreparedRowCount: 0,
                StageTraces: traces,
                Issues: ex.Issues,
                Persistence: null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return new ImportOutcome(
                Success: false,
                TableName: "ACCOUNTING_CASH_FLOWS_STATEMENT",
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
