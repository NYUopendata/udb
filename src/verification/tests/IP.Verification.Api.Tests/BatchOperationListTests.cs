using System.Security.Cryptography;
using System.Text.Json;
using Google.LongRunning;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using IP.Verification.Api.Transport.Protobuf;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class BatchOperationListTests
{
    private const string Parent="verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now=new(2026,11,18,0,0,0,TimeSpan.Zero);
    private static readonly VerificationActor Actor=new("fixture-issuer",Guid.NewGuid(),"school-reader");
    private static BatchOperationSnapshot Row(int i,bool done=false)
    {
        var r=new BatchRespondRequest(Parent,Guid.NewGuid(),[new(new(PreUploadCheckOperation.Respond,Parent+"/reportChecks/c1","\"AAAAAAAAAAE=\"","d1","secret-sentinel"),null)]);
        return new(new(1,Parent+"/operations/op"+i,1,Actor,r,[new(0,r.Requests[0].Command.Name,done?BatchItemState.Failed:BatchItemState.Pending,Failure:done?BatchItemFailure.Denied:null)]),done?BatchOperationState.Completed:BatchOperationState.Running,Now.AddMinutes(-i),done?Now.AddSeconds(-1):null,Now.AddDays(1),null,null);
    }
    private static BatchOperationPosition Position(BatchOperationSnapshot x)=>new(x.CreateTime,x.Journal.Name);
    private static FakeAccessSource Source()=>new(){Grants=[new(BusinessRole.School,VerificationOperation.ReadBatchOperation,Parent,true)]};
    private sealed class Clock:TimeProvider{public DateTimeOffset Time=Now;public override DateTimeOffset GetUtcNow()=>Time;}
    private sealed class Repo:IBatchOperationListRepository
    {
        public List<BatchOperationSnapshot> Rows=[Row(1),Row(2,true),Row(3),Row(4,true),Row(5)];public int Calls;public BatchOperationWindow? Window;
        public bool Missing,Unavailable,Crash,Wait;public Action? After;public Func<BatchOperationListSnapshot,BatchOperationListSnapshot>? Corrupt;
        public TaskCompletionSource Entered=new(TaskCreationOptions.RunContinuationsAsynchronously),Exited=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<BatchOperationListRead> ReadAsync(string parent,BatchOperationWindow window,CancellationToken cancellationToken=default)
        {
            Calls++;Window=window;if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("secret-sentinel");
            if(Wait){Entered.TrySetResult();try{await Task.Delay(Timeout.InfiniteTimeSpan,cancellationToken);}finally{Exited.TrySetResult();}}
            After?.Invoke();if(Missing)return new(BatchJournalReadStatus.NotFound);
            var rows=Rows.Where(x=>(window.Done is null||(x.State!=BatchOperationState.Running)==window.Done)
                &&(window.Upper is null||Position(x).CompareTo(window.Upper)<=0)&&(window.After is null||Position(x).CompareTo(window.After)<0)).OrderByDescending(Position).ToArray();
            var upper=window.Upper??(rows.FirstOrDefault() is {} first?Position(first):null);
            var snapshot=new BatchOperationListSnapshot(parent,upper,rows.Take(window.Limit).ToArray(),rows.Length>window.Limit);
            return new(BatchJournalReadStatus.Found,Corrupt?.Invoke(snapshot)??snapshot);
        }
    }
    private sealed class Fixture
    {
        public FakeAccessSource Access=Source();public Repo Repo=new();public Clock Clock=new();public AesPageTokenCodec Codec=new(RandomNumberGenerator.GetBytes(32));
        public BatchOperationListService Service=>new(new(Access),Repo,Codec,new(2,3,TimeSpan.FromMinutes(5)),Clock);
        public Task<BatchOperationListPage> List(BatchOperationListRequest? request=null,VerificationActor? actor=null,CancellationToken ct=default)=>Service.ListAsync(actor??Actor,request??new(Parent),ct);
    }
    [Fact]
    public async Task Navigation_preserves_original_upper_and_order_across_newer_admission_and_progress()
    {
        var f=new Fixture();var first=await f.List();
        f.Repo.Rows.Add(Row(0) with{CreateTime=Now.AddSeconds(-1)});f.Repo.Rows[2]=Row(3,true);
        var second=await f.List(new(Parent,3,first.NextPageToken));
        Assert.Equal(BatchOperationListOutcome.Success,first.Outcome);Assert.Equal(new[]{"op1","op2"},first.Operations.Select(x=>x.Name.Split('/')[^1]));Assert.NotEmpty(first.NextPageToken);
        Assert.Equal(BatchOperationListOutcome.Success,second.Outcome);Assert.Equal(new[]{"op3","op4","op5"},second.Operations.Select(x=>x.Name.Split('/')[^1]));Assert.True(second.Operations[0].Done);Assert.Empty(second.NextPageToken);Assert.Equal(Position(Row(1)),f.Repo.Window!.Upper);
    }
    [Theory]
    [InlineData("",5)][InlineData("done=true",2)][InlineData(" done = false ",3)]
    public async Task Filter_and_size_follow_current_state_without_reordering(string filter,int count)
    {var f=new Fixture();var page=await f.List(new(Parent,int.MaxValue,Filter:filter));Assert.Equal(BatchOperationListOutcome.Success,page.Outcome);Assert.Equal(Math.Min(3,count),page.Operations.Count);Assert.Equal(3,f.Repo.Window!.Limit);if(filter.Length!=0)Assert.All(page.Operations,x=>Assert.Equal(filter.Contains("true"),x.Done));}
    [Theory]
    [InlineData("actor")][InlineData("issuer")][InlineData("key")][InlineData("parent")][InlineData("filter")][InlineData("tamper")][InlineData("expired")]
    public async Task Cursor_is_bound_to_actor_scope_filter_and_original_expiry(string change)
    {
        var f=new Fixture();var page=await f.List();var calls=f.Repo.Calls;var a=Actor;var request=new BatchOperationListRequest(Parent,2,page.NextPageToken);
        switch(change){case "actor":a=a with{Subject=Guid.NewGuid()};break;case "issuer":a=a with{Issuer="other"};break;case "key":a=a with{LegacyUserKey="other"};break;case "parent":request=request with{Parent=Parent.Replace("p115","p114")};f.Access.Grants=[f.Access.Grants[0] with{ResourceName=request.Parent}];break;case "filter":request=request with{Filter="done=true"};break;case "tamper":request=request with{PageToken="x"+page.NextPageToken};break;case "expired":f.Clock.Time=Now.AddMinutes(5);break;}
        Assert.Equal(BatchOperationListOutcome.InvalidRequest,(await f.List(request,a)).Outcome);Assert.Equal(calls,f.Repo.Calls);
    }
    [Fact]
    public async Task Later_page_does_not_extend_original_expiry()
    {
        var f=new Fixture();var first=await f.List(new(Parent,1));f.Clock.Time=Now.AddMinutes(4);
        var second=await f.List(new(Parent,1,first.NextPageToken));f.Clock.Time=Now.AddMinutes(5);
        var expired=await f.List(new(Parent,1,second.NextPageToken));
        Assert.Equal(BatchOperationListOutcome.Success,first.Outcome);Assert.NotEmpty(first.NextPageToken);
        Assert.Equal(BatchOperationListOutcome.Success,second.Outcome);Assert.NotEmpty(second.NextPageToken);
        Assert.Equal(BatchOperationListOutcome.InvalidRequest,expired.Outcome);
    }
    [Fact]
    public async Task Expiry_during_read_rejects_the_page()
    {
        var f=new Fixture();var first=await f.List(new(Parent,1));
        f.Repo.After=()=>f.Clock.Time=Now.AddMinutes(5);
        var expired=await f.List(new(Parent,1,first.NextPageToken));
        Assert.Equal(BatchOperationListOutcome.Success,first.Outcome);Assert.NotEmpty(first.NextPageToken);
        Assert.Equal(BatchOperationListOutcome.InvalidRequest,expired.Outcome);
    }
    [Theory]
    [InlineData("size")][InlineData("filter")][InlineData("partial")][InlineData("token")]
    public async Task Invalid_or_unimplemented_request_fails_after_authorization_before_storage(string variant)
    {
        var f=new Fixture();var r=variant switch{"size"=>new BatchOperationListRequest(Parent,-1),"filter"=>new(Parent,Filter:"done != true"),"partial"=>new(Parent,ReturnPartialSuccess:true),_=>new(Parent,PageToken:"bad")};
        var authorized=await f.List(r);f.Access.Grants=[];var denied=await f.List(r);
        Assert.Equal(variant=="partial"?BatchOperationListOutcome.Unimplemented:BatchOperationListOutcome.InvalidRequest,authorized.Outcome);
        Assert.Equal(BatchOperationListOutcome.Denied,denied.Outcome);Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Revocation_after_read_hides_data_and_absence(bool missing)
    {var f=new Fixture();f.Repo.Missing=missing;f.Repo.After=()=>f.Access.Grants=[];Assert.Equal(BatchOperationListOutcome.Denied,(await f.List()).Outcome);Assert.Equal(2,f.Access.Calls);}
    [Theory]
    [InlineData("parent")][InlineData("upper")][InlineData("unordered")][InlineData("duplicate")][InlineData("oversize")][InlineData("short-more")][InlineData("corrupt")][InlineData("wrong-filter")]
    public async Task Invalid_page_and_journal_never_become_partial_success(string variant)
    {
        var f=new Fixture();f.Repo.Corrupt=s=>variant switch
        {"parent"=>s with{Parent=Parent.Replace("s01","s02")},"upper"=>s with{Upper=Position(Row(9))},"unordered"=>s with{Operations=s.Operations.Reverse().ToArray()},"duplicate"=>s with{Operations=[s.Operations[0],s.Operations[0]]},"oversize"=>s with{Operations=f.Repo.Rows},"short-more"=>s with{Operations=[]},"corrupt"=>s with{Operations=[s.Operations[0] with{Journal=s.Operations[0].Journal with{Items=[]}},s.Operations[1]]},_=>s with{Operations=[Row(1,true),s.Operations[1]]}};
        Assert.Equal(BatchOperationListOutcome.DataUnavailable,(await f.List(new(Parent,Filter:variant=="wrong-filter"?"done=false":""))).Outcome);
    }
    [Fact]
    public async Task Empty_parent_collection_is_a_successful_empty_page()
    {var f=new Fixture();f.Repo.Rows=[];var result=await f.List();Assert.Equal(BatchOperationListOutcome.Success,result.Outcome);Assert.Empty(result.Operations);Assert.Empty(result.NextPageToken);}
    [Fact]
    public async Task Missing_parent_is_not_an_empty_collection()
    {var f=new Fixture();f.Repo.Missing=true;Assert.Equal(BatchOperationListOutcome.NotFound,(await f.List()).Outcome);}
    [Theory]
    [InlineData("access",BatchOperationListOutcome.AccessUnavailable)][InlineData("storage",BatchOperationListOutcome.PersistenceUnavailable)]
    public async Task Known_outages_are_safe(string source,BatchOperationListOutcome expected)
    {var f=new Fixture();f.Access.Unavailable=source=="access";f.Repo.Unavailable=source=="storage";Assert.Equal(expected,(await f.List()).Outcome);}
    [Fact]
    public async Task Cancellation_before_read_never_enters_repository()
    {
        var f=new Fixture();using var cancel=new CancellationTokenSource();cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>f.List(ct:cancel.Token));Assert.Equal(0,f.Repo.Calls);
    }
    [Fact]
    public async Task Cancellation_during_repository_read_reaches_the_pending_request()
    {
        var f=new Fixture();
        using var running=new CancellationTokenSource();f.Repo.Wait=true;var pending=f.List(ct:running.Token);await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(3));running.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);
    }
    [Fact]
    public async Task Http_returns_official_list_message_with_nested_any_and_next_page()
    {
        await using var f=new HttpFixture();var first=await f.Get("?pageSize=1");var parser=new JsonParser(JsonParser.Settings.Default.WithTypeRegistry(TypeRegistry.FromMessages(BatchRespondReportChecksMetadata.Descriptor,BatchRespondReportChecksResponse.Descriptor,Google.Rpc.ErrorInfo.Descriptor,Google.Rpc.LocalizedMessage.Descriptor)));
        var page=parser.Parse<ListOperationsResponse>(first.GetRawText());
        var second=await f.Get("?pageSize=3&pageToken="+Uri.EscapeDataString(page.NextPageToken));
        Assert.Single(page.Operations);Assert.NotEmpty(page.NextPageToken);Assert.Empty(page.Unreachable);
        Assert.Equal(3,second.GetProperty("operations").GetArrayLength());Assert.Equal(6,f.Access.Calls);
    }
    [Theory]
    [InlineData("?pageSize=-1")][InlineData("?pageSize=2147483648")][InlineData("?pageSize=1&pageSize=2")][InlineData("?pageToken=a&pageToken=b")]
    [InlineData("?filter=&filter=")][InlineData("?returnPartialSuccess=false&returnPartialSuccess=false")][InlineData("?orderBy=name")][InlineData("?name=other")][InlineData("?actor=other")][InlineData("?returnPartialSuccess=1")][InlineData("?filter=state%3DRUNNING")]
    public async Task Http_rejects_unsupported_ambiguous_or_invalid_parameters(string query)
    {await using var f=new HttpFixture();await f.Get(query,400,"REQUEST_INVALID");Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Http_partial_success_is_unimplemented()
    {await using var f=new HttpFixture();await f.Get("?returnPartialSuccess=true",501,"METHOD_UNIMPLEMENTED");Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Http_denial_precedes_partial_success_validation()
    {await using var f=new HttpFixture();f.Access.Grants=[];await f.Get("?returnPartialSuccess=true",403,"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(BusinessRole.School)][InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Http_explicit_parent_scope_allows_each_role(BusinessRole role)
    {await using var f=new HttpFixture();f.Access.Grants=[f.Access.Grants[0] with{Role=role}];await f.Get();}
    [Fact]
    public async Task Http_unconfigured_endpoint_is_unavailable()
    {await using var f=new HttpFixture(lists:false);await f.Get(status:503,reason:"BATCH_OPERATION_LIST_UNAVAILABLE");Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Http_denial_precedes_unconfigured_endpoint_status()
    {await using var f=new HttpFixture(lists:false);f.Access.Grants=[];await f.Get(status:403,reason:"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Http_identity_precedes_unconfigured_endpoint_status()
    {await using var f=new HttpFixture(lists:false);f.Client.DefaultRequestHeaders.Authorization=null;await f.Get(status:401,reason:"IDENTITY_REQUIRED");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("missing",404,"RESOURCE_NOT_FOUND")][InlineData("storage",503,"PERSISTENCE_UNAVAILABLE")][InlineData("access",503,"ACCESS_SOURCE_UNAVAILABLE")][InlineData("crash",500,"INTERNAL_ERROR")]
    public async Task Http_maps_safe_errors(string fault,int status,string reason)
    {await using var f=new HttpFixture();f.Repo.Missing=fault=="missing";f.Repo.Unavailable=fault=="storage";f.Repo.Crash=fault=="crash";f.Access.Unavailable=fault=="access";await f.Get(status:status,reason:reason);}
    private sealed class HttpFixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Access=Source();public Repo Repo=new();public HttpClient Client;
        public HttpFixture(bool lists=true)
        {
            factory=identity.WithWebHostBuilder(b=>
            {b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>{["VerificationLists:Mode"]=lists?"Enabled":"Unconfigured",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="3",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))}));
                b.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(Access);s.RemoveAll<IBatchOperationListRepository>();s.AddSingleton<IBatchOperationListRepository>(Repo);s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(new Clock());});});
            Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());
        }
        public async Task<JsonElement> Get(string query="",int status=200,string? reason=null)
        {
            using var response=await Client.GetAsync("/v1/"+Parent+"/operations"+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);using var doc=JsonDocument.Parse(text);
            if(reason is not null){var error=doc.RootElement.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}
            return doc.RootElement.Clone();
        }
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
