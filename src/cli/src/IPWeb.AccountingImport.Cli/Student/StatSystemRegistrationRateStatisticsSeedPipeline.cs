using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatSystemRegistrationRateStatisticsSeedPipeline(
    StatSystemRegistrationRateStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatSystemRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    IStatSystemRegistrationRateStatisticsPersistence persistence)
{
    private const string TableName = "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatSystemRegistrationRateStatisticsImportRequest, StatSystemRegistrationRateStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatSystemRegistrationRateStatisticsImportRequest>("student.stat_department_registration_rate_statistics.import")
            .ReadSource<StatSystemRegistrationRateStatisticsReadSourceStage, StatSystemRegistrationRateStatisticsSourceWorkbook>()
            .Validate<StatSystemRegistrationRateStatisticsValidateStage, StatSystemRegistrationRateStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<StatSystemRegistrationRateStatisticsApplyBusinessRulesStage, StatSystemRegistrationRateStatisticsBusinessRulesResult>()
            .ShapeTarget<StatSystemRegistrationRateStatisticsShapeTargetStage, StatSystemRegistrationRateStatisticsBatch>()
            .PrepareWrite<StatSystemRegistrationRateStatisticsPrepareWriteStage, StatSystemRegistrationRateStatisticsWritePlan>()
            .Commit<StatSystemRegistrationRateStatisticsCommitStage, StatSystemRegistrationRateStatisticsCommitResult>()
            .ProjectResult<StatSystemRegistrationRateStatisticsProjectResultStage, StatSystemRegistrationRateStatisticsImportOutcome>();

    public StatSystemRegistrationRateStatisticsImportOutcome Import(StatSystemRegistrationRateStatisticsImportRequest request)
    {
        var context = new StatSystemRegistrationRateStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatSystemRegistrationRateStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatSystemRegistrationRateStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatSystemRegistrationRateStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatSystemRegistrationRateStatisticsReadSourceStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsValidateStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsShapeTargetStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsPrepareWriteStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsCommitStage>();
        services.AddTransient<StatSystemRegistrationRateStatisticsProjectResultStage>();
        return services;
    }
}
