using System.Text.Json;
using Google.LongRunning;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using IP.Verification.Api.Transport.Protobuf;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class BatchOperationApiTests
{
    private const string Parent = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = Parent + "/operations/op1";
    private static readonly DateTimeOffset Now = new(2026,11,18,0,0,0,TimeSpan.Zero);
    private static readonly VerificationActor Original = new("secret-sentinel-issuer",Guid.NewGuid(),"secret-sentinel-author");
    private static readonly JsonParser Parser = new(JsonParser.Settings.Default.WithTypeRegistry(TypeRegistry.FromMessages(
        BatchRespondReportChecksMetadata.Descriptor, BatchRespondReportChecksResponse.Descriptor,
        Google.Rpc.ErrorInfo.Descriptor, Google.Rpc.LocalizedMessage.Descriptor)));
    private static BatchOperationSnapshot Snapshot()
    {
        var request = new BatchRespondRequest(Parent,Guid.NewGuid(),Enumerable.Range(0,2).Select(i => new PreUploadCheckWrite(
            new(PreUploadCheckOperation.Respond,Parent+"/reportChecks/c"+i,"\"AAAAAAAAAAE=\"","版:1","secret-sentinel-comment"),Guid.NewGuid())).ToArray());
        return new(new(1,Name,1,Original,request,request.Requests.Select((w,i)=>new BatchItemJournal(i,w.Command.Name,BatchItemState.Pending)).ToArray()),
            BatchOperationState.Running,Now.AddMinutes(-1),null,Now.AddDays(1),null,null);
    }
    private static BatchItemJournal Success(BatchOperationSnapshot s,int index,long revision=1)
    {
        var c=s.Journal.Request.Requests[index].Command;
        return new(index,c.Name,BatchItemState.Succeeded,Success:new(1,PreUploadCheckOperation.Respond,
            new(c.Name,"verificationPeriods/p115/reportConfigs/r1",c.DataRevision!,revision,CheckProgressState.Completed,
                c.Name+"/responses/"+revision,"\"AAAAAAAAAAI=\""),2,Original,Now.AddSeconds(-20)));
    }
    private static BatchOperationSnapshot Items(BatchOperationSnapshot s,params BatchItemJournal[] items)
        => s with {Journal=s.Journal with{Items=items}};
    private static BatchOperationSnapshot Done(BatchOperationSnapshot s) => s with{State=BatchOperationState.Completed,CompleteTime=Now};

    [Fact]
    public async Task Pending_is_official_operation_with_typed_metadata_and_no_result()
    {
        await using var f=new Fixture();var json=await f.Get();var op=Parse(json);
        Assert.Equal(Name,op.Name);Assert.False(op.Done);Assert.Equal(Operation.ResultOneofCase.None,op.ResultCase);
        Assert.False(json.TryGetProperty("error",out _));Assert.False(json.TryGetProperty("response",out _));
        Assert.False(json.GetProperty("done").GetBoolean());var m=op.Metadata.Unpack<BatchRespondReportChecksMetadata>();
        Assert.Equal(Parent,m.Parent);Assert.Equal(2,m.TotalCount);Assert.Equal(2,m.PendingCount);Assert.Equal(0,m.SucceededCount);Assert.Empty(m.FailedRequests);
        Assert.Equal(new[]{0,1},m.Items.Select(x=>x.Index));Assert.All(m.Items,x=>Assert.Equal(BatchRespondItem.Types.State.Pending,x.State));
        Assert.Equal(Now.AddMinutes(-1),m.CreateTime.ToDateTimeOffset());Assert.Null(m.CompleteTime);
        Assert.Equal(3,f.Source.Calls);Assert.Equal(1,f.Repo.Reads);Assert.Equal(0,f.Repo.Admits);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Partial_and_all_failure_are_normal_done_results_with_original_indexes(bool allFailed)
    {
        await using var f=new Fixture();var s=f.Repo.Saved!;var item=s.Journal.Items[0];
        f.Repo.Saved=Done(Items(s,allFailed?item with{State=BatchItemState.Failed,Failure=BatchItemFailure.Denied}:Success(s,0,long.MaxValue),
            s.Journal.Items[1] with{State=BatchItemState.Failed,Failure=BatchItemFailure.StorageRolledBack}));
        var json=await f.Get();var op=Parse(json);Assert.True(op.Done);Assert.Equal(Operation.ResultOneofCase.Response,op.ResultCase);Assert.Null(op.Error);
        var m=op.Metadata.Unpack<BatchRespondReportChecksMetadata>();Assert.Equal(0,m.PendingCount);Assert.Equal(allFailed?2:1,m.FailedCount);
        var response=op.Response.Unpack<BatchRespondReportChecksResponse>();Assert.Equal(allFailed?0:1,response.SuccessfulResults.Count);
        Assert.Equal(13,m.FailedRequests[1].Code);AssertStatus(m.FailedRequests[1],"BATCH_ITEM_STORAGE_ROLLED_BACK");
        if(!allFailed)
        {
            var row=Assert.Single(response.SuccessfulResults);Assert.Equal(0,row.Index);Assert.Equal(long.MaxValue,row.ReportCheck.ResponseRevision);Assert.Empty(row.ReportCheck.AllowedActions);
            Assert.Equal("9223372036854775807",json.GetProperty("response").GetProperty("successfulResults")[0].GetProperty("reportCheck").GetProperty("responseRevision").GetString());
        }
        else Assert.Equal(7,m.FailedRequests[0].Code);
    }
    [Theory]
    [InlineData(BatchOperationFailureKind.Internal,13,"BATCH_OPERATION_FAILED")]
    [InlineData(BatchOperationFailureKind.Unavailable,14,"BATCH_OPERATION_UNAVAILABLE")]
    [InlineData(BatchOperationFailureKind.CorruptJournal,15,"BATCH_OPERATION_JOURNAL_CORRUPT")]
    public async Task Operation_failure_preserves_known_counts_and_unknown_items(BatchOperationFailureKind kind,int code,string reason)
    {
        await using var f=new Fixture();var s=f.Repo.Saved!;f.Repo.Saved=Items(s,Success(s,0),s.Journal.Items[1] with{State=BatchItemState.Running,AttemptId=Guid.NewGuid()})
            with{State=BatchOperationState.Failed,CompleteTime=Now,Error=new(kind)};
        var json=await f.Get();var op=Parse(json);Assert.True(op.Done);Assert.Equal(Operation.ResultOneofCase.Error,op.ResultCase);Assert.Null(op.Response);
        Assert.Equal(code,op.Error.Code);AssertStatus(op.Error,reason);Assert.False(json.GetProperty("error").TryGetProperty("status",out _));
        var m=op.Metadata.Unpack<BatchRespondReportChecksMetadata>();Assert.Equal(1,m.SucceededCount);Assert.Equal(1,m.PendingCount);Assert.Equal(0,m.FailedCount);Assert.Empty(m.FailedRequests);
        Assert.Equal(BatchRespondItem.Types.State.Running,m.Items[1].State);
    }
    [Theory]
    [InlineData(BatchItemFailure.InvalidRequest,3,"REQUEST_INVALID")]
    [InlineData(BatchItemFailure.Denied,7,"ACCESS_DENIED")]
    [InlineData(BatchItemFailure.AccessUnavailable,14,"ACCESS_SOURCE_UNAVAILABLE")]
    [InlineData(BatchItemFailure.NotFound,5,"RESOURCE_NOT_FOUND")]
    [InlineData(BatchItemFailure.DataUnavailable,14,"REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData(BatchItemFailure.VersionConflict,10,"ETAG_MISMATCH")]
    [InlineData(BatchItemFailure.DataRevisionConflict,9,"DATA_REVISION_CHANGED")]
    [InlineData(BatchItemFailure.RequestIdReused,3,"REQUEST_ID_REUSED")]
    [InlineData(BatchItemFailure.PeriodNotOpen,9,"PERIOD_NOT_OPEN")]
    [InlineData(BatchItemFailure.PeriodClosed,9,"PERIOD_CLOSED")]
    [InlineData(BatchItemFailure.ReportClosed,9,"REPORT_CONFIG_CLOSED")]
    [InlineData(BatchItemFailure.PostUploadPolicyRequired,9,"CHECK_LOCKED")]
    [InlineData(BatchItemFailure.StorageRolledBack,13,"BATCH_ITEM_STORAGE_ROLLED_BACK")]
    public async Task Item_failures_use_canonical_status_inside_any_not_http_codes(BatchItemFailure failure,int code,string reason)
    {
        await using var f=new Fixture();var s=f.Repo.Saved!;f.Repo.Saved=Items(s,s.Journal.Items[0] with{State=BatchItemState.Failed,Failure=failure},s.Journal.Items[1]);
        var op=Parse(await f.Get());Assert.False(op.Done);Assert.Equal(Operation.ResultOneofCase.None,op.ResultCase);
        var m=op.Metadata.Unpack<BatchRespondReportChecksMetadata>();Assert.Equal(1,m.FailedCount);Assert.Equal(1,m.PendingCount);
        var status=Assert.Single(m.FailedRequests).Value;Assert.Equal(code,status.Code);AssertStatus(status,reason);
    }
    [Theory]
    [InlineData(BusinessRole.School)][InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Exact_parent_read_grant_allows_different_author_and_each_role(BusinessRole role)
    {await using var f=new Fixture();f.Source.Grants=[f.Source.Grants[0] with{Role=role}];await f.Get();Assert.NotEqual(Original.Subject,f.Source.LastActor!.Subject);}
    [Theory]
    [InlineData("none")][InlineData("admit")][InlineData("single")][InlineData("other-parent")][InlineData("inactive")][InlineData("school")]
    public async Task Denied_reader_cannot_probe_name_or_query_or_repository(string variant)
    {
        await using var f=new Fixture();var g=f.Source.Grants[0];f.Source.Grants=variant switch
        {"none"=>[],"admit"=>[g with{Operation=VerificationOperation.BatchRespondReportChecks}],"single"=>[g with{Operation=VerificationOperation.RespondReportCheck}],"other-parent"=>[g with{ResourceName=Parent.Replace("s01","s02")}],"inactive"=>[g with{Active=false}],_=>[g]};
        if(variant=="school")f.Source.Schools=["s01","s02"];
        await f.Get(403,"ACCESS_DENIED",query:"?actor=spoof");Assert.Equal(0,f.Repo.Reads);
    }
    [Fact]
    public async Task Anonymous_does_not_access_grants_or_storage()
    {await using var f=new Fixture();f.Client.DefaultRequestHeaders.Authorization=null;await f.Get(401,"IDENTITY_REQUIRED");Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData("?name=other")][InlineData("?actor=spoof")][InlineData("?pageSize=1")]
    public async Task Get_rejects_query_overrides(string query)
    {await using var f=new Fixture();await f.Get(400,"REQUEST_INVALID",query:query);Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData("op_1")][InlineData("OP1")][InlineData("-op1")]
    public async Task Noncanonical_operation_id_is_rejected(string id)
    {await using var f=new Fixture();await f.Get(400,"REQUEST_INVALID",name:Parent+"/operations/"+id);Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Revocation_after_read_hides_result_and_absence(bool missing)
    {await using var f=new Fixture();f.Repo.Missing=missing;f.Repo.After=()=>f.Source.Grants=[];await f.Get(403,"ACCESS_DENIED");Assert.Equal(3,f.Source.Calls);}
    [Theory]
    [InlineData("access",503,"ACCESS_SOURCE_UNAVAILABLE")][InlineData("storage",503,"PERSISTENCE_UNAVAILABLE")]
    [InlineData("missing",404,"RESOURCE_NOT_FOUND")][InlineData("corrupt",503,"BATCH_OPERATION_DATA_UNAVAILABLE")]
    [InlineData("crash",500,"INTERNAL_ERROR")]
    public async Task Read_failures_are_safe_http_errors_distinct_from_operation_error(string kind,int code,string reason)
    {
        await using var f=new Fixture();f.Source.Unavailable=kind=="access";f.Repo.Unavailable=kind=="storage";f.Repo.Missing=kind=="missing";f.Repo.Crash=kind=="crash";
        if(kind=="corrupt")f.Repo.Saved=f.Repo.Saved! with{Journal=f.Repo.Saved!.Journal with{Items=[]}};
        await f.Get(code,reason);
    }
    [Fact]
    public async Task Unconfigured_storage_is_unavailable_without_fallback_or_writes()
    {await using var f=new Fixture(false);await f.Get(503,"PERSISTENCE_UNAVAILABLE");Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData("GET","",true)][InlineData("DELETE","",false)][InlineData("POST",":cancel",false)][InlineData("POST",":wait",false)]
    public async Task Unimplemented_standard_methods_require_current_scope_and_never_mutate(string method,string suffix,bool collection)
    {
        await using var f=new Fixture();using var request=new HttpRequestMessage(new HttpMethod(method),"/v1/"+(collection?Parent+"/operations":Name+suffix));
        using var response=await f.Client.SendAsync(request);await Check(response,501,"METHOD_UNIMPLEMENTED");Assert.Equal(0,f.Repo.Reads);Assert.Equal(0,f.Repo.Admits);
        f.Source.Grants=[];using var denied=await f.Client.SendAsync(new(new HttpMethod(method),request.RequestUri));await Check(denied,403,"ACCESS_DENIED");
    }
    [Fact]
    public async Task Cancellation_reaches_repository_and_next_poll_recovers()
    {
        await using var f=new Fixture();await f.Get();f.Repo.Wait=true;using var cancel=new CancellationTokenSource();
        var pending=f.Client.GetAsync("/v1/"+Name,cancel.Token);await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);await f.Repo.Exited.Task.WaitAsync(TimeSpan.FromSeconds(5));f.Repo.Wait=false;await f.Get();
    }
    private static Operation Parse(JsonElement json) => Parser.Parse<Operation>(json.GetRawText());
    private static void AssertStatus(Google.Rpc.Status status,string reason)
    {
        Assert.False(string.IsNullOrWhiteSpace(status.Message));Assert.Equal(2,status.Details.Count);
        Assert.Equal(reason,status.Details[0].Unpack<Google.Rpc.ErrorInfo>().Reason);Assert.Equal("verification.udb",status.Details[0].Unpack<Google.Rpc.ErrorInfo>().Domain);
        Assert.Equal("zh-TW",status.Details[1].Unpack<Google.Rpc.LocalizedMessage>().Locale);
    }
    private static async Task<JsonElement> Check(HttpResponseMessage response,int status,string? reason)
    {
        var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel",text);Assert.DoesNotContain("attemptId",text);Assert.DoesNotContain("requestIdExpiresAt",text);Assert.DoesNotContain("payloadHash",text);
        using var doc=JsonDocument.Parse(text);var root=doc.RootElement;
        if(reason is not null){var error=root.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}
        return root.Clone();
    }
    private sealed class Clock:TimeProvider{public override DateTimeOffset GetUtcNow()=>Now;}
    private sealed class Repo:IBatchRespondRepository
    {
        public BatchOperationSnapshot? Saved=Snapshot();public int Reads,Admits;public bool Missing,Unavailable,Crash,Wait;public Action? After;
        public TaskCompletionSource Entered=new(TaskCreationOptions.RunContinuationsAsynchronously),Exited=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor,BatchRespondRequest r,CancellationToken ct=default){Admits++;throw new InvalidOperationException("Read must not admit.");}
        public async Task<BatchJournalReadResult> ReadAsync(string name,CancellationToken cancellationToken=default)
        {
            Reads++;if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("secret-sentinel SQL");
            if(Wait){Entered.TrySetResult();try{await Task.Delay(Timeout.InfiniteTimeSpan,cancellationToken);}finally{Exited.TrySetResult();}}
            After?.Invoke();return new(Missing?BatchJournalReadStatus.NotFound:BatchJournalReadStatus.Found,Missing?null:Saved);
        }
    }
    private sealed class Fixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source {get;}=new(){Grants=[new(BusinessRole.School,VerificationOperation.ReadBatchOperation,Parent,true)]};
        public Repo Repo {get;}=new();public HttpClient Client {get;}
        public Fixture(bool repository=true)
        {
            factory=identity.WithWebHostBuilder(b=>b.ConfigureServices(s=>
            {s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(Source);s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(new Clock());if(repository){s.RemoveAll<IBatchRespondRepository>();s.AddSingleton<IBatchRespondRepository>(Repo);}}));
            Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());
        }
        public async Task<JsonElement> Get(int status=200,string? reason=null,string query="",string name=Name)
        {using var response=await Client.GetAsync("/v1/"+name+query);return await Check(response,status,reason);}
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
