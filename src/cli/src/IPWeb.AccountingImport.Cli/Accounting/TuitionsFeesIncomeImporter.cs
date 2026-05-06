using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class TuitionsFeesIncomeImporter
{
    private readonly TuitionsFeesIncomeSeedPipeline _pipeline;

    public TuitionsFeesIncomeImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ITuitionsFeesIncomePersistence persistence)
        => _pipeline = new TuitionsFeesIncomeSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static TuitionsFeesIncomeImporter CreateDefault(
        ITuitionsFeesIncomePersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public TuitionsFeesIncomeImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
