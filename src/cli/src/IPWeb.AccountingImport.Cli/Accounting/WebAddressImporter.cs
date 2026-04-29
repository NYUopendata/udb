using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class WebAddressImporter
{
    private readonly WebAddressSeedPipeline _pipeline;

    public WebAddressImporter(
        WebAddressReadSourceStage readSource,
        WebAddressValidateStage validate,
        WebAddressApplyBusinessRulesStage applyBusinessRules,
        WebAddressShapeTargetStage shapeTarget,
        WebAddressPrepareWriteStage prepareWrite,
        WebAddressCommitStage commit,
        WebAddressProjectResultStage projectResult)
        => _pipeline = new WebAddressSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

    public static WebAddressImporter CreateDefault(
        IWebAddressPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new WebAddressReadSourceStage(new OpenXmlWorksheetReader()),
            new WebAddressValidateStage(),
            new WebAddressApplyBusinessRulesStage(universityKeyResolver),
            new WebAddressShapeTargetStage(),
            new WebAddressPrepareWriteStage(),
            new WebAddressCommitStage(persistence),
            new WebAddressProjectResultStage());

    public WebAddressImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
