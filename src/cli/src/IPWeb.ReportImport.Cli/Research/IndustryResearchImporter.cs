using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.ReportImport.Cli.Research;

public sealed class IndustryResearchWarningState
{
    private readonly List<IndustryResearchWarning> warnings = [];
    public IReadOnlyList<IndustryResearchWarning> Snapshot() => Array.AsReadOnly(warnings.ToArray());
    public void Clear() => warnings.Clear();
    public void Add(IndustryResearchWarning warning) => warnings.Add(warning);
}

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
        var warnings=new IndustryResearchWarningState();
        using var services=new ServiceCollection().AddSingleton(context).AddSingleton(warnings).AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock)
            .AddTransient<IndustryResearchReadSourceStage>().AddTransient<IndustryResearchValidateStage>()
            .AddTransient<IndustryResearchApplyBusinessRulesStage>().AddTransient<IndustryResearchShapeTargetStage>()
            .AddTransient<IndustryResearchPrepareWriteStage>().AddTransient<IndustryResearchCommitStage>()
            .AddTransient<IndustryResearchProjectResultStage>().BuildServiceProvider();
        var result=new TrackedPipelineExecutor(services).Execute(Definition,request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false,"dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT",context.SourceRowCount,
                context.StageTraces.LastOrDefault(t=>t.Stage=="PrepareWrite")?.OutputCount??0,
                context.SnapshotStageTraces(),AccountingSeedErrorMapper.ToValidationIssues(result.Errors),null) { Warnings=warnings.Snapshot() };
    }
}
