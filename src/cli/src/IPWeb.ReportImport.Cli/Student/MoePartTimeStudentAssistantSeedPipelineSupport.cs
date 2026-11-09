using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class MoePartTimeStudentAssistantSeedPipelineContext(MoePartTimeStudentAssistantImportRequest request)
{
    public List<NumericZeroWarning> Warnings { get; } = [];
    public List<MoePartTimeStudentAssistantGroupSource> GroupSources { get; } = [];
    public MoePartTimeStudentAssistantSourceWorkbook? Source { get; private set; }
    public void SetSource(MoePartTimeStudentAssistantSourceWorkbook source)
    {
        Source = source;
        SetSourceRowCount(source.Rows.Count);
    }

    private readonly List<MoePartTimeStudentAssistantStageTrace> _stageTraces = [];

    public MoePartTimeStudentAssistantImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<MoePartTimeStudentAssistantStageTrace> StageTraces => _stageTraces;

    public MoePartTimeStudentAssistantStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new MoePartTimeStudentAssistantStageTrace(stage, inputCount, outputCount));
}

internal static class MoePartTimeStudentAssistantSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        MoePartTimeStudentAssistantSeedPipelineContext context,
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
        catch (MoePartTimeStudentAssistantImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(MoePartTimeStudentAssistantSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class MoePartTimeStudentAssistantSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<MoePartTimeStudentAssistantValidationIssue> issues)
        => issues.Select(static issue => new MoePartTimeStudentAssistantSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new MoePartTimeStudentAssistantSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<MoePartTimeStudentAssistantValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is MoePartTimeStudentAssistantSeedValidationError validationError
                ? validationError.Issue
                : new MoePartTimeStudentAssistantValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new MoePartTimeStudentAssistantValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record MoePartTimeStudentAssistantSeedValidationError(MoePartTimeStudentAssistantValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record MoePartTimeStudentAssistantSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
