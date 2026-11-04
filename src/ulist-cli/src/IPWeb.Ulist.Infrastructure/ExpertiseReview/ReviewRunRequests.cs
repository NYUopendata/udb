using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class ReviewRunRequests : IReviewRunRequests
{
    public byte[] Build(StoredReviewRun run,ReviewJob job,ReviewResultState state)
    {
        var row=run.Results.Single(x=>x.ResultId==job.ResultId);
        var item=run.Snapshot.Cases.Single(x=>x.Source.QcRptSeq==row.QcRptSeq);
        return job.Stage==ReviewStage.Decision?ReviewRequestBuilder.Decision(run.Snapshot,item.CaseId)
            :ReviewRequestBuilder.Remark(run.Snapshot,item.CaseId,state.Classification!,job.OptionCode);
    }
}
