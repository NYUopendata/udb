using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Evaluation;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Evaluation;

internal sealed class InstitutionalEvaluationSeedPipeline(
    InstitutionalEvaluationWorksheetReader reader,
    IInstitutionalEvaluationUniversityKeyResolver universityKeyResolver,
    IInstitutionalEvaluationPersistence persistence)
{
    private const string TableName = "SIRD_INSTITUTIONAL_EVALUATION";

    private static readonly TrackedPipelineDefinition<InstitutionalEvaluationImportRequest, InstitutionalEvaluationImportOutcome> Definition =
        TrackedPipelineDefinition.Start<InstitutionalEvaluationImportRequest>("evaluation.institutional_evaluation.import")
            .ReadSource<InstitutionalEvaluationReadSourceStage, InstitutionalEvaluationSourceWorkbook>()
            .Validate<InstitutionalEvaluationValidateStage, InstitutionalEvaluationValidatedSourceWorkbook>()
            .ApplyBusinessRules<InstitutionalEvaluationApplyBusinessRulesStage, InstitutionalEvaluationBusinessRulesResult>()
            .ShapeTarget<InstitutionalEvaluationShapeTargetStage, InstitutionalEvaluationShapedBatch>()
            .PrepareWrite<InstitutionalEvaluationPrepareWriteStage, InstitutionalEvaluationWritePlan>()
            .Commit<InstitutionalEvaluationCommitStage, InstitutionalEvaluationCommitResult>()
            .ProjectResult<InstitutionalEvaluationProjectResultStage, InstitutionalEvaluationImportOutcome>();

    public InstitutionalEvaluationImportOutcome Import(InstitutionalEvaluationImportRequest request)
    {
        var context = new InstitutionalEvaluationSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);
        return execution.IsSuccess && execution.Response is not null
            ? execution.Response
            : new InstitutionalEvaluationImportOutcome(
                false, TableName, context.SourceRowCount, 0, context.StageTraces,
                InstitutionalEvaluationSeedErrorMapper.ToValidationIssues(execution.Errors), null);
    }

    private ServiceCollection CreateServices(InstitutionalEvaluationSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<InstitutionalEvaluationReadSourceStage>();
        services.AddTransient<InstitutionalEvaluationValidateStage>();
        services.AddTransient<InstitutionalEvaluationApplyBusinessRulesStage>();
        services.AddTransient<InstitutionalEvaluationShapeTargetStage>();
        services.AddTransient<InstitutionalEvaluationPrepareWriteStage>();
        services.AddTransient<InstitutionalEvaluationCommitStage>();
        services.AddTransient<InstitutionalEvaluationProjectResultStage>();
        return services;
    }
}
