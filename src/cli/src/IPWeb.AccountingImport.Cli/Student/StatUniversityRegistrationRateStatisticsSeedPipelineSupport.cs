using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatUniversityRegistrationRateStatisticsSeedPipelineContext(
    StatUniversityRegistrationRateStatisticsImportRequest request)
{
    private readonly List<StatUniversityRegistrationRateStatisticsStageTrace> _stageTraces = [];

    public StatUniversityRegistrationRateStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatUniversityRegistrationRateStatisticsStageTrace> StageTraces => _stageTraces;

    public StatUniversityRegistrationRateStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatUniversityRegistrationRateStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatUniversityRegistrationRateStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatUniversityRegistrationRateStatisticsSeedPipelineContext context,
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
        catch (StatUniversityRegistrationRateStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatUniversityRegistrationRateStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatUniversityRegistrationRateStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatUniversityRegistrationRateStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatUniversityRegistrationRateStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatUniversityRegistrationRateStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatUniversityRegistrationRateStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatUniversityRegistrationRateStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatUniversityRegistrationRateStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatUniversityRegistrationRateStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatUniversityRegistrationRateStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatUniversityRegistrationRateStatisticsSeedValidationError(
    StatUniversityRegistrationRateStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatUniversityRegistrationRateStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
