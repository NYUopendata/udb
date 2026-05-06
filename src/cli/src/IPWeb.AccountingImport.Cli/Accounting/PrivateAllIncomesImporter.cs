using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class PrivateAllIncomesImporter
{
    private readonly PrivateAllIncomesSeedPipeline _pipeline;

    public PrivateAllIncomesImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IPrivateAllIncomesPersistence persistence)
        => _pipeline = new PrivateAllIncomesSeedPipeline(reader, universityKeyResolver, persistence);

    public static PrivateAllIncomesImporter CreateDefault(
        IPrivateAllIncomesPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public PrivateAllIncomesImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
