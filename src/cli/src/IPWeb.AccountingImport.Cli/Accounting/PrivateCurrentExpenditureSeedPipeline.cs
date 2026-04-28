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
    PrivateCurrentExpenditureReadSourceStage legacyStage,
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

internal sealed class PrivateCurrentExpenditureSeedValidateStage(
    PrivateCurrentExpenditureValidateStage legacyStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, PrivateCurrentExpenditureValidatedSourceWorkbook>
{
    public ErrorCollection<PrivateCurrentExpenditureValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedApplyBusinessRulesStage(
    PrivateCurrentExpenditureApplyBusinessRulesStage legacyStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<PrivateCurrentExpenditureValidatedSourceWorkbook, PrivateCurrentExpenditureBusinessRulesResult>
{
    public ErrorCollection<PrivateCurrentExpenditureBusinessRulesResult> Execute(PrivateCurrentExpenditureValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedShapeTargetStage(
    PrivateCurrentExpenditureShapeTargetStage legacyStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<PrivateCurrentExpenditureBusinessRulesResult, ShapedPrivateCurrentExpenditureBatch>
{
    public ErrorCollection<ShapedPrivateCurrentExpenditureBatch> Execute(PrivateCurrentExpenditureBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedPrepareWriteStage(
    PrivateCurrentExpenditurePrepareWriteStage legacyStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedPrivateCurrentExpenditureBatch, PrivateCurrentExpenditureWritePlan>
{
    public ErrorCollection<PrivateCurrentExpenditureWritePlan> Execute(ShapedPrivateCurrentExpenditureBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => legacyStage.Execute(source),
            new PrivateCurrentExpenditurePrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedCommitStage(
    PrivateCurrentExpenditureCommitStage legacyStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<PrivateCurrentExpenditureWritePlan, PrivateCurrentExpenditureCommitResult>
{
    public ErrorCollection<PrivateCurrentExpenditureCommitResult> Execute(PrivateCurrentExpenditureWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => legacyStage.Execute(source),
            new PrivateCurrentExpenditureCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class PrivateCurrentExpenditureSeedProjectResultStage(
    PrivateCurrentExpenditureProjectResultStage legacyStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<PrivateCurrentExpenditureCommitResult, PrivateCurrentExpenditureImportOutcome>
{
    public PrivateCurrentExpenditureImportOutcome Execute(PrivateCurrentExpenditureCommitResult input)
    {
        var outcome = legacyStage.Execute(new PrivateCurrentExpenditureProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
