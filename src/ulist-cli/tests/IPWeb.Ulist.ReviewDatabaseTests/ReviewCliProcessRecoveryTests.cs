using System.Data;
using System.Diagnostics;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
using Xunit.Abstractions;
namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewCliProcessRecoveryTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"review-process-"+Guid.NewGuid().ToString("N"));
    private readonly ITestOutputHelper output;
    public ReviewCliProcessRecoveryTests(ITestOutputHelper output){this.output=output;Directory.CreateDirectory(root);Directory.CreateDirectory(Path.Combine(root,"empty-trust"));}
    private void Evidence(string scenario,ReviewHttpsProxy proxy,ReviewRunSummary summary)
        =>output.WriteLine("cli-process-evidence:"+JsonSerializer.Serialize(new{scenario,Requests=proxy.Requests.Select(x=>x.Path).ToArray(),summary.Status,summary.Attempts,summary.CompletedCases,summary.UnknownCostAttempts}));
    public void Dispose()=>Directory.Delete(root,true);
    private static async Task<(string Cs,StoredReviewRun Run)> Setup()
    {
        var cs=await ReviewRunDatabaseTests.ConnectionAsync();var original=ReviewRunDatabaseTests.Snapshot(1);
        var rules=JsonSerializer.Deserialize<ReviewRules>(original.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var snapshot=ReviewPreparation.Prepare(new(115,"first","all",["batch-1"],1),original.Cases.Select(x=>x.Source with{CurrentText="合成姓名 same-teacher 量子"}),
            ReviewPreparation.ParseSettings(original.SettingsJson) with{Execution=new(10,3,1)},rules);
        return(cs,await new SqlReviewRunStore(cs).SaveAsync(snapshot,"test"));
    }
    private Process Start(string cs,StoredReviewRun run,ReviewHttpsProxy proxy,bool trusted=true,string? confirmation=null)
    {
        var dir=new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null&&!Directory.Exists(Path.Combine(dir.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli")))dir=dir.Parent;
        Assert.NotNull(dir);var start=new ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
        foreach(var arg in new[]{Path.Combine(dir!.FullName,"src/ulist-cli/src/IPWeb.Ulist.Cli/bin/Debug/net10.0/ulist.dll"),"expertise-review","run","--run-key",run.Snapshot.RunKey,
            "--actor","test","--artifact-dir",root,"--connection-env","ULIST_PROCESS_CONNECTION"})start.ArgumentList.Add(arg);
        if(confirmation is not null){start.ArgumentList.Add("--retry-unknown");start.ArgumentList.Add(confirmation);}
        start.Environment["ULIST_PROCESS_CONNECTION"]=cs;start.Environment["OPENAI_API_KEY"]="synthetic-test-key";
        foreach(var key in new[]{"HTTPS_PROXY","https_proxy","HTTP_PROXY","http_proxy"})start.Environment[key]=proxy.Address;
        foreach(var key in new[]{"ALL_PROXY","all_proxy","NO_PROXY","no_proxy"})start.Environment[key]="";
        start.Environment["SSL_CERT_FILE"]=trusted?proxy.RootCertificate:Path.Combine(root,"absent-root.pem");
        start.Environment["SSL_CERT_DIR"]=Path.Combine(root,"empty-trust");
        start.Environment["ULIST_REVIEW_SETTINGS_FILE"]=Path.Combine(root,"absent-settings.json");
        return Process.Start(start)!;
    }
    private static async Task<(int Code,JsonElement Json)> Finish(Process process)
    {
        var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
        try{await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(25));}
        catch{if(!process.HasExited)process.Kill(true);throw;}
        var text=await stdout;Assert.DoesNotContain("synthetic-test-key",text+await stderr);Assert.DoesNotContain("合成姓名",text);
        using var json=JsonDocument.Parse(text);return(process.ExitCode,json.RootElement.Clone());
    }
    private static async Task Stop(Process process)
    {if(!process.HasExited)process.Kill(true);await process.WaitForExitAsync();}
    [Fact]
    public async Task NonemptyRunUsesRealTlsAndCompletedProcessResumeMakesNoHttp()
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);
        using(var first=Start(f.Cs,f.Run,proxy))
        {
            var result=await Finish(first);Assert.Equal(0,result.Code);Assert.Equal("Completed",result.Json.GetProperty("Status").GetString());
        }
        Assert.Equal(new[]{"/v1/decisions","/v1/responses"},proxy.Requests.Select(x=>x.Path));
        using(var second=Start(f.Cs,f.Run,proxy))Assert.Equal(0,(await Finish(second)).Code);
        Assert.Equal(2,proxy.Requests.Count);var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);
        Assert.Equal(1,summary.CompletedCases);Assert.Equal(2,summary.Attempts);Assert.Equal(2,summary.UnknownCostAttempts);
        Evidence("completed-resume",proxy,summary);
    }
    [Fact]
    public async Task UntrustedTlsCannotCompleteOrReachApplicationHttp()
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);using var process=Start(f.Cs,f.Run,proxy,trusted:false);
        var result=await Finish(process);Assert.Equal(2,result.Code);Assert.Empty(proxy.Requests);
        Assert.Equal("Partial",result.Json.GetProperty("Status").GetString());
        var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);Assert.Equal(1,summary.Attempts);
        Evidence("terminal-without-retry",proxy,summary);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InterruptedRemarkRequiresExplicitUnknownRetryAcrossProcesses(bool graceful)
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);
        var received=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        proxy.Reply=async(request,ct)=>{if(request.Path=="/v1/responses"){received.TrySetResult();await release.Task.WaitAsync(ct);}return ReviewHttpsProxy.Success(request);};
        using(var first=Start(f.Cs,f.Run,proxy))
        {
            try
            {
                await received.Task.WaitAsync(TimeSpan.FromSeconds(15));
                if(graceful)
                {
                    var signal=new ProcessStartInfo("/bin/kill"){UseShellExecute=false};signal.ArgumentList.Add("-INT");signal.ArgumentList.Add(first.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    using var sender=Process.Start(signal)!;await sender.WaitForExitAsync();Assert.Equal(0,sender.ExitCode);
                    var cancelled=await Finish(first);Assert.Equal(130,cancelled.Code);Assert.Equal("Cancelled",cancelled.Json.GetProperty("Status").GetString());
                }
                else await Stop(first);
            }
            finally{await Stop(first);release.TrySetResult();}
        }
        Assert.Equal(2,proxy.Requests.Count);proxy.Reply=(request,_)=>Task.FromResult(ReviewHttpsProxy.Success(request));
        using(var resume=Start(f.Cs,f.Run,proxy))Assert.Equal(2,(await Finish(resume)).Code);
        Assert.Equal(2,proxy.Requests.Count);
        var key=new ReviewAttemptKey(new(f.Run.Results[0].ResultId,ReviewStage.Remarks,"A"),1);
        await using(var lease=await new SqlReviewRunLeaseProvider(f.Cs).AcquireAsync(f.Run.RunId))
        {
            var attempt=await new SqlReviewAttemptStore(lease,new ReviewArtifactStore(root)).GetAsync(key);
            Assert.Equal(ReviewAttemptStatus.Unknown,attempt!.Completion.Status);Assert.Null(attempt.Completion.EstimatedCost);
        }
        var confirmation=Path.Combine(root,"retry.json");
        await File.WriteAllTextAsync(confirmation,JsonSerializer.Serialize(new[]{new ReviewUnknownRetry(key,"確認未知呼叫後重試",true)},new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new System.Text.Json.Serialization.JsonStringEnumConverter()}}));
        using(var retry=Start(f.Cs,f.Run,proxy,confirmation:confirmation))Assert.Equal(0,(await Finish(retry)).Code);
        Assert.Equal(3,proxy.Requests.Count);var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);
        Assert.Equal(3,summary.Attempts);Assert.Equal(1,summary.CompletedCases);
        Evidence(graceful?"ctrl-c-unknown-retry":"killed-unknown-retry",proxy,summary);
    }
    [Fact]
    public async Task SavedResponseSurvivesKilledProcessBeforeSqlCompletionWithoutHttpReplay()
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);
        var received=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        proxy.Reply=async(request,ct)=>{if(request.Path=="/v1/decisions"){received.TrySetResult();await release.Task.WaitAsync(ct);}return ReviewHttpsProxy.Success(request);};
        using(var first=Start(f.Cs,f.Run,proxy))
        {
            try
            {
                await received.Task.WaitAsync(TimeSpan.FromSeconds(15));
                await using var c=new SqlConnection(f.Cs);await c.OpenAsync();await using var tx=(SqlTransaction)await c.BeginTransactionAsync();
                await using var q=new SqlCommand("SELECT STATUS FROM dbo.QC_EXPERTISE_AI_ATTEMPT WITH(UPDLOCK,HOLDLOCK) WHERE RESULT_ID=@id",c,tx);
                q.Parameters.Add("@id",SqlDbType.BigInt).Value=f.Run.Results[0].ResultId;Assert.Equal("Started",(string?)await q.ExecuteScalarAsync());
                release.TrySetResult();
                using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3));
                while(Directory.GetFiles(root,"response.json",SearchOption.AllDirectories).Length==0)await Task.Delay(10,timeout.Token);
                Assert.False(first.HasExited);await Stop(first);await tx.RollbackAsync();
            }
            finally{await Stop(first);release.TrySetResult();}
        }
        proxy.Reply=(request,_)=>Task.FromResult(ReviewHttpsProxy.Success(request));
        using(var resume=Start(f.Cs,f.Run,proxy))Assert.Equal(0,(await Finish(resume)).Code);
        Assert.Equal(new[]{"/v1/decisions","/v1/responses"},proxy.Requests.Select(x=>x.Path));
        var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);Assert.Equal(2,summary.Attempts);Assert.Equal(1,summary.CompletedCases);
        Evidence("saved-response-recovery",proxy,summary);
    }
    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    public async Task FatalHttpStopsTheProcessRunWithFailedExit(int status)
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);
        proxy.Reply=(_,_)=>Task.FromResult(new ReviewProxyReply(status,[123,125]));
        using var process=Start(f.Cs,f.Run,proxy);var result=await Finish(process);
        Assert.Equal(4,result.Code);Assert.Equal("Failed",result.Json.GetProperty("Status").GetString());Assert.Single(proxy.Requests);
        var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);Assert.Equal("Failed",summary.Status);
        Evidence("fatal-"+status,proxy,summary);
    }
    [Theory]
    [InlineData(429)]
    [InlineData(503)]
    public async Task TemporaryHttpCreatesDistinctAttemptAndThenCompletes(int status)
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);var calls=0;
        proxy.Reply=(request,_)=>Task.FromResult(Interlocked.Increment(ref calls)==1
            ?new ReviewProxyReply(status,[123,125],"0"):ReviewHttpsProxy.Success(request));
        using var process=Start(f.Cs,f.Run,proxy);Assert.Equal(0,(await Finish(process)).Code);
        Assert.Equal(new[]{"/v1/decisions","/v1/decisions","/v1/responses"},proxy.Requests.Select(x=>x.Path));
        var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);Assert.Equal(3,summary.Attempts);Assert.Equal(3,summary.UnknownCostAttempts);
        Evidence("retry-"+status,proxy,summary);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RefusalAndInvalidReplyRemainPartialWithoutRemarkHttp(bool refusal)
    {
        var f=await Setup();await using var proxy=new ReviewHttpsProxy(root);
        proxy.Reply=(request,_)=>
        {
            using var doc=JsonDocument.Parse(request.Body);
            var body=refusal?JsonSerializer.SerializeToUtf8Bytes(new{answers=new[]{new{name=doc.RootElement.GetProperty("questions")[0].GetProperty("name").GetString(),type="refusal"}}}):new byte[]{123,125};
            return Task.FromResult(new ReviewProxyReply(200,body));
        };
        using(var process=Start(f.Cs,f.Run,proxy))Assert.Equal(2,(await Finish(process)).Code);
        using(var resume=Start(f.Cs,f.Run,proxy))Assert.Equal(2,(await Finish(resume)).Code);
        Assert.Single(proxy.Requests);var summary=await new SqlReviewRunSummary(f.Cs).ReadAsync(f.Run);Assert.Equal(1,summary.Attempts);
        Evidence("terminal-without-retry",proxy,summary);
    }

}
