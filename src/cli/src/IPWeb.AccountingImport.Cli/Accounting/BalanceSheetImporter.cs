using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class BalanceSheetImporter
{
    private readonly BalanceSheetSeedPipeline _pipeline;

    public BalanceSheetImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IBalanceSheetPersistence persistence)
        => _pipeline = new BalanceSheetSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static BalanceSheetImporter CreateDefault(
        IBalanceSheetPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public BalanceSheetImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
