using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatSystemRegistrationRateStatisticsSeedPipelineContext(
    StatSystemRegistrationRateStatisticsImportRequest request)
{
    private readonly List<StatSystemRegistrationRateStatisticsStageTrace> _stageTraces = [];

    public StatSystemRegistrationRateStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatSystemRegistrationRateStatisticsStageTrace> StageTraces => _stageTraces;

    public StatSystemRegistrationRateStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatSystemRegistrationRateStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatSystemRegistrationRateStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatSystemRegistrationRateStatisticsSeedPipelineContext context,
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
        catch (StatSystemRegistrationRateStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatSystemRegistrationRateStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatSystemRegistrationRateStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatSystemRegistrationRateStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatSystemRegistrationRateStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatSystemRegistrationRateStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatSystemRegistrationRateStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatSystemRegistrationRateStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatSystemRegistrationRateStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatSystemRegistrationRateStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatSystemRegistrationRateStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatSystemRegistrationRateStatisticsSeedValidationError(
    StatSystemRegistrationRateStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatSystemRegistrationRateStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
