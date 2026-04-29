using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateCurrentExpenditureSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IPrivateCurrentExpenditurePersistence persistence)
{
    private const string TableName = "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateCurrentExpenditureImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_current_expenditure.import")
            .ReadSource<PrivateCurrentExpenditureReadSourceStage, SourceWorkbook>()
            .Validate<PrivateCurrentExpenditureValidateStage, PrivateCurrentExpenditureValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateCurrentExpenditureApplyBusinessRulesStage, PrivateCurrentExpenditureBusinessRulesResult>()
            .ShapeTarget<PrivateCurrentExpenditureShapeTargetStage, ShapedPrivateCurrentExpenditureBatch>()
            .PrepareWrite<PrivateCurrentExpenditurePrepareWriteStage, PrivateCurrentExpenditureWritePlan>()
            .Commit<PrivateCurrentExpenditureCommitStage, PrivateCurrentExpenditureCommitResult>()
            .ProjectResult<PrivateCurrentExpenditureProjectResultStage, PrivateCurrentExpenditureImportOutcome>();

    public PrivateCurrentExpenditureImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateCurrentExpenditureImportOutcome(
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
        services.AddTransient<PrivateCurrentExpenditureReadSourceStage>();
        services.AddTransient<PrivateCurrentExpenditureValidateStage>();
        services.AddTransient<PrivateCurrentExpenditureApplyBusinessRulesStage>();
        services.AddTransient<PrivateCurrentExpenditureShapeTargetStage>();
        services.AddTransient<PrivateCurrentExpenditurePrepareWriteStage>();
        services.AddTransient<PrivateCurrentExpenditureCommitStage>();
        services.AddTransient<PrivateCurrentExpenditureProjectResultStage>();
        return services;
    }
}
