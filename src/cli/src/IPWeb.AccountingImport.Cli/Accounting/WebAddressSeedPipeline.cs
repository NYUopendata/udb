using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class WebAddressSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IWebAddressPersistence persistence)
{
    private const string TableName = "ACCOUNTING_WEB_ADDRESS";

    private static readonly TrackedPipelineDefinition<ImportRequest, WebAddressImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.web_address.import")
            .ReadSource<WebAddressReadSourceStage, SourceWorkbook>()
            .Validate<WebAddressValidateStage, WebAddressValidatedSourceWorkbook>()
            .ApplyBusinessRules<WebAddressApplyBusinessRulesStage, WebAddressBusinessRulesResult>()
            .ShapeTarget<WebAddressShapeTargetStage, ShapedWebAddressBatch>()
            .PrepareWrite<WebAddressPrepareWriteStage, WebAddressWritePlan>()
            .Commit<WebAddressCommitStage, WebAddressCommitResult>()
            .ProjectResult<WebAddressProjectResultStage, WebAddressImportOutcome>();

    public WebAddressImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new WebAddressImportOutcome(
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
        services.AddTransient<WebAddressReadSourceStage>();
        services.AddTransient<WebAddressValidateStage>();
        services.AddTransient<WebAddressApplyBusinessRulesStage>();
        services.AddTransient<WebAddressShapeTargetStage>();
        services.AddTransient<WebAddressPrepareWriteStage>();
        services.AddTransient<WebAddressCommitStage>();
        services.AddTransient<WebAddressProjectResultStage>();
        return services;
    }
}
