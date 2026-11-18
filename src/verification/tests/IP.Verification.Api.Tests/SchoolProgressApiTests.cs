using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Tests;

public sealed class SchoolProgressApiTests
{
    private const string Name = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T04:00:00Z");
    [Theory]
    [InlineData(0, null, "NOT_STARTED", "AWAITING_CHECKS")]
    [InlineData(4, null, "IN_PROGRESS", "AWAITING_CHECKS")]
    [InlineData(10, null, "IN_PROGRESS", "AWAITING_SIGNATURE")]
    [InlineData(10, 11L, "COMPLETED", "SUBMITTED")]
    public async Task Get_returns_full_school_resource_without_personal_report_details(int completed, long? submitted, string progress, string signature)
    {
        await using var f = new Fixture(); f.Repo.Snapshot = Snapshot(10, completed, submitted);
        var data = await f.Get(query: "?actor=spoof&school=other&completedCount=10&progressState=COMPLETED");
        Assert.Equal(Name, data.GetProperty("name").GetString()); Assert.Equal("s01", data.GetProperty("school").GetString());
        Assert.Equal("\"school-v11\"", data.GetProperty("etag").GetString()); Assert.Equal("11", data.GetProperty("signatureRequirementRevision").GetString());
        Assert.Equal(10, data.GetProperty("totalCount").GetInt32()); Assert.Equal(completed, data.GetProperty("completedCount").GetInt32());
        Assert.Equal(10-completed, data.GetProperty("pendingCount").GetInt32()); Assert.Equal(progress, data.GetProperty("progressState").GetString());
        Assert.Equal(signature, data.GetProperty("signatureState").GetString()); Assert.True(data.GetProperty("requiresSignature").GetBoolean());
        Assert.Equal("OPEN", data.GetProperty("periodState").GetString()); Assert.Equal("WITHIN_CONFIGURED_LIMIT", data.GetProperty("freshness").GetString());
        Assert.Equal("2026-11-18T04:00:00Z", data.GetProperty("snapshotTime").GetString());
        Assert.Equal("GetSchoolVerification", Assert.Single(data.GetProperty("allowedActions").EnumerateArray()).GetString());
        Assert.DoesNotContain("reportChecks", data.ToString()); Assert.DoesNotContain("currentResponse", data.ToString()); Assert.DoesNotContain("actor", data.ToString());
        Assert.Equal(2, f.Source.Calls); Assert.Equal(Name, f.Repo.LastName); Assert.Equal("legacy-user-1", f.Source.LastActor!.LegacyUserKey);
    }
    [Fact]
    public async Task Zero_applicability_is_not_a_color_and_has_no_signature_requirement()
    {
        await using var f = new Fixture(); f.Repo.Snapshot = Snapshot(0,0) with { Facts = Snapshot(0,0).Facts with { Signature = null } };
        var data = await f.Get(); Assert.Equal("NOT_REQUIRED", data.GetProperty("progressState").GetString());
        Assert.Equal("NOT_APPLICABLE", data.GetProperty("signatureState").GetString()); Assert.False(data.GetProperty("requiresSignature").GetBoolean());
        Assert.Equal(0, data.GetProperty("totalCount").GetInt32()); Assert.Empty(data.GetProperty("statusReasons").EnumerateArray());
    }
    [Theory]
    [InlineData(false, "ENDED", "PERIOD_ENDED_INCOMPLETE")]
    [InlineData(true, "NOT_OPEN", "PERIOD_NOT_OPEN")]
    public async Task Period_reason_preserves_unfinished_facts(bool before, string period, string reason)
    {
        await using var f = new Fixture(); f.Repo.Snapshot = Snapshot(10,10) with { FirstStage = new("verificationPeriods/p115/stages/first", before ? Now.AddSeconds(1) : Now.AddDays(-1), before ? Now.AddDays(1) : Now, "stage-v1", null) };
        var data = await f.Get(); Assert.Equal(period, data.GetProperty("periodState").GetString()); Assert.Equal("IN_PROGRESS", data.GetProperty("progressState").GetString());
        Assert.Equal(new[] { "AWAITING_SIGNATURE", reason }, data.GetProperty("statusReasons").EnumerateArray().Select(x => x.GetString()));
    }
    [Fact]
    public async Task Individual_read_grants_do_not_limit_school_counts()
    {
        await using var f = new Fixture(); f.Source.Grants = [..f.Source.Grants, ..Enumerable.Range(1,3).Select(i => new ResourceGrant(BusinessRole.School, VerificationOperation.ReadReportCheck, Name+"/reportChecks/c"+i,true))];
        var data = await f.Get(); Assert.Equal(10, data.GetProperty("totalCount").GetInt32()); Assert.Equal(4, data.GetProperty("completedCount").GetInt32());
    }
    [Theory]
    [InlineData("none",403)]
    [InlineData("other-school",403)]
    [InlineData("other-period",403)]
    [InlineData("report-only",403)]
    [InlineData("inactive",403)]
    [InlineData("outage",503)]
    public async Task Authorization_precedes_existence_and_storage(string variant, int status)
    {
        await using var f = new Fixture(); var g = f.Source.Grants[0]; f.Repo.Snapshot = null;
        f.Source.Grants = variant switch { "none" => [], "other-school" => [g with { ResourceName = Name.Replace("s01","s02") }], "other-period" => [g with { ResourceName = Name.Replace("p115","p114") }], "report-only" => [g with { Operation = VerificationOperation.ReadReportCheck, ResourceName = Name+"/reportChecks/c1" }], _ => [g] };
        f.Source.Active = variant != "inactive"; f.Source.Unavailable = variant == "outage";
        await f.Get(status:status, reason:status==503 ? "ACCESS_SOURCE_UNAVAILABLE" : "ACCESS_DENIED"); Assert.Equal(0,f.Repo.Reads);
    }
    [Theory]
    [InlineData(BusinessRole.School)]
    [InlineData(BusinessRole.DataProvider)]
    [InlineData(BusinessRole.Workgroup)]
    [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Each_role_requires_exact_explicit_school_progress_grant(BusinessRole role)
    { await using var f = new Fixture(); f.Source.Grants = [f.Source.Grants[0] with { Role = role }]; await f.Get(); }
    [Fact]
    public async Task Revoke_between_http_filter_and_application_stops_read()
    { await using var f = new Fixture(revoke:true); await f.Get(status:403,reason:"ACCESS_DENIED"); Assert.Equal(2,f.Source.Calls); Assert.Equal(0,f.Repo.Reads); }
    [Fact]
    public async Task Missing_identity_stops_before_source_and_repository()
    { await using var f = new Fixture(); f.Client.DefaultRequestHeaders.Authorization=null; await f.Get(status:401,reason:"IDENTITY_REQUIRED"); Assert.Equal(0,f.Source.Calls); Assert.Equal(0,f.Repo.Reads); }
    [Fact]
    public async Task Authorized_absence_is_not_unknown_evidence()
    { await using var f = new Fixture(); f.Repo.Snapshot=null; await f.Get(status:404,reason:"RESOURCE_NOT_FOUND"); Assert.Equal(1,f.Repo.Reads); }
    [Theory]
    [InlineData("signature")]
    [InlineData("incomplete")]
    [InlineData("old")]
    [InlineData("future")]
    public async Task Unknown_or_stale_facts_are_unavailable_without_counts(string variant)
    {
        await using var f = new Fixture(); var s=f.Repo.Snapshot!;
        f.Repo.Snapshot=variant switch { "signature" => s with { Facts=s.Facts with { Signature=null } }, "incomplete" => s with { Facts=s.Facts with { ExpectedReportCount=11 } }, "old" => s with { SnapshotTime=Now.AddSeconds(-61) }, _ => s with { SnapshotTime=Now.AddTicks(1) } };
        var data=await f.Get(status:503,reason:"SCHOOL_PROGRESS_DATA_UNAVAILABLE"); Assert.False(data.TryGetProperty("totalCount",out _)); Assert.DoesNotContain("completedCount",data.ToString());
    }
    [Theory]
    [InlineData("policy","SCHOOL_PROGRESS_UNAVAILABLE")]
    [InlineData("storage","PERSISTENCE_UNAVAILABLE")]
    public async Task Missing_configuration_is_not_success(string variant,string reason)
    { await using var f=new Fixture(enabled:variant!="policy",repository:variant!="storage"); await f.Get(status:503,reason:reason); }
    [Fact]
    public async Task Safe_storage_failure_hides_sql_details()
    { await using var f=new Fixture(); f.Repo.Crash=true; await f.Get(status:500,reason:"INTERNAL_ERROR"); }
    [Fact]
    public async Task Invalid_resource_name_is_rejected_before_lookup()
    { await using var f=new Fixture(); await f.Get(path:"/v1/verificationPeriods/INVALID/schoolVerifications/s01",status:400,reason:"REQUEST_INVALID"); Assert.Equal(0,f.Repo.Reads); }
    [Theory]
    [InlineData("Mode","Other")]
    [InlineData("MaximumSnapshotAgeSeconds","0")]
    [InlineData("MaximumSnapshotAgeSeconds","-1")]
    public void Invalid_enabled_policy_refuses_startup(string field,string value)
    { var error=Assert.Throws<OptionsValidationException>(()=>{using var f=new Fixture(setting:new(field,value));}); Assert.DoesNotContain("secret-sentinel",error.Message); }

    private static SchoolProgressReadSnapshot Snapshot(int total,int completed,long? submitted=null)
        => new(new(Name,11,total,Enumerable.Range(1,total).Select(i=>new ReportProgressFact(Name+"/reportChecks/c"+i,"r"+i,11,i<=completed?CheckProgressState.Completed:CheckProgressState.Pending)).ToArray(),new(Name,11,submitted)),"\"school-v11\"",Now,new("verificationPeriods/p115/stages/first",Now.AddDays(-1),Now.AddDays(1),"stage-v1", null));
    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow()=>Now; }
    private sealed class Repo : ISchoolProgressReadRepository
    {
        public SchoolProgressReadSnapshot? Snapshot=SchoolProgressApiTests.Snapshot(10,4); public int Reads; public string? LastName; public bool Crash;
        public Task<SchoolProgressReadSnapshot?> ReadAsync(string name,CancellationToken token)
        { token.ThrowIfCancellationRequested(); Reads++; LastName=name; if(Crash)throw new InvalidOperationException("secret-sentinel SQL"); return Task.FromResult(Snapshot); }
    }
    private sealed class SourceWrapper(FakeAccessSource source,bool revoke) : IAccessGrantSource
    { public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token) { if(revoke&&source.Calls>0)source.Grants=[];return source.ReadAsync(actor,token); } }
    private sealed class Fixture : IAsyncDisposable,IDisposable
    {
        private readonly IdentityTestFactory identity=new(); private readonly WebApplicationFactory<Program> factory;
        public FakeAccessSource Source {get;}=new(){Grants=[new(BusinessRole.School,VerificationOperation.ReadSchoolProgress,Name,true)]}; public Repo Repo {get;}=new(); public HttpClient Client {get;}
        public Fixture(bool enabled=true,bool repository=true,bool revoke=false,KeyValuePair<string,string>? setting=null)
        {
            var config=new Dictionary<string,string?>{["VerificationProgress:Mode"]=enabled?"Enabled":"Unconfigured",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60"};
            if(setting is {} s)config["VerificationProgress:"+s.Key]=s.Value;
            factory=identity.WithWebHostBuilder(b=>{b.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(config));b.ConfigureServices(s=>{
                s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(new SourceWrapper(Source,revoke));s.RemoveAll<TimeProvider>();s.AddSingleton<TimeProvider>(new Clock());
                if(repository){s.RemoveAll<ISchoolProgressReadRepository>();s.AddSingleton<ISchoolProgressReadRepository>(Repo);}
            });});
            try{Client=factory.CreateClient();Client.DefaultRequestHeaders.Authorization=new("Bearer",identity.Token());}catch{factory.Dispose();identity.Dispose();throw;}
        }
        public async Task<JsonElement> Get(string query="",int status=200,string? reason=null,string? path=null)
        {
            using var response=await Client.GetAsync((path??"/v1/"+Name)+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);
            using var json=JsonDocument.Parse(text); if(reason is not null){var error=json.RootElement.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}
            return json.RootElement.Clone();
        }
        public void Dispose(){Client.Dispose();factory.Dispose();identity.Dispose();}
        public async ValueTask DisposeAsync(){Client.Dispose();await factory.DisposeAsync();await identity.DisposeAsync();}
    }
}
