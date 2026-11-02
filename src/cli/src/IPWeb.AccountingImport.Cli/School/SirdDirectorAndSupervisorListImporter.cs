using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class SirdDirectorAndSupervisorListImporter(ISirdDirectorAndSupervisorListQueryService universities, ISirdDirectorAndSupervisorListPersistence persistence)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, SirdDirectorAndSupervisorListOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.sird_director_and_supervisor_list.import")
            .ReadSource<SirdDirectorAndSupervisorListReadSourceStage, SirdDirectorAndSupervisorListSource>()
            .Validate<SirdDirectorAndSupervisorListValidateStage, SirdDirectorAndSupervisorListValidated>()
            .ApplyBusinessRules<SirdDirectorAndSupervisorListApplyBusinessRulesStage, SirdDirectorAndSupervisorListRuled>()
            .ShapeTarget<SirdDirectorAndSupervisorListShapeTargetStage, SirdDirectorAndSupervisorListShaped>()
            .PrepareWrite<SirdDirectorAndSupervisorListPrepareWriteStage, SirdDirectorAndSupervisorListWritePlan>()
            .Commit<SirdDirectorAndSupervisorListCommitStage, SirdDirectorAndSupervisorListCommitResult>()
            .ProjectResult<SirdDirectorAndSupervisorListProjectResultStage, SirdDirectorAndSupervisorListOutcome>();
    public SirdDirectorAndSupervisorListOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddTransient<SirdDirectorAndSupervisorListReadSourceStage>().AddTransient<SirdDirectorAndSupervisorListValidateStage>().AddTransient<SirdDirectorAndSupervisorListApplyBusinessRulesStage>().AddTransient<SirdDirectorAndSupervisorListShapeTargetStage>().AddTransient<SirdDirectorAndSupervisorListPrepareWriteStage>().AddTransient<SirdDirectorAndSupervisorListCommitStage>().AddTransient<SirdDirectorAndSupervisorListProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null, []);
    }
}
