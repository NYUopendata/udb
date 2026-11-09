using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class StatSuspendStudentStatisticsSeedPipeline(
    StatSuspendStudentStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
    IStatSuspendStudentStatisticsPersistence persistence,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
{
    private const string TableName = "STAT_SUSPEND_STUDENT_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatSuspendStudentStatisticsImportRequest, StatSuspendStudentStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatSuspendStudentStatisticsImportRequest>("student.stat_suspend_student_statistics.import")
            .ReadSource<StatSuspendStudentStatisticsReadSourceStage, StatSuspendStudentStatisticsSourceWorkbook>()
            .Validate<StatSuspendStudentStatisticsValidateStage, StatSuspendStudentStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatSuspendStudentStatisticsApplyBusinessRulesStage, StatSuspendStudentStatisticsBusinessRulesResult>()
            .ShapeTarget<StatSuspendStudentStatisticsShapeTargetStage, StatSuspendStudentStatisticsBatch>()
            .PrepareWrite<StatSuspendStudentStatisticsPrepareWriteStage, StatSuspendStudentStatisticsWritePlan>()
            .Commit<StatSuspendStudentStatisticsCommitStage, StatSuspendStudentStatisticsCommitResult>()
            .ProjectResult<StatSuspendStudentStatisticsProjectResultStage, StatSuspendStudentStatisticsImportOutcome>();

    public StatSuspendStudentStatisticsImportOutcome Import(StatSuspendStudentStatisticsImportRequest request)
    {
        var context = new StatSuspendStudentStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatSuspendStudentStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatSuspendStudentStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatSuspendStudentStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        if (educationSystemResolver is not null)
        {
            services.AddSingleton<IStatStudentEducationSystemResolver>(educationSystemResolver);
        }
        services.AddSingleton(persistence);
        services.AddTransient<StatSuspendStudentStatisticsReadSourceStage>();
        services.AddTransient<StatSuspendStudentStatisticsValidateStage>();
        services.AddTransient<StatSuspendStudentStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatSuspendStudentStatisticsShapeTargetStage>();
        services.AddTransient<StatSuspendStudentStatisticsPrepareWriteStage>();
        services.AddTransient<StatSuspendStudentStatisticsCommitStage>();
        services.AddTransient<StatSuspendStudentStatisticsProjectResultStage>();
        return services;
    }
}
