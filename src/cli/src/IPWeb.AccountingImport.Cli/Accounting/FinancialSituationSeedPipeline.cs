using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class FinancialSituationSeedPipeline(
    FinancialSituationReadSourceStage readSource,
    FinancialSituationValidateStage validate,
    FinancialSituationApplyBusinessRulesStage applyBusinessRules,
    FinancialSituationShapeTargetStage shapeTarget,
    FinancialSituationPrepareWriteStage prepareWrite,
    FinancialSituationCommitStage commit,
    FinancialSituationProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_FINANCIAL_SITUATION";

    private static readonly TrackedPipelineDefinition<ImportRequest, FinancialSituationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.financial_situation.import")
            .ReadSource<FinancialSituationSeedReadSourceStage, SourceWorkbook>()
            .Validate<FinancialSituationSeedValidateStage, FinancialSituationValidatedSourceWorkbook>()
            .ApplyBusinessRules<FinancialSituationSeedApplyBusinessRulesStage, FinancialSituationBusinessRulesResult>()
            .ShapeTarget<FinancialSituationSeedShapeTargetStage, ShapedFinancialSituationBatch>()
            .PrepareWrite<FinancialSituationSeedPrepareWriteStage, FinancialSituationWritePlan>()
            .Commit<FinancialSituationSeedCommitStage, FinancialSituationCommitResult>()
            .ProjectResult<FinancialSituationSeedProjectResultStage, FinancialSituationImportOutcome>();

    public FinancialSituationImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new FinancialSituationImportOutcome(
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
        services.AddTransient<FinancialSituationSeedReadSourceStage>();
        services.AddTransient<FinancialSituationSeedValidateStage>();
        services.AddTransient<FinancialSituationSeedApplyBusinessRulesStage>();
        services.AddTransient<FinancialSituationSeedShapeTargetStage>();
        services.AddTransient<FinancialSituationSeedPrepareWriteStage>();
        services.AddTransient<FinancialSituationSeedCommitStage>();
        services.AddTransient<FinancialSituationSeedProjectResultStage>();
        return services;
    }
}

internal sealed class FinancialSituationSeedReadSourceStage(
    FinancialSituationReadSourceStage behaviorStage,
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

internal sealed class FinancialSituationSeedValidateStage(
    FinancialSituationValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, FinancialSituationValidatedSourceWorkbook>
{
    public ErrorCollection<FinancialSituationValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class FinancialSituationSeedApplyBusinessRulesStage(
    FinancialSituationApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<FinancialSituationValidatedSourceWorkbook, FinancialSituationBusinessRulesResult>
{
    public ErrorCollection<FinancialSituationBusinessRulesResult> Execute(FinancialSituationValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class FinancialSituationSeedShapeTargetStage(
    FinancialSituationShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<FinancialSituationBusinessRulesResult, ShapedFinancialSituationBatch>
{
    public ErrorCollection<ShapedFinancialSituationBatch> Execute(FinancialSituationBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class FinancialSituationSeedPrepareWriteStage(
    FinancialSituationPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedFinancialSituationBatch, FinancialSituationWritePlan>
{
    public ErrorCollection<FinancialSituationWritePlan> Execute(ShapedFinancialSituationBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new FinancialSituationPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class FinancialSituationSeedCommitStage(
    FinancialSituationCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<FinancialSituationWritePlan, FinancialSituationCommitResult>
{
    public ErrorCollection<FinancialSituationCommitResult> Execute(FinancialSituationWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new FinancialSituationCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class FinancialSituationSeedProjectResultStage(
    FinancialSituationProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<FinancialSituationCommitResult, FinancialSituationImportOutcome>
{
    public FinancialSituationImportOutcome Execute(FinancialSituationCommitResult input)
    {
        var outcome = behaviorStage.Execute(new FinancialSituationProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
