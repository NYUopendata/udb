using IPWeb.AccountingImport.Contracts.Accounting;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Teacher;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class StatTeacherIntegrationImporter
{
    private readonly StatTeacherIntegrationSeedPipeline _pipeline;
    public StatTeacherIntegrationImporter(StatTeacherIntegrationWorksheetReader reader, IUniversityQueryService university, IStatTeacherIntegrationPeriodQueryService periods, IStatTeacherIntegrationPersistence persistence)
        => _pipeline = new(reader, university, periods, persistence);
    public StatTeacherIntegrationImportOutcome Import(ImportRequest request) => _pipeline.Import(request);
}

internal sealed class StatTeacherIntegrationSeedPipeline(StatTeacherIntegrationWorksheetReader reader, IUniversityQueryService university, IStatTeacherIntegrationPeriodQueryService periods, IStatTeacherIntegrationPersistence persistence)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, StatTeacherIntegrationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("teacher.stat_teacher_integration.import")
            .ReadSource<StatTeacherIntegrationReadSourceStage, StatTeacherIntegrationSource>()
            .Validate<StatTeacherIntegrationValidateStage, StatTeacherIntegrationValidatedSource>()
            .ApplyBusinessRules<StatTeacherIntegrationApplyBusinessRulesStage, IReadOnlyList<StatTeacherIntegrationBusinessRow>>()
            .ShapeTarget<StatTeacherIntegrationShapeTargetStage, IReadOnlyList<StatTeacherIntegrationTargetRow>>()
            .PrepareWrite<StatTeacherIntegrationPrepareWriteStage, StatTeacherIntegrationWritePlan>()
            .Commit<StatTeacherIntegrationCommitStage, StatTeacherIntegrationCommitResult>()
            .ProjectResult<StatTeacherIntegrationProjectResultStage, StatTeacherIntegrationImportOutcome>();
    public StatTeacherIntegrationImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var services = new ServiceCollection();
        services.AddSingleton(context); services.AddSingleton(reader); services.AddSingleton(university); services.AddSingleton(periods); services.AddSingleton(persistence);
        services.AddTransient<StatTeacherIntegrationReadSourceStage>(); services.AddTransient<StatTeacherIntegrationValidateStage>(); services.AddTransient<StatTeacherIntegrationApplyBusinessRulesStage>();
        services.AddTransient<StatTeacherIntegrationShapeTargetStage>(); services.AddTransient<StatTeacherIntegrationPrepareWriteStage>(); services.AddTransient<StatTeacherIntegrationCommitStage>(); services.AddTransient<StatTeacherIntegrationProjectResultStage>();
        using var provider = services.BuildServiceProvider();
        var execution = new TrackedPipelineExecutor(provider).Execute(Definition, request);
        return execution.IsSuccess && execution.Response is not null ? execution.Response : new(false, "STAT_TEACHER_INTEGATION_STATISTICS", context.SourceRowCount, 0, context.SnapshotStageTraces(), AccountingSeedErrorMapper.ToValidationIssues(execution.Errors), null);
    }
}
