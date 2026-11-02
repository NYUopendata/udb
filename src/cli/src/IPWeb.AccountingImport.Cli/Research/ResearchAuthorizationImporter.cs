using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Research;

public sealed class ResearchAuthorizationDiagnosticState
{
    public ImmutableArray<ResearchAuthorizationIssue> Issues { get; private set; } = [];
    public void Capture(ResearchAuthorizationIssue issue) => Issues = [issue];
}

public sealed class ResearchAuthorizationImporter(IResearchAuthorizationUniversityQueryService universities,
    IResearchAuthorizationPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, ResearchAuthorizationOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("research.research_authorization.import")
            .ReadSource<ResearchAuthorizationReadSourceStage, ResearchAuthorizationSource>()
            .Validate<ResearchAuthorizationValidateStage, ResearchAuthorizationValidated>()
            .ApplyBusinessRules<ResearchAuthorizationApplyBusinessRulesStage, ResearchAuthorizationRuled>()
            .ShapeTarget<ResearchAuthorizationShapeTargetStage, ResearchAuthorizationShaped>()
            .PrepareWrite<ResearchAuthorizationPrepareWriteStage, ResearchAuthorizationWritePlan>()
            .Commit<ResearchAuthorizationCommitStage, ResearchAuthorizationCommitResult>()
            .ProjectResult<ResearchAuthorizationProjectResultStage, ResearchAuthorizationOutcome>();

    public ResearchAuthorizationOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var diagnostics = new ResearchAuthorizationDiagnosticState();
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(diagnostics)
            .AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<ResearchAuthorizationReadSourceStage>().AddTransient<ResearchAuthorizationValidateStage>()
            .AddTransient<ResearchAuthorizationApplyBusinessRulesStage>().AddTransient<ResearchAuthorizationShapeTargetStage>()
            .AddTransient<ResearchAuthorizationPrepareWriteStage>().AddTransient<ResearchAuthorizationCommitStage>()
            .AddTransient<ResearchAuthorizationProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false, context.SourceRowCount, context.StageTraces.LastOrDefault(t => t.Stage == "PrepareWrite")?.OutputCount ?? 0,
                diagnostics.Issues.IsEmpty ? AccountingSeedErrorMapper.ToValidationIssues(result.Errors).Select(x => new ResearchAuthorizationIssue(x.Code,x.Message,null,x.SourceRowNumber,null,x.Field,null)).ToArray() : diagnostics.Issues, [], context.SnapshotStageTraces(), null);
    }
}
