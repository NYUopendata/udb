using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;


public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task BatchHost_http_admission_executes_and_replay_preserves_original_operation()
    {
        await using var f=await BatchFixture.Create();var resolver=new WorkerResolver(f.F.Actor with{Issuer="https://identity.example.invalid"});await using var host=new BatchWorkerHttpHost(new(f.Parent),resolver);using var client=host.Client();
        var request=await f.Request();var data=await WorkerPost(client,request);var name=data.GetProperty("name").GetString()!;var done=await WorkerDone(client,name);
        Assert.Equal(2,done.GetProperty("metadata").GetProperty("succeededCount").GetInt32());Assert.Equal(2,await f.F.Audits());
        Assert.Equal(name,(await WorkerPost(client,request)).GetProperty("name").GetString());Assert.Equal(2,await f.F.Audits());
        using var scope=host.Services.CreateScope();Assert.IsType<SqlBatchWorkSource>(scope.ServiceProvider.GetRequiredService<IBatchWorkSource>());Assert.IsType<SqlBatchItemExecutor>(scope.ServiceProvider.GetRequiredService<IBatchItemRunner>());
    }
    [Fact]
    public async Task BatchHost_fourth_storage_failure_returns_nine_successes_and_failed_only_repair()
    {
        await using var f=await BatchFixture.Create();
        for(var i=3;i<=10;i++)await f.F.Execute($"INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r{i}','r{i}','first'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1','c{i}','r{i}',N'資料:1'); INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,'c{i}');");
        await f.F.Execute("UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=10 WHERE PeriodId=@p");
        var writes=new List<PreUploadCheckWrite>();for(var i=1;i<=10;i++)writes.Add(await f.F.Write(check:"c"+i));
        await f.F.Execute("CREATE TRIGGER verification.wi09_host_fault ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE ResourceName LIKE '%/reportChecks/c4') THROW 50000,'Synthetic storage rejection',1; END");
        await using var host=new BatchWorkerHttpHost(new(f.Parent),new(f.F.Actor with{Issuer="https://identity.example.invalid"}));using var client=host.Client();string name;
        try
        {
            name=(await WorkerPost(client,new(f.Parent,Guid.NewGuid(),writes))).GetProperty("name").GetString()!;var done=await WorkerDone(client,name);var m=done.GetProperty("metadata");
            Assert.Equal(9,m.GetProperty("succeededCount").GetInt32());Assert.Equal(1,m.GetProperty("failedCount").GetInt32());Assert.Equal(0,m.GetProperty("pendingCount").GetInt32());Assert.Equal(13,m.GetProperty("failedRequests").GetProperty("3").GetProperty("code").GetInt32());
            Assert.Equal(Enumerable.Range(0,10).Where(x=>x!=3),done.GetProperty("response").GetProperty("successfulResults").EnumerateArray().Select(x=>x.GetProperty("index").GetInt32()));Assert.Equal(9,await f.F.Audits());
        }
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_host_fault");}
        var repair=(await WorkerPost(client,new(f.Parent,Guid.NewGuid(),[await f.F.Write(check:"c4")]))).GetProperty("name").GetString()!;await WorkerDone(client,repair);Assert.Equal(10,await f.F.Audits());Assert.Equal(1,(await HistoryHttp(client,name)).GetProperty("metadata").GetProperty("failedCount").GetInt32());
    }
    [Theory]
    [InlineData("resume")][InlineData("item-grant")][InlineData("parent-grant")][InlineData("deadline")][InlineData("remap")]
    public async Task BatchHost_shutdown_after_commit_then_withdraw_and_new_host_rechecks_remaining(string change)
    {
        await using var f=await BatchFixture.Create();var actor=f.F.Actor with{Issuer="https://identity.example.invalid"};var resolver=new WorkerResolver(actor);var access=new WorkerAccess(f.Parent);var pause=new CommitPause(Executor(f));string name;
        await using(var first=new BatchWorkerHttpHost(access,resolver,pause))
        {
            using var client=first.Client();name=(await WorkerPost(client,await f.Request())).GetProperty("name").GetString()!;await pause.Committed.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        Assert.Equal(1,await f.F.Audits());await f.F.Repo.ExecuteAsync(actor,await f.F.Write(PreUploadCheckOperation.Withdraw));var etag=(await f.F.Read())!.Check.ETag;
        if(change=="item-grant")access.Denied="c2";if(change=="parent-grant"){access.BatchAllowed=false;resolver.Calls=0;}if(change=="remap")resolver.Actor=actor with{LegacyUserKey="remapped-school-user"};
        if(change=="deadline")await f.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        await using var next=new BatchWorkerHttpHost(access,resolver);using var reader=next.Client();
        if(change=="parent-grant")
        {
            await WorkerWait(()=>Task.FromResult(resolver.Calls>0));Assert.Equal(BatchItemState.Pending,(await f.Repo.ReadAsync(name)).Operation!.Journal.Items[1].State);Assert.Equal(2,await f.F.Audits());access.BatchAllowed=true;
        }
        var done=await WorkerDone(reader,name);Assert.Equal(change is "item-grant" or "deadline"?1:2,done.GetProperty("metadata").GetProperty("succeededCount").GetInt32());Assert.Equal(etag,(await f.F.Read())!.Check.ETag);Assert.Equal("PENDING",(await f.F.Read())!.Check.State);
        var saved=(await f.Repo.ReadAsync(name)).Operation!;Assert.Equal(BatchItemState.Succeeded,saved.Journal.Items[0].State);
        if(change=="item-grant")Assert.Equal(BatchItemFailure.Denied,saved.Journal.Items[1].Failure);if(change=="deadline")Assert.Equal(BatchItemFailure.PeriodClosed,saved.Journal.Items[1].Failure);
        if(change=="remap")Assert.Equal("remapped-school-user",await f.F.Scalar("SELECT LegacyUserKey FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c2'"));
    }
    [Theory]
    [InlineData("inactive")][InlineData("unavailable")][InlineData("issuer")][InlineData("subject")][InlineData("empty-key")]
    public async Task BatchHost_untrusted_or_unavailable_current_actor_defers_then_recovers(string fault)
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var resolver=new WorkerResolver(f.F.Actor){Fault=fault};await using var host=new BatchWorkerHttpHost(new(f.Parent),resolver);using var client=host.Client();
        await WorkerWait(()=>Task.FromResult(resolver.Calls>=2));Assert.Equal(0,await f.F.Audits());Assert.All((await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items,x=>Assert.Equal(BatchItemState.Pending,x.State));resolver.Fault=null;
        await WorkerWait(async()=> (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.State==BatchOperationState.Completed);Assert.Equal(2,await f.F.Audits());
    }
    [Fact]
    public async Task BatchHost_two_hosts_execute_each_item_once()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var resolver=new WorkerResolver(f.F.Actor);await using var one=new BatchWorkerHttpHost(new(f.Parent),resolver);await using var two=new BatchWorkerHttpHost(new(f.Parent),resolver);using var c1=one.Client();using var c2=two.Client();
        await WorkerWait(async()=>(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.State==BatchOperationState.Completed);Assert.Equal(2,await f.F.Audits());Assert.Equal(2,await f.F.Count("CheckResponseHistory"));
    }
    [Fact]
    public async Task BatchHost_unknown_running_is_retained_while_pending_sibling_completes()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());await f.F.Execute("UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=NEWID() WHERE PeriodId=@p AND ItemIndex=0");
        await using var host=new BatchWorkerHttpHost(new(f.Parent),new(f.F.Actor));using var client=host.Client();await WorkerWait(async()=>await f.F.Audits()==1);
        var result=(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;Assert.Equal(BatchItemState.Running,result.Journal.Items[0].State);Assert.Equal(BatchItemState.Succeeded,result.Journal.Items[1].State);Assert.Equal(BatchOperationState.Running,result.State);
        Assert.Empty((await new SqlBatchWorkSource(f.F.Db).ReadAsync(null,10,default)).Candidates);
    }
    [Fact]
    public async Task BatchDiscovery_bounded_cursor_bypasses_corruption_without_writes_or_skipping_later_valid_work()
    {
        await using var f=await BatchFixture.Create();var a=await f.Admit(await f.Request());var b=await f.Admit(await f.Request());
        var first=new[]{a.Journal.Name,b.Journal.Name}.Order(StringComparer.Ordinal).First();await f.F.Execute($"DELETE verification.BatchRespondItem WHERE PeriodId=@p AND OperationId='{first.Split('/')[^1]}' AND ItemIndex=1");
        var before=await f.Facts();var source=new SqlBatchWorkSource(f.F.Db);var page=await source.ReadAsync(null,1,default);Assert.Empty(page.Candidates);Assert.Equal(1,page.UnavailableCount);Assert.NotNull(page.NextCursor);
        var next=await source.ReadAsync(page.NextCursor,1,default);Assert.Single(next.Candidates);Assert.NotEqual(first,next.Candidates[0].Name);Assert.NotNull(next.NextCursor);Assert.Empty((await source.ReadAsync(next.NextCursor,1,default)).Candidates);Assert.Equal(before,await f.Facts());
    }
    [Theory]
    [InlineData(0)][InlineData(-1)]
    public async Task BatchDiscovery_requires_bounded_positive_limit(int limit)
    {await using var f=await BatchFixture.Create();await Assert.ThrowsAsync<ArgumentException>(()=>new SqlBatchWorkSource(f.F.Db).ReadAsync(null,limit,default));}

    private sealed class WorkerAccess(string parent):IAccessGrantSource
    {
        public volatile bool BatchAllowed=true;public volatile string? Denied;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken ct)
        {
            var grants=new List<ResourceGrant>{new(BusinessRole.School,VerificationOperation.ReadBatchOperation,parent,true),new(BusinessRole.School,VerificationOperation.BatchRespondReportChecks,parent,BatchAllowed)};
            for(var i=1;i<=10;i++)if(Denied!="c"+i)grants.Add(new(BusinessRole.School,VerificationOperation.RespondReportCheck,parent+"/reportChecks/c"+i,true));
            return Task.FromResult<AccessSnapshot?>(new(actor,true,["s1"],grants));
        }
    }
    private sealed class WorkerResolver(VerificationActor actor):IBatchActorResolver
    {
        public VerificationActor Actor=actor;public volatile string? Fault;public int Calls;
        public Task<BatchActorResolution> ResolveAsync(string issuer,Guid subject,CancellationToken ct)
        {
            Interlocked.Increment(ref Calls);var fault=Fault;
            if(fault is "inactive" or "unavailable")return Task.FromResult(new BatchActorResolution(fault=="inactive"?BatchActorStatus.Inactive:BatchActorStatus.Unavailable));
            return Task.FromResult(new BatchActorResolution(BatchActorStatus.Current,fault switch{"issuer"=>Actor with{Issuer="wrong"},"subject"=>Actor with{Subject=Guid.NewGuid()},"empty-key"=>Actor with{LegacyUserKey=""},_=>Actor}));
        }
    }
    private sealed class CommitPause(IBatchItemRunner inner):IBatchItemRunner
    {
        public TaskCompletionSource Committed=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<BatchItemExecutionResult> RunAsync(VerificationActor actor,BatchItemExecutionRequest request,CancellationToken ct=default)
        {var result=await inner.RunAsync(actor,request,ct);Committed.TrySetResult();await Task.Delay(Timeout.Infinite,ct);return result;}
    }
    private static async Task<JsonElement> WorkerPost(HttpClient client,BatchRespondRequest request)
    {
        using var response=await client.PostAsJsonAsync("/v1/"+request.Parent+"/reportChecks:batchRespond",new{requestId=request.RequestId,requests=request.Requests.Select(x=>new{name=x.Command.Name,etag=x.Command.ETag,dataRevision=x.Command.DataRevision,comment=x.Command.Comment,requestId=x.RequestId})});
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone();
    }
    private static async Task<JsonElement> WorkerDone(HttpClient client,string name)
    {JsonElement result=default;await WorkerWait(async()=>{result=await HistoryHttp(client,name);return result.GetProperty("done").GetBoolean();});return result;}
    private static async Task WorkerWait(Func<Task<bool>> condition)
    {var until=DateTime.UtcNow.AddSeconds(10);while(DateTime.UtcNow<until){if(await condition())return;await Task.Delay(25);}Assert.Fail("Batch host did not reach the expected durable state.");}
    private sealed class BatchWorkerHttpHost(WorkerAccess access, WorkerResolver resolver, IBatchItemRunner? runner=null):WebApplicationFactory<Program>
    {
        private readonly RSA key=RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!);

            builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
            {
                ["Identity:Profile"]="Udb",["Identity:Issuer"]="https://identity.example.invalid",["Identity:Audience"]="batch-operation-sql",["Identity:PublicKeyPem"]=key.ExportSubjectPublicKeyInfoPem(),["Identity:SessionEndpoint"]="https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"]="IsolatedSql",["VerificationPersistence:ConnectionString"]=connection.ConnectionString,["VerificationPersistence:ExpectedMachine"]=Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                ["VerificationBatchExecution:Mode"]="Enabled",["VerificationBatchExecution:MaximumOperationsPerScan"]="1",["VerificationBatchExecution:PollIntervalMilliseconds"]="20",
                ["VerificationBatch:Mode"]="Enabled",["VerificationBatch:MaximumItems"]="10",
                ["VerificationLists:Mode"]="Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="10",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            }));builder.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(access);s.AddSingleton<IBatchActorResolver>(resolver);if(runner is not null){s.RemoveAll<IBatchItemRunner>();s.AddSingleton(runner);}s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(()=>new Session());});
        }
        public HttpClient Client()
        {
            var client=CreateClient();var token=new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid","batch-operation-sql",[new Claim("sub",resolver.Actor.Subject.ToString("D")),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key",resolver.Actor.LegacyUserKey)],DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256)));client.DefaultRequestHeaders.Authorization=new("Bearer",token);return client;
        }
        protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)key.Dispose();}
        private sealed class Session:HttpMessageHandler
        {protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));}
    }
}
