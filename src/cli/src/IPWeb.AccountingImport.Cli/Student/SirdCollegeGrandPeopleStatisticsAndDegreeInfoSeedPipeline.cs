using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Student;

internal sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipeline(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver,
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence)
{
    private const string TableName = "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";

    private static readonly TrackedPipelineDefinition<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome> Definition =
        TrackedPipelineDefinition.Start<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest>("student.sird_college_grand_people_statistics_and_degree_info.import")
            .ReadSource<SirdCollegeGrandPeopleStatisticsAndDegreeInfoReadSourceStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook>()
            .Validate<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook>()
            .ApplyBusinessRules<SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult>()
            .ShapeTarget<SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch>()
            .PrepareWrite<SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan>()
            .Commit<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult>()
            .ProjectResult<SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultStage, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome>();

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Import(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
    {
        var context = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(eduSystemResolver);
        services.AddSingleton(persistence);
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoReadSourceStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitStage>();
        services.AddTransient<SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultStage>();
        return services;
    }
}
