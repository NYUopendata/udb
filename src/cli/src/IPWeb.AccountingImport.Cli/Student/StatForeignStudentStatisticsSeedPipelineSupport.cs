using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatForeignStudentStatisticsSeedPipelineContext(StatForeignStudentStatisticsImportRequest request)
{
    private readonly List<StatForeignStudentStatisticsStageTrace> _stageTraces = [];

    public StatForeignStudentStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatForeignStudentStatisticsStageTrace> StageTraces => _stageTraces;

    public StatForeignStudentStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatForeignStudentStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatForeignStudentStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatForeignStudentStatisticsSeedPipelineContext context,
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
        catch (StatForeignStudentStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatForeignStudentStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatForeignStudentStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatForeignStudentStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatForeignStudentStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatForeignStudentStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatForeignStudentStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatForeignStudentStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatForeignStudentStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatForeignStudentStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatForeignStudentStatisticsValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record StatForeignStudentStatisticsSeedValidationError(StatForeignStudentStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatForeignStudentStatisticsSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
