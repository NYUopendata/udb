using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class TuitionsFeesIncomeSeedPipeline(
    TuitionsFeesIncomeReadSourceStage readSource,
    TuitionsFeesIncomeValidateStage validate,
    TuitionsFeesIncomeApplyBusinessRulesStage applyBusinessRules,
    TuitionsFeesIncomeShapeTargetStage shapeTarget,
    TuitionsFeesIncomePrepareWriteStage prepareWrite,
    TuitionsFeesIncomeCommitStage commit,
    TuitionsFeesIncomeProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_TUITIONS_FEES_INCOME";

    private static readonly TrackedPipelineDefinition<ImportRequest, TuitionsFeesIncomeImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.tuitions_fees_income.import")
            .ReadSource<TuitionsFeesIncomeSeedReadSourceStage, SourceWorkbook>()
            .Validate<TuitionsFeesIncomeSeedValidateStage, TuitionsFeesIncomeValidatedSourceWorkbook>()
            .ApplyBusinessRules<TuitionsFeesIncomeSeedApplyBusinessRulesStage, TuitionsFeesIncomeBusinessRulesResult>()
            .ShapeTarget<TuitionsFeesIncomeSeedShapeTargetStage, ShapedTuitionsFeesIncomeBatch>()
            .PrepareWrite<TuitionsFeesIncomeSeedPrepareWriteStage, TuitionsFeesIncomeWritePlan>()
            .Commit<TuitionsFeesIncomeSeedCommitStage, TuitionsFeesIncomeCommitResult>()
            .ProjectResult<TuitionsFeesIncomeSeedProjectResultStage, TuitionsFeesIncomeImportOutcome>();

    public TuitionsFeesIncomeImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new TuitionsFeesIncomeImportOutcome(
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
        services.AddTransient<TuitionsFeesIncomeSeedReadSourceStage>();
        services.AddTransient<TuitionsFeesIncomeSeedValidateStage>();
        services.AddTransient<TuitionsFeesIncomeSeedApplyBusinessRulesStage>();
        services.AddTransient<TuitionsFeesIncomeSeedShapeTargetStage>();
        services.AddTransient<TuitionsFeesIncomeSeedPrepareWriteStage>();
        services.AddTransient<TuitionsFeesIncomeSeedCommitStage>();
        services.AddTransient<TuitionsFeesIncomeSeedProjectResultStage>();
        return services;
    }
}

internal sealed class TuitionsFeesIncomeSeedReadSourceStage(
    TuitionsFeesIncomeReadSourceStage behaviorStage,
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

internal sealed class TuitionsFeesIncomeSeedValidateStage(
    TuitionsFeesIncomeValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, TuitionsFeesIncomeValidatedSourceWorkbook>
{
    public ErrorCollection<TuitionsFeesIncomeValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class TuitionsFeesIncomeSeedApplyBusinessRulesStage(
    TuitionsFeesIncomeApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<TuitionsFeesIncomeValidatedSourceWorkbook, TuitionsFeesIncomeBusinessRulesResult>
{
    public ErrorCollection<TuitionsFeesIncomeBusinessRulesResult> Execute(TuitionsFeesIncomeValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class TuitionsFeesIncomeSeedShapeTargetStage(
    TuitionsFeesIncomeShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<TuitionsFeesIncomeBusinessRulesResult, ShapedTuitionsFeesIncomeBatch>
{
    public ErrorCollection<ShapedTuitionsFeesIncomeBatch> Execute(TuitionsFeesIncomeBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class TuitionsFeesIncomeSeedPrepareWriteStage(
    TuitionsFeesIncomePrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedTuitionsFeesIncomeBatch, TuitionsFeesIncomeWritePlan>
{
    public ErrorCollection<TuitionsFeesIncomeWritePlan> Execute(ShapedTuitionsFeesIncomeBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new TuitionsFeesIncomePrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class TuitionsFeesIncomeSeedCommitStage(
    TuitionsFeesIncomeCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<TuitionsFeesIncomeWritePlan, TuitionsFeesIncomeCommitResult>
{
    public ErrorCollection<TuitionsFeesIncomeCommitResult> Execute(TuitionsFeesIncomeWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new TuitionsFeesIncomeCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class TuitionsFeesIncomeSeedProjectResultStage(
    TuitionsFeesIncomeProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<TuitionsFeesIncomeCommitResult, TuitionsFeesIncomeImportOutcome>
{
    public TuitionsFeesIncomeImportOutcome Execute(TuitionsFeesIncomeCommitResult input)
    {
        var outcome = behaviorStage.Execute(new TuitionsFeesIncomeProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
