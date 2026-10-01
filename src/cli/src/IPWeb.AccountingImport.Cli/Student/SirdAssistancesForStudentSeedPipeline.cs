using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdAssistancesForStudentSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdAssistancesForStudentReportMasterQueryService reportMasterKeyResolver,
    ISirdAssistancesForStudentPersistence persistence)
{
    private const string TableName = "SIRD_ASSISTANCES_FOR_STUDENT";

    private static readonly TrackedPipelineDefinition<SirdAssistancesForStudentImportRequest, SirdAssistancesForStudentImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdAssistancesForStudentImportRequest>("student.sird_assistances_for_student.import")
            .ReadSource<SirdAssistancesForStudentReadSourceStage, SourceWorkbook>()
            .Validate<SirdAssistancesForStudentValidateStage, SirdAssistancesForStudentValidatedSource>()
            .ApplyBusinessRules<SirdAssistancesForStudentApplyBusinessRulesStage, IReadOnlyList<SirdAssistancesForStudentRuledRow>>()
            .ShapeTarget<SirdAssistancesForStudentShapeTargetStage, IReadOnlyList<SirdAssistancesForStudentRow>>()
            .PrepareWrite<SirdAssistancesForStudentPrepareWriteStage, SirdAssistancesForStudentWritePlan>()
            .Commit<SirdAssistancesForStudentCommitStage, SirdAssistancesForStudentCommitResult>()
            .ProjectResult<SirdAssistancesForStudentProjectResultStage, SirdAssistancesForStudentImportOutcome>();

    public SirdAssistancesForStudentImportOutcome Import(SirdAssistancesForStudentImportRequest request)
    {
        var context = new SirdAssistancesForStudentSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdAssistancesForStudentImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdAssistancesForStudentSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdAssistancesForStudentSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(reportMasterKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdAssistancesForStudentReadSourceStage>();
        services.AddTransient<SirdAssistancesForStudentValidateStage>();
        services.AddTransient<SirdAssistancesForStudentApplyBusinessRulesStage>();
        services.AddTransient<SirdAssistancesForStudentShapeTargetStage>();
        services.AddTransient<SirdAssistancesForStudentPrepareWriteStage>();
        services.AddTransient<SirdAssistancesForStudentCommitStage>();
        services.AddTransient<SirdAssistancesForStudentProjectResultStage>();
        return services;
    }
}
