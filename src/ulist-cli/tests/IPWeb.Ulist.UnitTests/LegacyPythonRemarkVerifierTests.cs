using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonRemarkVerifierTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"legacy-remark-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonRemarkVerifierTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private static JsonNode FileFixture(string name)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-"+name+".json")))!;
    private static JsonObject Fixture(int index)=>FileFixture("remarks")["cases"]![index]!.AsObject();
    private static JsonElement Element(JsonNode value)=>JsonSerializer.SerializeToElement(value);
    private async Task<(LegacyPythonSourceSnapshot Source,LegacyPythonDecisionCheck Decision,string CaseId)> Setup(JsonObject fixture)
    {
        var d=fixture["inline_decision"]??FileFixture("decisions")["cases"]![fixture["decision_index"]!.GetValue<int>()]!;
        var f=fixture["inline_source"]??FileFixture("source")["variants"]![d["source_index"]!.GetValue<int>()]!;var store=new ReviewArtifactStore(root);
        var p=await store.WriteAsync("prepared.json",Encoding.UTF8.GetBytes(f["prepared"]!.ToJsonString()));var r=await store.WriteAsync("run.json",Encoding.UTF8.GetBytes(f["run"]!.ToJsonString()));
        var cases=f["prepared"]!["samples"]!.AsArray().Select(x=>new LegacyPythonManifestCase(x!["case_id"]!.GetValue<string>(),[])).ToArray();
        var source=await new LegacyPythonSourceReader(root).ReadAsync(new(1,"096546cfc6bd17f29f9f9f1825c03f3f88916daf",p,r,new("unused",new string('0',64)),null,null,cases));
        var id=d["case_id"]!.GetValue<string>();var decision=LegacyPythonDecisionVerifier.Verify(source,id,Element(d["result"]!),Element(d["request"]!),Element(d["response"]!));
        Assert.Equal(LegacyPythonDecisionStatus.Verified,decision.Status);return(source,decision,id);
    }
    private static LegacyPythonRemarkCheck Verify((LegacyPythonSourceSnapshot Source,LegacyPythonDecisionCheck Decision,string CaseId) f,JsonObject r)
        =>LegacyPythonRemarkVerifier.Verify(f.Source,f.CaseId,f.Decision,Element(r["result"]!),Element(r["request"]!),Element(r["response"]!));
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)][InlineData(5)][InlineData(6)][InlineData(7)]
    [InlineData(8)][InlineData(9)][InlineData(10)][InlineData(11)][InlineData(12)][InlineData(13)][InlineData(14)][InlineData(15)][InlineData(16)]
    public async Task NativeRemarkJobSignatureAndResultMatchWithoutTruncation(int index)
    {
        var r=Fixture(index);var f=await Setup(r);var check=Verify(f,r);var result=r["result"]!;
        Assert.Equal(LegacyPythonRemarkStatus.Verified,check.Status);Assert.NotNull(check.Result);
        Assert.Equal(result["status"]!.GetValue<string>(),check.Result!.Status);Assert.Equal(result["note"]!.GetValue<string>(),check.Result.Note);
        Assert.Equal(result["code"]!.GetValue<string>(),check.Code);Assert.Equal(result["needs_review"]!.GetValue<bool>(),check.Result.NeedsReview);
        Assert.Equal("LegacyPython",check.CostSource);Assert.Equal("Incomplete",check.CostStatus);
        if(index==12)Assert.Null(check.Usage);else Assert.Equal(10,check.Usage!.Value.GetProperty("input_tokens").GetInt32());
        if(index==1){Assert.Equal(200,check.Result.Note.EnumerateRunes().Count());Assert.Equal(400,check.Result.Note.Length);}
    }
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public async Task LegacyAcceptanceDoesNotRelaxCurrentGeneratedRemarkRules(int index)
    {
        var r=Fixture(index);var f=await Setup(r);Assert.Equal(LegacyPythonRemarkStatus.Verified,Verify(f,r).Status);
        Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Remark(Encoding.UTF8.GetBytes(r["response"]!.ToJsonString()),Element(r["request"]!)));
    }
    [Theory]
    [InlineData("note")][InlineData("usage")][InlineData("supported")][InlineData("review")][InlineData("evidence")][InlineData("response-id")][InlineData("extra")]
    public async Task ForgedResultIsRejected(string field)
    {
        var r=Fixture(4);var f=await Setup(r);var result=r["result"]!;
        switch(field){case "note":result["note"]="changed";break;case "usage":result["usage"]!["input_tokens"]=99;break;
            case "supported":result["category_supported"]=false;break;case "review":result["needs_review"]=true;break;
            case "evidence":result["evidence"]![0]!["quote"]="changed";break;case "response-id":result["response_id"]="different";break;
            case "extra":result["unchecked"]=true;break;}
        Assert.Equal(LegacyPythonRemarkStatus.ResultMismatch,Verify(f,r).Status);
    }
    [Theory]
    [InlineData("input")][InlineData("schema")][InlineData("instructions")][InlineData("extra")]
    public async Task RequestMustMatchOriginalSourceAndLegacyInstructions(string field)
    {
        var r=Fixture(0);var f=await Setup(r);var request=r["request"]!;
        switch(field){case "input":request["input"]![0]!["content"]="{}";break;case "schema":request["text"]!["format"]!["schema"]!["required"]=new JsonArray("remark");break;
            case "instructions":request["instructions"]="changed";break;case "extra":request["teacher_key"]="private-key";break;}
        Assert.Equal(LegacyPythonRemarkStatus.RequestMismatch,Verify(f,r).Status);
    }
    [Fact]
    public async Task RequestSignatureCannotBeReusedAcrossMethods()
    {
        var r=Fixture(2);var f=await Setup(r);r["result"]!["request_signature"]=ReviewPreparation.Hash(LegacyPythonJson.Canonical(Element(r["request"]!)));
        Assert.Equal(LegacyPythonRemarkStatus.SignatureMismatch,Verify(f,r).Status);
    }
    [Theory]
    [InlineData("job")][InlineData("code")][InlineData("single-multi")]
    public async Task WrongJobDoesNotAttachToAnotherOption(string kind)
    {
        var r=Fixture(4);var f=await Setup(r);
        if(kind=="job")r["result"]!["job_id"]="case_99999__D";
        if(kind=="code")r["result"]!["code"]="A";
        if(kind=="single-multi")r["result"]!["method"]="single";
        Assert.NotEqual(LegacyPythonRemarkStatus.Verified,Verify(f,r).Status);
    }
    [Fact]
    public async Task UnverifiedDecisionCannotAuthorizeRemarkEvidence()
    {
        var r=Fixture(0);var f=await Setup(r);f.Decision=f.Decision with{Status=LegacyPythonDecisionStatus.ResultMismatch};
        Assert.Equal(LegacyPythonRemarkStatus.DecisionUnavailable,Verify(f,r).Status);
    }
    [Fact]
    public async Task MissingResponseRemainsUnknownAndDoesNotFabricateUsage()
    {
        var r=Fixture(0);var f=await Setup(r);var check=LegacyPythonRemarkVerifier.Verify(f.Source,f.CaseId,f.Decision,Element(r["result"]!),Element(r["request"]!),null);
        Assert.Equal(LegacyPythonRemarkStatus.MissingResponse,check.Status);Assert.Null(check.Result);Assert.Null(check.Usage);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ClassificationProofMustBelongToSameCaseAndRun(bool otherRun)
    {
        var r=Fixture(0);var f=await Setup(r);
        f.Decision=otherRun?f.Decision with{RunSignature=new string('0',64)}:f.Decision with{CaseId="case_99999"};
        Assert.Equal(LegacyPythonRemarkStatus.DecisionUnavailable,Verify(f,r).Status);
    }

}
