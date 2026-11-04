using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonEvidenceReaderTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"legacy-evidence-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonEvidenceReaderTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Store=>new(root);
    private LegacyPythonEvidenceReader Reader=>new(root);
    private static JsonNode Fixture(string name)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-"+name+".json")))!;
    private Task<ReviewArtifactRef> Json(string path,JsonNode value)=>Store.WriteAsync(path,Encoding.UTF8.GetBytes(value.ToJsonString()));
    private async Task<LegacyPythonManifest> Package(int scenario=0)
    {
        var source=Fixture("source")["variants"]![0]!;var ds=Fixture("decisions")["cases"]!;var rs=Fixture("remarks")["cases"]!;
        var journal=Fixture("journal")["scenarios"]![scenario]!;var artifacts=new Dictionary<string,List<ReviewArtifactRef>>{{"case_00001",[]},{"case_00002",[]}};
        foreach(var i in new[]{0,3})
        {
            var d=ds[i]!;var id=d["case_id"]!.GetValue<string>();
            artifacts[id].Add(await Json("openai/"+id+".request.json",d["request"]!));artifacts[id].Add(await Json("openai/"+id+".response.json",d["response"]!));
        }
        foreach(var i in new[]{2,4,5})
        {
            var r=rs[i]!;var id=r["result"]!["case_id"]!.GetValue<string>();var job=r["result"]!["job_id"]!.GetValue<string>();
            artifacts[id].Add(await Json("openai/remarks/per-option/"+job+".request.json",r["request"]!));artifacts[id].Add(await Json("openai/remarks/per-option/"+job+".response.json",r["response"]!));
        }
        var prepared=await Json("prepared.json",source["prepared"]!);var run=await Json("openai/run.json",source["run"]!);
        var decisions=await Json("openai/results.json",new JsonArray(ds[0]!["result"]!.DeepClone(),ds[3]!["result"]!.DeepClone()));
        var remarks=await Json("openai/remarks/per-option/results.json",journal["remarks"]!);
        ReviewArtifactRef? jr=null;if(journal["journal"] is JsonNode j)jr=await Store.WriteAsync("openai/remarks/per-option/results.jsonl",Encoding.UTF8.GetBytes(j.GetValue<string>()));
        return new(1,"096546cfc6bd17f29f9f9f1825c03f3f88916daf",prepared,run,decisions,remarks,jr,
            artifacts.Select(x=>new LegacyPythonManifestCase(x.Key,x.Value)).ToArray());
    }
    private async Task<ReviewArtifactRef> Save(LegacyPythonManifest manifest)=>await Store.WriteJsonAsync("manifest-"+Guid.NewGuid().ToString("N")+".json",manifest);
    private async Task<LegacyPythonEvidenceReport> Read(LegacyPythonManifest manifest)
    {var reference=await Save(manifest);return await Reader.ReadAsync(reference.Path,reference.Sha256);}
    private async Task<ReviewArtifactRef> Replace(ReviewArtifactRef reference,JsonNode value)
    {await File.WriteAllTextAsync(Path.Combine(root,reference.Path),value.ToJsonString());return (await Store.FindAsync(reference.Path))!;}
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)]
    public async Task WholePackageMatchesFrozenJournalAndAggregateSemantics(int scenario)
    {
        var manifest=await Package(scenario);var pinned=await Save(manifest);var before=Directory.GetFiles(root,"*",SearchOption.AllDirectories).ToDictionary(x=>x,x=>File.ReadAllBytes(x));
        var report=await Reader.ReadAsync(pinned.Path,pinned.Sha256);var expected=Fixture("journal")["scenarios"]![scenario]!;
        Assert.Equal(2,report.VerifiedCases);Assert.Equal(0,report.Exceptions);Assert.Equal(2,report.CompletedCases);Assert.Equal(2,report.DecisionRecords);Assert.Equal(3,report.RemarkRecords);
        Assert.Equal(report.Total,report.VerifiedCases+report.Exceptions);
        foreach(var row in report.Cases)
        {
            Assert.Null(row.Error);var native=expected["expected"]!.AsArray().Single(x=>x!["case_id"]!.GetValue<string>()==row.CaseId)!;var actual=row.Aggregate!;
            Assert.Equal(native["status"]!.GetValue<string>(),actual.Status);Assert.Equal(native["note"]!.GetValue<string>(),actual.Note);
            Assert.Equal(native["needs_review"]!.GetValue<bool>(),actual.NeedsReview);Assert.Equal(native["category_supported"]!.GetValue<bool>(),actual.CategorySupported);
            Assert.Equal(native["executor"]!.GetValue<string>(),actual.Executor);Assert.Equal(native["response_id"]!.GetValue<string>(),actual.ResponseId);
            Assert.Equal(native["elapsed_seconds"]!.GetValue<double>(),actual.ElapsedSeconds);Assert.Equal(native["timestamp"]!.GetValue<string>(),actual.Timestamp);
            Assert.Equal(native["evidence"]!.AsArray().Select(x=>x!["code"]!.GetValue<string>()),actual.Evidence.Select(x=>x.Code));
        }
        Assert.Equal(expected["skipped"]!.AsArray().Select(x=>x!["line"]!.GetValue<int>()),report.SkippedJournalLines.Select(x=>x.Line));
        Assert.Equal(expected["skipped"]!.AsArray().Select(x=>x!["sha256"]!.GetValue<string>()),report.SkippedJournalLines.Select(x=>x.Sha256));
        Assert.Equal(report.EvidenceHash,(await Reader.ReadAsync(pinned.Path)).EvidenceHash);
        foreach(var file in before)Assert.Equal(file.Value,File.ReadAllBytes(file.Key));Assert.Equal(before.Count,Directory.GetFiles(root,"*",SearchOption.AllDirectories).Length);
    }
    [Theory]
    [InlineData("duplicate-decision")][InlineData("duplicate-remark")][InlineData("missing-decision")]
    public async Task ResultInventoryProblemsAreCountedWithoutDroppingOtherCases(string variant)
    {
        var m=await Package();
        if(variant=="duplicate-decision")
        {var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Decisions.Path)))!.AsArray();a.Add(a[0]!.DeepClone());m=m with{Decisions=await Replace(m.Decisions,a)};}
        else if(variant=="duplicate-remark")
        {var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Remarks!.Path)))!.AsArray();a.Add(a[0]!.DeepClone());m=m with{Remarks=await Replace(m.Remarks,a)};}
        else
        {var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Decisions.Path)))!.AsArray();a.RemoveAt(0);m=m with{Decisions=await Replace(m.Decisions,a)};}
        var r=await Read(m);Assert.Equal(1,r.VerifiedCases);Assert.Equal(1,r.Exceptions);Assert.NotNull(r.Cases[0].Error);Assert.Null(r.Cases[1].Error);
    }
    [Fact]
    public async Task MissingUnexecutedRemarkRemainsPendingWithoutInventingEvidence()
    {
        var m=await Package();var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Remarks!.Path)))!.AsArray();a.RemoveAt(2);
        m=m with{Remarks=await Replace(m.Remarks,a),Cases=m.Cases.Select(c=>c with{Artifacts=c.Artifacts.Where(x=>!x.Path.Contains("__K.",StringComparison.Ordinal)).ToArray()}).ToArray()};
        var r=await Read(m);Assert.Equal(2,r.VerifiedCases);Assert.Equal(1,r.CompletedCases);Assert.Equal(2,r.RemarkRecords);
        Assert.Equal("pending",r.Cases[1].Aggregate!.Status);Assert.Single(r.Cases[1].Remarks);Assert.Single(r.Cases[1].NativeRemarks);
    }
    [Fact]
    public async Task DecisionsOnlyDoesNotGuessRemarkSettingsOrReadUndeclaredFiles()
    {
        var m=await Package();m=m with{Remarks=null,RemarkJournal=null,Cases=m.Cases.Select(c=>c with{Artifacts=c.Artifacts.Where(x=>!x.Path.Contains("/remarks/",StringComparison.Ordinal)).ToArray()}).ToArray()};
        var r=await Read(m);Assert.Equal(2,r.VerifiedCases);Assert.Equal(0,r.CompletedCases);Assert.Null(r.RemarkSettings);Assert.Equal(0,r.RemarkRecords);
    }
    [Theory]
    [InlineData("missing")][InlineData("hash")][InlineData("undeclared")]
    public async Task ArtifactFailureOnlyExcludesItsCase(string variant)
    {
        var m=await Package();var artifact=m.Cases[0].Artifacts[0];
        if(variant=="missing")File.Delete(Path.Combine(root,artifact.Path));
        else if(variant=="hash")await File.WriteAllTextAsync(Path.Combine(root,artifact.Path),"{}");
        else m=m with{Cases=[m.Cases[0] with{Artifacts=m.Cases[0].Artifacts.Skip(1).ToArray()},m.Cases[1]]};
        var r=await Read(m);Assert.Equal(1,r.VerifiedCases);Assert.Equal(1,r.Exceptions);Assert.NotNull(r.Cases[0].Error);Assert.Null(r.Cases[1].Error);
    }
    [Fact]
    public async Task SharedFailurePreservesManifestTotalAsExceptions()
    {
        var m=await Package();File.Delete(Path.Combine(root,m.Decisions.Path));var r=await Read(m);
        Assert.Equal(2,r.Total);Assert.Equal(0,r.VerifiedCases);Assert.Equal(2,r.Exceptions);Assert.All(r.Cases,c=>Assert.NotNull(c.Error));
    }
    [Theory]
    [InlineData("foreign-case")][InlineData("malformed-record")][InlineData("mixed-method")]
    public async Task UnassignableOrMixedInventoryNeverSilentlyDisappears(string variant)
    {
        var m=await Package();var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Remarks!.Path)))!.AsArray();
        if(variant=="foreign-case")a[0]!["case_id"]="case_99999";else if(variant=="malformed-record")a[0]=null;else a[0]!["method"]="single";
        m=m with{Remarks=await Replace(m.Remarks,a)};var r=await Read(m);Assert.Equal(2,r.Exceptions);Assert.Equal(0,r.VerifiedCases);
    }
    [Fact]
    public async Task WrongJobIsNotIgnoredAsAnUnrelatedRow()
    {
        var m=await Package();var a=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(root,m.Remarks!.Path)))!.AsArray();a[0]!["job_id"]="case_99999__A";
        m=m with{Remarks=await Replace(m.Remarks,a)};var r=await Read(m);Assert.Equal(1,r.Exceptions);Assert.NotNull(r.Cases[0].Error);
    }
    [Fact]
    public async Task ChangedArtifactInvalidatesEvidenceHash()
    {
        var m=await Package();var pinned=await Save(m);var before=await Reader.ReadAsync(pinned.Path);
        await File.WriteAllTextAsync(Path.Combine(root,m.Cases[0].Artifacts[0].Path),"{}");var after=await Reader.ReadAsync(pinned.Path);
        Assert.NotEqual(before.EvidenceHash,after.EvidenceHash);Assert.Equal(1,after.Exceptions);
    }
    [Fact]
    public async Task MisassignedArtifactCannotBeBorrowedFromAnotherCase()
    {
        var m=await Package();var moved=m.Cases[0].Artifacts[0];m=m with{Cases=[m.Cases[0] with{Artifacts=m.Cases[0].Artifacts.Skip(1).ToArray()},m.Cases[1] with{Artifacts=m.Cases[1].Artifacts.Append(moved).ToArray()}]};
        var r=await Read(m);Assert.Equal(2,r.Exceptions);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task DeclaredLengthCheckMustMatchVerifiedDecision(bool corrupt)
    {
        var m=await Package();var length=Fixture("decisions")["cases"]![0]!["result"]!["length_check"]!.DeepClone();
        if(corrupt)length["limit"]=99;
        var file=await Json("openai/case_00001.length-check.json",length);
        m=m with{Cases=[m.Cases[0] with{Artifacts=m.Cases[0].Artifacts.Append(file).ToArray()},m.Cases[1]]};
        var r=await Read(m);Assert.Equal(corrupt?1:2,r.VerifiedCases);
    }
    [Fact]
    public async Task SinglePreservesUnprefixedHistoricalNoteAndRejectsMultiCodeCase()
    {
        var m=await Package();var remark=Fixture("remarks")["cases"]![0]!;
        // The second case has multiple codes, which single cannot aggregate.
        var request=await Json("single/case_00001.request.json",remark["request"]!);
        var response=await Json("single/case_00001.response.json",remark["response"]!);
        var results=await Json("single/results.json",new JsonArray(remark["result"]!.DeepClone()));
        m=m with{Remarks=results,Cases=m.Cases.Select(c=>c with{Artifacts=c.Artifacts.Where(a=>!a.Path.Contains("/remarks/",StringComparison.Ordinal))
            .Concat(c.CaseId=="case_00001"?new[]{request,response}:Array.Empty<ReviewArtifactRef>()).ToArray()}).ToArray()};
        var r=await Read(m);var c=r.Cases[0];Assert.Null(c.Error);
        Assert.Equal(remark["result"]!["note"]!.GetValue<string>(),c.Aggregate!.Note);
        Assert.Equal(1,r.CompletedCases);Assert.Equal(1,r.RemarkRecords);
    }
    [Theory]
    [InlineData("null")][InlineData("{}")][InlineData("{\"case_id\":\"case_99999\",\"job_id\":\"case_99999__A\"}")]
    public async Task ParseableButUnassignableJournalIsNotSkipped(string line)
    {
        var m=await Package();var journal=await Store.WriteAsync("openai/remarks/per-option/results.jsonl",Encoding.UTF8.GetBytes(line));
        var r=await Read(m with{RemarkJournal=journal});Assert.Equal(2,r.Exceptions);Assert.Empty(r.SkippedJournalLines);
    }
    [Fact]
    public async Task CancellationDoesNotReturnPartialApproval()
    {
        var m=await Package();var pinned=await Save(m);using var cancel=new CancellationTokenSource();cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Reader.ReadAsync(pinned.Path,pinned.Sha256,cancel.Token));
    }
}
