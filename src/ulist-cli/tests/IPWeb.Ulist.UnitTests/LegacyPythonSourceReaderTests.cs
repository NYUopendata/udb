using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonSourceReaderTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"python-source-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonSourceReaderTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private static JsonObject Fixture(int index)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-source.json")))!["variants"]![index]!.AsObject();
    private async Task<LegacyPythonManifest> Package(JsonNode fixture)
    {
        var store=new ReviewArtifactStore(root);var prepared=await store.WriteAsync("prepared.json",Encoding.UTF8.GetBytes(fixture["prepared"]!.ToJsonString()));
        var run=await store.WriteAsync("run.json",Encoding.UTF8.GetBytes(fixture["run"]!.ToJsonString()));
        var decisions=await store.WriteAsync("results.json",Encoding.UTF8.GetBytes("[]"));
        return new(1,"096546cfc6bd17f29f9f9f1825c03f3f88916daf",prepared,run,decisions,null,null,
            fixture["prepared"]!["samples"]!.AsArray().Select(x=>new LegacyPythonManifestCase(x!["case_id"]!.GetValue<string>(),[])).ToArray());
    }
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public void CanonicalBytesMatchIndependentPythonOracle(int index)
    {
        using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-source.json")));
        var item=doc.RootElement.GetProperty("canonical")[index];var canonical=LegacyPythonJson.Canonical(item.GetProperty("value"));
        Assert.Equal(item.GetProperty("text").GetString(),canonical);
        Assert.Equal(item.GetProperty("sha256").GetString(),ReviewPreparation.Hash(canonical));
    }
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public async Task NativePreparedAndRunVerifyWithoutChangingSource(int index)
    {
        var f=Fixture(index);var manifest=await Package(f);var snapshot=await new LegacyPythonSourceReader(root).ReadAsync(manifest);
        Assert.Equal(f["rules_hash"]!.GetValue<string>(),snapshot.RulesHash);Assert.Equal(2,snapshot.Cases.Count);
        Assert.All(snapshot.Cases,c=>Assert.Null(c.Error));Assert.Equal("qc1",snapshot.Cases[0].Mapping!.QcKey);
        Assert.Equal("舊專長\\\"\t\n𠀀",snapshot.Cases[0].Mapping!.PreviousText);
        Assert.Equal(f["run"]!["method"]!.GetValue<string>(),snapshot.Decision.Method);
        Assert.Equal("gpt-6-luna",snapshot.Decision.Model);
        if(index==3){Assert.Null(snapshot.Cases[0].Mapping!.BatchId);Assert.Null(snapshot.Cases[0].Mapping!.DataSource);Assert.Equal("period115",snapshot.Cases[0].Mapping!.PeriodKey);}
        else Assert.Equal("SYS_B_TEACHER_WRONG",snapshot.Cases[1].Mapping!.DataSource);
        Assert.Equal(manifest.Prepared.Sha256,(await new ReviewArtifactStore(root).FindAsync(manifest.Prepared.Path))!.Sha256);
        Assert.Equal(f["prepared"]!.ToJsonString(),JsonNode.Parse(snapshot.Prepared.GetRawText())!.ToJsonString());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SignedBatchWithHistoricalSourceLabelPreservesEvidenceAndRejectsTampering(bool tamper)
    {
        var fixture=Fixture(0);
        fixture["prepared"]!["source"]="ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE";
        // Independently calculated by Python json.dumps(sort_keys=True, ensure_ascii=False).
        fixture["run"]!["signature"]="9f98e36819845cb0c82b61bdf23caf9dcd94bf008ddfad8739e53c32ea4b41a7";
        if(tamper)fixture["prepared"]!["samples"]![0]!["batch_id"]="different-batch";
        var manifest=await Package(fixture);
        if(tamper)
        {
            await Assert.ThrowsAsync<InvalidDataException>(()=>new LegacyPythonSourceReader(root).ReadAsync(manifest));
            return;
        }
        var snapshot=await new LegacyPythonSourceReader(root).ReadAsync(manifest);
        Assert.All(snapshot.Cases,c=>Assert.Null(c.Error));
        Assert.Equal("ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE",snapshot.Prepared.GetProperty("source").GetString());
        Assert.Equal(fixture["prepared"]!["samples"]![0]!["batch_id"]!.GetValue<string>(),snapshot.Cases[0].Mapping!.BatchId);
        Assert.Equal(manifest.Prepared.Sha256,(await new ReviewArtifactStore(root).FindAsync(manifest.Prepared.Path))!.Sha256);
    }

    [Fact]
    public async Task MissingSourceTextIsAPerCaseExceptionAndOriginalNullSurvives()
    {
        var m=await Package(Fixture(4));var snapshot=await new LegacyPythonSourceReader(root).ReadAsync(m);
        Assert.Equal("SourceIncomplete",snapshot.Cases[0].Error);Assert.Null(snapshot.Cases[0].Mapping);
        Assert.Null(snapshot.Cases[1].Error);Assert.NotNull(snapshot.Cases[1].Mapping);
        Assert.Equal(JsonValueKind.Null,snapshot.Prepared.GetProperty("samples")[0].GetProperty("current_text").ValueKind);
    }
    [Fact]
    public async Task LegacyOriginalTextIsPreservedBeyondTwoHundredCharacters()
    {
        var m=await Package(Fixture(5));var snapshot=await new LegacyPythonSourceReader(root).ReadAsync(m);
        Assert.Equal(new string('文',201),snapshot.Cases[0].Mapping!.CurrentText);Assert.Null(snapshot.Cases[0].Error);
    }
    [Theory]
    [InlineData("text")][InlineData("rules")][InlineData("model")][InlineData("signature")][InlineData("source-hash")]
    [InlineData("mode")][InlineData("method-version")][InlineData("method")][InlineData("profile")][InlineData("count")]
    [InlineData("case-id")][InlineData("duplicate-case")][InlineData("threshold")]
    public async Task MismatchedSourceOrRunCannotBeAcceptedEvenWithFreshFileHashes(string variant)
    {
        var f=Fixture(variant=="threshold"?1:0);var p=f["prepared"]!;var r=f["run"]!;
        switch(variant)
        {
            case "text":p["samples"]![0]!["current_text"]="changed";break;
            case "rules":p["standards"]!["A"]="changed";break;
            case "model":r["model"]="other-model";break;
            case "signature":r["signature"]=new string('0',64);break;
            case "source-hash":p["source_hash"]=new string('0',64);break;
            case "mode":r["mode"]="mock";break;
            case "method-version":r["method_version"]=2;break;
            case "method":r["method"]="unknown";break;
            case "profile":p["profile"]="backtest";break;
            case "count":p["pending_count"]=1;break;
            case "case-id":p["samples"]![0]!["case_id"]="other";break;
            case "duplicate-case":p["samples"]![1]!["case_id"]=p["samples"]![0]!["case_id"]!.GetValue<string>();break;
            case "threshold":r["settings"]!["threshold"]=.9;break;
        }
        var manifest=await Package(f);
        await Assert.ThrowsAsync<InvalidDataException>(()=>new LegacyPythonSourceReader(root).ReadAsync(manifest));
    }
    [Fact]
    public async Task ManifestCaseSetMustExactlyEqualPrepared()
    {
        var m=await Package(Fixture(0));m=m with{Cases=[m.Cases[0]]};
        await Assert.ThrowsAsync<InvalidDataException>(()=>new LegacyPythonSourceReader(root).ReadAsync(m));
    }
    [Fact]
    public async Task FileChangedAfterPackageCheckIsNotParsed()
    {
        var m=await Package(Fixture(0));await File.AppendAllTextAsync(Path.Combine(root,m.Prepared.Path)," ");
        await Assert.ThrowsAsync<InvalidDataException>(()=>new LegacyPythonSourceReader(root).ReadAsync(m));
    }
    [Theory]
    [InlineData("{\"x\":1,\"x\":2}")]
    [InlineData("{\"x\":{\"nested\":1,\"nested\":2}}")]
    public void DuplicateJsonMembersCannotAcquireACanonicalHash(string json)
    {
        using var doc=JsonDocument.Parse(json);
        Assert.Throws<InvalidDataException>(()=>LegacyPythonJson.Canonical(doc.RootElement));
    }
}
