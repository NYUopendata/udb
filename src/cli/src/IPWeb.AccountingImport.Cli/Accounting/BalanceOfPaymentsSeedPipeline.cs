using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class BalanceOfPaymentsSeedPipeline(
    BalanceOfPaymentsReadSourceStage readSource,
    BalanceOfPaymentsValidateStage validate,
    BalanceOfPaymentsApplyBusinessRulesStage applyBusinessRules,
    BalanceOfPaymentsShapeTargetStage shapeTarget,
    BalanceOfPaymentsPrepareWriteStage prepareWrite,
    BalanceOfPaymentsCommitStage commit,
    BalanceOfPaymentsProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_BALANCE_OF_PAYMENTS";

    private static readonly TrackedPipelineDefinition<ImportRequest, BalanceOfPaymentsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.balance_of_payments.import")
            .ReadSource<BalanceOfPaymentsSeedReadSourceStage, SourceWorkbook>()
            .Validate<BalanceOfPaymentsSeedValidateStage, BalanceOfPaymentsValidatedSourceWorkbook>()
            .ApplyBusinessRules<BalanceOfPaymentsSeedApplyBusinessRulesStage, BalanceOfPaymentsBusinessRulesResult>()
            .ShapeTarget<BalanceOfPaymentsSeedShapeTargetStage, ShapedBalanceOfPaymentsBatch>()
            .PrepareWrite<BalanceOfPaymentsSeedPrepareWriteStage, BalanceOfPaymentsWritePlan>()
            .Commit<BalanceOfPaymentsSeedCommitStage, BalanceOfPaymentsCommitResult>()
            .ProjectResult<BalanceOfPaymentsSeedProjectResultStage, BalanceOfPaymentsImportOutcome>();

    public BalanceOfPaymentsImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new BalanceOfPaymentsImportOutcome(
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
        services.AddTransient<BalanceOfPaymentsSeedReadSourceStage>();
        services.AddTransient<BalanceOfPaymentsSeedValidateStage>();
        services.AddTransient<BalanceOfPaymentsSeedApplyBusinessRulesStage>();
        services.AddTransient<BalanceOfPaymentsSeedShapeTargetStage>();
        services.AddTransient<BalanceOfPaymentsSeedPrepareWriteStage>();
        services.AddTransient<BalanceOfPaymentsSeedCommitStage>();
        services.AddTransient<BalanceOfPaymentsSeedProjectResultStage>();
        return services;
    }
}

internal sealed class BalanceOfPaymentsSeedReadSourceStage(
    BalanceOfPaymentsReadSourceStage behaviorStage,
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

internal sealed class BalanceOfPaymentsSeedValidateStage(
    BalanceOfPaymentsValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, BalanceOfPaymentsValidatedSourceWorkbook>
{
    public ErrorCollection<BalanceOfPaymentsValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class BalanceOfPaymentsSeedApplyBusinessRulesStage(
    BalanceOfPaymentsApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<BalanceOfPaymentsValidatedSourceWorkbook, BalanceOfPaymentsBusinessRulesResult>
{
    public ErrorCollection<BalanceOfPaymentsBusinessRulesResult> Execute(BalanceOfPaymentsValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class BalanceOfPaymentsSeedShapeTargetStage(
    BalanceOfPaymentsShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<BalanceOfPaymentsBusinessRulesResult, ShapedBalanceOfPaymentsBatch>
{
    public ErrorCollection<ShapedBalanceOfPaymentsBatch> Execute(BalanceOfPaymentsBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class BalanceOfPaymentsSeedPrepareWriteStage(
    BalanceOfPaymentsPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedBalanceOfPaymentsBatch, BalanceOfPaymentsWritePlan>
{
    public ErrorCollection<BalanceOfPaymentsWritePlan> Execute(ShapedBalanceOfPaymentsBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new BalanceOfPaymentsPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class BalanceOfPaymentsSeedCommitStage(
    BalanceOfPaymentsCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<BalanceOfPaymentsWritePlan, BalanceOfPaymentsCommitResult>
{
    public ErrorCollection<BalanceOfPaymentsCommitResult> Execute(BalanceOfPaymentsWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new BalanceOfPaymentsCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class BalanceOfPaymentsSeedProjectResultStage(
    BalanceOfPaymentsProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<BalanceOfPaymentsCommitResult, BalanceOfPaymentsImportOutcome>
{
    public BalanceOfPaymentsImportOutcome Execute(BalanceOfPaymentsCommitResult input)
    {
        var outcome = behaviorStage.Execute(new BalanceOfPaymentsProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
