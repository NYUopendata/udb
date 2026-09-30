using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDropOutStudentStatisticsSeedPipelineContext(
    StatDropOutStudentStatisticsImportRequest request)
{
    private readonly List<StatDropOutStudentStatisticsStageTrace> _stageTraces = [];

    public StatDropOutStudentStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatDropOutStudentStatisticsStageTrace> StageTraces => _stageTraces;

    public StatDropOutStudentStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatDropOutStudentStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatDropOutStudentStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatDropOutStudentStatisticsSeedPipelineContext context,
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
        catch (StatDropOutStudentStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatDropOutStudentStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatDropOutStudentStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatDropOutStudentStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatDropOutStudentStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatDropOutStudentStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatDropOutStudentStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatDropOutStudentStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatDropOutStudentStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatDropOutStudentStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatDropOutStudentStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatDropOutStudentStatisticsSeedValidationError(
    StatDropOutStudentStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatDropOutStudentStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
