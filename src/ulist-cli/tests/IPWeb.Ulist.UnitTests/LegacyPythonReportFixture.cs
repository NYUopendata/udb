using System.Text;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.TestFixtures;

public sealed class LegacyPythonReportFixture : IDisposable
{
    public string Root { get; }=Path.Combine(Path.GetTempPath(),"legacy-report-"+Guid.NewGuid().ToString("N"));
    public LegacyPythonReportFixture()=>Directory.CreateDirectory(Root);
    public void Dispose()=>Directory.Delete(Root,true);
    public ReviewArtifactStore Store=>new(Root);
    public static JsonNode Fixture(string name)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-python-"+name+".json")))!;
    public Task<ReviewArtifactRef> Json(string path,JsonNode value)=>Store.WriteAsync(path,Encoding.UTF8.GetBytes(value.ToJsonString()));
    public async Task<ReviewArtifactRef> CreateAsync()
    {
        var source=Fixture("source")["variants"]![0]!;var ds=Fixture("decisions")["cases"]!;var rs=Fixture("remarks")["cases"]!;
        var cases=new Dictionary<string,List<ReviewArtifactRef>>{{"case_00001",[]},{"case_00002",[]}};
        foreach(var i in new[]{0,3})
        {
            var d=ds[i]!;var id=d["case_id"]!.GetValue<string>();
            cases[id].Add(await Json("openai/"+id+".request.json",d["request"]!));cases[id].Add(await Json("openai/"+id+".response.json",d["response"]!));
        }
        foreach(var i in new[]{2,4,5})
        {
            var r=rs[i]!;var id=r["result"]!["case_id"]!.GetValue<string>();var job=r["result"]!["job_id"]!.GetValue<string>();
            cases[id].Add(await Json("openai/remarks/per-option/"+job+".request.json",r["request"]!));cases[id].Add(await Json("openai/remarks/per-option/"+job+".response.json",r["response"]!));
        }
        var m=new LegacyPythonManifest(1,"096546cfc6bd17f29f9f9f1825c03f3f88916daf",
            await Json("prepared.json",source["prepared"]!),await Json("openai/run.json",source["run"]!),
            await Json("openai/results.json",new JsonArray(ds[0]!["result"]!.DeepClone(),ds[3]!["result"]!.DeepClone())),
            await Json("openai/remarks/per-option/results.json",new JsonArray(new[]{2,4,5}.Select(i=>rs[i]!["result"]!.DeepClone()).ToArray())),null,
            cases.Select(c=>new LegacyPythonManifestCase(c.Key,c.Value)).ToArray());
        return await Store.WriteJsonAsync("manifest.json",m);
    }
    public async Task<LegacyPythonEvidenceReport> EvidenceAsync()
    {var file=await CreateAsync();return await new LegacyPythonEvidenceReader(Root).ReadAsync(file.Path,file.Sha256);}
}
