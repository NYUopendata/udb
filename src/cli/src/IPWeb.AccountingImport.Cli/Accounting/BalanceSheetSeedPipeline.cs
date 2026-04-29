using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class BalanceSheetSeedPipeline(
    BalanceSheetReadSourceStage readSource,
    BalanceSheetValidateStage validate,
    BalanceSheetApplyBusinessRulesStage applyBusinessRules,
    BalanceSheetShapeTargetStage shapeTarget,
    BalanceSheetPrepareWriteStage prepareWrite,
    BalanceSheetCommitStage commit,
    BalanceSheetProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_BALANCE_SHEET";

    private static readonly TrackedPipelineDefinition<ImportRequest, BalanceSheetImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.balance_sheet.import")
            .ReadSource<BalanceSheetSeedReadSourceStage, SourceWorkbook>()
            .Validate<BalanceSheetSeedValidateStage, BalanceSheetValidatedSourceWorkbook>()
            .ApplyBusinessRules<BalanceSheetSeedApplyBusinessRulesStage, BalanceSheetBusinessRulesResult>()
            .ShapeTarget<BalanceSheetSeedShapeTargetStage, ShapedBalanceSheetBatch>()
            .PrepareWrite<BalanceSheetSeedPrepareWriteStage, BalanceSheetWritePlan>()
            .Commit<BalanceSheetSeedCommitStage, BalanceSheetCommitResult>()
            .ProjectResult<BalanceSheetSeedProjectResultStage, BalanceSheetImportOutcome>();

    public BalanceSheetImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new BalanceSheetImportOutcome(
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
        services.AddTransient<BalanceSheetSeedReadSourceStage>();
        services.AddTransient<BalanceSheetSeedValidateStage>();
        services.AddTransient<BalanceSheetSeedApplyBusinessRulesStage>();
        services.AddTransient<BalanceSheetSeedShapeTargetStage>();
        services.AddTransient<BalanceSheetSeedPrepareWriteStage>();
        services.AddTransient<BalanceSheetSeedCommitStage>();
        services.AddTransient<BalanceSheetSeedProjectResultStage>();
        return services;
    }
}

internal sealed class BalanceSheetSeedReadSourceStage(
    BalanceSheetReadSourceStage behaviorStage,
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

internal sealed class BalanceSheetSeedValidateStage(
    BalanceSheetValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, BalanceSheetValidatedSourceWorkbook>
{
    public ErrorCollection<BalanceSheetValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class BalanceSheetSeedApplyBusinessRulesStage(
    BalanceSheetApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<BalanceSheetValidatedSourceWorkbook, BalanceSheetBusinessRulesResult>
{
    public ErrorCollection<BalanceSheetBusinessRulesResult> Execute(BalanceSheetValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class BalanceSheetSeedShapeTargetStage(
    BalanceSheetShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<BalanceSheetBusinessRulesResult, ShapedBalanceSheetBatch>
{
    public ErrorCollection<ShapedBalanceSheetBatch> Execute(BalanceSheetBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class BalanceSheetSeedPrepareWriteStage(
    BalanceSheetPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedBalanceSheetBatch, BalanceSheetWritePlan>
{
    public ErrorCollection<BalanceSheetWritePlan> Execute(ShapedBalanceSheetBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new BalanceSheetPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class BalanceSheetSeedCommitStage(
    BalanceSheetCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<BalanceSheetWritePlan, BalanceSheetCommitResult>
{
    public ErrorCollection<BalanceSheetCommitResult> Execute(BalanceSheetWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new BalanceSheetCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class BalanceSheetSeedProjectResultStage(
    BalanceSheetProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<BalanceSheetCommitResult, BalanceSheetImportOutcome>
{
    public BalanceSheetImportOutcome Execute(BalanceSheetCommitResult input)
    {
        var outcome = behaviorStage.Execute(new BalanceSheetProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
