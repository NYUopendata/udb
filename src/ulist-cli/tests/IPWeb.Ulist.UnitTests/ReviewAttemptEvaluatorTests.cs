using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewAttemptEvaluatorTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"ulist-evaluate-"+Guid.NewGuid().ToString("N"));
    public ReviewAttemptEvaluatorTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Artifacts=>new(root);
    private sealed record Fixture(StoredReviewRun Run,StoredReviewAttemptStart Started,ReviewRequestReceipt Request,ReviewResponseReceipt Response);
    private async Task<Fixture> Setup(string method="choice",bool remarks=false)
    {
        var row=new ReviewCase(1,"batch","HEDB","SYS_B_TEACHER",115,"first","p115","u","teacher",null,null,null,"舊研究","研究", "Y","N");
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch"],1),[row],
            new(1,new(method,"decision",method=="predicate"?.8:null),new("per-option","remarks"),new()),
            new(1,"準則",new Dictionary<string,string>{{"A","無誤"}},new Dictionary<string,string>{{"A","無誤"},{"REVIEW","待確認"}}));
        var run=new StoredReviewRun(Guid.NewGuid(),"Prepared",snapshot,[new(10,1,"pending","pending",new byte[8])]);
        var key=new ReviewAttemptKey(new(10,remarks?ReviewStage.Remarks:ReviewStage.Decision,remarks?"A":""),1);
        var body=remarks?ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,Selected,"A"):ReviewRequestBuilder.Decision(snapshot,snapshot.Cases[0].CaseId);
        var request=new ReviewRequestReceipt(1,run.RunId,Guid.NewGuid(),key,snapshot.Cases[0].InputHash,"test",body);
        var reference=await Artifacts.WriteJsonAsync("request",request);
        var hash=Convert.ToHexStringLower(SHA256.HashData(body));
        var started=new StoredReviewAttemptStart(1,key,"Started",hash,reference,DateTimeOffset.UtcNow);
        var response=new ReviewResponseReceipt(1,run.RunId,key,hash,[],new(ReviewHttpOutcome.Received,12,200,CompletedAt:DateTimeOffset.UtcNow));
        return new(run,started,request,response);
    }
    private static Classification Selected=>new("ok",["A"],new Dictionary<string,double>(),null,null,"");
    private static ReviewResultState State=>new(10,new(1,Selected,[],[]),Selected,null,false,new byte[8]);
    private async Task<ReviewEvaluatedAttempt> Evaluate(Fixture f,string body,ReviewResultState? state=null)
    {
        var reference=await Artifacts.WriteJsonAsync(Guid.NewGuid()+"/response",f.Response with{Body=Encoding.UTF8.GetBytes(body)});
        return await new ReviewAttemptEvaluator(Artifacts).EvaluateAsync(f.Run,f.Started,reference,state);
    }
    [Theory]
    [InlineData("choice")]
    [InlineData("predicate")]
    public async Task FrozenRequestSelectsParserAndReturnsOriginalModel(string method)
    {
        var f=await Setup(method);var id=f.Run.Snapshot.Cases[0].CaseId;
        var answers=method=="choice"?new object[]{new{name=id,type="choice",choice="A",confidence=.9,probabilities=new[]{new{value="A",probability=.9},new{value="REVIEW",probability=.1}}}}:
            [new{name=id+"__A",type="predicate",probability=.9},new{name=id+"__REVIEW",type="predicate",probability=.1}];
        var result=await Evaluate(f,JsonSerializer.Serialize(new{answers}));
        Assert.Equal(ReviewAttemptStatus.Succeeded,result.Completion.Status);Assert.Equal(new[]{"A"},result.Model!.Codes);
        Assert.Null(result.Model.LengthCheck);Assert.Null(result.Remark);Assert.Null(result.Completion.EstimatedCost);
        Assert.Equal(12,result.Completion.ElapsedMs);Assert.NotNull(result.Completion.ResponseArtifact);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RefusalIsTerminalAndNotSuccess(bool remarks)
    {
        var f=await Setup(remarks:remarks);var id=f.Run.Snapshot.Cases[0].CaseId;
        var body=remarks?"{\"status\":\"completed\",\"output\":[{\"type\":\"message\",\"status\":\"completed\",\"content\":[{\"type\":\"refusal\"}]}]}":JsonSerializer.Serialize(new{answers=new[]{new{name=id,type="refusal"}}});
        var result=await Evaluate(f,body,remarks?State:null);
        Assert.Equal(ReviewAttemptStatus.Refused,result.Completion.Status);Assert.Null(result.Assessment.RetryNotBefore);
        Assert.Equal("refusal",remarks?result.Remark!.Status:result.Model!.Status);
    }
    [Theory]
    [InlineData("run")]
    [InlineData("attempt")]
    [InlineData("hash")]
    [InlineData("schema")]
    [InlineData("input")]
    [InlineData("body")]
    [InlineData("result")]
    public async Task MismatchedEvidenceCannotProduceCompletion(string variant)
    {
        var f=await Setup();
        if(variant is "input" or "body")
        {
            var r=variant=="input"?f.Request with{InputHash=new string('a',64)}:f.Request with{Body=Encoding.UTF8.GetBytes("{}")};
            var reference=await Artifacts.WriteJsonAsync("changed-request",r);
            var hash=Convert.ToHexStringLower(SHA256.HashData(r.Body));
            f=f with{Started=f.Started with{RequestArtifact=reference,RequestHash=hash},Response=f.Response with{RequestHash=hash}};
        }
        else if(variant=="result")f=f with{Run=f.Run with{Results=[]}};
        else f=f with{Response=variant switch{"run"=>f.Response with{RunId=Guid.NewGuid()},"attempt"=>f.Response with{Attempt=f.Response.Attempt with{Number=2}},"schema"=>f.Response with{SchemaVersion=2},_=>f.Response with{RequestHash=new string('b',64)}}};
        Assert.Equal("ExpertiseReview.AttemptEvidenceMismatch",(await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Evaluate(f,"{}"))).Message);
    }
    [Fact]
    public async Task InvalidAnswerKeepsUsageButNoSemanticResult()
    {
        var f=await Setup();var result=await Evaluate(f,"{\"usage\":{\"input_tokens\":1}}");
        Assert.Equal(ReviewAttemptStatus.InvalidResponse,result.Completion.Status);Assert.Equal("InvalidModelResponse",result.Completion.ErrorCode);
        Assert.NotNull(result.Completion.UsageJson);Assert.Null(result.Model);Assert.Null(result.Remark);
    }
    [Theory]
    [InlineData(429,ReviewAttemptStatus.RetryableFailure)]
    [InlineData(401,ReviewAttemptStatus.FatalFailure)]
    public async Task HttpFailureDoesNotParseSuccessfulLookingAnswer(int code,ReviewAttemptStatus expected)
    {
        var f=await Setup();f=f with{Response=f.Response with{Http=f.Response.Http! with{HttpStatus=code,RetryAfter="120"}}};
        var body=JsonSerializer.Serialize(new{answers=new[]{new{name=f.Run.Snapshot.Cases[0].CaseId,type="choice",choice="A",confidence=.9,probabilities=new[]{new{value="A",probability=.9},new{value="REVIEW",probability=.1}}}}});
        var result=await Evaluate(f,body);Assert.Equal(expected,result.Completion.Status);Assert.Null(result.Model);
        Assert.Equal(code==401,result.Assessment.StopDispatch);
    }
    [Fact]
    public async Task RemarkRequiresSameStoredResultAndValidQuote()
    {
        var f=await Setup(remarks:true);
        Assert.Equal("ExpertiseReview.AttemptEvidenceMismatch",(await Assert.ThrowsAsync<ReviewAttemptConflictException>(()=>Evaluate(f,"{}",State with{ResultId=11}))).Message);
        var text=JsonSerializer.Serialize(new{remark="研究內容明確",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote="研究"}}});
        var body=JsonSerializer.Serialize(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}});
        var result=await Evaluate(f,body,State);Assert.Equal(ReviewAttemptStatus.Succeeded,result.Completion.Status);Assert.Equal("研究內容明確",result.Remark!.Note);
        text=JsonSerializer.Serialize(new{remark="待確認",category_supported=true,needs_review=false,evidence=new[]{new{field="current_expertise",quote="不存在"}}});
        var bad=JsonSerializer.Serialize(new{status="completed",output=new[]{new{type="message",status="completed",content=new[]{new{type="output_text",text}}}}});
        Assert.Equal(ReviewAttemptStatus.InvalidResponse,(await Evaluate(f,bad,State)).Completion.Status);
    }
    [Fact]
    public async Task TamperedArtifactFailsBeforeInterpretation()
    {
        var f=await Setup();await File.WriteAllTextAsync(Path.Combine(root,"request"),"{}");
        await Assert.ThrowsAsync<InvalidDataException>(()=>Evaluate(f,"{}"));
    }
}
