using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StatForeignStudentStatisticsSeedPipeline(
    StatForeignStudentStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver,
    IStatForeignStudentStatisticsPersistence persistence)
{
    private const string TableName = "STAT_FOREIGN_STUDENT_STATISTICS";

    private static readonly TrackedPipelineDefinition<StatForeignStudentStatisticsImportRequest, StatForeignStudentStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StatForeignStudentStatisticsImportRequest>("student.stat_foreign_student_statistics.import")
            .ReadSource<StatForeignStudentStatisticsReadSourceStage, IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>>()
            .Validate<StatForeignStudentStatisticsValidateStage, IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>>()
            .ApplyBusinessRules<StatForeignStudentStatisticsApplyBusinessRulesStage, StatForeignStudentStatisticsBusinessRulesResult>()
            .ShapeTarget<StatForeignStudentStatisticsShapeTargetStage, StatForeignStudentStatisticsBatch>()
            .PrepareWrite<StatForeignStudentStatisticsPrepareWriteStage, StatForeignStudentStatisticsWritePlan>()
            .Commit<StatForeignStudentStatisticsCommitStage, StatForeignStudentStatisticsCommitResult>()
            .ProjectResult<StatForeignStudentStatisticsProjectResultStage, StatForeignStudentStatisticsImportOutcome>();

    public StatForeignStudentStatisticsImportOutcome Import(StatForeignStudentStatisticsImportRequest request)
    {
        var context = new StatForeignStudentStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StatForeignStudentStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StatForeignStudentStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StatForeignStudentStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(reportMasterKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StatForeignStudentStatisticsReadSourceStage>();
        services.AddTransient<StatForeignStudentStatisticsValidateStage>();
        services.AddTransient<StatForeignStudentStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StatForeignStudentStatisticsShapeTargetStage>();
        services.AddTransient<StatForeignStudentStatisticsPrepareWriteStage>();
        services.AddTransient<StatForeignStudentStatisticsCommitStage>();
        services.AddTransient<StatForeignStudentStatisticsProjectResultStage>();
        return services;
    }
}
