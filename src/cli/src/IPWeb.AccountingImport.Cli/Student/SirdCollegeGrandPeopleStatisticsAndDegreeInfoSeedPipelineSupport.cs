using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
{
    private readonly List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace> _stageTraces = [];

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace> StageTraces => _stageTraces;

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace(stage, inputCount, outputCount));
}

internal static class SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext context,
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
        catch (SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue> issues)
        => issues.Select(static issue => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedValidationError validationError
                ? validationError.Issue
                : new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedValidationError(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
