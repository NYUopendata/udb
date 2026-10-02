using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdStudySituationStatisticsSeedPipelineContext(
    SirdStudySituationStatisticsImportRequest request)
{
    private readonly List<SirdStudySituationStatisticsStageTrace> _stageTraces = [];

    public SirdStudySituationStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdStudySituationStatisticsStageTrace> StageTraces => _stageTraces;

    public SirdStudySituationStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdStudySituationStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class SirdStudySituationStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdStudySituationStatisticsSeedPipelineContext context,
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
        catch (SirdStudySituationStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdStudySituationStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdStudySituationStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdStudySituationStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdStudySituationStatisticsValidationIssue> issues)
        => issues.Select(static issue => new SirdStudySituationStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdStudySituationStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdStudySituationStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdStudySituationStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new SirdStudySituationStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdStudySituationStatisticsValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdStudySituationStatisticsSeedValidationError(
    SirdStudySituationStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdStudySituationStatisticsSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
