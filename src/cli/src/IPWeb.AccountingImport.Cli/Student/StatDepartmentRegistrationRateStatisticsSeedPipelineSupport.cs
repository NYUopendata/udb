using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatDepartmentRegistrationRateStatisticsSeedPipelineContext(
    StatDepartmentRegistrationRateStatisticsImportRequest request)
{
    private readonly List<StatDepartmentRegistrationRateStatisticsStageTrace> _stageTraces = [];

    public StatDepartmentRegistrationRateStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StatDepartmentRegistrationRateStatisticsStageTrace> StageTraces => _stageTraces;

    public StatDepartmentRegistrationRateStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StatDepartmentRegistrationRateStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class StatDepartmentRegistrationRateStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatDepartmentRegistrationRateStatisticsSeedPipelineContext context,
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
        catch (StatDepartmentRegistrationRateStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatDepartmentRegistrationRateStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatDepartmentRegistrationRateStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatDepartmentRegistrationRateStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StatDepartmentRegistrationRateStatisticsValidationIssue> issues)
        => issues.Select(static issue => new StatDepartmentRegistrationRateStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatDepartmentRegistrationRateStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StatDepartmentRegistrationRateStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatDepartmentRegistrationRateStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new StatDepartmentRegistrationRateStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StatDepartmentRegistrationRateStatisticsValidationIssue(
                "UnexpectedImportError",
                "Infrastructure.Seed pipeline failed without errors.",
                null,
                null)];
    }
}

internal sealed record StatDepartmentRegistrationRateStatisticsSeedValidationError(
    StatDepartmentRegistrationRateStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatDepartmentRegistrationRateStatisticsSeedUnexpectedError(
    string Code,
    string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
