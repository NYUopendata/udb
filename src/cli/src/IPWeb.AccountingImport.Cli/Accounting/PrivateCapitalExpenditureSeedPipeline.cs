using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class PrivateCapitalExpenditureSeedPipeline(
    PrivateCapitalExpenditureReadSourceStage readSource,
    PrivateCapitalExpenditureValidateStage validate,
    PrivateCapitalExpenditureApplyBusinessRulesStage applyBusinessRules,
    PrivateCapitalExpenditureShapeTargetStage shapeTarget,
    PrivateCapitalExpenditurePrepareWriteStage prepareWrite,
    PrivateCapitalExpenditureCommitStage commit,
    PrivateCapitalExpenditureProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";

    private static readonly TrackedPipelineDefinition<ImportRequest, PrivateCapitalExpenditureImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.private_capital_expenditure.import")
            .ReadSource<PrivateCapitalExpenditureSeedReadSourceStage, SourceWorkbook>()
            .Validate<PrivateCapitalExpenditureSeedValidateStage, PrivateCapitalExpenditureValidatedSourceWorkbook>()
            .ApplyBusinessRules<PrivateCapitalExpenditureSeedApplyBusinessRulesStage, PrivateCapitalExpenditureBusinessRulesResult>()
            .ShapeTarget<PrivateCapitalExpenditureSeedShapeTargetStage, ShapedPrivateCapitalExpenditureBatch>()
            .PrepareWrite<PrivateCapitalExpenditureSeedPrepareWriteStage, PrivateCapitalExpenditureWritePlan>()
            .Commit<PrivateCapitalExpenditureSeedCommitStage, PrivateCapitalExpenditureCommitResult>()
            .ProjectResult<PrivateCapitalExpenditureSeedProjectResultStage, PrivateCapitalExpenditureImportOutcome>();

    public PrivateCapitalExpenditureImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new PrivateCapitalExpenditureImportOutcome(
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
        services.AddTransient<PrivateCapitalExpenditureSeedReadSourceStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedValidateStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedApplyBusinessRulesStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedShapeTargetStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedPrepareWriteStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedCommitStage>();
        services.AddTransient<PrivateCapitalExpenditureSeedProjectResultStage>();
        return services;
    }
}

internal sealed class PrivateCapitalExpenditureSeedReadSourceStage(
    PrivateCapitalExpenditureReadSourceStage behaviorStage,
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

internal sealed class PrivateCapitalExpenditureSeedValidateStage(
    PrivateCapitalExpenditureValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, PrivateCapitalExpenditureValidatedSourceWorkbook>
{
    public ErrorCollection<PrivateCapitalExpenditureValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class PrivateCapitalExpenditureSeedApplyBusinessRulesStage(
    PrivateCapitalExpenditureApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<PrivateCapitalExpenditureValidatedSourceWorkbook, PrivateCapitalExpenditureBusinessRulesResult>
{
    public ErrorCollection<PrivateCapitalExpenditureBusinessRulesResult> Execute(PrivateCapitalExpenditureValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCapitalExpenditureSeedShapeTargetStage(
    PrivateCapitalExpenditureShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<PrivateCapitalExpenditureBusinessRulesResult, ShapedPrivateCapitalExpenditureBatch>
{
    public ErrorCollection<ShapedPrivateCapitalExpenditureBatch> Execute(PrivateCapitalExpenditureBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class PrivateCapitalExpenditureSeedPrepareWriteStage(
    PrivateCapitalExpenditurePrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedPrivateCapitalExpenditureBatch, PrivateCapitalExpenditureWritePlan>
{
    public ErrorCollection<PrivateCapitalExpenditureWritePlan> Execute(ShapedPrivateCapitalExpenditureBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new PrivateCapitalExpenditurePrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCapitalExpenditureSeedCommitStage(
    PrivateCapitalExpenditureCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<PrivateCapitalExpenditureWritePlan, PrivateCapitalExpenditureCommitResult>
{
    public ErrorCollection<PrivateCapitalExpenditureCommitResult> Execute(PrivateCapitalExpenditureWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new PrivateCapitalExpenditureCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class PrivateCapitalExpenditureSeedProjectResultStage(
    PrivateCapitalExpenditureProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<PrivateCapitalExpenditureCommitResult, PrivateCapitalExpenditureImportOutcome>
{
    public PrivateCapitalExpenditureImportOutcome Execute(PrivateCapitalExpenditureCommitResult input)
    {
        var outcome = behaviorStage.Execute(new PrivateCapitalExpenditureProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
