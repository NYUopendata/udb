using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdJointDualDegreeStudentsStatisticsSeedPipeline(
    SirdJointDualDegreeStudentsStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdJointDualDegreeStudentsStatisticsEduSystemResolver eduSystemResolver,
    ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
    ISirdJointDualDegreeStudentsStatisticsPersistence persistence)
{
    private const string TableName = "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS";

    private static readonly TrackedPipelineDefinition<SirdJointDualDegreeStudentsStatisticsImportRequest, SirdJointDualDegreeStudentsStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdJointDualDegreeStudentsStatisticsImportRequest>("student.sird_joint_dual_degree_students_statistics.import")
            .ReadSource<SirdJointDualDegreeStudentsStatisticsReadSourceStage, SirdJointDualDegreeStudentsStatisticsSourceWorkbook>()
            .Validate<SirdJointDualDegreeStudentsStatisticsValidateStage, SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage, SirdJointDualDegreeStudentsStatisticsBusinessRulesResult>()
            .ShapeTarget<SirdJointDualDegreeStudentsStatisticsShapeTargetStage, SirdJointDualDegreeStudentsStatisticsBatch>()
            .PrepareWrite<SirdJointDualDegreeStudentsStatisticsPrepareWriteStage, SirdJointDualDegreeStudentsStatisticsWritePlan>()
            .Commit<SirdJointDualDegreeStudentsStatisticsCommitStage, SirdJointDualDegreeStudentsStatisticsCommitResult>()
            .ProjectResult<SirdJointDualDegreeStudentsStatisticsProjectResultStage, SirdJointDualDegreeStudentsStatisticsImportOutcome>();

    public SirdJointDualDegreeStudentsStatisticsImportOutcome Import(
        SirdJointDualDegreeStudentsStatisticsImportRequest request)
    {
        var context = new SirdJointDualDegreeStudentsStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdJointDualDegreeStudentsStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdJointDualDegreeStudentsStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdJointDualDegreeStudentsStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(rptMstKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsReadSourceStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsValidateStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsShapeTargetStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsPrepareWriteStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsCommitStage>();
        services.AddTransient<SirdJointDualDegreeStudentsStatisticsProjectResultStage>();
        return services;
    }
}
