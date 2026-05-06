using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class BalanceOfPaymentsSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IBalanceOfPaymentsPersistence persistence)
{
    private const string TableName = "ACCOUNTING_BALANCE_OF_PAYMENTS";

    private static readonly TrackedPipelineDefinition<ImportRequest, BalanceOfPaymentsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.balance_of_payments.import")
            .ReadSource<BalanceOfPaymentsReadSourceStage, SourceWorkbook>()
            .Validate<BalanceOfPaymentsValidateStage, BalanceOfPaymentsValidatedSourceWorkbook>()
            .ApplyBusinessRules<BalanceOfPaymentsApplyBusinessRulesStage, BalanceOfPaymentsBusinessRulesResult>()
            .ShapeTarget<BalanceOfPaymentsShapeTargetStage, ShapedBalanceOfPaymentsBatch>()
            .PrepareWrite<BalanceOfPaymentsPrepareWriteStage, BalanceOfPaymentsWritePlan>()
            .Commit<BalanceOfPaymentsCommitStage, BalanceOfPaymentsCommitResult>()
            .ProjectResult<BalanceOfPaymentsProjectResultStage, BalanceOfPaymentsImportOutcome>();

    public BalanceOfPaymentsImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new BalanceOfPaymentsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            AccountingSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(AccountingSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<BalanceOfPaymentsReadSourceStage>();
        services.AddTransient<BalanceOfPaymentsValidateStage>();
        services.AddTransient<BalanceOfPaymentsApplyBusinessRulesStage>();
        services.AddTransient<BalanceOfPaymentsShapeTargetStage>();
        services.AddTransient<BalanceOfPaymentsPrepareWriteStage>();
        services.AddTransient<BalanceOfPaymentsCommitStage>();
        services.AddTransient<BalanceOfPaymentsProjectResultStage>();
        return services;
    }
}
