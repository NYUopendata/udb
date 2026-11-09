using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

public sealed class StudentInternshipInstitutionSeedPipelineContext(StudentInternshipInstitutionImportRequest request)
{
    private readonly List<StudentInternshipInstitutionStageTrace> _stageTraces = [];

    public StudentInternshipInstitutionImportRequest Request { get; } = request;

    public StudentInternshipInstitutionSourceWorkbook? Source { get; private set; }
    public List<StudentInternshipInstitutionDiagnostic> Diagnostics { get; } = [];
    public List<StudentInternshipInstitutionSourceGroup> SourceGroups { get; } = [];
    public void SetSource(StudentInternshipInstitutionSourceWorkbook source)
    {
        Source = source;
        SetSourceRowCount(source.Rows.Count);
    }

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StudentInternshipInstitutionStageTrace> StageTraces => _stageTraces;

    public StudentInternshipInstitutionStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StudentInternshipInstitutionStageTrace(stage, inputCount, outputCount));
}

internal static class StudentInternshipInstitutionSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StudentInternshipInstitutionSeedPipelineContext context,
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
        catch (StudentInternshipInstitutionImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StudentInternshipInstitutionSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StudentInternshipInstitutionSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StudentInternshipInstitutionSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<StudentInternshipInstitutionValidationIssue> issues)
        => issues.Select(static issue => new StudentInternshipInstitutionSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StudentInternshipInstitutionSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<StudentInternshipInstitutionValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StudentInternshipInstitutionSeedValidationError validationError
                ? validationError.Issue
                : new StudentInternshipInstitutionValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new StudentInternshipInstitutionValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record StudentInternshipInstitutionSeedValidationError(StudentInternshipInstitutionValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StudentInternshipInstitutionSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
