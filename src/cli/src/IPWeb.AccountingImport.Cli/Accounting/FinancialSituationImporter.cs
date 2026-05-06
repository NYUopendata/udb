using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class FinancialSituationImporter
{
    private readonly FinancialSituationSeedPipeline _pipeline;

    public FinancialSituationImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IFinancialSituationPersistence persistence)
        => _pipeline = new FinancialSituationSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static FinancialSituationImporter CreateDefault(
        IFinancialSituationPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public FinancialSituationImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
