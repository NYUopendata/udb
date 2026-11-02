using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class SchoolFeesImporter(SchoolFeesWorksheetReader reader, IUniversityQueryService universities,
    ISchoolFeesSystemQueryService systems, ISchoolFeesPersistence persistence)
{
    private readonly SchoolFeesSeedPipeline pipeline = new(reader, universities, systems, persistence);
    public SchoolFeesOutcome Import(ImportRequest request) => pipeline.Import(request);
}

internal sealed class SchoolFeesSeedPipeline(SchoolFeesWorksheetReader reader, IUniversityQueryService universities,
    ISchoolFeesSystemQueryService systems, ISchoolFeesPersistence persistence)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, SchoolFeesOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("school.fees_charges_standards.import")
            .ReadSource<SchoolFeesReadSourceStage, SchoolFeesSource>()
            .Validate<SchoolFeesValidateStage, SchoolFeesValidatedSource>()
            .ApplyBusinessRules<SchoolFeesApplyBusinessRulesStage, SchoolFeesRuledBatch>()
            .ShapeTarget<SchoolFeesShapeTargetStage, SchoolFeesBatch>()
            .PrepareWrite<SchoolFeesPrepareWriteStage, SchoolFeesWritePlan>()
            .Commit<SchoolFeesCommitStage, SchoolFeesCommitResult>()
            .ProjectResult<SchoolFeesProjectResultStage, SchoolFeesOutcome>();

    public SchoolFeesOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universities);
        services.AddSingleton(systems);
        services.AddSingleton(persistence);
        services.AddTransient<SchoolFeesReadSourceStage>();
        services.AddTransient<SchoolFeesValidateStage>();
        services.AddTransient<SchoolFeesApplyBusinessRulesStage>();
        services.AddTransient<SchoolFeesShapeTargetStage>();
        services.AddTransient<SchoolFeesPrepareWriteStage>();
        services.AddTransient<SchoolFeesCommitStage>();
        services.AddTransient<SchoolFeesProjectResultStage>();
        using var provider = services.BuildServiceProvider();
        var result = new TrackedPipelineExecutor(provider).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false,
            "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS", context.SourceRowCount, 0,
            context.SnapshotStageTraces(), AccountingSeedErrorMapper.ToValidationIssues(result.Errors), null);
    }
}
