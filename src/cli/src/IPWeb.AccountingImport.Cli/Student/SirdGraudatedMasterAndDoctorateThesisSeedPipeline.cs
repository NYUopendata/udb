using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdGraudatedMasterAndDoctorateThesisSeedPipeline(
    SirdGraudatedMasterAndDoctorateThesisWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver eduSystemResolver,
    ISirdGraudatedMasterAndDoctorateThesisPersistence persistence)
{
    private const string TableName = "GRAUDATEDMASTERANDDOCTORATETHESISMASTER";

    private static readonly TrackedPipelineDefinition<SirdGraudatedMasterAndDoctorateThesisImportRequest, SirdGraudatedMasterAndDoctorateThesisImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdGraudatedMasterAndDoctorateThesisImportRequest>("student.sird_graudated_master_and_doctorate_thesis.import")
            .ReadSource<SirdGraudatedMasterAndDoctorateThesisReadSourceStage, SirdGraudatedMasterAndDoctorateThesisSourceWorkbook>()
            .Validate<SirdGraudatedMasterAndDoctorateThesisValidateStage, SirdGraudatedMasterAndDoctorateThesisValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage, SirdGraudatedMasterAndDoctorateThesisBusinessRulesResult>()
            .ShapeTarget<SirdGraudatedMasterAndDoctorateThesisShapeTargetStage, SirdGraudatedMasterAndDoctorateThesisBatch>()
            .PrepareWrite<SirdGraudatedMasterAndDoctorateThesisPrepareWriteStage, SirdGraudatedMasterAndDoctorateThesisWritePlan>()
            .Commit<SirdGraudatedMasterAndDoctorateThesisCommitStage, SirdGraudatedMasterAndDoctorateThesisCommitResult>()
            .ProjectResult<SirdGraudatedMasterAndDoctorateThesisProjectResultStage, SirdGraudatedMasterAndDoctorateThesisImportOutcome>();

    public SirdGraudatedMasterAndDoctorateThesisImportOutcome Import(SirdGraudatedMasterAndDoctorateThesisImportRequest request)
    {
        var context = new SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdGraudatedMasterAndDoctorateThesisImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdGraudatedMasterAndDoctorateThesisSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdGraudatedMasterAndDoctorateThesisSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisReadSourceStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisValidateStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisApplyBusinessRulesStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisShapeTargetStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisPrepareWriteStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisCommitStage>();
        services.AddTransient<SirdGraudatedMasterAndDoctorateThesisProjectResultStage>();
        return services;
    }
}
