using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatStudentRetentionRateStatisticsSeedPipelineContext(
    StatStudentRetentionRateStatisticsImportRequest request)
{
    private readonly List<StatStudentRetentionRateStatisticsStageTrace> _stageTraces = [];

    public StatStudentRetentionRateStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatStudentRetentionRateStatisticsStageTrace> StageTraces => _stageTraces;

    public StatStudentRetentionRateStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatStudentRetentionRateStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatStudentRetentionRateStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatStudentRetentionRateStatisticsSeedPipelineContext context,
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
        catch (StatStudentRetentionRateStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatStudentRetentionRateStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatStudentRetentionRateStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatStudentRetentionRateStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatStudentRetentionRateStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatStudentRetentionRateStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatStudentRetentionRateStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatStudentRetentionRateStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatStudentRetentionRateStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatStudentRetentionRateStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatStudentRetentionRateStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatStudentRetentionRateStatisticsSeedValidationError(
    StatStudentRetentionRateStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatStudentRetentionRateStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
