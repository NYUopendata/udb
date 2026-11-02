using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Research;

public sealed class TeacherResearchSponsorWarningState
{
    public ImmutableArray<TeacherResearchSponsorWarning> Warnings { get; private set; } = [];
    public void Capture(ImmutableArray<TeacherResearchSponsorWarning> warnings) => Warnings = warnings;
}

public sealed class TeacherResearchSponsorImporter(IUniversityQueryService universities,
    ITeacherResearchSponsorPersistence persistence, Func<DateTime>? clock = null)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, TeacherResearchSponsorOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("research.teacher_research_sponsor.import")
            .ReadSource<TeacherResearchSponsorReadSourceStage, TeacherResearchSponsorSource>()
            .Validate<TeacherResearchSponsorValidateStage, TeacherResearchSponsorValidated>()
            .ApplyBusinessRules<TeacherResearchSponsorApplyBusinessRulesStage, TeacherResearchSponsorRuled>()
            .ShapeTarget<TeacherResearchSponsorShapeTargetStage, TeacherResearchSponsorShaped>()
            .PrepareWrite<TeacherResearchSponsorPrepareWriteStage, TeacherResearchSponsorWritePlan>()
            .Commit<TeacherResearchSponsorCommitStage, TeacherResearchSponsorCommitResult>()
            .ProjectResult<TeacherResearchSponsorProjectResultStage, TeacherResearchSponsorOutcome>();

    public TeacherResearchSponsorOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var warnings = new TeacherResearchSponsorWarningState();
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(warnings)
            .AddSingleton(universities).AddSingleton(persistence).AddSingleton(clock ?? (() => DateTime.Now))
            .AddTransient<TeacherResearchSponsorReadSourceStage>().AddTransient<TeacherResearchSponsorValidateStage>()
            .AddTransient<TeacherResearchSponsorApplyBusinessRulesStage>().AddTransient<TeacherResearchSponsorShapeTargetStage>()
            .AddTransient<TeacherResearchSponsorPrepareWriteStage>().AddTransient<TeacherResearchSponsorCommitStage>()
            .AddTransient<TeacherResearchSponsorProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response :
            new(false, context.SourceRowCount, context.StageTraces.LastOrDefault(t => t.Stage == "PrepareWrite")?.OutputCount ?? 0,
                AccountingSeedErrorMapper.ToValidationIssues(result.Errors), warnings.Warnings, context.SnapshotStageTraces(), null);
    }
}
