using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateCurrentExpenditureSeedPipeline(
    PrivateCurrentExpenditureReadSourceStage readSource,
    PrivateCurrentExpenditureValidateStage validate,
    PrivateCurrentExpenditureApplyBusinessRulesStage applyBusinessRules,
    PrivateCurrentExpenditureShapeTargetStage shapeTarget,
    PrivateCurrentExpenditurePrepareWriteStage prepareWrite,
    PrivateCurrentExpenditureCommitStage commit,
    PrivateCurrentExpenditureProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateCurrentExpenditureImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_current_expenditure.import")
            .ReadSource<PrivateCurrentExpenditureSeedReadSourceStage, SourceWorkbook>()
            .Validate<PrivateCurrentExpenditureSeedValidateStage, PrivateCurrentExpenditureValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateCurrentExpenditureSeedApplyBusinessRulesStage, PrivateCurrentExpenditureBusinessRulesResult>()
            .ShapeTarget<PrivateCurrentExpenditureSeedShapeTargetStage, ShapedPrivateCurrentExpenditureBatch>()
            .PrepareWrite<PrivateCurrentExpenditureSeedPrepareWriteStage, PrivateCurrentExpenditureWritePlan>()
            .Commit<PrivateCurrentExpenditureSeedCommitStage, PrivateCurrentExpenditureCommitResult>()
            .ProjectResult<PrivateCurrentExpenditureSeedProjectResultStage, PrivateCurrentExpenditureImportOutcome>();

    public PrivateCurrentExpenditureImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateCurrentExpenditureImportOutcome(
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
        services.AddTransient<PrivateCurrentExpenditureSeedReadSourceStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedValidateStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedApplyBusinessRulesStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedShapeTargetStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedPrepareWriteStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedCommitStage>();
        services.AddTransient<PrivateCurrentExpenditureSeedProjectResultStage>();
        return services;
    }
}

internal sealed class PrivateCurrentExpenditureSeedReadSourceStage(
    PrivateCurrentExpenditureReadSourceStage behaviorStage,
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

internal sealed class PrivateCurrentExpenditureSeedValidateStage(
    PrivateCurrentExpenditureValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, PrivateCurrentExpenditureValidatedSourceWorkbook>
{
    public ErrorCollection<PrivateCurrentExpenditureValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedApplyBusinessRulesStage(
    PrivateCurrentExpenditureApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<PrivateCurrentExpenditureValidatedSourceWorkbook, PrivateCurrentExpenditureBusinessRulesResult>
{
    public ErrorCollection<PrivateCurrentExpenditureBusinessRulesResult> Execute(PrivateCurrentExpenditureValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedShapeTargetStage(
    PrivateCurrentExpenditureShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<PrivateCurrentExpenditureBusinessRulesResult, ShapedPrivateCurrentExpenditureBatch>
{
    public ErrorCollection<ShapedPrivateCurrentExpenditureBatch> Execute(PrivateCurrentExpenditureBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedPrepareWriteStage(
    PrivateCurrentExpenditurePrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedPrivateCurrentExpenditureBatch, PrivateCurrentExpenditureWritePlan>
{
    public ErrorCollection<PrivateCurrentExpenditureWritePlan> Execute(ShapedPrivateCurrentExpenditureBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new PrivateCurrentExpenditurePrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedCommitStage(
    PrivateCurrentExpenditureCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<PrivateCurrentExpenditureWritePlan, PrivateCurrentExpenditureCommitResult>
{
    public ErrorCollection<PrivateCurrentExpenditureCommitResult> Execute(PrivateCurrentExpenditureWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new PrivateCurrentExpenditureCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedProjectResultStage(
    PrivateCurrentExpenditureProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<PrivateCurrentExpenditureCommitResult, PrivateCurrentExpenditureImportOutcome>
{
    public PrivateCurrentExpenditureImportOutcome Execute(PrivateCurrentExpenditureCommitResult input)
    {
        var outcome = behaviorStage.Execute(new PrivateCurrentExpenditureProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
