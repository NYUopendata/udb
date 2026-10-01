using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class StudbStudentStatisticsSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStudbStudentStatisticsPersistence persistence)
{
    private const string TableName = "STUDB_STUDENT_STATISTICS";

    private static readonly TrackedPipelineDefinition<StudbStudentStatisticsImportRequest, StudbStudentStatisticsImportOutcome> Definition =
        TrackedPipelineDefinition.Start<StudbStudentStatisticsImportRequest>("student.studb_student_statistics.import")
            .ReadSource<StudbStudentStatisticsReadSourceStage, StudbStudentStatisticsSourceWorkbook>()
            .Validate<StudbStudentStatisticsValidateStage, StudbStudentStatisticsValidatedSource>()
            .ApplyBusinessRules<StudbStudentStatisticsApplyBusinessRulesStage, IReadOnlyList<StudbStudentStatisticsRuledRow>>()
            .ShapeTarget<StudbStudentStatisticsShapeTargetStage, IReadOnlyList<StudbStudentStatisticsRow>>()
            .PrepareWrite<StudbStudentStatisticsPrepareWriteStage, StudbStudentStatisticsWritePlan>()
            .Commit<StudbStudentStatisticsCommitStage, StudbStudentStatisticsCommitResult>()
            .ProjectResult<StudbStudentStatisticsProjectResultStage, StudbStudentStatisticsImportOutcome>();

    public StudbStudentStatisticsImportOutcome Import(StudbStudentStatisticsImportRequest request)
    {
        var context = new StudbStudentStatisticsSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new StudbStudentStatisticsImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            StudbStudentStatisticsSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(StudbStudentStatisticsSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<StudbStudentStatisticsReadSourceStage>();
        services.AddTransient<StudbStudentStatisticsValidateStage>();
        services.AddTransient<StudbStudentStatisticsApplyBusinessRulesStage>();
        services.AddTransient<StudbStudentStatisticsShapeTargetStage>();
        services.AddTransient<StudbStudentStatisticsPrepareWriteStage>();
        services.AddTransient<StudbStudentStatisticsCommitStage>();
        services.AddTransient<StudbStudentStatisticsProjectResultStage>();
        return services;
    }
}
