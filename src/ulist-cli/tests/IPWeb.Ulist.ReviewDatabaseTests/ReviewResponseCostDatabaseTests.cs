using System.Data;
using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewResponseCostDatabaseTests
{
    [Fact]
    public async Task SavedReceiptsKeepRetryAndInvalidAnswerCostsSeparateFromUnknownCost()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();
        var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(),"test");
        await using var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        var root=Path.Combine(Path.GetTempPath(),"ulist-cost-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var artifacts=new ReviewArtifactStore(root);
            var store=new SqlReviewAttemptStore(lease,artifacts);
            var quote=new ReviewPriceQuote(ReviewStage.Decision,"fixture-decision","USD","synthetic-v1",new(2,.5m,3,4,5));
            const string usage="\"usage\":{\"input_tokens\":1000,\"output_tokens\":100,\"input_tokens_details\":{\"cached_tokens\":200,\"cache_write_tokens\":300,\"cache_write_tokens_details\":{\"ttl_30m_tokens\":100,\"ttl_12h_tokens\":200}}}";
            for(var i=0;i<3;i++)
            {
                var index=i==2?1:0;
                var key=new ReviewAttemptKey(new(run.Results[index].ResultId,ReviewStage.Decision,""),i==1?2:1);
                var requestBody=ReviewRequestBuilder.Decision(run.Snapshot,run.Snapshot.Cases[index].CaseId);
                var request=new ReviewRequestReceipt(1,run.RunId,lease.OwnerId,key,run.Snapshot.Cases[index].InputHash,"test",requestBody,Price:quote);
                var requestRef=await artifacts.WriteJsonAsync(i+"/request",request);
                var started=await store.StartAsync(requestRef,run.Results[index].RowVersion);
                Assert.Equal(ReviewAttemptStartDisposition.Created,started.Disposition);
                var completed=new DateTimeOffset(2026,11,4,0,0,0,TimeSpan.Zero);
                var http=new ReviewHttpMetadata(ReviewHttpOutcome.Received,12,i==0?429:200,RetryAfter:i==0?"120":null,CompletedAt:completed);
                var response=new ReviewResponseReceipt(1,run.RunId,key,started.Attempt!.RequestHash,Encoding.UTF8.GetBytes(i==2?"{}":"{"+usage+"}"),http);
                var responseRef=await artifacts.WriteJsonAsync(i+"/response",response);
                var savedRequest=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(requestRef);
                var savedResponse=await artifacts.ReadJsonAsync<ReviewResponseReceipt>(responseRef);
                Assert.Equal(quote,savedRequest.Price);Assert.Equal(completed,savedResponse.Http!.CompletedAt);
                var assessment=ReviewResponseInspector.Inspect(savedResponse,savedRequest.Price,"fixture-decision",3);
                var status=assessment.Status;
                if(i==0)
                {
                    Assert.Equal(ReviewAttemptStatus.RetryableFailure,status);
                    Assert.Equal(completed.AddSeconds(120),assessment.RetryNotBefore);
                }
                else
                {
                    Assert.Null(status);
                    using var parsedRequest=JsonDocument.Parse(savedRequest.Body);
                    Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Choice(savedResponse.Body,parsedRequest.RootElement,new Dictionary<string,string>{{"A","無誤"}}));
                    status=ReviewAttemptStatus.InvalidResponse;
                }
                Assert.Equal(i==2?(decimal?)null:.0027m,assessment.EstimatedCost);
                var finished=await store.FinishAsync(key,new(status!.Value,http.ElapsedMs,http.HttpStatus,assessment.ErrorCode,http.ProviderRequestId,
                    assessment.UsageJson,assessment.EstimatedCost,assessment.Currency,assessment.PriceVersion,responseRef));
                Assert.Equal(finished,await store.GetAsync(key));
            }
            await using var c=new SqlConnection(cs);await c.OpenAsync();
            await using var q=new SqlCommand("SELECT COUNT(*),SUM(a.ESTIMATED_COST),SUM(CASE WHEN a.ESTIMATED_COST IS NULL THEN 1 ELSE 0 END) FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@run",c);
            q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=run.RunId;
            await using var reader=await q.ExecuteReaderAsync();Assert.True(await reader.ReadAsync());
            Assert.Equal(3,reader.GetInt32(0));Assert.Equal(.0054m,reader.GetDecimal(1));Assert.Equal(1,reader.GetInt32(2));
            var unchanged=(await new SqlReviewRunStore(cs).FindByKeyAsync(run.Snapshot.RunKey))!;
            for(var i=0;i<2;i++)Assert.Equal(run.Results[i].RowVersion,unchanged.Results[i].RowVersion);
        }
        finally{Directory.Delete(root,true);}
    }
}
