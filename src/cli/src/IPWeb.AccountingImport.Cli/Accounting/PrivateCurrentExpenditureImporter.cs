using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateCurrentExpenditureImporter
{
    private readonly PrivateCurrentExpenditureSeedPipeline _pipeline;

    public PrivateCurrentExpenditureImporter(
        PrivateCurrentExpenditureReadSourceStage readSource,
        PrivateCurrentExpenditureValidateStage validate,
        PrivateCurrentExpenditureApplyBusinessRulesStage applyBusinessRules,
        PrivateCurrentExpenditureShapeTargetStage shapeTarget,
        PrivateCurrentExpenditurePrepareWriteStage prepareWrite,
        PrivateCurrentExpenditureCommitStage commit,
        PrivateCurrentExpenditureProjectResultStage projectResult)
        => _pipeline = new PrivateCurrentExpenditureSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

    public static PrivateCurrentExpenditureImporter CreateDefault(
        IPrivateCurrentExpenditurePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new PrivateCurrentExpenditureReadSourceStage(new OpenXmlWorksheetReader()),
            new PrivateCurrentExpenditureValidateStage(),
            new PrivateCurrentExpenditureApplyBusinessRulesStage(universityKeyResolver),
            new PrivateCurrentExpenditureShapeTargetStage(),
            new PrivateCurrentExpenditurePrepareWriteStage(),
            new PrivateCurrentExpenditureCommitStage(persistence),
            new PrivateCurrentExpenditureProjectResultStage());

    public PrivateCurrentExpenditureImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
