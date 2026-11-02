using System.Collections.Immutable;
using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using Microsoft.Extensions.DependencyInjection;

namespace IPWeb.AccountingImport.Cli.School;

public sealed class ForeignLanguageTeacherAndStudentImporter(IForeignLanguageTeacherAndStudentQueryService universities, IForeignLanguageTeacherAndStudentPersistence persistence)
{
    private static readonly TrackedPipelineDefinition<ImportRequest, ForeignLanguageTeacherAndStudentOutcome> Definition = TrackedPipelineDefinition.Start<ImportRequest>("school.foreign_language_teacher_and_student.import")
            .ReadSource<ForeignLanguageTeacherAndStudentReadSourceStage, ForeignLanguageTeacherAndStudentSource>()
            .Validate<ForeignLanguageTeacherAndStudentValidateStage, ForeignLanguageTeacherAndStudentValidated>()
            .ApplyBusinessRules<ForeignLanguageTeacherAndStudentApplyBusinessRulesStage, ForeignLanguageTeacherAndStudentRuled>()
            .ShapeTarget<ForeignLanguageTeacherAndStudentShapeTargetStage, ForeignLanguageTeacherAndStudentShaped>()
            .PrepareWrite<ForeignLanguageTeacherAndStudentPrepareWriteStage, ForeignLanguageTeacherAndStudentWritePlan>()
            .Commit<ForeignLanguageTeacherAndStudentCommitStage, ForeignLanguageTeacherAndStudentCommitResult>()
            .ProjectResult<ForeignLanguageTeacherAndStudentProjectResultStage, ForeignLanguageTeacherAndStudentOutcome>();
    public ForeignLanguageTeacherAndStudentOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = new ServiceCollection().AddSingleton(context).AddSingleton(universities).AddSingleton(persistence).AddTransient<ForeignLanguageTeacherAndStudentReadSourceStage>().AddTransient<ForeignLanguageTeacherAndStudentValidateStage>().AddTransient<ForeignLanguageTeacherAndStudentApplyBusinessRulesStage>().AddTransient<ForeignLanguageTeacherAndStudentShapeTargetStage>().AddTransient<ForeignLanguageTeacherAndStudentPrepareWriteStage>().AddTransient<ForeignLanguageTeacherAndStudentCommitStage>().AddTransient<ForeignLanguageTeacherAndStudentProjectResultStage>().BuildServiceProvider();
        var result = new TrackedPipelineExecutor(services).Execute(Definition, request);
        return result.IsSuccess && result.Response is not null ? result.Response : new(false, context.SourceRowCount, 0, AccountingSeedErrorMapper.ToValidationIssues(result.Errors), context.SnapshotStageTraces(), null, []);
    }
}
