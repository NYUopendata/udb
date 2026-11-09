using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StudentInternshipSituationSeedPipelineContext(StudentInternshipSituationImportRequest request)
{
    private readonly List<StudentInternshipSituationStageTrace> _stageTraces = [];

    public StudentInternshipSituationImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }
    public StudentInternshipSituationSourceWorkbook? Source { get; set; }
    public List<StudentInternshipSituationSourceGroup> SourceGroups { get; } = [];
    public List<StudentInternshipSituationDiagnostic> Diagnostics { get; } = [];

    public IReadOnlyList<StudentInternshipSituationStageTrace> StageTraces => _stageTraces;

    public StudentInternshipSituationStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StudentInternshipSituationStageTrace(stage, inputCount, outputCount));
}

internal static class StudentInternshipSituationSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StudentInternshipSituationSeedPipelineContext context,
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
        catch (StudentInternshipSituationImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StudentInternshipSituationSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StudentInternshipSituationSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StudentInternshipSituationSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StudentInternshipSituationValidationIssue> issues)
        => issues.Select(static issue => new StudentInternshipSituationSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StudentInternshipSituationSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StudentInternshipSituationValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StudentInternshipSituationSeedValidationError validationError
                ? validationError.Issue
                : new StudentInternshipSituationValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StudentInternshipSituationValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record StudentInternshipSituationSeedValidationError(StudentInternshipSituationValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StudentInternshipSituationSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}

