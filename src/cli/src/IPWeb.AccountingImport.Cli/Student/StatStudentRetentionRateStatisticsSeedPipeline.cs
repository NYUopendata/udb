using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatStudentRetentionRateStatisticsSeedPipeline(
    StatStudentRetentionRateStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatStudentRetentionRateStatisticsPeriodKeyResolver periodKeyResolver,
    IStatStudentRetentionRateStatisticsPersistence persistence)
{
    private const string TableName = "STAT_STUDENT_RETENTION_RATE_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatStudentRetentionRateStatisticsImportRequest, StatStudentRetentionRateStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatStudentRetentionRateStatisticsImportRequest>("student.stat_student_retention_rate_statistics.import")
            .ReadSource<StatStudentRetentionRateStatisticsReadSourceStage, StatStudentRetentionRateStatisticsSourceWorkbook>()
            .Validate<StatStudentRetentionRateStatisticsValidateStage, StatStudentRetentionRateStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatStudentRetentionRateStatisticsApplyBusinessRulesStage, StatStudentRetentionRateStatisticsBusinessRulesResult>()
            .ShapeTarget<StatStudentRetentionRateStatisticsShapeTargetStage, StatStudentRetentionRateStatisticsBatch>()
            .PrepareWrite<StatStudentRetentionRateStatisticsPrepareWriteStage, StatStudentRetentionRateStatisticsWritePlan>()
            .Commit<StatStudentRetentionRateStatisticsCommitStage, StatStudentRetentionRateStatisticsCommitResult>()
            .ProjectResult<StatStudentRetentionRateStatisticsProjectResultStage, StatStudentRetentionRateStatisticsImportOutcome>();

    public StatStudentRetentionRateStatisticsImportOutcome Import(StatStudentRetentionRateStatisticsImportRequest request)
    {
        var context = new StatStudentRetentionRateStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatStudentRetentionRateStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatStudentRetentionRateStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatStudentRetentionRateStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatStudentRetentionRateStatisticsReadSourceStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsValidateStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsShapeTargetStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsPrepareWriteStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsCommitStage>();
        services.AddTransient<StatStudentRetentionRateStatisticsProjectResultStage>();
        return services;
    }
}
