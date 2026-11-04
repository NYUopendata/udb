using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewResultProjectionDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-result-"+Guid.NewGuid().ToString("N"));
    public ReviewResultProjectionDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(string Cs,StoredReviewRun Run,IReviewRunLease Lease,SqlReviewResultStore Results,SqlReviewAttemptStore Attempts);
    private async Task<Fixture> Setup(string text="短文",string method="per-option")
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var initial=ReviewRunDatabaseTests.Snapshot(1);
        var settings=ReviewPreparation.ParseSettings(initial.SettingsJson);
        var rules=new ReviewRules(1,Guid.NewGuid().ToString(),new Dictionary<string,string>{{"A","無誤"},{"D","錯誤"},{"K","長度"}},
            new Dictionary<string,string>{{"A","無誤"},{"D","錯誤"},{"K","長度"},{"REVIEW","複核"}});
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],1),initial.Cases.Select(x=>x.Source with{CurrentText=text}),settings with{Remarks=settings.Remarks with{Method=method}},rules);
        var run=await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test");var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId);
        return new(cs,run,lease,new(lease,Artifacts),new(lease,Artifacts));
    }
    private async Task<ReviewProjectionSource> Finish(Fixture f,ReviewStage stage,string code,ReviewAttemptStatus status,byte[] version)
    {
        var key=new ReviewAttemptKey(new(f.Run.Results[0].ResultId,stage,code),1);
        var request=new ReviewRequestReceipt(1,f.Run.RunId,f.Lease.OwnerId,key,f.Run.Snapshot.Cases[0].InputHash,"test",[123,125]);
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/request",request);
        var started=await f.Attempts.StartAsync(reference,version);
        var response=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",new ReviewResponseReceipt(1,f.Run.RunId,key,started.Attempt!.RequestHash,[123,125]));
        await f.Attempts.FinishAsync(key,new(status,ResponseArtifact:response));return new(key,response);
    }
    private static Classification Model(string status="ok")=>new(status,["D"],new Dictionary<string,double>{{"D",0.9}},0.9,null,"分類說明");
    [Fact]
    public async Task SavedWireResponsesProduceDecisionAndRemarkProjectionWithoutHumanWrites()
    {
        var f=await Setup();await using var lease=f.Lease;var human=await HumanHash(f);
        var item=f.Run.Snapshot.Cases[0];var id=f.Run.Results[0].ResultId;
        async Task<(ReviewEvaluatedAttempt Evaluation,ReviewProjectionSource Source)> Evaluate(ReviewStage stage,string code,byte[] body,ReviewResultState? state=null)
        {
            var key=new ReviewAttemptKey(new(id,stage,code),1);
            var payload=stage==ReviewStage.Decision?ReviewRequestBuilder.Decision(f.Run.Snapshot,item.CaseId)
                :ReviewRequestBuilder.Remark(f.Run.Snapshot,item.CaseId,state!.Classification!,code);
            var request=new ReviewRequestReceipt(1,f.Run.RunId,lease.OwnerId,key,item.InputHash,"test",payload);
            var requestRef=await Artifacts.WriteJsonAsync(stage+"/request",request);
            var calls=0;
            var transport=new DelegateTransport(async()=>
            {
                calls++;
                Assert.Equal(ReviewAttemptStatus.Started,(await f.Attempts.GetAsync(key))!.Completion.Status);
                await lease.CheckAsync();
                return new(body,new(ReviewHttpOutcome.Received,12,200,CompletedAt:DateTimeOffset.UtcNow));
            });
            var executor=new ReviewAttemptExecutor(lease,Artifacts,f.Attempts,f.Results,new ReviewAttemptEvaluator(Artifacts),transport);
            var executed=await executor.ExecuteAsync(f.Run,requestRef);
            Assert.Equal(ReviewAttemptStatus.Succeeded,executed.Evaluation!.Completion.Status);
            var duplicate=await executor.ExecuteAsync(f.Run,requestRef);
            Assert.Equal(ReviewAttemptStartDisposition.AlreadyRecorded,duplicate.Disposition);Assert.Equal(1,calls);
            Assert.Equal(executed.Result!.RowVersion,duplicate.Result!.RowVersion);
            return(executed.Evaluation,new(key,executed.Evaluation.Completion.ResponseArtifact!));
        }
        var decisionBody=JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=item.CaseId,type="choice",choice="D",confidence=.9,
            probabilities=new[]{new{value="A",probability=.05},new{value="D",probability=.9},new{value="REVIEW",probability=.05}}}}});
        var decision=await Evaluate(ReviewStage.Decision,"",decisionBody);
        var projection=new ReviewResultProjection(1,decision.Evaluation.Model,[],[decision.Source]);
        var current=await f.Results.ProjectAsync(id,projection,f.Run.Results[0].RowVersion);
        var text=JsonSerializer.Serialize(new{remark="短文符合待修正條件",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote="短文"}}});
        var remarkBody=JsonSerializer.SerializeToUtf8Bytes(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}});
        var remark=await Evaluate(ReviewStage.Remarks,"D",remarkBody,await f.Results.GetAsync(id));
        projection=projection with{Remarks=[new("D",remark.Evaluation.Remark!)],Sources=[decision.Source,remark.Source]};
        current=await f.Results.ProjectAsync(id,projection,current.RowVersion);
        Assert.Equal("ok",current.RemarkAggregate!.Status);Assert.False(current.NeedsReview);
        Assert.Equal("短文符合待修正條件",Assert.Single(current.RemarkAggregate.Items).Result.Note);
        var replay=await f.Results.ProjectAsync(id,projection,current.RowVersion);Assert.Equal(current.RowVersion,replay.RowVersion);
        Assert.Equal(human,await HumanHash(f));
    }
    private sealed class DelegateTransport(Func<Task<ReviewHttpExchange>> send) : IReviewTransport
    {
        public Task<ReviewHttpExchange> SendAsync(ReviewStage stage,ReadOnlyMemory<byte> body,int timeoutSeconds,CancellationToken ct=default)=>send();
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReceivedResponseIsSavedAfterCancellationOrLeaseLoss(bool loseLease)
    {
        var f=await Setup();await using var lease=f.Lease;using var cancellation=new CancellationTokenSource();
        var item=f.Run.Snapshot.Cases[0];var key=new ReviewAttemptKey(new(f.Run.Results[0].ResultId,ReviewStage.Decision,""),1);
        var request=new ReviewRequestReceipt(1,f.Run.RunId,lease.OwnerId,key,item.InputHash,"test",ReviewRequestBuilder.Decision(f.Run.Snapshot,item.CaseId));
        var reference=await Artifacts.WriteJsonAsync("request",request);var calls=0;
        var transport=new DelegateTransport(async()=>
        {
            calls++;Assert.Equal(ReviewAttemptStatus.Started,(await f.Attempts.GetAsync(key))!.Completion.Status);
            if(loseLease)await lease.DisposeAsync();else cancellation.Cancel();
            return new([123,125],new(ReviewHttpOutcome.Received,12,200,CompletedAt:DateTimeOffset.UtcNow));
        });
        var executor=new ReviewAttemptExecutor(lease,Artifacts,f.Attempts,f.Results,new ReviewAttemptEvaluator(Artifacts),transport);
        if(loseLease)await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>executor.ExecuteAsync(f.Run,reference,cancellation.Token));
        else Assert.Equal(ReviewAttemptStatus.InvalidResponse,(await executor.ExecuteAsync(f.Run,reference,cancellation.Token)).Evaluation!.Completion.Status);
        var path=$"{f.Run.RunId:N}/{reference.Sha256}/response.json";
        var bytes=await File.ReadAllBytesAsync(Path.Combine(root,path));
        var saved=await Artifacts.ReadJsonAsync<ReviewResponseReceipt>(new(path,Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes))));
        Assert.Equal(new byte[]{123,125},saved.Body);Assert.Equal(key,saved.Attempt);Assert.Equal(1,calls);
        if(loseLease)
        {
            await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
            Assert.Equal(ReviewAttemptStatus.Started,(await new SqlReviewAttemptStore(next,Artifacts).GetAsync(key))!.Completion.Status);
        }
    }
    private static async Task Error(string code,Func<Task> action)
        =>Assert.Equal("ExpertiseReview."+code,(await Assert.ThrowsAsync<ReviewAttemptConflictException>(action)).Message);
    private static async Task<string> HumanHash(Fixture f)
    {
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();await using var q=new SqlCommand("SELECT CONCAT(CHECKSUM_AGG(BINARY_CHECKSUM(*)),':',(SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.QCT_EXPERTISE_ERROR)) FROM dbo.QC_TEACHER_EXPERTISE",c);
        return (string)(await q.ExecuteScalarAsync())!;
    }
    [Fact]
    public async Task DecisionRecomputesLengthAndExactReplayKeepsVersionAndHumanTables()
    {
        var f=await Setup(new string('文',36));await using var lease=f.Lease;var human=await HumanHash(f);
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var projection=new ReviewResultProjection(1,Model(),[],[source]);
        var result=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion);
        Assert.Equal(new[]{"D","K"},result.Classification!.Codes);Assert.Equal("pending",result.RemarkAggregate!.Status);
        Assert.True(result.NeedsReview);Assert.NotEqual(f.Run.Results[0].RowVersion,result.RowVersion);
        var again=await f.Results.ProjectAsync(result.ResultId,projection,new byte[8]);Assert.Equal(result.RowVersion,again.RowVersion);
        Assert.Equal(ReviewPreparation.CanonicalJson(result),ReviewPreparation.CanonicalJson(await f.Results.GetAsync(result.ResultId)));
        Assert.Equal(human,await HumanHash(f));
    }
    [Fact]
    public async Task SuccessfulRemarksAggregateAndPreventOverwriteOrRemoval()
    {
        var f=await Setup();await using var lease=f.Lease;
        var decision=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var projection=new ReviewResultProjection(1,Model(),[],[decision]);var current=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion);
        var source=await Finish(f,ReviewStage.Remarks,"D",ReviewAttemptStatus.Succeeded,current.RowVersion);
        var remark=ExpertiseRemarkRules.Validate("D"," 舊原文 ","短文","符合條件",true,false,[new("current_expertise","短文")]);
        var complete=projection with{Remarks=[new("D",remark)],Sources=[decision,source]};
        current=await f.Results.ProjectAsync(current.ResultId,complete,current.RowVersion);
        Assert.Equal("ok",current.RemarkAggregate!.Status);Assert.False(current.NeedsReview);
        await Error("ResultSuccessfulJobImmutable",()=>f.Results.ProjectAsync(current.ResultId,complete with{Remarks=[new("D",remark with{Note="變更"})]},current.RowVersion));
        await Error("ResultJobMissing",()=>f.Results.ProjectAsync(current.ResultId,projection,current.RowVersion));
    }
    [Fact]
    public async Task AiRemarkPreservesSeventyFiveNonBmpTextCodePoints()
    {
        var f=await Setup();await using var lease=f.Lease;var human=await HumanHash(f);
        var decision=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var projection=new ReviewResultProjection(1,Model(),[],[decision]);
        var state=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion);
        var source=await Finish(f,ReviewStage.Remarks,"D",ReviewAttemptStatus.Succeeded,state.RowVersion);
        var note=string.Concat(Enumerable.Repeat("𠀀",75));
        var remark=ExpertiseRemarkRules.Validate("D"," 舊原文 ","短文",note,true,false,[new("current_expertise","短文")]);
        projection=projection with{Remarks=[new("D",remark)],Sources=[decision,source]};
        state=await f.Results.ProjectAsync(state.ResultId,projection,state.RowVersion);
        var read=await f.Results.GetAsync(state.ResultId);
        Assert.Equal(note,Assert.Single(read!.Projection.Remarks).Result.Note);
        Assert.Equal(note,Assert.Single(read.RemarkAggregate!.Items).Result.Note);
        Assert.Equal("ok",read.RemarkAggregate.Status);Assert.False(read.NeedsReview);
        Assert.Equal(state.RowVersion,(await f.Results.ProjectAsync(state.ResultId,projection,new byte[8])).RowVersion);
        Assert.Equal(human,await HumanHash(f));
    }
    [Fact]
    public async Task StaleVersionCannotOverwriteAndFailedAttemptCannotProveSuccess()
    {
        var f=await Setup();await using var lease=f.Lease;
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.InvalidResponse,f.Run.Results[0].RowVersion);
        await Error("ResultAttemptStatusMismatch",()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model(),[],[source]),f.Run.Results[0].RowVersion));
        var projection=new ReviewResultProjection(1,Model("error"),[],[source]);
        var current=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion);
        await Error("ResultVersionConflict",()=>f.Results.ProjectAsync(current.ResultId,projection with{Model=Model("error") with{Note="另一說明"}},f.Run.Results[0].RowVersion));
        Assert.Equal("error",current.Classification!.Status);
    }
    [Theory]
    [InlineData("input-k")]
    [InlineData("missing-source")]
    [InlineData("duplicate-source")]
    [InlineData("wrong-result")]
    [InlineData("version")]
    public async Task InvalidProjectionCannotWrite(string variant)
    {
        var f=await Setup();await using var lease=f.Lease;var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var projection=new ReviewResultProjection(1,Model(),[],[source]);
        projection=variant switch
        {
            "input-k"=>projection with{Model=Model() with{Codes=["K"]}},"missing-source"=>projection with{Sources=[]},
            "duplicate-source"=>projection with{Sources=[source,source]},"wrong-result"=>projection with{Sources=[source with{Attempt=source.Attempt with{Job=source.Attempt.Job with{ResultId=long.MaxValue}}}]},
            _=>projection with{SchemaVersion=2}
        };
        await Error("ResultProjectionInvalid",()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion));
        Assert.Equal(f.Run.Results[0].RowVersion,(await f.Results.GetAsync(f.Run.Results[0].ResultId))!.RowVersion);
    }
    [Fact]
    public async Task SingleWithMultipleFinalCodesRequiresReviewWithoutRemarkJobs()
    {
        var f=await Setup(new string('文',36),"single");await using var lease=f.Lease;
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var result=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model(),[],[source]),f.Run.Results[0].RowVersion);
        Assert.True(result.NeedsReview);Assert.Equal("error",result.RemarkAggregate!.Status);Assert.Empty(result.RemarkAggregate.Items);
    }
    [Fact]
    public async Task LostLeaseCannotProjectAndOtherRunCannotReadResult()
    {
        var f=await Setup();var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        await f.Lease.DisposeAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>f.Results.GetAsync(f.Run.Results[0].ResultId));
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model(),[],[source]),f.Run.Results[0].RowVersion));
        var other=await Setup();await using var lease=other.Lease;Assert.Null(await other.Results.GetAsync(f.Run.Results[0].ResultId));
    }
    [Fact]
    public async Task ConcurrentDifferentSnapshotsWithSameVersionHaveOneWinner()
    {
        var f=await Setup();await using var lease=f.Lease;
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.InvalidResponse,f.Run.Results[0].RowVersion);
        async Task<ReviewResultState?> Project(string note)
        {
            try{return await f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model("error") with{Note=note},[],[source]),f.Run.Results[0].RowVersion);}
            catch(ReviewAttemptConflictException ex){Assert.Equal("ExpertiseReview.ResultVersionConflict",ex.Message);return null;}
        }
        var results=await Task.WhenAll(Project("解析錯誤一"),Project("解析錯誤二"));
        var winner=Assert.Single(results,x=>x is not null)!;
        Assert.Equal(winner.RowVersion,(await f.Results.GetAsync(winner.ResultId))!.RowVersion);
    }
    [Fact]
    public async Task MultiOptionRemarksPreserveSuccessAndAggregateRefusal()
    {
        var text=new string('文',36);var f=await Setup(text);await using var lease=f.Lease;
        var decision=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var p=new ReviewResultProjection(1,Model(),[],[decision]);var state=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,p,f.Run.Results[0].RowVersion);
        var d=await Finish(f,ReviewStage.Remarks,"D",ReviewAttemptStatus.Succeeded,state.RowVersion);
        var remark=ExpertiseRemarkRules.Validate("D"," 舊原文 ",text,"有引用",true,false,[new("current_expertise","文")]);
        p=p with{Remarks=[new("D",remark)],Sources=[decision,d]};state=await f.Results.ProjectAsync(state.ResultId,p,state.RowVersion);
        Assert.Equal("pending",state.RemarkAggregate!.Status);
        var k=await Finish(f,ReviewStage.Remarks,"K",ReviewAttemptStatus.Refused,state.RowVersion);
        p=p with{Remarks=[new("D",remark),new("K",new("refusal","拒答",null,true,[]))],Sources=[decision,d,k]};
        state=await f.Results.ProjectAsync(state.ResultId,p,state.RowVersion);
        Assert.Equal("refusal",state.RemarkAggregate!.Status);Assert.Equal(new[]{"D","K"},state.RemarkAggregate.Items.Select(x=>x.Code));
        Assert.True(state.NeedsReview);Assert.Equal(ReviewPreparation.CanonicalJson(remark),ReviewPreparation.CanonicalJson(state.RemarkAggregate.Items[0].Result));
    }
    [Theory]
    [InlineData("quote")]
    [InlineData("capacity")]
    [InlineData("nonbmp-capacity")]
    [InlineData("76-text")]
    [InlineData("emoji")]
    [InlineData("old-200-text")]
    [InlineData("supported")]
    public async Task InvalidRemarkCannotBecomeSuccessfulProjection(string variant)
    {
        var f=await Setup();await using var lease=f.Lease;
        var decision=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var p=new ReviewResultProjection(1,Model(),[],[decision]);var state=await f.Results.ProjectAsync(f.Run.Results[0].ResultId,p,f.Run.Results[0].RowVersion);
        var source=await Finish(f,ReviewStage.Remarks,"D",ReviewAttemptStatus.Succeeded,state.RowVersion);
        var remark=new RemarkResult("ok","有引用",true,false,[new("current_expertise","短文")]);
        remark=variant switch{"quote"=>remark with{Evidence=[new("current_expertise","不存在")]},"76-text"=>remark with{Note=new string('文',76)},"emoji"=>remark with{Note="需確認😀"},"old-200-text"=>remark with{Note=new string('文',200)},"capacity"=>remark with{Note=new string('文',201)},"nonbmp-capacity"=>remark with{Note=string.Concat(Enumerable.Repeat("😀",201))},_=>remark with{CategorySupported=false}};
        await Error("ResultProjectionInvalid",()=>f.Results.ProjectAsync(state.ResultId,p with{Remarks=[new("D",remark)],Sources=[decision,source]},state.RowVersion));
        Assert.Equal(state.RowVersion,(await f.Results.GetAsync(state.ResultId))!.RowVersion);
    }
    [Fact]
    public async Task ResponseHashAndStoredAttemptReferenceMustMatch()
    {
        var f=await Setup();await using var lease=f.Lease;
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var receipt=await Artifacts.ReadJsonAsync<ReviewResponseReceipt>(source.ResponseArtifact);
        var replacement=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",receipt with{Body=[1]});
        await Error("ResultResponseMismatch",()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model(),[],[source with{ResponseArtifact=replacement}]),f.Run.Results[0].RowVersion));
        await File.WriteAllTextAsync(Path.Combine(root,source.ResponseArtifact.Path),"{}");
        await Assert.ThrowsAsync<InvalidDataException>(()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,new(1,Model(),[],[source]),f.Run.Results[0].RowVersion));
        Assert.Equal(f.Run.Results[0].RowVersion,(await f.Results.GetAsync(f.Run.Results[0].ResultId))!.RowVersion);
    }
    [Theory]
    [InlineData("text")]
    [InlineData("hash")]
    [InlineData("local-check")]
    [InlineData("settings")]
    [InlineData("rules")]
    public async Task CorruptFrozenInputIsRejectedWithoutRepair(string variant)
    {
        var f=await Setup();await using var lease=f.Lease;
        var sql=variant switch{"text"=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET CURRENT_TEXT=N'改動' WHERE RUN_ID=@run",
            "hash"=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET INPUT_HASH=REPLICATE('a',64) WHERE RUN_ID=@run",
            "settings"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET SETTINGS_JSON=JSON_MODIFY(SETTINGS_JSON,'$.remarks.method','single') WHERE RUN_ID=@run",
            "rules"=>"UPDATE dbo.QC_EXPERTISE_AI_RUN SET RULES_SNAPSHOT=JSON_MODIFY(RULES_SNAPSHOT,'$.context','changed') WHERE RUN_ID=@run",
            _=>"UPDATE dbo.QC_EXPERTISE_AI_RESULT SET LOCAL_CHECK_JSON=JSON_MODIFY(LOCAL_CHECK_JSON,'$.lengthCheck.reportingLength',999) WHERE RUN_ID=@run"};
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=f.Run.RunId;await q.ExecuteNonQueryAsync();
        await Error("ResultStoredStateInvalid",()=>f.Results.GetAsync(f.Run.Results[0].ResultId));
    }

    [Fact]
    public async Task FailedResultUpdateRollsBackAndNewOwnerReplaysSavedEvidence()
    {
        var f=await Setup();await using var lease=f.Lease;
        var source=await Finish(f,ReviewStage.Decision,"",ReviewAttemptStatus.Succeeded,f.Run.Results[0].RowVersion);
        var projection=new ReviewResultProjection(1,Model(),[],[source]);
        await using var c=new SqlConnection(f.Cs);await c.OpenAsync();
        var id=f.Run.Results[0].ResultId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        await using(var create=new SqlCommand("CREATE TRIGGER dbo.AiProjectionFailure ON dbo.QC_EXPERTISE_AI_RESULT AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE RESULT_ID="+id+") THROW 51099,'InjectedProjectionFailure',1; END",c))await create.ExecuteNonQueryAsync();
        try{await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>f.Results.ProjectAsync(f.Run.Results[0].ResultId,projection,f.Run.Results[0].RowVersion));}
        finally{await using var drop=new SqlCommand("DROP TRIGGER dbo.AiProjectionFailure",c);await drop.ExecuteNonQueryAsync();}
        await using var next=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId);
        var store=new SqlReviewResultStore(next,Artifacts);var unchanged=await store.GetAsync(f.Run.Results[0].ResultId);
        Assert.Null(unchanged!.Classification);Assert.Equal(f.Run.Results[0].RowVersion,unchanged.RowVersion);
        Assert.Equal("ok",(await store.ProjectAsync(unchanged.ResultId,projection,unchanged.RowVersion)).Classification!.Status);
    }

}
