using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.School;

internal sealed class TeacherTeachingRatioSeedPipeline(
    TeacherTeachingRatioWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IPeriodKeyResolver periodKeyResolver,
    ITeacherTeachingRatioPersistence persistence)
{
    private const string TableName = "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO";

    private static readonly TrackedPipelineDefinition<TeacherTeachingRatioImportRequest, TeacherTeachingRatioImportOutcome> Definition =
        TrackedPipelineDefinition.Start<TeacherTeachingRatioImportRequest>("school.teacher_teaching_ratio.import")
            .ReadSource<TeacherTeachingRatioReadSourceStage, TeacherTeachingRatioSourceWorkbook>()
            .Validate<TeacherTeachingRatioValidateStage, TeacherTeachingRatioValidatedSourceWorkbook>()
            .ApplyBusinessRules<TeacherTeachingRatioApplyBusinessRulesStage, TeacherTeachingRatioBusinessRulesResult>()
            .ShapeTarget<TeacherTeachingRatioShapeTargetStage, TeacherTeachingRatioBatch>()
            .PrepareWrite<TeacherTeachingRatioPrepareWriteStage, TeacherTeachingRatioWritePlan>()
            .Commit<TeacherTeachingRatioCommitStage, TeacherTeachingRatioCommitResult>()
            .ProjectResult<TeacherTeachingRatioProjectResultStage, TeacherTeachingRatioImportOutcome>();

    public TeacherTeachingRatioImportOutcome Import(TeacherTeachingRatioImportRequest request)
    {
        var context = new TeacherTeachingRatioSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new TeacherTeachingRatioImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            TeacherTeachingRatioSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(TeacherTeachingRatioSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(periodKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<TeacherTeachingRatioReadSourceStage>();
        services.AddTransient<TeacherTeachingRatioValidateStage>();
        services.AddTransient<TeacherTeachingRatioApplyBusinessRulesStage>();
        services.AddTransient<TeacherTeachingRatioShapeTargetStage>();
        services.AddTransient<TeacherTeachingRatioPrepareWriteStage>();
        services.AddTransient<TeacherTeachingRatioCommitStage>();
        services.AddTransient<TeacherTeachingRatioProjectResultStage>();
        return services;
    }
}
