using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class RelatedRatioImporter
{
    private readonly RelatedRatioSeedPipeline _pipeline;

    public RelatedRatioImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IRelatedRatioPersistence persistence)
        => _pipeline = new RelatedRatioSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static RelatedRatioImporter CreateDefault(
        IRelatedRatioPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public RelatedRatioImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
