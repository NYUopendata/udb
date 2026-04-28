using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Accounting;

public sealed class BalanceOfPaymentsImporter
{
    private readonly BalanceOfPaymentsSeedPipeline _pipeline;

    public BalanceOfPaymentsImporter(
        BalanceOfPaymentsReadSourceStage readSource,
        BalanceOfPaymentsValidateStage validate,
        BalanceOfPaymentsApplyBusinessRulesStage applyBusinessRules,
        BalanceOfPaymentsShapeTargetStage shapeTarget,
        BalanceOfPaymentsPrepareWriteStage prepareWrite,
        BalanceOfPaymentsCommitStage commit,
        BalanceOfPaymentsProjectResultStage projectResult)
        => _pipeline = new BalanceOfPaymentsSeedPipeline(
            readSource,
            validate,
            applyBusinessRules,
            shapeTarget,
            prepareWrite,
            commit,
            projectResult);

    public static BalanceOfPaymentsImporter CreateDefault(
        IBalanceOfPaymentsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver)
        => new(
            new BalanceOfPaymentsReadSourceStage(new OpenXmlWorksheetReader()),
            new BalanceOfPaymentsValidateStage(),
            new BalanceOfPaymentsApplyBusinessRulesStage(universityKeyResolver),
            new BalanceOfPaymentsShapeTargetStage(),
            new BalanceOfPaymentsPrepareWriteStage(),
            new BalanceOfPaymentsCommitStage(persistence),
            new BalanceOfPaymentsProjectResultStage());

    public BalanceOfPaymentsImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}
