using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdDelayGraduationStatisticsSeedPipelineContext(
    SirdDelayGraduationStatisticsImportRequest request)
{
    private readonly List<SirdDelayGraduationStatisticsStageTrace> _stageTraces = [];

    public SirdDelayGraduationStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdDelayGraduationStatisticsStageTrace> StageTraces => _stageTraces;

    public SirdDelayGraduationStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdDelayGraduationStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class SirdDelayGraduationStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdDelayGraduationStatisticsSeedPipelineContext context,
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
        catch (SirdDelayGraduationStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdDelayGraduationStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdDelayGraduationStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdDelayGraduationStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdDelayGraduationStatisticsValidationIssue> issues)
        => issues.Select(static issue => new SirdDelayGraduationStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdDelayGraduationStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdDelayGraduationStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdDelayGraduationStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new SirdDelayGraduationStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdDelayGraduationStatisticsValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdDelayGraduationStatisticsSeedValidationError(
    SirdDelayGraduationStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdDelayGraduationStatisticsSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
