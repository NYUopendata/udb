using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateAllIncomesSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IPrivateAllIncomesPersistence persistence)
{
    private const string TableName = "ACCOUNTING_PRIVATE_ALL_INCOMES";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateAllIncomesImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_all_incomes.import")
            .ReadSource<PrivateAllIncomesReadSourceStage, SourceWorkbook>()
            .Validate<PrivateAllIncomesValidateStage, PrivateAllIncomesValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateAllIncomesApplyBusinessRulesStage, PrivateAllIncomesBusinessRulesResult>()
            .ShapeTarget<PrivateAllIncomesShapeTargetStage, ShapedPrivateAllIncomesBatch>()
            .PrepareWrite<PrivateAllIncomesPrepareWriteStage, PrivateAllIncomesWritePlan>()
            .Commit<PrivateAllIncomesCommitStage, PrivateAllIncomesCommitResult>()
            .ProjectResult<PrivateAllIncomesProjectResultStage, PrivateAllIncomesImportOutcome>();

    public PrivateAllIncomesImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateAllIncomesImportOutcome(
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
        services.AddTransient<PrivateAllIncomesReadSourceStage>();
        services.AddTransient<PrivateAllIncomesValidateStage>();
        services.AddTransient<PrivateAllIncomesApplyBusinessRulesStage>();
        services.AddTransient<PrivateAllIncomesShapeTargetStage>();
        services.AddTransient<PrivateAllIncomesPrepareWriteStage>();
        services.AddTransient<PrivateAllIncomesCommitStage>();
        services.AddTransient<PrivateAllIncomesProjectResultStage>();
        return services;
    }
}
