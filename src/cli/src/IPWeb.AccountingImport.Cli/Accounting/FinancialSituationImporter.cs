using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class FinancialSituationImporter
{
    private readonly FinancialSituationSeedPipeline _pipeline;

    public FinancialSituationImporter(
        FinancialSituationReadSourceStage readSource,
        FinancialSituationValidateStage validate,
        FinancialSituationApplyBusinessRulesStage applyBusinessRules,
        FinancialSituationShapeTargetStage shapeTarget,
        FinancialSituationPrepareWriteStage prepareWrite,
        FinancialSituationCommitStage commit,
        FinancialSituationProjectResultStage projectResult)
        => _pipeline = new FinancialSituationSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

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
            new FinancialSituationProjectResultStage());

    public FinancialSituationImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
