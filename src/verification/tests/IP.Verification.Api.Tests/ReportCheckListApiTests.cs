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

public sealed class ReportCheckListApiTests
{
    private const string Parent="verificationPeriods/p115/schoolVerifications/s01";
    private const string Period="verificationPeriods/p115";
    private static string Name(int n)=>Parent+"/reportChecks/c"+n;
    private static readonly DateTimeOffset Now=DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    [Fact]
    public async Task List_http_preserves_get_shape_effective_states_and_verified_actor()
    {
        await using var f=new Fixture();var data=await f.Get("?pageSize=3");var rows=data.GetProperty("reportChecks").EnumerateArray().ToArray();
        Assert.Equal(new[]{Name(3),Name(2),Name(1)},rows.Select(x=>x.GetProperty("name").GetString()));
        Assert.Equal(new[]{"RECHECK_REQUIRED","PENDING","COMPLETED"},rows.Select(x=>x.GetProperty("state").GetString()));
        Assert.Equal(Name(1)+"/responses/9223372036854775807",rows[2].GetProperty("currentResponse").GetString());
        Assert.Equal("9223372036854775807",rows[2].GetProperty("responseRevision").GetString());
        Assert.Equal("版:007 ' \"",rows[2].GetProperty("dataRevision").GetString());
        Assert.All(rows,x=>{Assert.Equal("first",x.GetProperty("section").GetString());Assert.Equal("GetReportCheck",Assert.Single(x.GetProperty("allowedActions").EnumerateArray()).GetString());});
        Assert.False(rows[0].TryGetProperty("currentResponse",out _));Assert.False(rows[1].TryGetProperty("currentResponse",out _));
        Assert.Equal("",data.GetProperty("nextPageToken").GetString());Assert.Equal(2,data.EnumerateObject().Count());
        Assert.DoesNotContain("membership",data.ToString());Assert.DoesNotContain("actor",data.ToString());Assert.Equal(Parent,f.Repo.LastParent);
        Assert.Equal(3,f.Source.Calls);Assert.Equal("legacy-user-1",f.Source.LastActor!.LegacyUserKey);
    }
    [Fact]
    public async Task List_http_default_size_and_resized_next_page_use_the_same_collection()
    {
        await using var f=new Fixture();var first=await f.Get();var token=first.GetProperty("nextPageToken").GetString();
        var rest=await f.Get("?pageSize=999&pageToken="+token);
        Assert.Equal(2,first.GetProperty("reportChecks").GetArrayLength());Assert.NotEmpty(token!);
        Assert.Equal(Name(1),Assert.Single(rest.GetProperty("reportChecks").EnumerateArray()).GetProperty("name").GetString());Assert.Equal("",rest.GetProperty("nextPageToken").GetString());
    }
    [Fact]
    public async Task List_http_filter_and_order_use_the_same_collection()
    {
        await using var f=new Fixture();
        var filtered=await f.Get("?filter="+Uri.EscapeDataString("section = \"first\" AND state = \"PENDING\"")+"&orderBy=name%20desc");
        var empty=await f.Get("?filter="+Uri.EscapeDataString("reportConfig = \"verificationPeriods/other/reportConfigs/cfg1\""));Assert.Empty(empty.GetProperty("reportChecks").EnumerateArray());
        Assert.Equal(Name(2),Assert.Single(filtered.GetProperty("reportChecks").EnumerateArray()).GetProperty("name").GetString());
    }
    [Theory]
    [InlineData("?pageSize=-1")][InlineData("?pageSize=")][InlineData("?pageSize=2147483648")][InlineData("?pageSize=1.5")][InlineData("?pageSize=%201")]
    [InlineData("?pageSize=1&pageSize=2")][InlineData("?pageToken=&pageToken=x")][InlineData("?filter=&filter=x")][InlineData("?orderBy=name&orderBy=name%20desc")]
    [InlineData("?filter=unknown")][InlineData("?filter=section%20%3D%20%22second%22")][InlineData("?orderBy=unknown")][InlineData("?pageToken=secret-sentinel")]
    [InlineData("?parent=verificationPeriods/other")][InlineData("?actor=spoof&school=s02")][InlineData("?state=COMPLETED")]
    public async Task List_http_invalid_or_duplicate_query_never_reaches_storage(string query)
    {await using var f=new Fixture();await f.Get(query,400,"REQUEST_INVALID");Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData("none",403)][InlineData("read-only",403)][InlineData("other-school",403)][InlineData("other-period",403)][InlineData("inactive",403)][InlineData("outage",503)][InlineData("ambiguous",403)]
    public async Task List_http_authorization_precedes_invalid_query_and_storage(string variant,int status)
    {
        await using var f=new Fixture();var g=f.Source.Grants[0];f.Source.Grants=variant switch {
            "none"=>[],"read-only"=>f.Source.Grants.Skip(1).ToArray(),"other-school"=>[g with{ResourceName=Parent.Replace("s01","s02")}],
            "other-period"=>[g with{ResourceName=Parent.Replace("p115","p114")}],_=>f.Source.Grants};
        f.Source.Active=variant!="inactive";f.Source.Unavailable=variant=="outage";if(variant=="ambiguous")f.Source.Schools=["s01","s02"];
        await f.Get("?pageSize=invalid",status,status==503?"ACCESS_SOURCE_UNAVAILABLE":"ACCESS_DENIED");Assert.Equal(0,f.Repo.Reads);
    }
    [Theory]
    [InlineData(BusinessRole.School)][InlineData(BusinessRole.DataProvider)][InlineData(BusinessRole.Workgroup)][InlineData(BusinessRole.SystemAdministrator)]
    public async Task List_http_roles_still_require_individual_read_intersection(BusinessRole role)
    {
        await using var f=new Fixture();f.Source.Grants=[new(role,VerificationOperation.ListReportChecks,Parent,true),new(role,VerificationOperation.ReadReportCheck,Name(1),true),new(role,VerificationOperation.ReadReportCheck,Name(2).Replace("s01","s02"),true)];
        Assert.Equal(Name(1),Assert.Single((await f.Get()).GetProperty("reportChecks").EnumerateArray()).GetProperty("name").GetString());Assert.Equal(new[]{Name(1)},f.Repo.LastNames);
    }
    [Fact]
    public async Task List_http_empty_read_scope_returns_no_rows()
    {
        await using var f=new Fixture();f.Source.Grants=[f.Source.Grants[0]];Assert.Empty((await f.Get()).GetProperty("reportChecks").EnumerateArray());Assert.Equal(1,f.Repo.Reads);
    }
    [Fact]
    public async Task List_http_empty_read_scope_still_validates_membership_metadata()
    {
        await using var f=new Fixture();f.Source.Grants=[f.Source.Grants[0]];f.Repo.Fault="unknown";
        await f.Get(status:503,reason:"REPORT_CHECK_DATA_UNAVAILABLE");Assert.Equal(1,f.Repo.Reads);
    }
    [Theory]
    [InlineData("filter")][InlineData("scope")][InlineData("ordering")][InlineData("expired")]
    public async Task List_http_cursor_rejects_context_changes(string change)
    {
        await using var f=new Fixture();var token=(await f.Get("?pageSize=1")).GetProperty("nextPageToken").GetString();
        if(change=="scope")f.Source.Grants=f.Source.Grants.Where(x=>x.ResourceName!=Name(1)).ToArray();
        if(change=="ordering")f.Repo.OrderingRevision="v2";if(change=="expired")f.Clock.Value=Now.AddMinutes(6);
        await f.Get("?pageToken="+token+(change=="filter"?"&filter="+Uri.EscapeDataString("state = \"PENDING\""):""),400,"REQUEST_INVALID");
    }
    [Theory]
    [InlineData("before")][InlineData("after")][InlineData("absent")][InlineData("scope")]
    public async Task List_http_reauthorizes_after_filter_and_after_repository(string variant)
    {
        await using var f=new Fixture(revoke:variant=="before");
        if(variant!="before")f.Repo.OnRead=()=>f.Source.Grants=variant=="scope"?f.Source.Grants.Where(x=>x.ResourceName!=Name(1)).ToArray():[];
        if(variant=="absent")f.Repo.Fault="absent";
        await f.Get(status:variant=="scope"?400:403,reason:variant=="scope"?"REQUEST_INVALID":"ACCESS_DENIED");Assert.Equal(variant=="before"?0:1,f.Repo.Reads);
    }
    [Theory]
    [InlineData("absent",404,"RESOURCE_NOT_FOUND")][InlineData("unknown",503,"REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData("old",503,"REPORT_CHECK_DATA_UNAVAILABLE")][InlineData("storage",503,"PERSISTENCE_UNAVAILABLE")][InlineData("crash",500,"INTERNAL_ERROR")]
    public async Task List_http_safe_errors_never_disclose_partial_rows(string fault,int status,string reason)
    {await using var f=new Fixture();f.Repo.Fault=fault;var body=await f.Get(status:status,reason:reason);Assert.False(body.TryGetProperty("reportChecks",out _));}
    [Theory]
    [InlineData("progress","REPORT_CHECK_UNAVAILABLE")][InlineData("pagination","REPORT_CHECK_UNAVAILABLE")][InlineData("storage","PERSISTENCE_UNAVAILABLE")]
    public async Task List_http_unconfigured_dependencies_fail_closed(string missing,string reason)
    {await using var f=new Fixture(missing:missing);await f.Get(status:503,reason:reason);}
    [Fact]
    public async Task List_http_invalid_parent_stops_before_sources()
    {
        await using var f=new Fixture();await f.Get(parent:Parent.Replace("p115","INVALID"),status:400,reason:"REQUEST_INVALID");Assert.Equal(0,f.Source.Calls);
    }
    [Fact]
    public async Task List_http_missing_identity_stops_before_sources()
    {
        await using var f=new Fixture();f.Client.DefaultRequestHeaders.Authorization=null;
        await f.Get(status:401,reason:"IDENTITY_REQUIRED");Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Reads);
    }
    [Fact]
    public async Task List_http_cancellation_reaches_repository_and_same_client_recovers()
    {
        await using var f=new Fixture();f.Repo.WaitForCancellation=true;using var cancel=new CancellationTokenSource();
        var read=f.Client.GetAsync("/v1/"+Parent+"/reportChecks",cancel.Token);await f.Repo.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));cancel.Cancel();
        var cancellation=await Record.ExceptionAsync(async()=>await read);await f.Repo.Finished.Task.WaitAsync(TimeSpan.FromSeconds(5));
        f.Repo.WaitForCancellation=false;var recovered=await f.Get();
        Assert.IsAssignableFrom<OperationCanceledException>(cancellation);Assert.NotEmpty(recovered.GetProperty("reportChecks").EnumerateArray());Assert.Equal(2,f.Repo.Reads);
    }

    private sealed class Clock:TimeProvider {public DateTimeOffset Value=Now;public override DateTimeOffset GetUtcNow()=>Value;}
    private sealed class Repo:IReportCheckListRepository
    {
        public int Reads;public string? LastParent;public IReadOnlyList<string>? LastNames;public string? Fault;public string OrderingRevision="v1";public Action? OnRead;
        public bool WaitForCancellation;public TaskCompletionSource Entered{get;}=new(TaskCreationOptions.RunContinuationsAsynchronously);public TaskCompletionSource Finished{get;}=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<ReportCheckListSnapshot?> ReadAsync(string parent,IReadOnlyList<string> names,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Reads++;LastParent=parent;LastNames=names;OnRead?.Invoke();
            if(WaitForCancellation){Entered.TrySetResult();try{await Task.Delay(Timeout.Infinite,token);}finally{Finished.TrySetResult();}}
            if(Fault=="crash")throw new InvalidOperationException("secret-sentinel SQL");if(Fault=="storage")throw new VerificationPersistenceUnavailableException();if(Fault=="absent")return null;
            var rows=Enumerable.Range(1,3).Where(i=>names.Contains(Name(i))).Select(i=>{
                var completed=i!=2;var rev=i==1?long.MaxValue:completed?1:0;var data=i==3?"new-data":"版:007 ' \"";
                return new ReportCheckListEntry(new(Name(i),"r"+i,data,rev,completed?rev:null,completed?"COMPLETED":"PENDING","\"check-"+i+"\"",11),
                    new(Period+"/reportConfigs/cfg"+i,"r"+i,"first","OPEN","cfg"+i,null),completed?new(Name(i),rev,"版:007 ' \"",Now.AddMinutes(-1)):null,i==1?2:1,i==2?20:10);}).ToArray();
            return new(parent,11,new(Period+"/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage",null),
                Fault=="unknown"?null:new(1,3,[Name(1),Name(2),Name(3)],"set-v1",Now.AddDays(-1)),OrderingRevision,Fault=="old"?Now.AddMinutes(-2):Now,rows);
        }
    }
    private sealed class SourceWrapper(FakeAccessSource source,bool revoke):IAccessGrantSource
    {public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token){if(revoke&&source.Calls>0)source.Grants=[];return source.ReadAsync(actor,token);}}
    private sealed class Fixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source{get;}=new(){Grants=[new(BusinessRole.School,VerificationOperation.ListReportChecks,Parent,true),..Enumerable.Range(1,3).Select(i=>new ResourceGrant(BusinessRole.School,VerificationOperation.ReadReportCheck,Name(i),true))]};
        public Repo Repo{get;}=new();public Clock Clock{get;}=new();public HttpClient Client{get;}
        public Fixture(string missing="",bool revoke=false)
        {
            var config=new Dictionary<string,string?>{["VerificationProgress:Mode"]=missing=="progress"?"Unconfigured":"Enabled",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",["VerificationLists:Mode"]=missing=="pagination"?"Unconfigured":"Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="3",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))};
            factory=identity.WithWebHostBuilder(b=>{b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(config));b.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source,revoke));s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(Clock);if(missing!="storage"){s.RemoveAll<IReportCheckListRepository>();s.AddSingleton<IReportCheckListRepository>(Repo);}});});
            Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());
        }
        public async Task<JsonElement> Get(string query="",int status=200,string? reason=null,string parent=Parent)
        {
            using var response=await Client.GetAsync("/v1/"+parent+"/reportChecks"+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);
            using var j=JsonDocument.Parse(text);if(reason is not null){var e=j.RootElement.GetProperty("error");Assert.Equal(status,e.GetProperty("code").GetInt32());Assert.Contains(e.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}
            return j.RootElement.Clone();
        }
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
