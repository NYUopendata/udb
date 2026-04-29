using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class RelatedRatioSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IRelatedRatioPersistence persistence)
{
    private const string TableName = "ACCOUNTING_RELATED_RATIO";

    private static readonly TrackedPipelineDefinition<ImportRequest, RelatedRatioImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.related_ratio.import")
            .ReadSource<RelatedRatioReadSourceStage, SourceWorkbook>()
            .Validate<RelatedRatioValidateStage, RelatedRatioValidatedSourceWorkbook>()
            .ApplyBusinessRules<RelatedRatioApplyBusinessRulesStage, RelatedRatioBusinessRulesResult>()
            .ShapeTarget<RelatedRatioShapeTargetStage, ShapedRelatedRatioBatch>()
            .PrepareWrite<RelatedRatioPrepareWriteStage, RelatedRatioWritePlan>()
            .Commit<RelatedRatioCommitStage, RelatedRatioCommitResult>()
            .ProjectResult<RelatedRatioProjectResultStage, RelatedRatioImportOutcome>();

    public RelatedRatioImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new RelatedRatioImportOutcome(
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
        services.AddTransient<RelatedRatioReadSourceStage>();
        services.AddTransient<RelatedRatioValidateStage>();
        services.AddTransient<RelatedRatioApplyBusinessRulesStage>();
        services.AddTransient<RelatedRatioShapeTargetStage>();
        services.AddTransient<RelatedRatioPrepareWriteStage>();
        services.AddTransient<RelatedRatioCommitStage>();
        services.AddTransient<RelatedRatioProjectResultStage>();
        return services;
    }
}
