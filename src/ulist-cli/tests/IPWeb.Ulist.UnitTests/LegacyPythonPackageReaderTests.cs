using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyPythonPackageReaderTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"legacy-python-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonPackageReaderTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private ReviewArtifactStore Store=>new(root);
    private LegacyPythonPackageReader Reader=>new(root);
    private const string Baseline="096546cfc6bd17f29f9f9f1825c03f3f88916daf";
    private async Task<LegacyPythonManifest> Package()
    {
        var prepared=await Store.WriteAsync("prepared.json",Encoding.UTF8.GetBytes("{\"profile\":\"production\"}"));
        var run=await Store.WriteAsync("openai/run.json",Encoding.UTF8.GetBytes("{\"mode\":\"openai\"}"));
        var decisions=await Store.WriteAsync("openai/results.json",Encoding.UTF8.GetBytes("[]"));
        var first=await Store.WriteAsync("openai/case_00001.response.json",Encoding.UTF8.GetBytes("{\"usage\":null}"));
        var second=await Store.WriteAsync("openai/case_00002.response.json",Encoding.UTF8.GetBytes("{\"note\":\"舊成果完整保存\"}"));
        return new(1,Baseline,prepared,run,decisions,null,null,[new("case_00001",[first]),new("case_00002",[second])]);
    }
    private async Task<ReviewArtifactRef> Manifest(LegacyPythonManifest value,string name="manifest.json")
        =>await Store.WriteJsonAsync(name,value);
    [Fact]
    public async Task EveryDeclaredFileIsVerifiedWithoutChangingOriginalBytes()
    {
        var manifest=await Package();var pinned=await Manifest(manifest);
        var before=Directory.GetFiles(root,"*",SearchOption.AllDirectories).ToDictionary(p=>p,p=>File.ReadAllBytes(p));
        var report=await Reader.ReadAsync(pinned.Path,pinned.Sha256);
        Assert.Equal(2,report.Total);Assert.Equal(2,report.VerifiedCases);Assert.Equal(0,report.Exceptions);
        Assert.Equal(5,report.Files.Count);Assert.All(report.Files,f=>Assert.Equal(LegacyPythonFileStatus.Verified,f.Status));
        Assert.All(report.Cases,c=>Assert.Empty(c.FailedFiles));
        foreach(var file in before)Assert.Equal(file.Value,File.ReadAllBytes(file.Key));
        Assert.Equal(before.Count,Directory.GetFiles(root,"*",SearchOption.AllDirectories).Length);
        Assert.Equal(report.ReportHash,(await Reader.ReadAsync(pinned.Path)).ReportHash);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task MissingOrChangedCaseArtifactOnlyExcludesThatCase(bool changed)
    {
        var manifest=await Package();await Manifest(manifest);var file=manifest.Cases[0].Artifacts[0];
        if(changed)await File.WriteAllTextAsync(Path.Combine(root,file.Path),"different");else File.Delete(Path.Combine(root,file.Path));
        var report=await Reader.ReadAsync("manifest.json");
        Assert.Equal(1,report.VerifiedCases);Assert.Equal(1,report.Exceptions);Assert.Equal(report.Total,report.VerifiedCases+report.Exceptions);
        Assert.Equal(file.Path,Assert.Single(report.Cases[0].FailedFiles));Assert.Empty(report.Cases[1].FailedFiles);
        Assert.Equal(changed?LegacyPythonFileStatus.HashMismatch:LegacyPythonFileStatus.Missing,report.Files.Single(x=>x.Expected.Path==file.Path).Status);
    }
    [Theory]
    [InlineData("prepared")][InlineData("run")][InlineData("decisions")]
    public async Task MissingSharedArtifactMakesEveryCaseAnException(string role)
    {
        var manifest=await Package();await Manifest(manifest);
        var file=role switch{"prepared"=>manifest.Prepared,"run"=>manifest.Run,_=>manifest.Decisions};File.Delete(Path.Combine(root,file.Path));
        var report=await Reader.ReadAsync("manifest.json");Assert.Equal(0,report.VerifiedCases);Assert.Equal(2,report.Exceptions);
        Assert.All(report.Cases,c=>Assert.Equal(file.Path,Assert.Single(c.FailedFiles)));
    }
    [Fact]
    public async Task OptionalRemarksAndJournalArePinnedWhenDeclared()
    {
        var manifest=await Package();var remarks=await Store.WriteAsync("openai/remarks/results.json",Encoding.UTF8.GetBytes("[]"));
        var journal=await Store.WriteAsync("openai/remarks/results.jsonl",Encoding.UTF8.GetBytes("{\"note\":\""+new string('文',201)+"\"}\n"));
        manifest=manifest with{Remarks=remarks,RemarkJournal=journal};await Manifest(manifest);
        var report=await Reader.ReadAsync("manifest.json");Assert.Equal(7,report.Files.Count);Assert.Equal(2,report.VerifiedCases);
        Assert.Equal(journal.Sha256,(await Store.FindAsync(journal.Path))!.Sha256);
        File.Delete(Path.Combine(root,journal.Path));Assert.Equal(2,(await Reader.ReadAsync("manifest.json")).Exceptions);
    }
    [Fact]
    public async Task PinnedManifestRejectsChangedBytesBeforeReturningAReport()
    {
        var pinned=await Manifest(await Package());await File.AppendAllTextAsync(Path.Combine(root,pinned.Path)," ");
        await Assert.ThrowsAsync<InvalidDataException>(()=>Reader.ReadAsync(pinned.Path,pinned.Sha256));
    }
    [Fact]
    public async Task ArtifactStateChangesInvalidateReportHash()
    {
        var manifest=await Package();await Manifest(manifest);var before=await Reader.ReadAsync("manifest.json");
        File.Delete(Path.Combine(root,manifest.Cases[0].Artifacts[0].Path));var missing=await Reader.ReadAsync("manifest.json");
        Assert.NotEqual(before.ReportHash,missing.ReportHash);
        await File.WriteAllTextAsync(Path.Combine(root,manifest.Cases[0].Artifacts[0].Path),"tampered");
        Assert.NotEqual(missing.ReportHash,(await Reader.ReadAsync("manifest.json")).ReportHash);
    }
    [Theory]
    [InlineData("version")][InlineData("baseline")][InlineData("duplicate-case")][InlineData("duplicate-file")]
    [InlineData("hash")][InlineData("unknown-field")][InlineData("unknown-ref-field")][InlineData("empty-case")]
    public async Task InvalidManifestCannotProduceAReport(string variant)
    {
        var manifest=await Package();
        var json=JsonNode.Parse(ReviewPreparation.CanonicalJson(manifest))!;
        switch(variant)
        {
            case "version":json["schemaVersion"]=2;break;
            case "baseline":json["baselineCommit"]=new string('0',40);break;
            case "duplicate-case":json["cases"]![1]!["caseId"]=json["cases"]![0]!["caseId"]!.GetValue<string>();break;
            case "duplicate-file":json["cases"]![1]!["artifacts"]=json["cases"]![0]!["artifacts"]!.DeepClone();break;
            case "hash":json["prepared"]!["sha256"]="invalid";break;
            case "unknown-field":json["extra"]=true;break;
            case "unknown-ref-field":json["prepared"]!["extra"]=true;break;
            case "empty-case":json["cases"]![0]!["caseId"]="";break;
        }
        await File.WriteAllTextAsync(Path.Combine(root,"manifest.json"),json.ToJsonString());
        await Assert.ThrowsAsync<InvalidDataException>(()=>Reader.ReadAsync("manifest.json"));
    }
    [Theory]
    [InlineData("{\"schemaVersion\":1,\"schemaVersion\":1}")]
    [InlineData("{\"prepared\":{\"path\":\"a\",\"path\":\"b\"}}")]
    [InlineData("{truncated")]
    public async Task DuplicatePropertiesAndMalformedJsonAreRejected(string json)
    {
        await File.WriteAllTextAsync(Path.Combine(root,"manifest.json"),json);
        await Assert.ThrowsAsync<InvalidDataException>(()=>Reader.ReadAsync("manifest.json"));
    }
    [Theory]
    [InlineData("../outside")][InlineData("/absolute")][InlineData("nested/../../outside")][InlineData("a\\b")]
    public async Task ArtifactTraversalIsRejected(string path)
    {
        var manifest=await Package();manifest=manifest with{Prepared=manifest.Prepared with{Path=path}};await Manifest(manifest);
        await Assert.ThrowsAsync<InvalidDataException>(()=>Reader.ReadAsync("manifest.json"));
    }
    [Fact]
    public async Task SymlinkArtifactIsNotRead()
    {
        var manifest=await Package();await Manifest(manifest);var path=Path.Combine(root,manifest.Cases[0].Artifacts[0].Path);
        File.Delete(path);File.CreateSymbolicLink(path,Path.Combine(root,manifest.Prepared.Path));
        await Assert.ThrowsAsync<ArgumentException>(()=>Reader.ReadAsync("manifest.json"));
    }
    [Fact]
    public async Task DirectoryInPlaceOfArtifactIsUnreadableNotVerified()
    {
        var manifest=await Package();await Manifest(manifest);var path=Path.Combine(root,manifest.Cases[0].Artifacts[0].Path);
        File.Delete(path);Directory.CreateDirectory(path);
        var report=await Reader.ReadAsync("manifest.json");Assert.Equal(1,report.Exceptions);
        Assert.Contains(report.Files,x=>x.Status==LegacyPythonFileStatus.Unreadable);
    }
    [Fact]
    public async Task CancellationDoesNotReturnPartialApproval()
    {
        await Manifest(await Package());using var cts=new CancellationTokenSource();cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Reader.ReadAsync("manifest.json",ct:cts.Token));
    }
}
