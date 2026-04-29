using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateCapitalExpenditureImporter
{
    private readonly PrivateCapitalExpenditureSeedPipeline _pipeline;

    public PrivateCapitalExpenditureImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IPrivateCapitalExpenditurePersistence persistence)
        => _pipeline = new PrivateCapitalExpenditureSeedPipeline(reader, universityKeyResolver, persistence);

    public static PrivateCapitalExpenditureImporter CreateDefault(
        IPrivateCapitalExpenditurePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public PrivateCapitalExpenditureImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
