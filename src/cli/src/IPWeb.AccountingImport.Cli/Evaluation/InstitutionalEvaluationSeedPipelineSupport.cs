using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public sealed class InstitutionalEvaluationSeedPipelineContext(InstitutionalEvaluationImportRequest request)
{
    private readonly List<InstitutionalEvaluationStageTrace> _stageTraces = [];

    public InstitutionalEvaluationImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<InstitutionalEvaluationStageTrace> StageTraces => _stageTraces;

    public InstitutionalEvaluationStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new InstitutionalEvaluationStageTrace(stage, inputCount, outputCount));
}

internal static class InstitutionalEvaluationSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        InstitutionalEvaluationSeedPipelineContext context,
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
        catch (InstitutionalEvaluationImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(InstitutionalEvaluationSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(InstitutionalEvaluationSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class InstitutionalEvaluationSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<InstitutionalEvaluationValidationIssue> issues)
        => issues.Select(static issue => new InstitutionalEvaluationSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new InstitutionalEvaluationSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<InstitutionalEvaluationValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is InstitutionalEvaluationSeedValidationError validationError
                ? validationError.Issue
                : new InstitutionalEvaluationValidationIssue(error.Code, error.Description, null, null))
            .ToArray();
        return issues.Length > 0
            ? issues
            : [new InstitutionalEvaluationValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record InstitutionalEvaluationSeedValidationError(InstitutionalEvaluationValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;
    public string Description => Issue.Message;
    public ResultType Type => ResultType.Validation;
}

internal sealed record InstitutionalEvaluationSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
