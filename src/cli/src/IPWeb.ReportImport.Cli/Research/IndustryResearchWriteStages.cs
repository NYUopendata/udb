using System.Globalization;
using System.Text;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ReportImport.Cli.Research;

[Stage("PrepareWrite", StageBoundary.Effect)]
public sealed class IndustryResearchPrepareWriteStage(AccountingSeedPipelineContext context, Func<DateTime> clock)
    : IPrepareWriteStage<IndustryResearchShaped,IndustryResearchWritePlan>
{
    public IndustryResearchWritePlan Execute(IndustryResearchShaped input)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding(950,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var date=clock().ToString("yyyy/MM/dd HH:mm:ss",CultureInfo.InvariantCulture);
        var rows=input.Rows.Select(r=>
        {
            try
            {
                if(encoding.GetByteCount(r.RepresentativeUnit)>100 || encoding.GetByteCount(r.UniversityKey)>12)
                    throw new AccountingImportException([new("TextCapacityExceeded","Text exceeds database varchar capacity.",null,null)]);
            }
            catch(EncoderFallbackException)
            { throw new AccountingImportException([new("UnrepresentableText","Text cannot be represented in the declared database code page.",null,null)]); }
            return new IndustryResearchDataModel(0,"000000000000",1,r.DataSource,r.Year,r.UniversityKey,r.FundCategory,r.ProjectCategory,r.Amount,
                "Y","N",date,"Robot",1,r.RepresentativeUnit);
        }).ToArray();
        return new(context.Request.Target==ReportPersistenceTarget.Json,date,Array.AsReadOnly(rows)) { Warnings=input.Warnings };
    }
    ErrorCollection<IndustryResearchWritePlan> IStage<IndustryResearchShaped,ErrorCollection<IndustryResearchWritePlan>>.Execute(IndustryResearchShaped input)
        => AccountingSeedStageExecution.Execute("PrepareWrite",Execute,input,context,x=>x.Rows.Count,x=>x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class IndustryResearchCommitStage(AccountingSeedPipelineContext context,IIndustryResearchPersistence persistence)
    : ICommitStage<IndustryResearchWritePlan,IndustryResearchCommitResult>
{
    public IndustryResearchCommitResult Execute(IndustryResearchWritePlan input) => new(persistence.Commit(input,context.Request));
    ErrorCollection<IndustryResearchCommitResult> IStage<IndustryResearchWritePlan,ErrorCollection<IndustryResearchCommitResult>>.Execute(IndustryResearchWritePlan input)
        => AccountingSeedStageExecution.Execute("Commit",Execute,input,context,x=>x.Rows.Count,x=>x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class IndustryResearchProjectResultStage(AccountingSeedPipelineContext context, IndustryResearchWarningState? warnings = null)
    : IProjectResultStage<IndustryResearchCommitResult,IndustryResearchOutcome>
{
    public IndustryResearchOutcome Execute(IndustryResearchCommitResult input)
    {
        context.RecordSuccess("ProjectResult",input.Persistence.PreparedRowCount,input.Persistence.PreparedRowCount);
        return new(true,input.Persistence.TableName,context.SourceRowCount,input.Persistence.PreparedRowCount,context.SnapshotStageTraces(),[],input.Persistence) { Warnings=warnings?.Snapshot() ?? [] };
    }
}
