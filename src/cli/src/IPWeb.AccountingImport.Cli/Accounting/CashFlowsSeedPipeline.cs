using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class CashFlowsSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ICashFlowsPersistence persistence)
{
    private const string TableName = "ACCOUNTING_CASH_FLOWS_STATEMENT";

    private static readonly TrackedPipelineDefinition<ImportRequest, ImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.cash_flows_statement.import")
            .ReadSource<ReadSourceStage, SourceWorkbook>()
            .Validate<ValidateStage, ValidatedSourceWorkbook>()
            .ApplyBusinessRules<ApplyBusinessRulesStage, BusinessRulesResult>()
            .ShapeTarget<ShapeTargetStage, ShapedCashFlowsBatch>()
            .PrepareWrite<PrepareWriteStage, CashFlowsWritePlan>()
            .Commit<CommitStage, CommitResult>()
            .ProjectResult<ProjectResultStage, ImportOutcome>();

    public ImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new ImportOutcome(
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
        services.AddTransient<ReadSourceStage>();
        services.AddTransient<ValidateStage>();
        services.AddTransient<ApplyBusinessRulesStage>();
        services.AddTransient<ShapeTargetStage>();
        services.AddTransient<PrepareWriteStage>();
        services.AddTransient<CommitStage>();
        services.AddTransient<ProjectResultStage>();
        return services;
    }
}
