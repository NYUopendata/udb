using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class BalanceSheetSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IBalanceSheetPersistence persistence)
{
    private const string TableName = "ACCOUNTING_BALANCE_SHEET";

    private static readonly TrackedPipelineDefinition<ImportRequest, BalanceSheetImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.balance_sheet.import")
            .ReadSource<BalanceSheetReadSourceStage, SourceWorkbook>()
            .Validate<BalanceSheetValidateStage, BalanceSheetValidatedSourceWorkbook>()
            .ApplyBusinessRules<BalanceSheetApplyBusinessRulesStage, BalanceSheetBusinessRulesResult>()
            .ShapeTarget<BalanceSheetShapeTargetStage, ShapedBalanceSheetBatch>()
            .PrepareWrite<BalanceSheetPrepareWriteStage, BalanceSheetWritePlan>()
            .Commit<BalanceSheetCommitStage, BalanceSheetCommitResult>()
            .ProjectResult<BalanceSheetProjectResultStage, BalanceSheetImportOutcome>();

    public BalanceSheetImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new BalanceSheetImportOutcome(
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
        services.AddTransient<BalanceSheetReadSourceStage>();
        services.AddTransient<BalanceSheetValidateStage>();
        services.AddTransient<BalanceSheetApplyBusinessRulesStage>();
        services.AddTransient<BalanceSheetShapeTargetStage>();
        services.AddTransient<BalanceSheetPrepareWriteStage>();
        services.AddTransient<BalanceSheetCommitStage>();
        services.AddTransient<BalanceSheetProjectResultStage>();
        return services;
    }
}
