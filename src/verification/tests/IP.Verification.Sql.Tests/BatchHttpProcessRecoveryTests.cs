using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private sealed record HttpProcessInput(string Parent,VerificationActor Actor,string PublicKeyPem,bool ParentActive,string[] GrantedChecks,int? PauseAfterIndex,bool PauseAfterAdmission,string ActorStatus,string? SignatureRoot=null,string? SignaturePause=null);
    private static HttpProcessInput HttpInput(BatchFixture f,RSA key,int? pause=null)
        =>new(f.Parent,f.F.Actor with{Issuer="https://identity.example.invalid"},key.ExportSubjectPublicKeyInfoPem(),true,["c1","c2"],pause,false,"Current");

    [Fact]
    public async Task BatchHttpProcess_admission_committed_without_http_response_survives_kill_and_replays_original_operation()
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key) with{PauseAfterAdmission=true};var request=await f.Request();string name;
        await using(var child=await HttpCrashChild.Start(input,"admission-kill"))
        {
            using var client=child.Client(key,input.Actor);var post=HttpProcessPost(client,request);name=await child.Admitted.Task.WaitAsync(TimeSpan.FromSeconds(15));
            var saved=(await f.Repo.ReadAsync(name)).Operation!;Assert.All(saved.Journal.Items,x=>Assert.Equal(BatchItemState.Pending,x.State));Assert.Equal(0,await f.F.Audits());Assert.False(post.IsCompleted);
            await child.KillAsync();await Assert.ThrowsAsync<HttpRequestException>(()=>post);
        }
        await using var next=await HttpCrashChild.Start(input with{PauseAfterAdmission=false},"admission-restart");using var reader=next.Client(key,input.Actor);var done=await WorkerDone(reader,name);
        Assert.Equal(2,done.GetProperty("metadata").GetProperty("succeededCount").GetInt32());Assert.Equal(name,(await HttpProcessPost(reader,request)).GetProperty("name").GetString());Assert.Equal(2,await f.F.Audits());await next.StopAsync();
    }

    [Fact]
    public async Task BatchHttpProcess_kill_during_uncommitted_write_retains_admission_and_new_host_completes_once()
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key);var before=await f.F.Facts();string name;
        await f.F.Execute("CREATE TRIGGER verification.wi09_http_process_delay ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE ResourceName LIKE '%/reportChecks/c1') WAITFOR DELAY '00:00:15'; END");
        try
        {
            await using var child=await HttpCrashChild.Start(input,"uncommitted-kill");using var client=child.Client(key,input.Actor);name=(await HttpProcessPost(client,await f.Request())).GetProperty("name").GetString()!;
            await WorkerWait(async()=> (int)(await f.F.Scalar("SELECT COUNT(*) FROM verification.CheckResponseHistory WITH(READUNCOMMITTED) WHERE PeriodId=@p"))! ==1);
            Assert.Equal(1,(int)(await f.F.Scalar("SELECT COUNT(*) FROM verification.BatchRespondItem WITH(READUNCOMMITTED) WHERE PeriodId=@p AND ItemIndex=0 AND State='RUNNING'"))!);child.ObservedUncommitted=true;await child.KillAsync();
            using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(25));var saved=(await f.Repo.ReadAsync(name,limit.Token)).Operation!;Assert.Equal(1,saved.Journal.Revision);Assert.All(saved.Journal.Items,x=>Assert.Equal(BatchItemState.Pending,x.State));Assert.Equal(before,await f.F.Facts());
        }
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_http_process_delay");}
        await using var next=await HttpCrashChild.Start(input,"uncommitted-restart");using var reader=next.Client(key,input.Actor);await WorkerDone(reader,name);Assert.Equal(2,await f.F.Audits());Assert.Equal(2,await f.F.Receipts());await next.StopAsync();
    }

    [Theory]
    [InlineData("resume")][InlineData("item-grant")][InlineData("parent-grant")][InlineData("deadline")][InlineData("remap")]
    public async Task BatchHttpProcess_kill_after_first_commit_then_withdraw_and_restart_uses_current_conditions(string change)
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key,0);var saved=await HttpKillAfterCommit(f,key,input,await f.Request(),"partial-"+change);var receipt=saved.Journal.Items[0].Success;
        Assert.Equal(PreUploadCheckWriteStatus.Committed,(await f.F.Repo.ExecuteAsync(input.Actor,await f.F.Write(PreUploadCheckOperation.Withdraw))).Status);var withdrawn=(await f.F.Read())!.Check;
        if(change=="deadline")await f.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        var restart=input with{PauseAfterIndex=null,ParentActive=change!="parent-grant",GrantedChecks=change=="item-grant"?["c1"]:["c1","c2"],Actor=change=="remap"?input.Actor with{LegacyUserKey="remapped-school-user"}:input.Actor};
        await using var next=await HttpCrashChild.Start(restart,"partial-restart-"+change);using var reader=next.Client(key,restart.Actor);
        if(change=="parent-grant")
        {await next.GrantsRead.Task.WaitAsync(TimeSpan.FromSeconds(15));var pending=await HistoryHttp(reader,saved.Journal.Name);Assert.False(pending.GetProperty("done").GetBoolean());Assert.Equal(1,pending.GetProperty("metadata").GetProperty("pendingCount").GetInt32());}
        else await WorkerDone(reader,saved.Journal.Name);
        await next.StopAsync();var actual=(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;Assert.Equal(receipt,actual.Journal.Items[0].Success);Assert.Equal(withdrawn.ETag,(await f.F.Read())!.Check.ETag);Assert.Equal("PENDING",(await f.F.Read())!.Check.State);
        if(change=="parent-grant")Assert.Equal(BatchItemState.Pending,actual.Journal.Items[1].State);
        else if(change is "item-grant" or "deadline")Assert.Equal(change=="item-grant"?BatchItemFailure.Denied:BatchItemFailure.PeriodClosed,actual.Journal.Items[1].Failure);
        else Assert.Equal(BatchItemState.Succeeded,actual.Journal.Items[1].State);
        Assert.Equal(change is "resume" or "remap"?3:2,await f.F.Audits());if(change=="remap")Assert.Equal("remapped-school-user",await f.F.Scalar("SELECT LegacyUserKey FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c2'"));
    }

    [Fact]
    public async Task BatchHttpProcess_final_commit_survives_kill_and_polling_or_replay_never_undoes_later_withdrawal()
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key,0);var request=await f.Request();request=request with{Requests=[request.Requests[0]]};
        var saved=await HttpKillAfterCommit(f,key,input,request,"final");Assert.Equal(BatchOperationState.Completed,saved.State);await f.F.Repo.ExecuteAsync(input.Actor,await f.F.Write(PreUploadCheckOperation.Withdraw));var domain=await f.F.Facts();var journal=await f.Facts();
        await using var next=await HttpCrashChild.Start(input with{PauseAfterIndex=null},"final-restart");using var client=next.Client(key,input.Actor);Assert.True((await HistoryHttp(client,saved.Journal.Name)).GetProperty("done").GetBoolean());Assert.Equal(saved.Journal.Name,(await HttpProcessPost(client,request)).GetProperty("name").GetString());await next.StopAsync();Assert.Equal(domain,await f.F.Facts());Assert.Equal(journal,await f.Facts());
    }

    [Fact]
    public async Task BatchHttpProcess_two_independent_http_hosts_after_kill_commit_remaining_item_only_once()
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key,0);var saved=await HttpKillAfterCommit(f,key,input,await f.Request(),"competing");await f.F.Repo.ExecuteAsync(input.Actor,await f.F.Write(PreUploadCheckOperation.Withdraw));var withdrawn=(await f.F.Read())!.Check;
        var restart=input with{PauseAfterIndex=null};await using var c=await f.F.Db.OpenAsync();await using var t=(Microsoft.Data.SqlClient.SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f.F,c,t);
        HttpCrashChild? one=null,two=null;
        try
        {
            one=await HttpCrashChild.Start(restart,"competing-a");two=await HttpCrashChild.Start(restart,"competing-b");Assert.NotEqual(one.Pid,two.Pid);Assert.NotEqual(one.Address,two.Address);await t.RollbackAsync();
            using var a=one.Client(key,input.Actor);using var b=two.Client(key,input.Actor);await Task.WhenAll(WorkerDone(a,saved.Journal.Name),WorkerDone(b,saved.Journal.Name));await one.StopAsync();await two.StopAsync();
        }
        finally{if(one is not null)await one.DisposeAsync();if(two is not null)await two.DisposeAsync();}
        Assert.Equal(2,await f.F.Count("CheckResponseHistory"));Assert.Equal(3,await f.F.Audits());Assert.Equal(1,(await f.F.Read("c2"))!.Check.ResponseRevision);Assert.Equal(withdrawn.ETag,(await f.F.Read())!.Check.ETag);
    }

    [Theory]
    [InlineData("Inactive")][InlineData("Unavailable")]
    public async Task BatchHttpProcess_current_actor_unavailable_defers_durable_work_until_new_host_can_resolve(string status)
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key) with{ActorStatus=status};string name;
        await using(var child=await HttpCrashChild.Start(input,"identity-"+status))
        {using var client=child.Client(key,input.Actor);name=(await HttpProcessPost(client,await f.Request())).GetProperty("name").GetString()!;Assert.Equal(status,await child.Resolved.Task.WaitAsync(TimeSpan.FromSeconds(15)));Assert.Equal(0,await f.F.Audits());await child.StopAsync();}
        await using var next=await HttpCrashChild.Start(input with{ActorStatus="Current"},"identity-restart-"+status);using var reader=next.Client(key,input.Actor);await WorkerDone(reader,name);await next.StopAsync();Assert.Equal(2,await f.F.Audits());
    }

    [Theory]
    [InlineData("gate")][InlineData("scope")]
    public async Task BatchHttpProcess_harness_rejects_nonfixture_or_missing_opt_in_before_listening(string variant)
    {
        await using var f=await BatchFixture.Create();using var key=RSA.Create(2048);var input=HttpInput(f,key);if(variant=="scope")input=input with{Parent="verificationPeriods/other/schoolVerifications/s1"};var before=await f.F.Facts();
        await using var child=await HttpCrashChild.Start(input,"guard-"+variant,expectedReady:false,gate:variant=="gate"?"wrong":"isolated-batch-http-v1");Assert.Null(child.Address);await child.AssertRejected();Assert.Equal(before,await f.F.Facts());
    }

    private static async Task<BatchOperationSnapshot> HttpKillAfterCommit(BatchFixture f,RSA key,HttpProcessInput input,BatchRespondRequest request,string label)
    {
        await using var child=await HttpCrashChild.Start(input,label+"-kill");using var client=child.Client(key,input.Actor);var name=(await HttpProcessPost(client,request)).GetProperty("name").GetString()!;Assert.Equal("0",await child.Committed.Task.WaitAsync(TimeSpan.FromSeconds(15)));
        var saved=(await f.Repo.ReadAsync(name)).Operation!;Assert.Equal(BatchItemState.Succeeded,saved.Journal.Items[0].State);Assert.Equal(2,saved.Journal.Revision);await child.KillAsync();return saved;
    }
    private static async Task<JsonElement> HttpProcessPost(HttpClient client,BatchRespondRequest request)
    {
        using var response=await client.PostAsJsonAsync("/v1/"+request.Parent+"/reportChecks:batchRespond",new{requestId=request.RequestId,requests=request.Requests.Select(x=>new{name=x.Command.Name,etag=x.Command.ETag,dataRevision=x.Command.DataRevision,comment=x.Command.Comment,requestId=x.RequestId})});Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);return(await response.Content.ReadFromJsonAsync<JsonElement>()).Clone();
    }
    private sealed record HttpHarnessEvent(string Kind,string Value);
    private sealed class HttpCrashChild:IAsyncDisposable
    {
        private readonly Process process;private readonly Task pump;private readonly Task<string> error;private readonly string label;private readonly DateTimeOffset started=DateTimeOffset.UtcNow;
        private readonly TaskCompletionSource<string> first=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<string> Admitted=new(TaskCreationOptions.RunContinuationsAsynchronously),Committed=new(TaskCreationOptions.RunContinuationsAsynchronously),Resolved=new(TaskCreationOptions.RunContinuationsAsynchronously),GrantsRead=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<string> SignatureFileSaved=new(TaskCreationOptions.RunContinuationsAsynchronously),SignatureCommitted=new(TaskCreationOptions.RunContinuationsAsynchronously);
        private bool killed,cleanupKill,disposed;public bool ObservedUncommitted;public string? Address;public int Pid=>process.Id;
        private HttpCrashChild(Process process,string label)
        {
            this.process=process;this.label=label;error=process.StandardError.ReadToEndAsync();pump=Task.Run(async()=>
            {
                while(await process.StandardOutput.ReadLineAsync() is {} line)
                {
                    var item=JsonSerializer.Deserialize<HttpHarnessEvent>(line)??throw new InvalidOperationException("Invalid harness event.");
                    if(item.Kind=="ready"){Address=item.Value;first.TrySetResult("ready");}
                    else if(item.Kind is "rejected" or "not-implemented" or "failed")first.TrySetResult(item.Kind);
                    else if(item.Kind=="signature-file-saved")SignatureFileSaved.TrySetResult(item.Value);
                    else if(item.Kind=="signature-committed")SignatureCommitted.TrySetResult(item.Value);
                    else if(item.Kind=="admitted")Admitted.TrySetResult(item.Value);
                    else if(item.Kind=="committed")Committed.TrySetResult(item.Value);
                    else if(item.Kind=="resolved")Resolved.TrySetResult(item.Value);
                    else if(item.Kind=="grants-read")GrantsRead.TrySetResult(item.Value);
                }
            });
        }
        public static async Task<HttpCrashChild> Start(HttpProcessInput input,string label,bool expectedReady=true,string gate="isolated-batch-http-v1")
        {
            var dll=Path.Combine(AppContext.BaseDirectory,"http-process-harness","IP.Verification.HttpProcessHarness.dll");Assert.True(File.Exists(dll));
            var info=new ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};info.ArgumentList.Add(dll);info.Environment["VERIFICATION_HTTP_PROCESS_HARNESS"]=gate;info.Environment["DOTNET_USE_POLLING_FILE_WATCHER"]="1";
            var child=new HttpCrashChild(Process.Start(info)!,label);
            try
            {
                await child.process.StandardInput.WriteLineAsync(JsonSerializer.Serialize(input));await child.process.StandardInput.FlushAsync();Assert.Equal(expectedReady?"ready":"rejected",await child.first.Task.WaitAsync(TimeSpan.FromSeconds(20)));
                if(expectedReady){Assert.True(Uri.TryCreate(child.Address,UriKind.Absolute,out var uri));Assert.Equal("http",uri.Scheme);Assert.Equal("127.0.0.1",uri.Host);Assert.NotEqual(0,uri.Port);}return child;
            }
            catch{await child.DisposeAsync();throw;}
        }
        public HttpClient Client(RSA key,VerificationActor actor)
        {
            var client=new HttpClient{BaseAddress=new Uri(Address!),Timeout=TimeSpan.FromSeconds(30)};
            var jwt=new JwtSecurityToken("https://identity.example.invalid","batch-http-process",[new Claim("sub",actor.Subject.ToString("D")),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key",actor.LegacyUserKey)],DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256));client.DefaultRequestHeaders.Authorization=new("Bearer",new JwtSecurityTokenHandler().WriteToken(jwt));return client;
        }
        public async Task KillAsync(){Assert.False(process.HasExited);process.Kill(entireProcessTree:true);killed=true;await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15));Assert.NotEqual(0,process.ExitCode);}
        public async Task StopAsync(){await process.StandardInput.WriteLineAsync("stop");await process.StandardInput.FlushAsync();await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));Assert.Equal(0,process.ExitCode);Assert.Empty(await error);await pump;}
        public async Task AssertRejected(){await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15));Assert.Equal(3,process.ExitCode);Assert.Empty(await error);await pump;}
        public async ValueTask DisposeAsync()
        {
            if(disposed)return;disposed=true;if(!process.HasExited){process.Kill(entireProcessTree:true);cleanupKill=true;}await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));await error;await pump;
            var directory=Environment.GetEnvironmentVariable("VERIFICATION_HTTP_PROCESS_EVIDENCE_DIR");if(!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);var evidence=new{label,pid=process.Id,startedAt=started,finishedAt=DateTimeOffset.UtcNow,ready=Address is not null,loopbackAddress=Address,admissionObserved=Admitted.Task.IsCompletedSuccessfully,itemCommitObserved=Committed.Task.IsCompletedSuccessfully,observedUncommitted=ObservedUncommitted,signatureFileSaved=SignatureFileSaved.Task.IsCompletedSuccessfully,signatureCommitted=SignatureCommitted.Task.IsCompletedSuccessfully,deliberatelyKilled=killed,cleanupKill,exitCode=process.ExitCode};await File.WriteAllTextAsync(Path.Combine(directory,$"http-process-{process.Id}-{Guid.NewGuid():N}.json"),JsonSerializer.Serialize(evidence));
            }
            process.Dispose();
        }
    }
}
