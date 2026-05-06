using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateCurrentExpenditureImporter
{
    private readonly PrivateCurrentExpenditureSeedPipeline _pipeline;

    public PrivateCurrentExpenditureImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IPrivateCurrentExpenditurePersistence persistence)
        => _pipeline = new PrivateCurrentExpenditureSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static PrivateCurrentExpenditureImporter CreateDefault(
        IPrivateCurrentExpenditurePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public PrivateCurrentExpenditureImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
