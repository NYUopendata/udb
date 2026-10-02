using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext(
    SirdGraudatedMasterAndDoctorateThesisImportRequest request)
{
    private readonly List<SirdGraudatedMasterAndDoctorateThesisStageTrace> _stageTraces = [];

    public SirdGraudatedMasterAndDoctorateThesisImportRequest Request { get; } = request;

    public int SourceRowCount { get; private set; }

    public IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisStageTrace> StageTraces => _stageTraces;

    public SirdGraudatedMasterAndDoctorateThesisStageTrace[] SnapshotStageTraces() => _stageTraces.ToArray();

    public void SetSourceRowCount(int sourceRowCount) => SourceRowCount = sourceRowCount;

    public void RecordSuccess(string stage, int inputCount, int outputCount)
        => _stageTraces.Add(new SirdGraudatedMasterAndDoctorateThesisStageTrace(stage, inputCount, outputCount));
}

internal static class SirdGraudatedMasterAndDoctorateThesisSeedStageExecution
{
    public static ErrorCollection<TOutput> Execute<TInput, TOutput>(
        string stage,
        Func<TInput, TOutput> execute,
        TInput input,
        SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext context,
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
        catch (SirdGraudatedMasterAndDoctorateThesisImportException ex)
        {
            return ErrorCollection<TOutput>.FromValue(SirdGraudatedMasterAndDoctorateThesisSeedErrorMapper.ToSeedErrors(ex.Issues));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return ErrorCollection<TOutput>.FromValue(SirdGraudatedMasterAndDoctorateThesisSeedErrorMapper.ToUnexpectedError(ex));
        }
    }
}

internal static class SirdGraudatedMasterAndDoctorateThesisSeedErrorMapper
{
    public static IReadOnlyList<IErrorResult> ToSeedErrors(IEnumerable<SirdGraudatedMasterAndDoctorateThesisValidationIssue> issues)
        => issues.Select(static issue => new SirdGraudatedMasterAndDoctorateThesisSeedValidationError(issue)).ToArray();

    public static IErrorResult ToUnexpectedError(Exception exception)
        => new SirdGraudatedMasterAndDoctorateThesisSeedUnexpectedError("UnexpectedImportError", exception.Message);

    public static IReadOnlyList<SirdGraudatedMasterAndDoctorateThesisValidationIssue> ToValidationIssues(IEnumerable<IErrorResult> errors)
    {
        var issues = errors.Select(static error => error is SirdGraudatedMasterAndDoctorateThesisSeedValidationError validationError
                ? validationError.Issue
                : new SirdGraudatedMasterAndDoctorateThesisValidationIssue(error.Code, error.Description, null, null))
            .ToArray();

        return issues.Length > 0
            ? issues
            : [new SirdGraudatedMasterAndDoctorateThesisValidationIssue("UnexpectedImportError", "Infrastructure.Seed pipeline failed without errors.", null, null)];
    }
}

internal sealed record SirdGraudatedMasterAndDoctorateThesisSeedValidationError(
    SirdGraudatedMasterAndDoctorateThesisValidationIssue Issue) : IErrorResult
{
    public string Code => Issue.Code;

    public string Description => Issue.Message;

    public ResultType Type => ResultType.Validation;
}

internal sealed record SirdGraudatedMasterAndDoctorateThesisSeedUnexpectedError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Unexpected;
}
