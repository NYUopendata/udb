using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class WebAddressSeedPipeline(
    WebAddressReadSourceStage readSource,
    WebAddressValidateStage validate,
    WebAddressApplyBusinessRulesStage applyBusinessRules,
    WebAddressShapeTargetStage shapeTarget,
    WebAddressPrepareWriteStage prepareWrite,
    WebAddressCommitStage commit,
    WebAddressProjectResultStage projectResult)
{
    private const string TableName = "ACCOUNTING_WEB_ADDRESS";

    private static readonly TrackedPipelineDefinition<ImportRequest, WebAddressImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.web_address.import")
            .ReadSource<WebAddressSeedReadSourceStage, SourceWorkbook>()
            .Validate<WebAddressSeedValidateStage, WebAddressValidatedSourceWorkbook>()
            .ApplyBusinessRules<WebAddressSeedApplyBusinessRulesStage, WebAddressBusinessRulesResult>()
            .ShapeTarget<WebAddressSeedShapeTargetStage, ShapedWebAddressBatch>()
            .PrepareWrite<WebAddressSeedPrepareWriteStage, WebAddressWritePlan>()
            .Commit<WebAddressSeedCommitStage, WebAddressCommitResult>()
            .ProjectResult<WebAddressSeedProjectResultStage, WebAddressImportOutcome>();

    public WebAddressImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new WebAddressImportOutcome(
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
        services.AddTransient<WebAddressSeedReadSourceStage>();
        services.AddTransient<WebAddressSeedValidateStage>();
        services.AddTransient<WebAddressSeedApplyBusinessRulesStage>();
        services.AddTransient<WebAddressSeedShapeTargetStage>();
        services.AddTransient<WebAddressSeedPrepareWriteStage>();
        services.AddTransient<WebAddressSeedCommitStage>();
        services.AddTransient<WebAddressSeedProjectResultStage>();
        return services;
    }
}

internal sealed class WebAddressSeedReadSourceStage(
    WebAddressReadSourceStage behaviorStage,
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

internal sealed class WebAddressSeedValidateStage(
    WebAddressValidateStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, WebAddressValidatedSourceWorkbook>
{
    public ErrorCollection<WebAddressValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "Validate",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class WebAddressSeedApplyBusinessRulesStage(
    WebAddressApplyBusinessRulesStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IApplyBusinessRulesStage<WebAddressValidatedSourceWorkbook, WebAddressBusinessRulesResult>
{
    public ErrorCollection<WebAddressBusinessRulesResult> Execute(WebAddressValidatedSourceWorkbook input)
        => AccountingSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class WebAddressSeedShapeTargetStage(
    WebAddressShapeTargetStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IShapeTargetStage<WebAddressBusinessRulesResult, ShapedWebAddressBatch>
{
    public ErrorCollection<ShapedWebAddressBatch> Execute(WebAddressBusinessRulesResult input)
        => AccountingSeedStageAdapter.Execute(
            "ShapeTarget",
            source => behaviorStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class WebAddressSeedPrepareWriteStage(
    WebAddressPrepareWriteStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IPrepareWriteStage<ShapedWebAddressBatch, WebAddressWritePlan>
{
    public ErrorCollection<WebAddressWritePlan> Execute(ShapedWebAddressBatch input)
        => AccountingSeedStageAdapter.Execute(
            "PrepareWrite",
            source => behaviorStage.Execute(source),
            new WebAddressPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class WebAddressSeedCommitStage(
    WebAddressCommitStage behaviorStage,
    AccountingSeedPipelineContext context)
    : ICommitStage<WebAddressWritePlan, WebAddressCommitResult>
{
    public ErrorCollection<WebAddressCommitResult> Execute(WebAddressWritePlan input)
        => AccountingSeedStageAdapter.Execute(
            "Commit",
            source => behaviorStage.Execute(source),
            new WebAddressCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class WebAddressSeedProjectResultStage(
    WebAddressProjectResultStage behaviorStage,
    AccountingSeedPipelineContext context)
    : IProjectResultStage<WebAddressCommitResult, WebAddressImportOutcome>
{
    public WebAddressImportOutcome Execute(WebAddressCommitResult input)
    {
        var outcome = behaviorStage.Execute(new WebAddressProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}
