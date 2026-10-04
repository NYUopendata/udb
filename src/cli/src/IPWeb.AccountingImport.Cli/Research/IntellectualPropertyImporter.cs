using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Research;

public sealed class IntellectualPropertyWarningState
{
    public ImmutableArray<IntellectualPropertyWarning> Warnings { get; private set; } = [];
    public void Capture(ImmutableArray<IntellectualPropertyWarning> warnings) => Warnings = warnings;
}

public sealed class IntellectualPropertyImporter(IUniversityQueryService universities,
    IIntellectualPropertyPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, IntellectualPropertyOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("research.intellectual_property.import")
            .ReadSource<IntellectualPropertyReadSourceStage, IntellectualPropertySource>()
            .Validate<IntellectualPropertyValidateStage, IntellectualPropertyValidated>()
            .ApplyBusinessRules<IntellectualPropertyApplyBusinessRulesStage, IntellectualPropertyRuled>()
            .ShapeTarget<IntellectualPropertyShapeTargetStage, IntellectualPropertyShaped>()
            .PrepareWrite<IntellectualPropertyPrepareWriteStage, IntellectualPropertyWritePlan>()
            .Commit<IntellectualPropertyCommitStage, IntellectualPropertyCommitResult>()
            .ProjectResult<IntellectualPropertyProjectResultStage, IntellectualPropertyOutcome>();

    public IntellectualPropertyOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var warnings = new IntellectualPropertyWarningState();
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(warnings)
            .AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<IntellectualPropertyReadSourceStage>().AddTransient<IntellectualPropertyValidateStage>()
            .AddTransient<IntellectualPropertyApplyBusinessRulesStage>().AddTransient<IntellectualPropertyShapeTargetStage>()
            .AddTransient<IntellectualPropertyPrepareWriteStage>().AddTransient<IntellectualPropertyCommitStage>()
            .AddTransient<IntellectualPropertyProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false, context.SourceRowCount, context.StageTraces.LastOrDefault(t => t.Stage == "PrepareWrite")?.OutputCount ?? 0,
                AccountingSeedErrorMapper.ToValidationIssues(result.Errors), warnings.Warnings, context.SnapshotStageTraces(), null);
    }
}
