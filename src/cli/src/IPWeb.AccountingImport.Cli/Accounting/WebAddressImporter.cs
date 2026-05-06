using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class WebAddressImporter
{
    private readonly WebAddressSeedPipeline _pipeline;

    public WebAddressImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IWebAddressPersistence persistence)
        => _pipeline = new WebAddressSeedPipeline(reader, universityKeyResolver, persistence);

    public static WebAddressImporter CreateDefault(
        IWebAddressPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public WebAddressImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
