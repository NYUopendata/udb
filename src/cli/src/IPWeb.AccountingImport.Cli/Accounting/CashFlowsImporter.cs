using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class CashFlowsImporter
{
    private readonly CashFlowsSeedPipeline _pipeline;

    public CashFlowsImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        ICashFlowsPersistence persistence)
        => _pipeline = new CashFlowsSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static CashFlowsImporter CreateDefault(
        ICashFlowsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public ImportOutcome Import(ImportRequest request)
        => _pipeline.Import(request);
}
