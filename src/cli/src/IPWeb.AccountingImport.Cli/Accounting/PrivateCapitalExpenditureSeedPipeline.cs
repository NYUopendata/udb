using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateCapitalExpenditureSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IPrivateCapitalExpenditurePersistence persistence)
{
    private const string TableName = "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateCapitalExpenditureImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_capital_expenditure.import")
            .ReadSource<PrivateCapitalExpenditureReadSourceStage, SourceWorkbook>()
            .Validate<PrivateCapitalExpenditureValidateStage, PrivateCapitalExpenditureValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateCapitalExpenditureApplyBusinessRulesStage, PrivateCapitalExpenditureBusinessRulesResult>()
            .ShapeTarget<PrivateCapitalExpenditureShapeTargetStage, ShapedPrivateCapitalExpenditureBatch>()
            .PrepareWrite<PrivateCapitalExpenditurePrepareWriteStage, PrivateCapitalExpenditureWritePlan>()
            .Commit<PrivateCapitalExpenditureCommitStage, PrivateCapitalExpenditureCommitResult>()
            .ProjectResult<PrivateCapitalExpenditureProjectResultStage, PrivateCapitalExpenditureImportOutcome>();

    public PrivateCapitalExpenditureImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateCapitalExpenditureImportOutcome(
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
        services.AddTransient<PrivateCapitalExpenditureReadSourceStage>();
        services.AddTransient<PrivateCapitalExpenditureValidateStage>();
        services.AddTransient<PrivateCapitalExpenditureApplyBusinessRulesStage>();
        services.AddTransient<PrivateCapitalExpenditureShapeTargetStage>();
        services.AddTransient<PrivateCapitalExpenditurePrepareWriteStage>();
        services.AddTransient<PrivateCapitalExpenditureCommitStage>();
        services.AddTransient<PrivateCapitalExpenditureProjectResultStage>();
        return services;
    }
}
