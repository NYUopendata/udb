using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class CashFlowsSeedPipeline(
    ReadSourceStage readSource,
    ValidateStage validate,
    ApplyBusinessRulesStage applyBusinessRules,
    ShapeTargetStage shapeTarget,
    PrepareWriteStage prepareWrite,
    CommitStage commit,
    ProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_CASH_FLOWS_STATEMENT";

    private static readonly TrackedPipelineDefinition<ImportRequest, ImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.cash_flows_statement.import")
            .ReadSource<CashFlowsSeedReadSourceStage, SourceWorkbook>()
            .Validate<CashFlowsSeedValidateStage, ValidatedSourceWorkbook>()
            .ApplyBusinessRules<CashFlowsSeedApplyBusinessRulesStage, BusinessRulesResult>()
            .ShapeTarget<CashFlowsSeedShapeTargetStage, ShapedCashFlowsBatch>()
            .PrepareWrite<CashFlowsSeedPrepareWriteStage, CashFlowsWritePlan>()
            .Commit<CashFlowsSeedCommitStage, CommitResult>()
            .ProjectResult<CashFlowsSeedProjectResultStage, ImportOutcome>();

    public ImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new ImportOutcome(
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
        services.AddTransient<CashFlowsSeedReadSourceStage>();
        services.AddTransient<CashFlowsSeedValidateStage>();
        services.AddTransient<CashFlowsSeedApplyBusinessRulesStage>();
        services.AddTransient<CashFlowsSeedShapeTargetStage>();
        services.AddTransient<CashFlowsSeedPrepareWriteStage>();
        services.AddTransient<CashFlowsSeedCommitStage>();
        services.AddTransient<CashFlowsSeedProjectResultStage>();
        return services;
    }
}

internal sealed class CashFlowsSeedReadSourceStage(
    ReadSourceStage legacyStage,
    AccountingSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, SourceWorkbook>
{
    public ErrorCollection<SourceWorkbook> Execute(ImportRequest input)
        => AccountingSeedStageAdapter.Execute(
            "ReadSource",
            source => legacyStage.Execute(source),
            input,
            context,
            static _ => 1,
            static output => output.Rows.Count,
            output => context.SetSourceRowCount(output.Rows.Count));
}

internal sealed class CashFlowsSeedValidateStage(
    ValidateStage legacyStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, ValidatedSourceWorkbook>
{
    public ErrorCollection<ValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class CashFlowsSeedApplyBusinessRulesStage(
    ApplyBusinessRulesStage legacyStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<ValidatedSourceWorkbook, BusinessRulesResult>
{
    public ErrorCollection<BusinessRulesResult> Execute(ValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class CashFlowsSeedShapeTargetStage(
    ShapeTargetStage legacyStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<BusinessRulesResult, ShapedCashFlowsBatch>
{
    public ErrorCollection<ShapedCashFlowsBatch> Execute(BusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class CashFlowsSeedPrepareWriteStage(
    PrepareWriteStage legacyStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedCashFlowsBatch, CashFlowsWritePlan>
{
    public ErrorCollection<CashFlowsWritePlan> Execute(ShapedCashFlowsBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => legacyStage.Execute(source),
            new PrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class CashFlowsSeedCommitStage(
    CommitStage legacyStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<CashFlowsWritePlan, CommitResult>
{
    public ErrorCollection<CommitResult> Execute(CashFlowsWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => legacyStage.Execute(source),
            new CashFlowsCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class CashFlowsSeedProjectResultStage(
    ProjectResultStage legacyStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<CommitResult, ImportOutcome>
{
    public ImportOutcome Execute(CommitResult input)
    {
        var outcome = legacyStage.Execute(new ProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
