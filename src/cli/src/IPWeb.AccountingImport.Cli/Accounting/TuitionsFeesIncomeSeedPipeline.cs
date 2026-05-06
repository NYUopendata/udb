using Infrastructure.Seed.DataPipeline;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Extensions.DependencyInjection;

using SeedTrackedPipelineExecutor = Infrastructure.Seed.DataPipeline.TrackedPipelineExecutor;

namespace IPWeb.AccountingImport.Cli.Accounting;

internal sealed class TuitionsFeesIncomeSeedPipeline(
    OpenXmlWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ITuitionsFeesIncomePersistence persistence)
{
    private const string TableName = "ACCOUNTING_TUITIONS_FEES_INCOME";

    private static readonly TrackedPipelineDefinition<ImportRequest, TuitionsFeesIncomeImportOutcome> Definition =
        TrackedPipelineDefinition.Start<ImportRequest>("accounting.tuitions_fees_income.import")
            .ReadSource<TuitionsFeesIncomeReadSourceStage, SourceWorkbook>()
            .Validate<TuitionsFeesIncomeValidateStage, TuitionsFeesIncomeValidatedSourceWorkbook>()
            .ApplyBusinessRules<TuitionsFeesIncomeApplyBusinessRulesStage, TuitionsFeesIncomeBusinessRulesResult>()
            .ShapeTarget<TuitionsFeesIncomeShapeTargetStage, ShapedTuitionsFeesIncomeBatch>()
            .PrepareWrite<TuitionsFeesIncomePrepareWriteStage, TuitionsFeesIncomeWritePlan>()
            .Commit<TuitionsFeesIncomeCommitStage, TuitionsFeesIncomeCommitResult>()
            .ProjectResult<TuitionsFeesIncomeProjectResultStage, TuitionsFeesIncomeImportOutcome>();

    public TuitionsFeesIncomeImportOutcome Import(ImportRequest request)
    {
        var context = new AccountingSeedPipelineContext(request);
        using var services = CreateServices(context).BuildServiceProvider();
        var execution = new SeedTrackedPipelineExecutor(services).Execute(Definition, request);

        if (execution.IsSuccess && execution.Response is not null)
        {
            return execution.Response;
        }

        return new TuitionsFeesIncomeImportOutcome(
            false,
            TableName,
            context.SourceRowCount,
            0,
            context.StageTraces,
            AccountingSeedErrorMapper.ToValidationIssues(execution.Errors),
            null);
    }

    private ServiceCollection CreateServices(AccountingSeedPipelineContext context)
    {
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton(reader);
        services.AddSingleton(universityKeyResolver);
        services.AddSingleton(persistence);
        services.AddTransient<TuitionsFeesIncomeReadSourceStage>();
        services.AddTransient<TuitionsFeesIncomeValidateStage>();
        services.AddTransient<TuitionsFeesIncomeApplyBusinessRulesStage>();
        services.AddTransient<TuitionsFeesIncomeShapeTargetStage>();
        services.AddTransient<TuitionsFeesIncomePrepareWriteStage>();
        services.AddTransient<TuitionsFeesIncomeCommitStage>();
        services.AddTransient<TuitionsFeesIncomeProjectResultStage>();
        return services;
    }
}
