using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class BalanceOfPaymentsImporter
{
    private readonly BalanceOfPaymentsSeedPipeline _pipeline;

    public BalanceOfPaymentsImporter(
        OpenXmlWorksheetReader reader,
        IUniversityKeyResolver universityKeyResolver,
        IBalanceOfPaymentsPersistence persistence)
        => _pipeline = new BalanceOfPaymentsSeedPipeline(
            reader,
            universityKeyResolver,
            persistence);

    public static BalanceOfPaymentsImporter CreateDefault(
        IBalanceOfPaymentsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new OpenXmlWorksheetReader(),
            universityKeyResolver,
            persistence);

    public BalanceOfPaymentsImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
