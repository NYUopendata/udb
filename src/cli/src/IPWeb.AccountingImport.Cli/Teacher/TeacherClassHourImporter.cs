using IPWeb.AccountingImport.Cli.Queries;
using Infrastructure.Seed.DataPipeline;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherClassHourImporter(
    TeacherClassHourWorksheetReader reader,
    IUniversityQueryService universities,
    ITeacherClassHourReportMasterQuery reportMasters,
    ITeacherClassHourPersistence persistence,
    TeacherClassHourReadSourceStage? readSource = null)
{
    private static readonly TrackedPipelineDefinition<TeacherClassHourImportInput, TeacherClassHourResult> Definition =
        TrackedPipelineDefinition.Start<TeacherClassHourImportInput>("teacher.class_hour.import")
            .ReadSource<TeacherClassHourTrackedReadSourceStage, TeacherClassHourNormalizedSource>()
            .Validate<TeacherClassHourTrackedValidateStage, TeacherClassHourValidated>()
            .ApplyBusinessRules<TeacherClassHourTrackedApplyBusinessRulesStage, TeacherClassHourBusiness>()
            .ShapeTarget<TeacherClassHourTrackedShapeTargetStage, TeacherClassHourShaped>()
            .PrepareWrite<TeacherClassHourTrackedPrepareWriteStage, TeacherClassHourWritePlan>()
            .Commit<TeacherClassHourTrackedCommitStage, TeacherClassHourCommitted>()
            .ProjectResult<TeacherClassHourTrackedProjectResultStage, TeacherClassHourResult>();

    public TeacherClassHourResult Import(string normalizedPath, string manifestPath, TeacherClassHourSourceKind kind)
    {
        var services = new ServiceCollection();
        services.AddSingleton(reader);
        services.AddSingleton(readSource ?? new TeacherClassHourReadSourceStage());
        services.AddSingleton(new TeacherClassHourValidateStage());
        services.AddSingleton(new TeacherClassHourApplyBusinessRulesStage());
        services.AddSingleton(new TeacherClassHourShapeTargetStage());
        services.AddSingleton(new TeacherClassHourPrepareWriteStage(universities, reportMasters));
        services.AddSingleton(new TeacherClassHourCommitStage(persistence));
        services.AddSingleton(new TeacherClassHourProjectResultStage());
        services.AddTransient<TeacherClassHourTrackedReadSourceStage>();
        services.AddTransient<TeacherClassHourTrackedValidateStage>();
        services.AddTransient<TeacherClassHourTrackedApplyBusinessRulesStage>();
        services.AddTransient<TeacherClassHourTrackedShapeTargetStage>();
        services.AddTransient<TeacherClassHourTrackedPrepareWriteStage>();
        services.AddTransient<TeacherClassHourTrackedCommitStage>();
        services.AddTransient<TeacherClassHourTrackedProjectResultStage>();
        using var provider = services.BuildServiceProvider();
        var execution = new TrackedPipelineExecutor(provider).Execute(Definition, new TeacherClassHourImportInput(normalizedPath, manifestPath, kind));
        if (!execution.IsSuccess || execution.Response is null)
            throw new InvalidDataException(string.Join("; ", execution.Errors.Select(error => error.Description)));
        return execution.Response;
    }
}
