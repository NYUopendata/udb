using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext(
    SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
{
    private readonly List<SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace> _stageTraces = [];

    public SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace> StageTraces => _stageTraces;

    public SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdContinuingEducationAndExchangeStudentsStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class SirdContinuingEducationAndExchangeStudentsStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdContinuingEducationAndExchangeStudentsStatisticsSeedPipelineContext context,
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
        catch (SirdContinuingEducationAndExchangeStudentsStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdContinuingEducationAndExchangeStudentsStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdContinuingEducationAndExchangeStudentsStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdContinuingEducationAndExchangeStudentsStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue> issues)
        => issues.Select(static issue => new SirdContinuingEducationAndExchangeStudentsStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdContinuingEducationAndExchangeStudentsStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdContinuingEducationAndExchangeStudentsStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdContinuingEducationAndExchangeStudentsStatisticsSeedValidationError(
    SirdContinuingEducationAndExchangeStudentsStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdContinuingEducationAndExchangeStudentsStatisticsSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
