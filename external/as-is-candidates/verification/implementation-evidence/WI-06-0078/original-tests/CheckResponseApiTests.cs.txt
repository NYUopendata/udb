using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class CheckResponseApiTests
{
    private const string Parent="verificationPeriods/p115/schoolVerifications/s01/reportChecks/c1";
    private static readonly DateTimeOffset Now=DateTimeOffset.Parse("2026-11-18T09:00:00Z");
    private static readonly VerificationActor Original=new("original-issuer",Guid.Parse("22222222-2222-2222-2222-222222222222"),"disabled-author");
    private static string Name(long revision)=>Parent+"/responses/"+revision.ToString(CultureInfo.InvariantCulture);
    private static CheckResponseView Row(long revision)=>new(Name(revision)," 問題\r\n😀 原文 ","版:007 ' \"",revision,Original,Now.AddDays(-10));
    [Fact]
    public async Task Get_returns_immutable_resource_and_original_author_with_exact_int64_string()
    {
        await using var f=new Fixture();f.Repo.Rows=[Row(long.MaxValue)];f.Repo.LastRevision=long.MaxValue;
        var data=await f.Request(path:"/v1/"+Name(long.MaxValue));
        Assert.Equal(Name(long.MaxValue),data.GetProperty("name").GetString());Assert.Equal("9223372036854775807",data.GetProperty("responseRevision").GetString());
        Assert.Equal(Row(1).Comment,data.GetProperty("comment").GetString());Assert.Equal(Row(1).DataRevision,data.GetProperty("dataRevision").GetString());
        Assert.Equal(Row(1).CreateTime,data.GetProperty("createTime").GetDateTimeOffset());var actor=data.GetProperty("actor");
        Assert.Equal(Original.Issuer,actor.GetProperty("issuer").GetString());Assert.Equal(Original.Subject.ToString("D"),actor.GetProperty("subject").GetString());Assert.Equal(Original.LegacyUserKey,actor.GetProperty("legacyUserKey").GetString());
        Assert.Equal(6,data.EnumerateObject().Count());Assert.Equal(3,actor.EnumerateObject().Count());Assert.Equal(3,f.Source.Calls);Assert.Equal(1,f.Repo.Calls);Assert.Equal("legacy-user-1",f.Source.LastActor!.LegacyUserKey);
    }
    [Theory]
    [InlineData("")][InlineData("responseRevision")][InlineData("responseRevision desc")]
    public async Task List_paginates_numeric_versions_and_keeps_boundary_while_new_responses_arrive(string order)
    {
        await using var f=new Fixture();var query="?pageSize=2&orderBy="+Uri.EscapeDataString(order);var first=await f.Request(list:true,query:query);
        var rows=first.GetProperty("responses").EnumerateArray().ToArray();
        var token=first.GetProperty("nextPageToken").GetString();f.Repo.Rows.Add(Row(5));f.Repo.LastRevision=5;
        var second=await f.Request(list:true,query:query+"&pageToken="+Uri.EscapeDataString(token ?? throw new InvalidOperationException("The first page did not issue a cursor.")));
        Assert.Equal(2,rows.Length);Assert.Equal(order=="responseRevision"?"1":"4",rows[0].GetProperty("responseRevision").GetString());Assert.False(string.IsNullOrEmpty(token));
        Assert.Equal(2,second.GetProperty("responses").GetArrayLength());Assert.Equal("",second.GetProperty("nextPageToken").GetString());
        Assert.DoesNotContain(second.GetProperty("responses").EnumerateArray(),x=>x.GetProperty("responseRevision").GetString()=="5");
        Assert.Equal(4,f.Repo.Window!.UpperRevision);Assert.Equal(2,f.Repo.Window.Limit);Assert.Equal(2,first.EnumerateObject().Count());
    }
    [Theory]
    [InlineData(BusinessRole.School)][InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task Every_role_needs_explicit_history_scope(BusinessRole role)
    {await using var f=new Fixture();f.Source.Grants=[f.Source.Grants[0] with{Role=role}];await f.Request();await f.Request(list:true);}
    [Theory]
    [InlineData("none")][InlineData("current-read")][InlineData("respond")][InlineData("wrong-school")][InlineData("wrong-check")][InlineData("wrong-period")][InlineData("inactive")][InlineData("ambiguous-school")]
    public async Task History_denial_precedes_query_validation_and_repository(string fault)
    {
        await using var f=new Fixture();var grant=f.Source.Grants[0];f.Source.Grants=fault switch
        {"none"=>[],"current-read"=>[grant with{Operation=VerificationOperation.ReadReportCheck}],"respond"=>[grant with{Operation=VerificationOperation.RespondReportCheck}],"wrong-school"=>[grant with{ResourceName=Parent.Replace("s01","s02")}],"wrong-check"=>[grant with{ResourceName=Parent.Replace("c1","c2")}],"wrong-period"=>[grant with{ResourceName=Parent.Replace("p115","p114")}],"inactive"=>[grant with{Active=false}],_=>f.Source.Grants};
        if(fault=="ambiguous-school")f.Source.Schools=["s01","s02"];
        await f.Request(query:"?actor=spoof",status:403,reason:"ACCESS_DENIED");await f.Request(list:true,query:"?pageSize=bad",status:403,reason:"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Unauthenticated_history_reads_never_reach_scope_or_storage(bool list)
    {await using var f=new Fixture();f.Client.DefaultRequestHeaders.Authorization=null;await f.Request(list:list,status:401,reason:"IDENTITY_REQUIRED");Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Revocation_between_http_filter_and_application_stops_storage(bool list)
    {await using var f=new Fixture(revoke:true);await f.Request(list:list,status:403,reason:"ACCESS_DENIED");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(false,false)][InlineData(false,true)][InlineData(true,false)][InlineData(true,true)]
    public async Task Revocation_after_storage_hides_data_and_absence(bool list,bool absent)
    {await using var f=new Fixture();f.Repo.Absent=absent;f.Repo.OnRead=()=>f.Source.Grants=[];await f.Request(list:list,status:403,reason:"ACCESS_DENIED");Assert.Equal(3,f.Source.Calls);}
    [Theory]
    [InlineData("?pageSize=1&pageSize=2")][InlineData("?pageToken=a&pageToken=b")][InlineData("?filter=&filter=")][InlineData("?orderBy=&orderBy=")]
    [InlineData("?actor=spoof")][InlineData("?PageSize=2")][InlineData("?pageSize=bad")][InlineData("?pageSize=2147483648")][InlineData("?pageSize=-1")]
    [InlineData("?filter=state%3DCOMPLETED")][InlineData("?orderBy=name")][InlineData("?pageToken=bad")]
    public async Task Unsupported_or_repeated_list_query_never_reaches_storage(string query)
    {await using var f=new Fixture();await f.Request(list:true,query:query,status:400,reason:"REQUEST_INVALID");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("0")][InlineData("01")][InlineData("-1")][InlineData("9223372036854775808")]
    public async Task Noncanonical_response_revision_rejected(string revision)
    {await using var f=new Fixture();await f.Request(path:"/v1/"+Parent+"/responses/"+revision,status:400,reason:"REQUEST_INVALID");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Invalid_parent_stops_before_authorization(bool list)
    {await using var f=new Fixture();await f.Request(path:"/v1/"+Parent.Replace("p115","INVALID")+"/responses"+(list?"":"/1"),status:400,reason:"REQUEST_INVALID");Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Calls);}
    [Fact]
    public async Task Get_rejects_query_overrides()
    {await using var f=new Fixture();await f.Request(query:"?name=other&actor=spoof",status:400,reason:"REQUEST_INVALID");Assert.Equal(0,f.Repo.Calls);}
    [Theory]
    [InlineData("access",503,"ACCESS_SOURCE_UNAVAILABLE")][InlineData("storage",503,"PERSISTENCE_UNAVAILABLE")]
    [InlineData("missing",404,"RESOURCE_NOT_FOUND")][InlineData("unknown",503,"CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE")]
    [InlineData("old",503,"CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE")][InlineData("crash",500,"INTERNAL_ERROR")]
    public async Task Failures_map_to_safe_standard_errors(string fault,int status,string reason)
    {
        await using var f=new Fixture();f.Source.Unavailable=fault=="access";f.Repo.Unavailable=fault=="storage";f.Repo.Absent=fault=="missing";f.Repo.Crash=fault=="crash";f.Repo.Unknown=fault=="unknown";f.Repo.Old=fault=="old";
        await f.Request(status:status,reason:reason);await f.Request(list:true,status:status,reason:reason);
    }
    [Theory]
    [InlineData(false,true,true,"CHECK_RESPONSE_HISTORY_UNAVAILABLE")][InlineData(true,false,true,"CHECK_RESPONSE_HISTORY_UNAVAILABLE")][InlineData(true,true,false,"PERSISTENCE_UNAVAILABLE")]
    public async Task Explicit_policy_and_storage_are_required(bool progress,bool lists,bool repository,string reason)
    {await using var f=new Fixture(progress:progress,lists:lists,repository:repository);await f.Request(status:503,reason:reason);await f.Request(list:true,status:503,reason:reason);}
    [Fact]
    public async Task Known_empty_history_is_not_missing_parent()
    {await using var f=new Fixture();f.Repo.LastRevision=0;f.Repo.Rows=[];var list=await f.Request(list:true);Assert.Empty(list.GetProperty("responses").EnumerateArray());Assert.Equal("",list.GetProperty("nextPageToken").GetString());await f.Request(status:404,reason:"RESOURCE_NOT_FOUND");}
    [Theory]
    [InlineData(false,400,"REQUEST_INVALID")]
    [InlineData(true,403,"ACCESS_DENIED")]
    public async Task Continuation_token_cannot_change_order_or_bypass_revocation(bool revoke,int status,string reason)
    {
        await using var f=new Fixture();var first=await f.Request(list:true,query:"?pageSize=1");var token=Uri.EscapeDataString(first.GetProperty("nextPageToken").GetString()!);var calls=f.Repo.Calls;
        if(revoke)f.Source.Grants=[];
        await f.Request(list:true,query:"?pageToken="+token+(revoke?"":"&orderBy=responseRevision"),status:status,reason:reason);
        Assert.Equal(calls,f.Repo.Calls);
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Request_cancellation_reaches_history_repository_and_client_recovers(bool list)
    {
        await using var f=new Fixture();await f.Request(list:list);f.Repo.Wait=true;using var cancel=new CancellationTokenSource();
        var request=f.Client.GetAsync("/v1/"+Parent+"/responses"+(list?"":"/1"),cancel.Token);await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));cancel.Cancel();
        var cancellation=await Record.ExceptionAsync(async()=>await request);await f.Repo.Finished.Task.WaitAsync(TimeSpan.FromSeconds(5));f.Repo.Wait=false;
        var recovered=await f.Request(list:list);
        Assert.IsAssignableFrom<OperationCanceledException>(cancellation);Assert.True(recovered.TryGetProperty(list?"responses":"responseRevision",out _));Assert.Equal(3,f.Repo.Calls);
    }
    private sealed class Clock:TimeProvider{public override DateTimeOffset GetUtcNow()=>Now;}
    private sealed class Repo:ICheckResponseReadRepository
    {
        public List<CheckResponseView> Rows=[Row(1),Row(2),Row(3),Row(4)];public long LastRevision=4;public int Calls;public CheckResponseWindow? Window;
        public bool Absent,Unknown,Old,Unavailable,Crash,Wait;public Action? OnRead;
        public TaskCompletionSource Entered=new(TaskCreationOptions.RunContinuationsAsynchronously),Finished=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<CheckResponseReadSnapshot?> ReadAsync(string parent,CheckResponseWindow window,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Calls++;Window=window;OnRead?.Invoke();if(Unavailable)throw new VerificationPersistenceUnavailableException();if(Crash)throw new InvalidOperationException("secret-sentinel SQL");
            if(Wait){Entered.TrySetResult();try{await Task.Delay(Timeout.InfiniteTimeSpan,token);}finally{Finished.TrySetResult();}}
            if(Absent)return null;
            var rows=Rows.Where(x=>window.ExactRevision is {} exact?x.ResponseRevision==exact:x.ResponseRevision<=(window.UpperRevision??LastRevision)&&(window.AfterRevision is null||(window.Descending?x.ResponseRevision<window.AfterRevision:x.ResponseRevision>window.AfterRevision)));
            rows=window.Descending?rows.OrderByDescending(x=>x.ResponseRevision):rows.OrderBy(x=>x.ResponseRevision);
            return new(parent,Unknown?null:"verificationPeriods/p115/reportConfigs/cfg1","first",LastRevision,Old?Now.AddSeconds(-61):Now,rows.Take(window.Limit).ToArray());
        }
    }
    private sealed class SourceWrapper(FakeAccessSource source,bool revoke):IAccessGrantSource
    {public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token){if(revoke&&source.Calls>0)source.Grants=[];return source.ReadAsync(actor,token);}}
    private sealed class Fixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source {get;}=new(){Grants=[new(BusinessRole.School,VerificationOperation.ReadCheckResponseHistory,Parent,true)]};
        public Repo Repo {get;}=new();public HttpClient Client {get;}
        public Fixture(bool progress=true,bool lists=true,bool repository=true,bool revoke=false)
        {
            factory=identity.WithWebHostBuilder(b=>
            {
                b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
                { ["VerificationProgress:Mode"]=progress?"Enabled":"Unconfigured",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",
                  ["VerificationLists:Mode"]=lists?"Enabled":"Unconfigured",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="10",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)) }));
                b.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source,revoke));s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(new Clock());if(repository){s.RemoveAll<ICheckResponseReadRepository>();s.AddSingleton<ICheckResponseReadRepository>(Repo);}});
            });Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());
        }
        public async Task<JsonElement> Request(bool list=false,string query="",int status=200,string? reason=null,string? path=null)
        {
            using var response=await Client.GetAsync((path??"/v1/"+Parent+"/responses"+(list?"":"/1"))+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);
            using var json=JsonDocument.Parse(text);if(reason is not null){var error=json.RootElement.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Equal(status switch{400=>"INVALID_ARGUMENT",401=>"UNAUTHENTICATED",403=>"PERMISSION_DENIED",404=>"NOT_FOUND",503=>"UNAVAILABLE",_=>"INTERNAL"},error.GetProperty("status").GetString());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.LocalizedMessage"&&x.GetProperty("locale").GetString()=="zh-TW");}
            return json.RootElement.Clone();
        }
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
