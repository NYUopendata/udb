using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class FinancialSituationSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IFinancialSituationPersistence persistence)
{
    private const string TableName = "ACCOUNTING_FINANCIAL_SITUATION";

    private static readonly TrackedPipelineDefinition<ImportRequest, FinancialSituationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.financial_situation.import")
            .ReadSource<FinancialSituationReadSourceStage, SourceWorkbook>()
            .Validate<FinancialSituationValidateStage, FinancialSituationValidatedSourceWorkbook>()
            .ApplyBusinessRules<FinancialSituationApplyBusinessRulesStage, FinancialSituationBusinessRulesResult>()
            .ShapeTarget<FinancialSituationShapeTargetStage, ShapedFinancialSituationBatch>()
            .PrepareWrite<FinancialSituationPrepareWriteStage, FinancialSituationWritePlan>()
            .Commit<FinancialSituationCommitStage, FinancialSituationCommitResult>()
            .ProjectResult<FinancialSituationProjectResultStage, FinancialSituationImportOutcome>();

    public FinancialSituationImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new FinancialSituationImportOutcome(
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
        services.AddTransient<FinancialSituationReadSourceStage>();
        services.AddTransient<FinancialSituationValidateStage>();
        services.AddTransient<FinancialSituationApplyBusinessRulesStage>();
        services.AddTransient<FinancialSituationShapeTargetStage>();
        services.AddTransient<FinancialSituationPrepareWriteStage>();
        services.AddTransient<FinancialSituationCommitStage>();
        services.AddTransient<FinancialSituationProjectResultStage>();
        return services;
    }
}
