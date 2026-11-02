using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class MemberOfTheBoardRelativesByBloodImporter(IMemberOfTheBoardRelativesByBloodQueryService universities, IMemberOfTheBoardRelativesByBloodPersistence persistence)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, MemberOfTheBoardRelativesByBloodOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.member_of_the_board_relatives_by_blood.import")
            .ReadSource<MemberOfTheBoardRelativesByBloodReadSourceStage, MemberOfTheBoardRelativesByBloodSource>()
            .Validate<MemberOfTheBoardRelativesByBloodValidateStage, MemberOfTheBoardRelativesByBloodValidated>()
            .ApplyBusinessRules<MemberOfTheBoardRelativesByBloodApplyBusinessRulesStage, MemberOfTheBoardRelativesByBloodRuled>()
            .ShapeTarget<MemberOfTheBoardRelativesByBloodShapeTargetStage, MemberOfTheBoardRelativesByBloodShaped>()
            .PrepareWrite<MemberOfTheBoardRelativesByBloodPrepareWriteStage, MemberOfTheBoardRelativesByBloodWritePlan>()
            .Commit<MemberOfTheBoardRelativesByBloodCommitStage, MemberOfTheBoardRelativesByBloodCommitResult>()
            .ProjectResult<MemberOfTheBoardRelativesByBloodProjectResultStage, MemberOfTheBoardRelativesByBloodOutcome>();
    public MemberOfTheBoardRelativesByBloodOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddTransient<MemberOfTheBoardRelativesByBloodReadSourceStage>().AddTransient<MemberOfTheBoardRelativesByBloodValidateStage>().AddTransient<MemberOfTheBoardRelativesByBloodApplyBusinessRulesStage>().AddTransient<MemberOfTheBoardRelativesByBloodShapeTargetStage>().AddTransient<MemberOfTheBoardRelativesByBloodPrepareWriteStage>().AddTransient<MemberOfTheBoardRelativesByBloodCommitStage>().AddTransient<MemberOfTheBoardRelativesByBloodProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null, []);
    }
}
