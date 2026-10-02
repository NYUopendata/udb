using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Accounting;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatAccommodationStatusSeedPipelineContext(StatAccommodationStatusImportRequest request)
{
    private readonly List<StageTrace> _stageTraces = [];

    public StatAccommodationStatusImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<StageTrace> StageTraces => _stageTraces;

    public StageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new StageTrace(stage, inputCount, outputCount));
}

internal static class StatAccommodationStatusSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        StatAccommodationStatusSeedPipelineContext context,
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
        catch (AccountingImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(StatAccommodationStatusSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(StatAccommodationStatusSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class StatAccommodationStatusSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<ValidationIssue> issues)
        => issues.Select(static issue => new StatAccommodationStatusSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new StatAccommodationStatusSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<ValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is StatAccommodationStatusSeedValidationError validationError
                ? validationError.Issue
                : new ValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new ValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record StatAccommodationStatusSeedValidationError(ValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record StatAccommodationStatusSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
