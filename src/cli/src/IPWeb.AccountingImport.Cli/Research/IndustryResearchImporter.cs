using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Research;

public sealed class IndustryResearchImporter(IUniversityQueryService universities,IIndustryResearchPersistence persistence,Func<DateTime>? clock=null)
{
    private readonly IndustryResearchSeedPipeline _pipeline=new(universities,persistence,clock??(()=>DateTime.Now));
    public IndustryResearchOutcome Import(ImportRequest request)=>_pipeline.Import(request);
}

internal sealed class IndustryResearchSeedPipeline(IUniversityQueryService universities,IIndustryResearchPersistence persistence,Func<DateTime> clock)
{
    private static readonly TrackedPipelineDefinition<ImportRequest,IndustryResearchOutcome> Definition=
        TrackedPipelineDefinition.Start<ImportRequest>("research.industry_cooperative_research_project.import")
            .ReadSource<IndustryResearchReadSourceStage,IndustryResearchSource>()
            .Validate<IndustryResearchValidateStage,IndustryResearchValidated>()
            .ApplyBusinessRules<IndustryResearchApplyBusinessRulesStage,IndustryResearchRuled>()
            .ShapeTarget<IndustryResearchShapeTargetStage,IndustryResearchShaped>()
            .PrepareWrite<IndustryResearchPrepareWriteStage,IndustryResearchWritePlan>()
            .Commit<IndustryResearchCommitStage,IndustryResearchCommitResult>()
            .ProjectResult<IndustryResearchProjectResultStage,IndustryResearchOutcome>();

    public IndustryResearchOutcome Import(ImportRequest request)
    {
        var context=new AccountingSeedPipelineContext(request);
        using var services=new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock)
            .AddTransient<IndustryResearchReadSourceStage>().AddTransient<IndustryResearchValidateStage>()
            .AddTransient<IndustryResearchApplyBusinessRulesStage>().AddTransient<IndustryResearchShapeTargetStage>()
            .AddTransient<IndustryResearchPrepareWriteStage>().AddTransient<IndustryResearchCommitStage>()
            .AddTransient<IndustryResearchProjectResultStage>().BuildServiceProvider();
        var result=new TrackedPipelineExecutor(services).Execute(Definition,request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false,"dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT",context.SourceRowCount,
                context.StageTraces.LastOrDefault(t=>t.Stage=="PrepareWrite")?.OutputCount??0,
                context.SnapshotStageTraces(),AccountingSeedErrorMapper.ToValidationIssues(result.Errors),null);
    }
}
