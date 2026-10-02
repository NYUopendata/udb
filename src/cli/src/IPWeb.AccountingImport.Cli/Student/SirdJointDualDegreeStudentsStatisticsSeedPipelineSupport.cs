using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdJointDualDegreeStudentsStatisticsSeedPipelineContext(
    SirdJointDualDegreeStudentsStatisticsImportRequest request)
{
    private readonly List<SirdJointDualDegreeStudentsStatisticsStageTrace> _stageTraces = [];

    public SirdJointDualDegreeStudentsStatisticsImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdJointDualDegreeStudentsStatisticsStageTrace> StageTraces => _stageTraces;

    public SirdJointDualDegreeStudentsStatisticsStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdJointDualDegreeStudentsStatisticsStageTrace(stage, inputCount, outputCount));
}

internal static class SirdJointDualDegreeStudentsStatisticsSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdJointDualDegreeStudentsStatisticsSeedPipelineContext context,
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
        catch (SirdJointDualDegreeStudentsStatisticsImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdJointDualDegreeStudentsStatisticsSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdJointDualDegreeStudentsStatisticsSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdJointDualDegreeStudentsStatisticsSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdJointDualDegreeStudentsStatisticsValidationIssue> issues)
        => issues.Select(static issue => new SirdJointDualDegreeStudentsStatisticsSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdJointDualDegreeStudentsStatisticsSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdJointDualDegreeStudentsStatisticsValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdJointDualDegreeStudentsStatisticsSeedValidationError validationError
                ? validationError.Issue
                : new SirdJointDualDegreeStudentsStatisticsValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdJointDualDegreeStudentsStatisticsValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdJointDualDegreeStudentsStatisticsSeedValidationError(
    SirdJointDualDegreeStudentsStatisticsValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdJointDualDegreeStudentsStatisticsSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
