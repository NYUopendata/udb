using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class RelatedRatioImporter
{
    private readonly RelatedRatioSeedPipeline _pipeline;

    public RelatedRatioImporter(
        RelatedRatioReadSourceStage readSource,
        RelatedRatioValidateStage validate,
        RelatedRatioApplyBusinessRulesStage applyBusinessRules,
        RelatedRatioShapeTargetStage shapeTarget,
        RelatedRatioPrepareWriteStage prepareWrite,
        RelatedRatioCommitStage commit,
        RelatedRatioProjectResultStage projectResult)
        => _pipeline = new RelatedRatioSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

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
            new RelatedRatioProjectResultStage());

    public RelatedRatioImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
