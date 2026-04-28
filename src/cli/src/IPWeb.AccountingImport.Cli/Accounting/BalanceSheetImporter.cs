using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class BalanceSheetImporter
{
    private readonly BalanceSheetSeedPipeline _pipeline;

    public BalanceSheetImporter(
        BalanceSheetReadSourceStage readSource,
        BalanceSheetValidateStage validate,
        BalanceSheetApplyBusinessRulesStage applyBusinessRules,
        BalanceSheetShapeTargetStage shapeTarget,
        BalanceSheetPrepareWriteStage prepareWrite,
        BalanceSheetCommitStage commit,
        BalanceSheetProjectResultStage projectResult)
        => _pipeline = new BalanceSheetSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

    public static BalanceSheetImporter CreateDefault(
        IBalanceSheetPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new BalanceSheetReadSourceStage(new OpenXmlWorksheetReader()),
            new BalanceSheetValidateStage(),
            new BalanceSheetApplyBusinessRulesStage(universityKeyResolver),
            new BalanceSheetShapeTargetStage(),
            new BalanceSheetPrepareWriteStage(),
            new BalanceSheetCommitStage(persistence),
            new BalanceSheetProjectResultStage());

    public BalanceSheetImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
