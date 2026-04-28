using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class CashFlowsImporter
{
    private readonly CashFlowsSeedPipeline _pipeline;

    public CashFlowsImporter(
        ReadSourceStage readSource,
        ValidateStage validate,
        ApplyBusinessRulesStage applyBusinessRules,
        ShapeTargetStage shapeTarget,
        PrepareWriteStage prepareWrite,
        CommitStage commit,
        ProjectResultStage projectResult)
        => _pipeline = new CashFlowsSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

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
            new ProjectResultStage());

    public ImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
