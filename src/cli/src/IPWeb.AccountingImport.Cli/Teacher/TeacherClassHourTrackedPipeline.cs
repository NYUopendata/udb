using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherClassHourImportInput(string NormalizedPath, string ManifestPath, TeacherClassHourSourceKind Kind);
public sealed record TeacherClassHourValidated(TeacherClassHourSourceKind Kind, string SourceSha256, string SourceSheet, IReadOnlyList<TeacherClassHourRow> Rows);
public sealed record TeacherClassHourBusiness(TeacherClassHourSourceKind Kind, string SourceSha256, string SourceSheet, IReadOnlyList<TeacherClassHourTargetRow> Rows);
public sealed record TeacherClassHourShaped(string SourceSha256, string SourceSheet, IReadOnlyList<TeacherClassHourTargetRow> Rows);
public sealed record TeacherClassHourCommitted(TeacherClassHourWritePlan Plan, int WrittenRows);

internal sealed record TeacherClassHourPipelineError(string Code, string Description) : IErrorResult
{
    public ResultType Type => ResultType.Validation;
}

internal static class TeacherClassHourStageExecution
{
    public static ErrorCollection<T> Run<T>(Func<T> execute)
    {
        try { return ErrorCollection<T>.FromValue(execute()); }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        { return ErrorCollection<T>.FromValue(new TeacherClassHourPipelineError("TeacherClassHourStageFailed", ex.Message)); }
    }
}

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class TeacherClassHourTrackedReadSourceStage(TeacherClassHourWorksheetReader reader, TeacherClassHourReadSourceStage verifier)
    : IReadSourceStage<TeacherClassHourImportInput, TeacherClassHourNormalizedSource>
{
    private TeacherClassHourNormalizedSource RunCore(TeacherClassHourImportInput input)
    {
        var sheet = input.Kind == TeacherClassHourSourceKind.Tvedb ? "教4-1" : "教1";
        var source = verifier.Execute(reader.Read(input.NormalizedPath, sheet), input.ManifestPath);
        if (source.Kind != input.Kind) throw new InvalidDataException("Requested source and approved manifest profile differ.");
        return source;
    }
    public ErrorCollection<TeacherClassHourNormalizedSource> Execute(TeacherClassHourImportInput input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("Validate")]
public sealed class TeacherClassHourTrackedValidateStage(TeacherClassHourValidateStage validator)
    : IValidateStage<TeacherClassHourNormalizedSource, TeacherClassHourValidated>
{
    private TeacherClassHourValidated RunCore(TeacherClassHourNormalizedSource input)
        => new(input.Kind, input.OriginalSha256, input.Workbook.SheetName, validator.Execute(input));
    public ErrorCollection<TeacherClassHourValidated> Execute(TeacherClassHourNormalizedSource input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("ApplyBusinessRules")]
public sealed class TeacherClassHourTrackedApplyBusinessRulesStage(TeacherClassHourApplyBusinessRulesStage rules)
    : IApplyBusinessRulesStage<TeacherClassHourValidated, TeacherClassHourBusiness>
{
    private TeacherClassHourBusiness RunCore(TeacherClassHourValidated input)
        => new(input.Kind, input.SourceSha256, input.SourceSheet, rules.Execute(input.Rows, input.Kind));
    public ErrorCollection<TeacherClassHourBusiness> Execute(TeacherClassHourValidated input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("ShapeTarget")]
public sealed class TeacherClassHourTrackedShapeTargetStage(TeacherClassHourShapeTargetStage shape)
    : IShapeTargetStage<TeacherClassHourBusiness, TeacherClassHourShaped>
{
    private TeacherClassHourShaped RunCore(TeacherClassHourBusiness input)
        => new(input.SourceSha256, input.SourceSheet, shape.Execute(input.Rows));
    public ErrorCollection<TeacherClassHourShaped> Execute(TeacherClassHourBusiness input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("PrepareWrite")]
public sealed class TeacherClassHourTrackedPrepareWriteStage(TeacherClassHourPrepareWriteStage prepare)
    : IPrepareWriteStage<TeacherClassHourShaped, TeacherClassHourWritePlan>
{
    private TeacherClassHourWritePlan RunCore(TeacherClassHourShaped input)
        => prepare.Execute(input.Rows, input.SourceSha256) with { SourceSheet = input.SourceSheet };
    public ErrorCollection<TeacherClassHourWritePlan> Execute(TeacherClassHourShaped input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class TeacherClassHourTrackedCommitStage(TeacherClassHourCommitStage commit)
    : ICommitStage<TeacherClassHourWritePlan, TeacherClassHourCommitted>
{
    private TeacherClassHourCommitted RunCore(TeacherClassHourWritePlan input)
        => new(input, commit.Execute(input));
    public ErrorCollection<TeacherClassHourCommitted> Execute(TeacherClassHourWritePlan input)
        => TeacherClassHourStageExecution.Run(() => RunCore(input));
}

[Stage("ProjectResult")]
public sealed class TeacherClassHourTrackedProjectResultStage(TeacherClassHourProjectResultStage project)
    : IProjectResultStage<TeacherClassHourCommitted, TeacherClassHourResult>
{
    private TeacherClassHourResult RunCore(TeacherClassHourCommitted input)
        => project.Execute(input.Plan, input.WrittenRows);
    public TeacherClassHourResult Execute(TeacherClassHourCommitted input)
        => RunCore(input);
}
