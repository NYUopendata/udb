using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantImplementationSeedPipelineContext(MoePartTimeStudentAssistantImplementationImportRequest request)
{
    private readonly List<MoePartTimeStudentAssistantImplementationStageTrace> _stageTraces = [];

    public MoePartTimeStudentAssistantImplementationImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<MoePartTimeStudentAssistantImplementationStageTrace> StageTraces => _stageTraces;

    public MoePartTimeStudentAssistantImplementationStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new MoePartTimeStudentAssistantImplementationStageTrace(stage, inputCount, outputCount));
}

internal static class MoePartTimeStudentAssistantImplementationSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        MoePartTimeStudentAssistantImplementationSeedPipelineContext context,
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
        catch (MoePartTimeStudentAssistantImplementationImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantImplementationSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantImplementationSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class MoePartTimeStudentAssistantImplementationSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<MoePartTimeStudentAssistantImplementationValidationIssue> issues)
        => issues.Select(static issue => new MoePartTimeStudentAssistantImplementationSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new MoePartTimeStudentAssistantImplementationSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<MoePartTimeStudentAssistantImplementationValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is MoePartTimeStudentAssistantImplementationSeedValidationError validationError
                ? validationError.Issue
                : new MoePartTimeStudentAssistantImplementationValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new MoePartTimeStudentAssistantImplementationValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record MoePartTimeStudentAssistantImplementationSeedValidationError(MoePartTimeStudentAssistantImplementationValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record MoePartTimeStudentAssistantImplementationSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
