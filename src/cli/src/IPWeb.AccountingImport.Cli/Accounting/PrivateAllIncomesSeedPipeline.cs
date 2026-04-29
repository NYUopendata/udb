using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateAllIncomesSeedPipeline(
    PrivateAllIncomesReadSourceStage readSource,
    PrivateAllIncomesValidateStage validate,
    PrivateAllIncomesApplyBusinessRulesStage applyBusinessRules,
    PrivateAllIncomesShapeTargetStage shapeTarget,
    PrivateAllIncomesPrepareWriteStage prepareWrite,
    PrivateAllIncomesCommitStage commit,
    PrivateAllIncomesProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_PRIVATE_ALL_INCOMES";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateAllIncomesImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_all_incomes.import")
            .ReadSource<PrivateAllIncomesSeedReadSourceStage, SourceWorkbook>()
            .Validate<PrivateAllIncomesSeedValidateStage, PrivateAllIncomesValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateAllIncomesSeedApplyBusinessRulesStage, PrivateAllIncomesBusinessRulesResult>()
            .ShapeTarget<PrivateAllIncomesSeedShapeTargetStage, ShapedPrivateAllIncomesBatch>()
            .PrepareWrite<PrivateAllIncomesSeedPrepareWriteStage, PrivateAllIncomesWritePlan>()
            .Commit<PrivateAllIncomesSeedCommitStage, PrivateAllIncomesCommitResult>()
            .ProjectResult<PrivateAllIncomesSeedProjectResultStage, PrivateAllIncomesImportOutcome>();

    public PrivateAllIncomesImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateAllIncomesImportOutcome(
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
        services.AddTransient<PrivateAllIncomesSeedReadSourceStage>();
        services.AddTransient<PrivateAllIncomesSeedValidateStage>();
        services.AddTransient<PrivateAllIncomesSeedApplyBusinessRulesStage>();
        services.AddTransient<PrivateAllIncomesSeedShapeTargetStage>();
        services.AddTransient<PrivateAllIncomesSeedPrepareWriteStage>();
        services.AddTransient<PrivateAllIncomesSeedCommitStage>();
        services.AddTransient<PrivateAllIncomesSeedProjectResultStage>();
        return services;
    }
}

internal sealed class PrivateAllIncomesSeedReadSourceStage(
    PrivateAllIncomesReadSourceStage behaviorStage,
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

internal sealed class PrivateAllIncomesSeedValidateStage(
    PrivateAllIncomesValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, PrivateAllIncomesValidatedSourceWorkbook>
{
    public ErrorCollection<PrivateAllIncomesValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class PrivateAllIncomesSeedApplyBusinessRulesStage(
    PrivateAllIncomesApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<PrivateAllIncomesValidatedSourceWorkbook, PrivateAllIncomesBusinessRulesResult>
{
    public ErrorCollection<PrivateAllIncomesBusinessRulesResult> Execute(PrivateAllIncomesValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateAllIncomesSeedShapeTargetStage(
    PrivateAllIncomesShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<PrivateAllIncomesBusinessRulesResult, ShapedPrivateAllIncomesBatch>
{
    public ErrorCollection<ShapedPrivateAllIncomesBatch> Execute(PrivateAllIncomesBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class PrivateAllIncomesSeedPrepareWriteStage(
    PrivateAllIncomesPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedPrivateAllIncomesBatch, PrivateAllIncomesWritePlan>
{
    public ErrorCollection<PrivateAllIncomesWritePlan> Execute(ShapedPrivateAllIncomesBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new PrivateAllIncomesPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateAllIncomesSeedCommitStage(
    PrivateAllIncomesCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<PrivateAllIncomesWritePlan, PrivateAllIncomesCommitResult>
{
    public ErrorCollection<PrivateAllIncomesCommitResult> Execute(PrivateAllIncomesWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new PrivateAllIncomesCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class PrivateAllIncomesSeedProjectResultStage(
    PrivateAllIncomesProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<PrivateAllIncomesCommitResult, PrivateAllIncomesImportOutcome>
{
    public PrivateAllIncomesImportOutcome Execute(PrivateAllIncomesCommitResult input)
    {
        var outcome = behaviorStage.Execute(new PrivateAllIncomesProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
