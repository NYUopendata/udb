using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class RelatedRatioSeedPipeline(
    RelatedRatioReadSourceStage readSource,
    RelatedRatioValidateStage validate,
    RelatedRatioApplyBusinessRulesStage applyBusinessRules,
    RelatedRatioShapeTargetStage shapeTarget,
    RelatedRatioPrepareWriteStage prepareWrite,
    RelatedRatioCommitStage commit,
    RelatedRatioProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_RELATED_RATIO";

    private static readonly TrackedPipelineDefinition<ImportRequest, RelatedRatioImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.related_ratio.import")
            .ReadSource<RelatedRatioSeedReadSourceStage, SourceWorkbook>()
            .Validate<RelatedRatioSeedValidateStage, RelatedRatioValidatedSourceWorkbook>()
            .ApplyBusinessRules<RelatedRatioSeedApplyBusinessRulesStage, RelatedRatioBusinessRulesResult>()
            .ShapeTarget<RelatedRatioSeedShapeTargetStage, ShapedRelatedRatioBatch>()
            .PrepareWrite<RelatedRatioSeedPrepareWriteStage, RelatedRatioWritePlan>()
            .Commit<RelatedRatioSeedCommitStage, RelatedRatioCommitResult>()
            .ProjectResult<RelatedRatioSeedProjectResultStage, RelatedRatioImportOutcome>();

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
        services.AddSingleton(readSource);
        services.AddSingleton(validate);
        services.AddSingleton(applyBusinessRules);
        services.AddSingleton(shapeTarget);
        services.AddSingleton(prepareWrite);
        services.AddSingleton(commit);
        services.AddSingleton(projectResult);
        services.AddTransient<RelatedRatioSeedReadSourceStage>();
        services.AddTransient<RelatedRatioSeedValidateStage>();
        services.AddTransient<RelatedRatioSeedApplyBusinessRulesStage>();
        services.AddTransient<RelatedRatioSeedShapeTargetStage>();
        services.AddTransient<RelatedRatioSeedPrepareWriteStage>();
        services.AddTransient<RelatedRatioSeedCommitStage>();
        services.AddTransient<RelatedRatioSeedProjectResultStage>();
        return services;
    }
}

internal sealed class RelatedRatioSeedReadSourceStage(
    RelatedRatioReadSourceStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, SourceWorkbook>
{
    public ErrorCollection<SourceWorkbook> Execute(ImportRequest input)
        => AccountingSeedStageAdapter.Execute(
            "ReadSource",
            source => behaviorStage.Execute(source),
            input,
            context,
            static _ => 1,
            static output => output.Rows.Count,
            output => context.SetSourceRowCount(output.Rows.Count));
}

internal sealed class RelatedRatioSeedValidateStage(
    RelatedRatioValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, RelatedRatioValidatedSourceWorkbook>
{
    public ErrorCollection<RelatedRatioValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class RelatedRatioSeedApplyBusinessRulesStage(
    RelatedRatioApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<RelatedRatioValidatedSourceWorkbook, RelatedRatioBusinessRulesResult>
{
    public ErrorCollection<RelatedRatioBusinessRulesResult> Execute(RelatedRatioValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class RelatedRatioSeedShapeTargetStage(
    RelatedRatioShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<RelatedRatioBusinessRulesResult, ShapedRelatedRatioBatch>
{
    public ErrorCollection<ShapedRelatedRatioBatch> Execute(RelatedRatioBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class RelatedRatioSeedPrepareWriteStage(
    RelatedRatioPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedRelatedRatioBatch, RelatedRatioWritePlan>
{
    public ErrorCollection<RelatedRatioWritePlan> Execute(ShapedRelatedRatioBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new RelatedRatioPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class RelatedRatioSeedCommitStage(
    RelatedRatioCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<RelatedRatioWritePlan, RelatedRatioCommitResult>
{
    public ErrorCollection<RelatedRatioCommitResult> Execute(RelatedRatioWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new RelatedRatioCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class RelatedRatioSeedProjectResultStage(
    RelatedRatioProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<RelatedRatioCommitResult, RelatedRatioImportOutcome>
{
    public RelatedRatioImportOutcome Execute(RelatedRatioCommitResult input)
    {
        var outcome = behaviorStage.Execute(new RelatedRatioProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
