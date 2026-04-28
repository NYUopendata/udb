using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class TuitionsFeesIncomeImporter
{
    private readonly TuitionsFeesIncomeSeedPipeline _pipeline;

    public TuitionsFeesIncomeImporter(
        TuitionsFeesIncomeReadSourceStage readSource,
        TuitionsFeesIncomeValidateStage validate,
        TuitionsFeesIncomeApplyBusinessRulesStage applyBusinessRules,
        TuitionsFeesIncomeShapeTargetStage shapeTarget,
        TuitionsFeesIncomePrepareWriteStage prepareWrite,
        TuitionsFeesIncomeCommitStage commit,
        TuitionsFeesIncomeProjectResultStage projectResult)
        => _pipeline = new TuitionsFeesIncomeSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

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
            new TuitionsFeesIncomeProjectResultStage());

    public TuitionsFeesIncomeImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
