using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatSuspendStudentStatisticsSeedPipelineContext(
    StatSuspendStudentStatisticsImportRequest request)
{
    private readonly List<StatSuspendStudentStatisticsStageTrace> _stageTraces = [];

    public StatSuspendStudentStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatSuspendStudentStatisticsStageTrace> StageTraces => _stageTraces;

    public StatSuspendStudentStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatSuspendStudentStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatSuspendStudentStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatSuspendStudentStatisticsSeedPipelineContext context,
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
        catch (StatSuspendStudentStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatSuspendStudentStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatSuspendStudentStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatSuspendStudentStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatSuspendStudentStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatSuspendStudentStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatSuspendStudentStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatSuspendStudentStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatSuspendStudentStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatSuspendStudentStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatSuspendStudentStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatSuspendStudentStatisticsSeedValidationError(
    StatSuspendStudentStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatSuspendStudentStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
