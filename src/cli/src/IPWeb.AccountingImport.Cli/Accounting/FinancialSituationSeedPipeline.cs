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
        var context = new FinancialSituationSeedPipelineContext(request);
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
            FinancialSituationSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(FinancialSituationSeedPipelineContext context)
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

internal sealed class FinancialSituationSeedPipelineContext(ImportRequest request)
{
    private readonly List<StageTrace> _stageTraces = [];

    public ImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StageTrace> StageTraces => _stageTraces;

    public StageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StageTrace(stage, inputCount, outputCount));
}

internal sealed class FinancialSituationSeedReadSourceStage(
    FinancialSituationReadSourceStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IReadSourceStage<ImportRequest, SourceWorkbook>
{
    public ErrorCollection<SourceWorkbook> Execute(ImportRequest input)
        => FinancialSituationSeedStageAdapter.Execute(
            "ReadSource",
            source => legacyStage.Execute(source),
            input,
            context,
            static _ => 1,
            static output => output.Rows.Count,
            output => context.SetSourceRowCount(output.Rows.Count));
}

internal sealed class FinancialSituationSeedValidateStage(
    FinancialSituationValidateStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IValidateStage<SourceWorkbook, FinancialSituationValidatedSourceWorkbook>
{
    public ErrorCollection<FinancialSituationValidatedSourceWorkbook> Execute(SourceWorkbook input)
        => FinancialSituationSeedStageAdapter.Execute(
            "Validate",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);
}

internal sealed class FinancialSituationSeedApplyBusinessRulesStage(
    FinancialSituationApplyBusinessRulesStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IApplyBusinessRulesStage<FinancialSituationValidatedSourceWorkbook, FinancialSituationBusinessRulesResult>
{
    public ErrorCollection<FinancialSituationBusinessRulesResult> Execute(FinancialSituationValidatedSourceWorkbook input)
        => FinancialSituationSeedStageAdapter.Execute(
            "ApplyBusinessRules",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class FinancialSituationSeedShapeTargetStage(
    FinancialSituationShapeTargetStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IShapeTargetStage<FinancialSituationBusinessRulesResult, ShapedFinancialSituationBatch>
{
    public ErrorCollection<ShapedFinancialSituationBatch> Execute(FinancialSituationBusinessRulesResult input)
        => FinancialSituationSeedStageAdapter.Execute(
            "ShapeTarget",
            source => legacyStage.Execute(source),
            input,
            context,
            static source => source.Rows.Count,
            static output => output.Batch.Rows.Count);
}

internal sealed class FinancialSituationSeedPrepareWriteStage(
    FinancialSituationPrepareWriteStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IPrepareWriteStage<ShapedFinancialSituationBatch, FinancialSituationWritePlan>
{
    public ErrorCollection<FinancialSituationWritePlan> Execute(ShapedFinancialSituationBatch input)
        => FinancialSituationSeedStageAdapter.Execute(
            "PrepareWrite",
            source => legacyStage.Execute(source),
            new FinancialSituationPrepareWriteInput(input, context.Request.Target == ReportPersistenceTarget.Json),
            context,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
}

internal sealed class FinancialSituationSeedCommitStage(
    FinancialSituationCommitStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : ICommitStage<FinancialSituationWritePlan, FinancialSituationCommitResult>
{
    public ErrorCollection<FinancialSituationCommitResult> Execute(FinancialSituationWritePlan input)
        => FinancialSituationSeedStageAdapter.Execute(
            "Commit",
            source => legacyStage.Execute(source),
            new FinancialSituationCommitInput(input, context.Request),
            context,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
}

internal sealed class FinancialSituationSeedProjectResultStage(
    FinancialSituationProjectResultStage legacyStage,
    FinancialSituationSeedPipelineContext context)
    : IProjectResultStage<FinancialSituationCommitResult, FinancialSituationImportOutcome>
{
    public FinancialSituationImportOutcome Execute(FinancialSituationCommitResult input)
    {
        var outcome = legacyStage.Execute(new FinancialSituationProjectResultInput(
            context.SourceRowCount,
            context.SnapshotStageTraces(),
            input));
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = context.SnapshotStageTraces() };
    }
}

internal static class FinancialSituationSeedStageAdapter
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        FinancialSituationSeedPipelineContext context,
        Func<TInput, int> inputCount,
        Func<TOutput, int> outputCount,
        Action<TOutput>? afterSuccess = null)
    {
        try
        {
            var output = execute(input);
            afterSuccess?.Invoke(output);
            context.RecordSuccess(stage, inputCount(input), outputCount(output));
            return ErrorCollection<TOutput>.FromValue(output);
        }
        catch (CashFlowsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(FinancialSituationSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(FinancialSituationSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class FinancialSituationSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<ValidationIssue> issues)
        => issues.Select(static issue => new FinancialSituationSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new FinancialSituationSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<ValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is FinancialSituationSeedValidationError validationError
                ? validationError.Issue
                : new ValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new ValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record FinancialSituationSeedValidationError(ValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record FinancialSituationSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
