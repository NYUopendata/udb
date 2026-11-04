using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonDecisionVerifierTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"legacy-decision-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonDecisionVerifierTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private static JsonObject Fixture(int index)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-decisions.json")))!["cases"]![index]!.AsObject();
    private static JsonElement Element(JsonNode value)=>JsonSerializer.SerializeToElement(value);
    private async Task<LegacyPythonSourceSnapshot> Source(JsonObject fixture)
    {
        var sources=JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-source.json")))!;
        var f=sources["variants"]![fixture["source_index"]!.GetValue<int>()]!;var store=new ReviewArtifactStore(root);
        var p=await store.WriteAsync("prepared.json",Encoding.UTF8.GetBytes(f["prepared"]!.ToJsonString()));
        var r=await store.WriteAsync("run.json",Encoding.UTF8.GetBytes(f["run"]!.ToJsonString()));
        var cases=f["prepared"]!["samples"]!.AsArray().Select(x=>new LegacyPythonManifestCase(x!["case_id"]!.GetValue<string>(),[])).ToArray();
        return await new LegacyPythonSourceReader(root).ReadAsync(new(1,"096546cfc6bd17f29f9f9f1825c03f3f88916daf",p,r,new("unused",new string('0',64)),null,null,cases));
    }
    private static LegacyPythonDecisionCheck Verify(LegacyPythonSourceSnapshot s,JsonObject f)
        =>LegacyPythonDecisionVerifier.Verify(s,f["case_id"]!.GetValue<string>(),Element(f["result"]!),Element(f["request"]!),Element(f["response"]!));
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)][InlineData(5)][InlineData(6)]
    [InlineData(7)][InlineData(8)][InlineData(9)][InlineData(10)][InlineData(11)][InlineData(12)]
    public async Task FrozenPythonRequestsAndResultsMatchPerCase(int index)
    {
        var f=Fixture(index);var s=await Source(f);var check=Verify(s,f);
        Assert.Equal(LegacyPythonDecisionStatus.Verified,check.Status);Assert.NotNull(check.Classification);
        Assert.Equal(f["result"]!["status"]!.GetValue<string>(),check.Classification!.Status);
        Assert.Equal(f["expected_codes"]!.AsArray().Select(x=>x!.GetValue<string>()),check.Classification.Codes);
        Assert.Equal(f["result"]!["note"]!.GetValue<string>(),check.Classification.Note);
        Assert.Equal("LegacyPython",check.CostSource);Assert.Equal("Incomplete",check.CostStatus);
        if(index==12)Assert.Null(check.Usage);else Assert.Equal(10,check.Usage!.Value.GetProperty("input_tokens").GetInt32());
    }
    [Theory]
    [InlineData("extra")][InlineData("model")][InlineData("input")][InlineData("case")][InlineData("evidence")][InlineData("choice")]
    public async Task RequestMustMatchFrozenInputsAndOldRedaction(string variant)
    {
        var f=Fixture(0);var s=await Source(f);var r=f["request"]!;
        switch(variant)
        {
            case "extra":r["teacher_key"]="private-teacher";break;
            case "model":r["model"]="another";break;
            case "input":r["input"]="different rules";break;
            case "case":r["questions"]![0]!["name"]="case_99999";break;
            case "evidence":r["questions"]![0]!["instructions"]="different source";break;
            case "choice":r["questions"]![0]!["choices"]![0]!["description"]="different definition";break;
        }
        Assert.Equal(LegacyPythonDecisionStatus.RequestMismatch,Verify(s,f).Status);
    }
    [Theory]
    [InlineData("code")][InlineData("probability")][InlineData("note")][InlineData("usage")][InlineData("response-id")]
    [InlineData("model-result")][InlineData("length")][InlineData("source")][InlineData("extra")]
    public async Task AlteredPythonProjectionCannotBeAccepted(string variant)
    {
        var f=Fixture(3);var s=await Source(f);var r=f["result"]!;
        switch(variant)
        {
            case "code":r["codes"]![0]="A";break;
            case "probability":r["probabilities"]!["D"]=.2;break;
            case "note":r["note"]="forged note";break;
            case "usage":r["usage"]!["input_tokens"]=99;break;
            case "response-id":r["response_id"]="different";break;
            case "model-result":r["model_result"]!["code"]="A";break;
            case "length":r["length_check"]!["reporting_length"]=35;break;
            case "source":r["code_sources"]!["K"]="Decisions";break;
            case "extra":r["unverified_field"]=true;break;
        }
        Assert.Equal(LegacyPythonDecisionStatus.ResultMismatch,Verify(s,f).Status);
    }
    [Theory]
    [InlineData("mode")][InlineData("method")][InlineData("executor")][InlineData("case")][InlineData("elapsed")][InlineData("timestamp")]
    public async Task IncorrectMetadataDoesNotMasqueradeAsNativeResult(string variant)
    {
        var f=Fixture(0);var s=await Source(f);var r=f["result"]!;
        switch(variant){case "mode":r["mode"]="mock";break;case "method":r["method"]="predicate";break;
            case "executor":r["executor"]="MOCK/rules";break;case "case":r["case_id"]="other";break;
            case "elapsed":r["elapsed_seconds"]=-1;break;case "timestamp":r["timestamp"]="invalid";break;}
        Assert.NotEqual(LegacyPythonDecisionStatus.Verified,Verify(s,f).Status);
    }
    [Fact]
    public async Task MissingRawResponseDoesNotInventAttemptOrSuccessfulEvidence()
    {
        var f=Fixture(0);var s=await Source(f);var check=LegacyPythonDecisionVerifier.Verify(s,f["case_id"]!.GetValue<string>(),Element(f["result"]!),Element(f["request"]!),null);
        Assert.Equal(LegacyPythonDecisionStatus.MissingResponse,check.Status);Assert.Null(check.Classification);Assert.Null(check.Usage);
    }
    [Fact]
    public async Task InvalidModelAnswerStillPreservesRawUsage()
    {
        var f=Fixture(6);var s=await Source(f);var check=Verify(s,f);
        Assert.Equal(LegacyPythonDecisionStatus.Verified,check.Status);Assert.Equal("error",check.Classification!.Status);
        Assert.False(Element(f["result"]!).TryGetProperty("usage",out _));Assert.Equal(10,check.Usage!.Value.GetProperty("input_tokens").GetInt32());
    }
    [Fact]
    public async Task UsageComparisonDoesNotRoundAdjacentLargeIntegersTogether()
    {
        var f=Fixture(0);var s=await Source(f);
        f["response"]!["usage"]!["input_tokens"]=9007199254740992L;
        f["result"]!["usage"]!["input_tokens"]=9007199254740992L;
        Assert.Equal(LegacyPythonDecisionStatus.Verified,Verify(s,f).Status);
        f["result"]!["usage"]!["input_tokens"]=9007199254740993L;
        Assert.Equal(LegacyPythonDecisionStatus.ResultMismatch,Verify(s,f).Status);
    }
    [Fact]
    public async Task DuplicateRawUsageDoesNotAcquireVerifiedStatus()
    {
        var f=Fixture(0);var s=await Source(f);
        using var raw=JsonDocument.Parse("{\"usage\":{},\"usage\":{}}");
        var check=LegacyPythonDecisionVerifier.Verify(s,f["case_id"]!.GetValue<string>(),Element(f["result"]!),Element(f["request"]!),raw.RootElement);
        Assert.Equal(LegacyPythonDecisionStatus.InvalidRecord,check.Status);Assert.Null(check.Classification);
    }

}
