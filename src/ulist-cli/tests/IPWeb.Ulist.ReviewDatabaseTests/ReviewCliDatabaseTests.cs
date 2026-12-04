using System.Data;
using System.Diagnostics;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewCliDatabaseTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"review-cli-"+Guid.NewGuid().ToString("N"));
    public ReviewCliDatabaseTests()=>Directory.CreateDirectory(root);
    public void Dispose()=>Directory.Delete(root,true);
    private async Task<(int Code,JsonElement Json,string Error)> Command(string cs,params string[] args)
    {
        var dir=new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null&&!Directory.Exists(Path.Combine(dir.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli")))dir=dir.Parent;
        Assert.NotNull(dir);
        var exe=Path.Combine(dir!.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli/bin/Debug/net10.0/ulist.dll");
        var start=new ProcessStartInfo("dotnet"){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        start.ArgumentList.Add(exe);start.ArgumentList.Add("expertise-review");foreach(var arg in args)start.ArgumentList.Add(arg);
        start.ArgumentList.Add("--connection-env");start.ArgumentList.Add("ULIST_CLI_TEST_CONNECTION");
        start.Environment["ULIST_CLI_TEST_CONNECTION"]=cs;start.Environment["ULIST_REVIEW_SETTINGS_FILE"]=Path.Combine(root,"settings.json");
        start.Environment["ULIST_REVIEW_RULES_FILE"]=Path.Combine(root,"rules.json");start.Environment.Remove("OPENAI_API_KEY");
        using var process=Process.Start(start)!;
        var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));
        var text=await stdout;Assert.DoesNotContain("合成姓名",text);Assert.DoesNotContain("private-id",text);Assert.DoesNotContain(cs,text);
        using var json=JsonDocument.Parse(text);return(process.ExitCode,json.RootElement.Clone(),await stderr);
    }
    private void Settings()=>File.WriteAllText(Path.Combine(root,"settings.json"),ReviewPreparation.CanonicalJson(ReviewCaseDatabaseTests.Settings));
    [Fact]
    public async Task PrepareAndStatusUseRealProcessAndPreserveSnapshotOnRepeat()
    {
        await new ReviewCaseDatabaseTests().InitializeAsync();var cs=await ReviewRunDatabaseTests.ConnectionAsync();Settings();
        var rules=ReviewCaseDatabaseTests.Rules with{Context=Guid.NewGuid().ToString()};File.WriteAllText(Path.Combine(root,"rules.json"),ReviewPreparation.CanonicalJson(rules));
        Guid? id=null;
        try
        {
            string[] args=["prepare","--year","115","--section","first","--source","all","--batch","case-batch,case-batch","--expected-count","3","--actor","test"];
            var result=await Command(cs,args);Assert.Equal(0,result.Code);Assert.Equal("",result.Error);
            id=result.Json.GetProperty("RunId").GetGuid();var key=result.Json.GetProperty("RunKey").GetString()!;
            Assert.Equal(3,result.Json.GetProperty("Cases").GetInt32());Assert.Equal(0,result.Json.GetProperty("RemarkJobs").GetInt32());
            Assert.Equal("fixture-decision",result.Json.GetProperty("Settings").GetProperty("Decision").GetProperty("Model").GetString());
            Assert.Equal(id,(await Command(cs,args)).Json.GetProperty("RunId").GetGuid());
            File.WriteAllText(Path.Combine(root,"settings.json"),"not json");
            var status=await Command(cs,"status","--run-key",key);Assert.Equal(0,status.Code);Assert.Equal("Prepared",status.Json.GetProperty("Status").GetString());
            Assert.Equal(result.Json.GetRawText(),status.Json.GetRawText());
            var report=Path.Combine(root,"review.xlsx");
            var exported=await Command(cs,"export","--run-key",key,"--output",report);
            Assert.Equal(0,exported.Code);Assert.Equal("Exported",exported.Json.GetProperty("Status").GetString());Assert.True(File.Exists(report));
            Assert.Equal(3,exported.Json.GetProperty("Receipt").GetProperty("Cases").GetInt32());
            var bytes=await File.ReadAllBytesAsync(report);
            Assert.Equal(6,(await Command(cs,"export","--run-key",key,"--output",report)).Code);Assert.Equal(bytes,await File.ReadAllBytesAsync(report));
            var replaced=await Command(cs,"export","--run-key",key,"--output",report,"--overwrite");Assert.Equal(0,replaced.Code);
            Assert.Equal(bytes,await File.ReadAllBytesAsync(Path.Combine(root,replaced.Json.GetProperty("Receipt").GetProperty("Backup").GetString()!)));
            Assert.Equal(0,(await Command(cs,"status","--run-key",key)).Json.GetProperty("Attempts").GetInt32());
            var invalid=await Command(cs,args);Assert.Equal(3,invalid.Code);Assert.Equal("ConfigurationUnavailable",invalid.Json.GetProperty("Status").GetString());
            Settings();var wrong=args.ToArray();wrong[Array.IndexOf(wrong,"--expected-count")+1]="2";
            Assert.Equal(3,(await Command(cs,wrong)).Code);
        }
        finally
        {
            if(id is not null)
            {
                await using var c=new SqlConnection(cs);await c.OpenAsync();await using var q=new SqlCommand("DELETE dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id; DELETE dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id",c);
                q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=id;await q.ExecuteNonQueryAsync();
            }
        }
    }
    [Fact]
    public async Task RunEmptySnapshotInNewProcessesIgnoresChangedDeploymentAndPreservesCompletion()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(0),"test");
        Directory.CreateDirectory(Path.Combine(root,"artifacts"));
        File.WriteAllText(Path.Combine(root,"settings.json"),"invalid deployment replacement");
        string[] args=["run","--run-key",run.Snapshot.RunKey,"--actor","test","--artifact-dir",Path.Combine(root,"artifacts")];
        var first=await Command(cs,args);Assert.Equal(0,first.Code);Assert.Equal("Completed",first.Json.GetProperty("Status").GetString());
        Assert.Equal("fixture-decision",first.Json.GetProperty("Settings").GetProperty("Decision").GetProperty("Model").GetString());
        ReviewRunState state;
        await using(var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId))state=await new SqlReviewRunStateStore(lease).GetAsync();
        Assert.Equal(first.Json.GetRawText(),(await Command(cs,args)).Json.GetRawText());
        await using(var lease=await new SqlReviewRunLeaseProvider(cs).AcquireAsync(run.RunId))Assert.Equal(state,await new SqlReviewRunStateStore(lease).GetAsync());
        Assert.Equal(0,(await Command(cs,"status","--run-key",run.Snapshot.RunKey)).Json.GetProperty("Attempts").GetInt32());
    }
    [Fact]
    public async Task MissingApiKeyRejectsBeforeStartedOrRunStateMutation()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var run=await new SqlReviewRunStore(cs).SaveAsync(ReviewRunDatabaseTests.Snapshot(1),"test");
        var result=await Command(cs,"run","--run-key",run.Snapshot.RunKey,"--actor","test","--artifact-dir",Path.Combine(root,"artifacts"));
        Assert.Equal(3,result.Code);Assert.Equal("ConfigurationUnavailable",result.Json.GetProperty("Status").GetString());
        var summary=await new SqlReviewRunSummary(cs).ReadAsync(run);Assert.Equal("Prepared",summary.Status);Assert.Equal(0,summary.Attempts);
        Assert.False(Directory.Exists(Path.Combine(root,"artifacts")));
    }
}
