using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateAllIncomesImporter
{
    private readonly PrivateAllIncomesSeedPipeline _pipeline;

    public PrivateAllIncomesImporter(
        PrivateAllIncomesReadSourceStage readSource,
        PrivateAllIncomesValidateStage validate,
        PrivateAllIncomesApplyBusinessRulesStage applyBusinessRules,
        PrivateAllIncomesShapeTargetStage shapeTarget,
        PrivateAllIncomesPrepareWriteStage prepareWrite,
        PrivateAllIncomesCommitStage commit,
        PrivateAllIncomesProjectResultStage projectResult)
        => _pipeline = new PrivateAllIncomesSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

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
            new PrivateAllIncomesProjectResultStage());

    public PrivateAllIncomesImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
