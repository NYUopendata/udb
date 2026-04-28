using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateCapitalExpenditureImporter
{
    private readonly PrivateCapitalExpenditureSeedPipeline _pipeline;

    public PrivateCapitalExpenditureImporter(
        PrivateCapitalExpenditureReadSourceStage readSource,
        PrivateCapitalExpenditureValidateStage validate,
        PrivateCapitalExpenditureApplyBusinessRulesStage applyBusinessRules,
        PrivateCapitalExpenditureShapeTargetStage shapeTarget,
        PrivateCapitalExpenditurePrepareWriteStage prepareWrite,
        PrivateCapitalExpenditureCommitStage commit,
        PrivateCapitalExpenditureProjectResultStage projectResult)
        => _pipeline = new PrivateCapitalExpenditureSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

    public static PrivateCapitalExpenditureImporter CreateDefault(
        IPrivateCapitalExpenditurePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new PrivateCapitalExpenditureReadSourceStage(new OpenXmlWorksheetReader()),
            new PrivateCapitalExpenditureValidateStage(),
            new PrivateCapitalExpenditureApplyBusinessRulesStage(universityKeyResolver),
            new PrivateCapitalExpenditureShapeTargetStage(),
            new PrivateCapitalExpenditurePrepareWriteStage(),
            new PrivateCapitalExpenditureCommitStage(persistence),
            new PrivateCapitalExpenditureProjectResultStage());

    public PrivateCapitalExpenditureImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
