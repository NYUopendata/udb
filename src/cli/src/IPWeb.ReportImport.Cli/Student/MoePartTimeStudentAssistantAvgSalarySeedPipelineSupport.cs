using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantAvgSalarySeedPipelineContext(MoePartTimeStudentAssistantAvgSalaryImportRequest request)
{
    public List<NumericZeroWarning> Warnings { get; } = [];

    private readonly List<MoePartTimeStudentAssistantAvgSalaryStageTrace> _stageTraces = [];

    public MoePartTimeStudentAssistantAvgSalaryImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryStageTrace> StageTraces => _stageTraces;

    public MoePartTimeStudentAssistantAvgSalaryStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new MoePartTimeStudentAssistantAvgSalaryStageTrace(stage, inputCount, outputCount));
}

internal static class MoePartTimeStudentAssistantAvgSalarySeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        MoePartTimeStudentAssistantAvgSalarySeedPipelineContext context,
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
        catch (MoePartTimeStudentAssistantAvgSalaryImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantAvgSalarySeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantAvgSalarySeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class MoePartTimeStudentAssistantAvgSalarySeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<MoePartTimeStudentAssistantAvgSalaryValidationIssue> issues)
        => issues.Select(static issue => new MoePartTimeStudentAssistantAvgSalarySeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new MoePartTimeStudentAssistantAvgSalarySeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is MoePartTimeStudentAssistantAvgSalarySeedValidationError validationError
                ? validationError.Issue
                : new MoePartTimeStudentAssistantAvgSalaryValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new MoePartTimeStudentAssistantAvgSalaryValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record MoePartTimeStudentAssistantAvgSalarySeedValidationError(MoePartTimeStudentAssistantAvgSalaryValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record MoePartTimeStudentAssistantAvgSalarySeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
