using Infrastructure.Seed.DataPipeline;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.ReportImport.Cli.Student;

internal sealed class StatDropOutStudentStatisticsSeedPipeline(
    StatDropOutStudentStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
    IStatDropOutStudentStatisticsPersistence persistence,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
{
    private const string TableName = "STAT_DROP_OUT_STUDENT_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatDropOutStudentStatisticsImportRequest, StatDropOutStudentStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatDropOutStudentStatisticsImportRequest>("student.stat_drop_out_student_statistics.import")
            .ReadSource<StatDropOutStudentStatisticsReadSourceStage, StatDropOutStudentStatisticsSourceWorkbook>()
            .Validate<StatDropOutStudentStatisticsValidateStage, StatDropOutStudentStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatDropOutStudentStatisticsApplyBusinessRulesStage, StatDropOutStudentStatisticsBusinessRulesResult>()
            .ShapeTarget<StatDropOutStudentStatisticsShapeTargetStage, StatDropOutStudentStatisticsBatch>()
            .PrepareWrite<StatDropOutStudentStatisticsPrepareWriteStage, StatDropOutStudentStatisticsWritePlan>()
            .Commit<StatDropOutStudentStatisticsCommitStage, StatDropOutStudentStatisticsCommitResult>()
            .ProjectResult<StatDropOutStudentStatisticsProjectResultStage, StatDropOutStudentStatisticsImportOutcome>();

    public StatDropOutStudentStatisticsImportOutcome Import(StatDropOutStudentStatisticsImportRequest request)
    {
        var context = new StatDropOutStudentStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatDropOutStudentStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatDropOutStudentStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatDropOutStudentStatisticsSeedPipelineContext context)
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
        services.AddTransient<StatDropOutStudentStatisticsReadSourceStage>();
        services.AddTransient<StatDropOutStudentStatisticsValidateStage>();
        services.AddTransient<StatDropOutStudentStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatDropOutStudentStatisticsShapeTargetStage>();
        services.AddTransient<StatDropOutStudentStatisticsPrepareWriteStage>();
        services.AddTransient<StatDropOutStudentStatisticsCommitStage>();
        services.AddTransient<StatDropOutStudentStatisticsProjectResultStage>();
        return services;
    }
}
