using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Research;

public sealed class CooperativeImporter(ISpinOutUniversityQueryService universities,
    ISpinOutPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, SpinOutOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("research.cooperative.import")
            .ReadSource<SpinOutReadSourceStage, SpinOutSource>()
            .Validate<CooperativeValidateStage, CooperativeValidated>()
            .ApplyBusinessRules<CooperativeApplyBusinessRulesStage, CooperativeRuled>()
            .ShapeTarget<CooperativeShapeTargetStage, CooperativeShaped>()
            .PrepareWrite<CooperativePrepareWriteStage, SpinOutWritePlan>()
            .Commit<SpinOutCommitStage, SpinOutCommitResult>()
            .ProjectResult<SpinOutProjectResultStage, SpinOutOutcome>();

    public SpinOutOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var warnings = new SpinOutWarningState();
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(warnings)
            .AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<SpinOutReadSourceStage>().AddTransient<CooperativeValidateStage>()
            .AddTransient<CooperativeApplyBusinessRulesStage>().AddTransient<CooperativeShapeTargetStage>()
            .AddTransient<CooperativePrepareWriteStage>().AddTransient<SpinOutCommitStage>()
            .AddTransient<SpinOutProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false, context.SourceRowCount, context.StageTraces.LastOrDefault(t => t.Stage == "PrepareWrite")?.OutputCount ?? 0,
                AccountingSeedErrorMapper.ToValidationIssues(result.Errors), warnings.Warnings, context.SnapshotStageTraces(), null);
    }
}
