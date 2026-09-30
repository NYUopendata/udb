using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdInternationalUniversityCooperationSeedPipelineContext(
    SirdInternationalUniversityCooperationImportRequest request)
{
    private readonly List<SirdInternationalUniversityCooperationStageTrace> _stageTraces = [];

    public SirdInternationalUniversityCooperationImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdInternationalUniversityCooperationStageTrace> StageTraces => _stageTraces;

    public SirdInternationalUniversityCooperationStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdInternationalUniversityCooperationStageTrace(stage, inputCount, outputCount));
}

internal static class SirdInternationalUniversityCooperationSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdInternationalUniversityCooperationSeedPipelineContext context,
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
        catch (SirdInternationalUniversityCooperationImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdInternationalUniversityCooperationSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdInternationalUniversityCooperationSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdInternationalUniversityCooperationSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdInternationalUniversityCooperationValidationIssue> issues)
        => issues.Select(static issue => new SirdInternationalUniversityCooperationSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdInternationalUniversityCooperationSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdInternationalUniversityCooperationValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdInternationalUniversityCooperationSeedValidationError validationError
                ? validationError.Issue
                : new SirdInternationalUniversityCooperationValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdInternationalUniversityCooperationValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdInternationalUniversityCooperationSeedValidationError(
    SirdInternationalUniversityCooperationValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdInternationalUniversityCooperationSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
