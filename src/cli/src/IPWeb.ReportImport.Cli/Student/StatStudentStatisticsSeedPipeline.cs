using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class StatStudentStatisticsSeedPipeline(
    StatStudentStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
    IStatStudentStatisticsPersistence persistence,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
{
    private const string TableName = "STAT_STUDENT_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatStudentStatisticsImportRequest, StatStudentStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatStudentStatisticsImportRequest>("student.stat_student_statistics.import")
            .ReadSource<StatStudentStatisticsReadSourceStage, StatStudentStatisticsSourceWorkbook>()
            .Validate<StatStudentStatisticsValidateStage, StatStudentStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatStudentStatisticsApplyBusinessRulesStage, StatStudentStatisticsBusinessRulesResult>()
            .ShapeTarget<StatStudentStatisticsShapeTargetStage, StatStudentStatisticsBatch>()
            .PrepareWrite<StatStudentStatisticsPrepareWriteStage, StatStudentStatisticsWritePlan>()
            .Commit<StatStudentStatisticsCommitStage, StatStudentStatisticsCommitResult>()
            .ProjectResult<StatStudentStatisticsProjectResultStage, StatStudentStatisticsImportOutcome>();

    public StatStudentStatisticsImportOutcome Import(StatStudentStatisticsImportRequest request)
    {
        var context = new StatStudentStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatStudentStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatStudentStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatStudentStatisticsSeedPipelineContext context)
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
        services.AddTransient<StatStudentStatisticsReadSourceStage>();
        services.AddTransient<StatStudentStatisticsValidateStage>();
        services.AddTransient<StatStudentStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatStudentStatisticsShapeTargetStage>();
        services.AddTransient<StatStudentStatisticsPrepareWriteStage>();
        services.AddTransient<StatStudentStatisticsCommitStage>();
        services.AddTransient<StatStudentStatisticsProjectResultStage>();
        return services;
    }
}
