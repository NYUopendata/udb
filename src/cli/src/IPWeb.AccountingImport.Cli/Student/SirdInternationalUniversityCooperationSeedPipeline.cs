using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdInternationalUniversityCooperationSeedPipeline(
    SirdInternationalUniversityCooperationWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdInternationalUniversityCooperationPersistence persistence)
{
    private const string TableName = "SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION";

    private static readonly TrackedPipelineDefinition<SirdInternationalUniversityCooperationImportRequest, SirdInternationalUniversityCooperationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdInternationalUniversityCooperationImportRequest>("student.sird_international_university_cooperation.import")
            .ReadSource<SirdInternationalUniversityCooperationReadSourceStage, SirdInternationalUniversityCooperationSourceWorkbook>()
            .Validate<SirdInternationalUniversityCooperationValidateStage, SirdInternationalUniversityCooperationValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdInternationalUniversityCooperationApplyBusinessRulesStage, SirdInternationalUniversityCooperationBusinessRulesResult>()
            .ShapeTarget<SirdInternationalUniversityCooperationShapeTargetStage, SirdInternationalUniversityCooperationBatch>()
            .PrepareWrite<SirdInternationalUniversityCooperationPrepareWriteStage, SirdInternationalUniversityCooperationWritePlan>()
            .Commit<SirdInternationalUniversityCooperationCommitStage, SirdInternationalUniversityCooperationCommitResult>()
            .ProjectResult<SirdInternationalUniversityCooperationProjectResultStage, SirdInternationalUniversityCooperationImportOutcome>();

    public SirdInternationalUniversityCooperationImportOutcome Import(SirdInternationalUniversityCooperationImportRequest request)
    {
        var context = new SirdInternationalUniversityCooperationSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdInternationalUniversityCooperationImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdInternationalUniversityCooperationSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdInternationalUniversityCooperationSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdInternationalUniversityCooperationReadSourceStage>();
        services.AddTransient<SirdInternationalUniversityCooperationValidateStage>();
        services.AddTransient<SirdInternationalUniversityCooperationApplyBusinessRulesStage>();
        services.AddTransient<SirdInternationalUniversityCooperationShapeTargetStage>();
        services.AddTransient<SirdInternationalUniversityCooperationPrepareWriteStage>();
        services.AddTransient<SirdInternationalUniversityCooperationCommitStage>();
        services.AddTransient<SirdInternationalUniversityCooperationProjectResultStage>();
        return services;
    }
}
