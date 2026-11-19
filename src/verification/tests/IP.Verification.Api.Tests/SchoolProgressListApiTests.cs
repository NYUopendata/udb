using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class SchoolProgressListApiTests
{
    private const string Parent="verificationPeriods/p115";
    private static string Name(int n)=>Parent+"/schoolVerifications/s0"+n;
    private static readonly DateTimeOffset Now=DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    [Fact]
    public async Task Http_list_preserves_all_five_states_get_shape_and_server_actor()
    {
        await using var f=new Fixture(); var body=await f.Get("?pageSize=5&parent=verificationPeriods/other&actor=spoof&school=s99&completedCount=99");
        var rows=body.GetProperty("schoolVerifications").EnumerateArray().ToArray();Assert.Equal(5,rows.Length);
        Assert.Equal(new[]{"NOT_STARTED","IN_PROGRESS","IN_PROGRESS","COMPLETED","NOT_REQUIRED"},rows.Select(x=>x.GetProperty("progressState").GetString()));
        Assert.Equal(new[]{0,4,10,10,0},rows.Select(x=>x.GetProperty("completedCount").GetInt32()));
        Assert.Equal("AWAITING_SIGNATURE",rows[2].GetProperty("signatureState").GetString());Assert.False(rows[4].GetProperty("requiresSignature").GetBoolean());
        Assert.All(rows,x=>{Assert.Equal("11",x.GetProperty("signatureRequirementRevision").GetString());Assert.Equal("2026-11-18T04:00:00Z",x.GetProperty("snapshotTime").GetString());Assert.Equal("WITHIN_CONFIGURED_LIMIT",x.GetProperty("freshness").GetString());Assert.Equal("OPEN",x.GetProperty("periodState").GetString());Assert.Equal("GetSchoolVerification",Assert.Single(x.GetProperty("allowedActions").EnumerateArray()).GetString());});
        Assert.Equal(Name(1),rows[0].GetProperty("name").GetString());Assert.Equal("s01",rows[0].GetProperty("school").GetString());Assert.Equal("",body.GetProperty("nextPageToken").GetString());Assert.False(body.TryGetProperty("totalSize",out _));
        Assert.DoesNotContain("reportChecks",body.ToString());Assert.DoesNotContain("actor",body.ToString());Assert.Equal(3,f.Source.Calls);Assert.Equal("legacy-user-1",f.Source.LastActor!.LegacyUserKey);Assert.Equal(Parent,f.Repo.LastParent);
    }
    [Fact]
    public async Task Pagination_defaults_caps_and_resizes_to_reach_end()
    {
        await using var f=new Fixture();var a=await f.Get();var token=a.GetProperty("nextPageToken").GetString();
        var b=await f.Get("?pageSize=999&pageToken="+token);
        Assert.Equal(2,a.GetProperty("schoolVerifications").GetArrayLength());Assert.False(string.IsNullOrEmpty(token));
        Assert.Equal(new[]{Name(3),Name(4),Name(5)},b.GetProperty("schoolVerifications").EnumerateArray().Select(x=>x.GetProperty("name").GetString()));Assert.Equal("",b.GetProperty("nextPageToken").GetString());
        Assert.Equal(2,f.Repo.Reads);
    }
    [Fact]
    public async Task Saved_cursor_does_not_authorize_after_grant_revocation()
    {
        await using var f=new Fixture();var a=await f.Get();var token=a.GetProperty("nextPageToken").GetString();
        f.Source.Grants=[];await f.Get("?pageToken="+token,403,"ACCESS_DENIED");
        Assert.False(string.IsNullOrEmpty(token));Assert.Equal(1,f.Repo.Reads);
    }
    [Fact]
    public async Task Filter_and_order_return_matching_schools()
    {
        await using var f=new Fixture();var a=await f.Get("?filter="+Uri.EscapeDataString("state = \"IN_PROGRESS\"")+"&orderBy=name%20desc");
        Assert.Equal(new[]{Name(3),Name(2)},a.GetProperty("schoolVerifications").EnumerateArray().Select(x=>x.GetProperty("name").GetString()));
    }
    [Fact]
    public async Task Filter_with_no_matches_returns_empty_page_and_no_cursor()
    {
        await using var f=new Fixture();var b=await f.Get("?filter="+Uri.EscapeDataString("school = \"s01\" AND state = \"COMPLETED\""));
        Assert.Empty(b.GetProperty("schoolVerifications").EnumerateArray());Assert.Equal("",b.GetProperty("nextPageToken").GetString());
    }
    [Theory]
    [InlineData("?pageSize=-1")][InlineData("?pageSize=")][InlineData("?pageSize=2147483648")][InlineData("?pageSize=1.5")][InlineData("?pageSize=%201")]
    [InlineData("?pageSize=1&pageSize=2")][InlineData("?pageToken=&pageToken=x")][InlineData("?filter=&filter=x")][InlineData("?orderBy=name&orderBy=name%20desc")]
    [InlineData("?filter=actor%3Dspoof")][InlineData("?orderBy=unknown")][InlineData("?pageToken=invalid-secret-sentinel")]
    public async Task Invalid_queries_do_not_reach_storage(string query)
    {await using var f=new Fixture();await f.Get(query,400,"REQUEST_INVALID");Assert.Equal(0,f.Repo.Reads);}
    [Theory]
    [InlineData("none",403)][InlineData("other-period",403)][InlineData("read-only",403)][InlineData("inactive",403)][InlineData("outage",503)][InlineData("ambiguous-school",403)]
    public async Task Authorization_precedes_invalid_query_and_source_lookup(string variant,int status)
    {
        await using var f=new Fixture();f.Source.Grants=variant switch {"none"=>[],"other-period"=>[new(BusinessRole.Workgroup,VerificationOperation.ListSchoolVerifications,"verificationPeriods/other",true)],"read-only"=>[new(BusinessRole.Workgroup,VerificationOperation.ReadSchoolProgress,Name(1),true)],"ambiguous-school"=>[new(BusinessRole.School,VerificationOperation.ListSchoolVerifications,Parent,true)],_=>f.Source.Grants};
        f.Source.Active=variant!="inactive";f.Source.Unavailable=variant=="outage";if(variant=="ambiguous-school")f.Source.Schools=["s01","s02"];
        await f.Get("?pageSize=invalid",status,status==503?"ACCESS_SOURCE_UNAVAILABLE":"ACCESS_DENIED");Assert.Equal(0,f.Repo.Reads);
    }
    [Theory]
    [InlineData(BusinessRole.School,1)][InlineData(BusinessRole.DataProvider,5)][InlineData(BusinessRole.Workgroup,5)][InlineData(BusinessRole.SystemAdministrator,5)]
    public async Task Role_does_not_broaden_scope_and_school_remains_own_school(BusinessRole role,int count)
    {await using var f=new Fixture();f.Source.Grants=f.Source.Grants.Select(x=>x with {Role=role}).ToArray();Assert.Equal(count,(await f.Get("?pageSize=5")).GetProperty("schoolVerifications").GetArrayLength());}
    [Fact]
    public async Task Collection_capability_alone_returns_known_empty_scope()
    {await using var f=new Fixture();f.Source.Grants=f.Source.Grants.Where(x=>x.Operation==VerificationOperation.ListSchoolVerifications).ToArray();Assert.Empty((await f.Get()).GetProperty("schoolVerifications").EnumerateArray());Assert.Empty(f.Repo.LastNames!);}
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Revocation_after_filter_or_during_read_is_rechecked(bool duringRead)
    {await using var f=new Fixture(revokeBeforeApplication:!duringRead);if(duringRead)f.Repo.OnRead=()=>f.Source.Grants=[];await f.Get(status:403,reason:"ACCESS_DENIED");Assert.Equal(duringRead?1:0,f.Repo.Reads);}
    [Theory]
    [InlineData("scope")][InlineData("query")][InlineData("roster")]
    public async Task Cursor_binds_current_scope_query_and_roster(string change)
    {
        await using var f=new Fixture();var token=(await f.Get("?pageSize=1")).GetProperty("nextPageToken").GetString();
        if(change=="scope")f.Source.Grants=f.Source.Grants.Where(x=>x.ResourceName!=Name(5)).ToArray();if(change=="roster")f.Repo.Revision="v2";
        await f.Get("?pageToken="+token+(change=="query"?"&orderBy=name%20desc":""),400,"REQUEST_INVALID");
    }
    [Theory]
    [InlineData("unknown")][InlineData("old")][InlineData("signature")]
    public async Task Unknown_or_stale_data_does_not_return_partial_rows(string fault)
    {await using var f=new Fixture();f.Repo.Fault=fault;await f.Get(status:503,reason:"SCHOOL_PROGRESS_DATA_UNAVAILABLE");}
    [Theory]
    [InlineData("progress","SCHOOL_PROGRESS_UNAVAILABLE")][InlineData("pagination","SCHOOL_PROGRESS_UNAVAILABLE")][InlineData("storage","PERSISTENCE_UNAVAILABLE")]
    public async Task Unconfigured_dependencies_are_unavailable_not_an_empty_success(string missing,string reason)
    {await using var f=new Fixture(missing:missing);await f.Get(status:503,reason:reason);}
    [Fact]
    public async Task Unexpected_storage_fault_is_sanitized()
    {await using var f=new Fixture();f.Repo.Fault="crash";await f.Get(status:500,reason:"INTERNAL_ERROR");}
    [Fact]
    public async Task Missing_identity_is_rejected_before_authorization()
    {await using var f=new Fixture();f.Client.DefaultRequestHeaders.Authorization=null;await f.Get(status:401,reason:"IDENTITY_REQUIRED");Assert.Equal(0,f.Source.Calls);Assert.Equal(0,f.Repo.Reads);}
    [Fact]
    public async Task Invalid_parent_is_rejected_before_authorization()
    {await using var f=new Fixture();await f.Get(status:400,reason:"REQUEST_INVALID",parent:"verificationPeriods/INVALID");Assert.Equal(0,f.Source.Calls);}

    private sealed class Clock:TimeProvider{public override DateTimeOffset GetUtcNow()=>Now;}
    private sealed class Repo:ISchoolProgressListRepository
    {
        public int Reads;public string Revision="v1";public string? Fault;public Action? OnRead;public string? LastParent;public IReadOnlyList<string>? LastNames;
        public Task<SchoolProgressListSnapshot?> ReadAsync(string parent,IReadOnlyList<string> names,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();Reads++;LastParent=parent;LastNames=names;OnRead?.Invoke();if(Fault=="crash")throw new InvalidOperationException("secret-sentinel SQL");if(Fault=="unknown")return Task.FromResult<SchoolProgressListSnapshot?>(null);
            var time=Fault=="old"?Now.AddSeconds(-61):Now;var stage=new StageSnapshot(Parent+"/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage-v1",null);
            var rows=Enumerable.Range(1,5).Where(i=>names.Contains(Name(i))).Select(i=>{
                var count=i==5?0:10;var completed=i switch {1=>0,2=>4,5=>0,_=>10};
                var facts=new SchoolProgressFacts(Name(i),11,count,Enumerable.Range(1,count).Select(n=>new ReportProgressFact(Name(i)+"/reportChecks/c"+n,"r"+n,11,n<=completed?CheckProgressState.Completed:CheckProgressState.Pending)).ToArray(),Fault=="signature"&&i==4?null:new(Name(i),11,i==4?11:null));
                return new SchoolProgressListEntry(Name(i),"000"+i,new(facts,"etag-"+i,time,stage));}).ToArray();
            return Task.FromResult<SchoolProgressListSnapshot?>(new(parent,Revision,rows.Length,time,rows));
        }
    }
    private sealed class SourceWrapper(FakeAccessSource source,bool revoke):IAccessGrantSource
    {public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token){if(revoke&&source.Calls>0)source.Grants=[];return source.ReadAsync(actor,token);}}
    private sealed class Fixture:IAsyncDisposable
    {
        private readonly IdentityTestFactory identity=new();private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source{get;}=new(){Grants=[new(BusinessRole.Workgroup,VerificationOperation.ListSchoolVerifications,Parent,true),..Enumerable.Range(1,5).Select(i=>new ResourceGrant(BusinessRole.Workgroup,VerificationOperation.ReadSchoolProgress,Name(i),true))]};
        public Repo Repo{get;}=new();public HttpClient Client{get;}
        public Fixture(string missing="",bool revokeBeforeApplication=false)
        {
            var config=new Dictionary<string,string?>{["VerificationProgress:Mode"]=missing=="progress"?"Unconfigured":"Enabled",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",["VerificationLists:Mode"]=missing=="pagination"?"Unconfigured":"Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="5",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))};
            factory=identity.WithWebHostBuilder(b=>{b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(config));b.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source,revokeBeforeApplication));s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(new Clock());if(missing!="storage"){s.RemoveAll<ISchoolProgressListRepository>();s.AddSingleton<ISchoolProgressListRepository>(Repo);}});});Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());
        }
        public async Task<JsonElement> Get(string query="",int status=200,string? reason=null,string parent=Parent)
        {
            using var response=await Client.GetAsync("/v1/"+parent+"/schoolVerifications"+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);
            using var j=JsonDocument.Parse(text);if(reason is not null){var e=j.RootElement.GetProperty("error");Assert.Equal(status,e.GetProperty("code").GetInt32());Assert.Contains(e.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);Assert.False(j.RootElement.TryGetProperty("schoolVerifications",out _));Assert.DoesNotContain("completedCount",text);}
            return j.RootElement.Clone();
        }
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
