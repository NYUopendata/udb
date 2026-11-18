using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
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

public sealed partial class ReportCheckReadSqlTests
{
    [Fact]
    public async Task Product_list_http_uses_sql_di_and_get_resources_with_resize_and_filter()
    {
        await using var h=await ListHarness.Create();var before=await h.F.Facts();await using var host=new ListCheckHost(h);using var client=host.Client();
        using var first=await client.GetAsync(host.Path+"?pageSize=1");var a=await HttpResult(first,200);var row=Assert.Single(a.GetProperty("reportChecks").EnumerateArray());Assert.Equal(h.Name(3),row.GetProperty("name").GetString());
        var token=a.GetProperty("nextPageToken").GetString();Assert.NotEmpty(token!);
        using var next=await client.GetAsync(host.Path+"?pageSize=999&pageToken="+token);var b=await HttpResult(next,200);Assert.Equal(new[]{h.Name(1),h.Name(2)},b.GetProperty("reportChecks").EnumerateArray().Select(x=>x.GetProperty("name").GetString()));Assert.Equal("",b.GetProperty("nextPageToken").GetString());
        foreach(var item in b.GetProperty("reportChecks").EnumerateArray()) {
            using var get=await client.GetAsync("/v1/"+item.GetProperty("name").GetString());var single=await HttpResult(get,200);Assert.Equal(single.ToString(),item.ToString()); }
        using var filtered=await client.GetAsync(host.Path+"?filter="+Uri.EscapeDataString("state = \"COMPLETED\"")+"&orderBy=name%20desc");var c=await HttpResult(filtered,200);Assert.Equal(h.Name(1),Assert.Single(c.GetProperty("reportChecks").EnumerateArray()).GetProperty("name").GetString());
        using var scope=host.Services.CreateScope();Assert.IsType<SqlReportCheckListRepository>(scope.ServiceProvider.GetRequiredService<IReportCheckListRepository>());
        Assert.Equal(before,await h.F.Facts());Assert.Equal(0,await h.F.Audits());Assert.Equal(0,await h.F.Count("SchoolSignatureEvidence"));
    }
    [Theory]
    [InlineData("catalog")][InlineData("membership")][InlineData("missing-member")][InlineData("display-order")]
    public async Task Product_list_http_unknown_sources_are_safe_errors_not_empty_success(string fault)
    {
        await using var h=await ListHarness.Create();
        if(fault=="membership")await h.F.Execute("UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s01'");
        if(fault=="missing-member")await h.F.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c3'");
        if(fault=="display-order")await h.F.Execute("UPDATE verification.ReportConfig SET DisplayOrder=NULL,CreatedAtUtc=NULL,CatalogRevision=NULL WHERE PeriodId=@p AND ConfigId='cfg1'");
        var before=await h.F.Facts();await using var host=new ListCheckHost(h,unconfiguredCatalog:fault=="catalog");using var client=host.Client();
        using var response=await client.GetAsync(host.Path);var body=await HttpResult(response,503,"REPORT_CHECK_DATA_UNAVAILABLE");Assert.False(body.TryGetProperty("reportChecks",out _));Assert.Equal(before,await h.F.Facts());
    }
    [Fact]
    public async Task Product_list_http_personal_subset_cannot_hide_incomplete_full_membership()
    {
        await using var h=await ListHarness.Create();h.Names=[h.Name(1)];await using var host=new ListCheckHost(h);using var client=host.Client();
        using var ok=await client.GetAsync(host.Path);Assert.Single((await HttpResult(ok,200)).GetProperty("reportChecks").EnumerateArray());
        await h.F.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c3'");
        using var incomplete=await client.GetAsync(host.Path);await HttpResult(incomplete,503,"REPORT_CHECK_DATA_UNAVAILABLE");
    }
    [Fact]
    public async Task Product_list_http_known_zero_keeps_history_and_needs_no_catalog()
    {
        await using var h=await ListHarness.Create();await h.F.Execute("INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,0,SYSUTCDATETIME(),N'set-v2'); UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01'");
        await using var host=new ListCheckHost(h,unconfiguredCatalog:true);using var client=host.Client();using var response=await client.GetAsync(host.Path);
        var body=await HttpResult(response,200);Assert.Empty(body.GetProperty("reportChecks").EnumerateArray());Assert.Equal("",body.GetProperty("nextPageToken").GetString());Assert.Equal(2,await h.F.Count("CheckResponseHistory"));
    }
    [Fact]
    public async Task Product_list_http_catalog_revocation_is_checked_after_sql_read()
    {
        await using var h=await ListHarness.Create();await using var host=new ListCheckHost(h);using var client=host.Client();
        h.Source=(reports,_)=>{host.Grants.Allowed=false;return Task.FromResult<ReportGroupOrderingSnapshot?>(h.DefaultSource(reports));};
        using var denied=await client.GetAsync(host.Path);await HttpResult(denied,403,"ACCESS_DENIED");Assert.Equal(1,h.SourceCalls);
    }
    [Fact]
    public async Task Product_list_http_changed_order_invalidates_cursor_then_restart_reads_current_order()
    {
        await using var h=await ListHarness.Create();await using var host=new ListCheckHost(h);using var client=host.Client();
        using var first=await client.GetAsync(host.Path+"?pageSize=1");var token=(await HttpResult(first,200)).GetProperty("nextPageToken").GetString();
        await h.F.Execute("UPDATE verification.ReportConfig SET DisplayOrder=-1 WHERE PeriodId=@p AND ConfigId='cfg1'");
        using var invalid=await client.GetAsync(host.Path+"?pageToken="+token);await HttpResult(invalid,400,"REQUEST_INVALID");
        using var restart=await client.GetAsync(host.Path+"?pageSize=3");Assert.Equal(h.Name(1),(await HttpResult(restart,200)).GetProperty("reportChecks")[0].GetProperty("name").GetString());
    }
    [Fact]
    public async Task Product_list_http_denied_capability_precedes_wrong_machine_guard()
    {
        await using var h=await ListHarness.Create();await using var host=new ListCheckHost(h,wrongMachine:true);host.Grants.Allowed=false;using var client=host.Client();
        using var response=await client.GetAsync(host.Path);await HttpResult(response,403,"ACCESS_DENIED");Assert.Equal(0,h.SourceCalls);
    }
    [Fact]
    public async Task Product_list_http_two_sql_timeouts_and_same_client_recovery()
    {
        await using var h=await ListHarness.Create();var before=await h.F.Facts();await using var host=new ListCheckHost(h,shortTimeout:true);using var client=host.Client();
        await using(var c=await h.F.Db.OpenAsync())await using(var t=(SqlTransaction)await c.BeginTransactionAsync()) {
            await Hold(c,t,h.F.Period,stage:true);
            try{for(var i=0;i<2;i++){using var response=await client.GetAsync(host.Path);await HttpResult(response,503,"PERSISTENCE_UNAVAILABLE");}}
            finally{await t.RollbackAsync();}
        }
        using var recovered=await client.GetAsync(host.Path);await HttpResult(recovered,200);Assert.Equal(before,await h.F.Facts());
    }
    private sealed class ListCheckHost(ListHarness h,bool shortTimeout=false,bool wrongMachine=false,bool unconfiguredCatalog=false):WebApplicationFactory<Program>
    {
        private readonly RSA key=RSA.Create(2048);private readonly string pageKey=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        public ListHttpGrants Grants{get;}=new(h);public string Path=>"/v1/"+h.F.School+"/reportChecks";
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var sql=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")??"");
            if(shortTimeout){sql.CommandTimeout=1;sql.MaxPoolSize=1;sql.ConnectTimeout=3;sql.ApplicationName="verification-list-http-"+Guid.NewGuid().ToString("N");}
            builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?> {
                ["Identity:Profile"]="Udb",["Identity:Issuer"]="https://identity.example.invalid",["Identity:Audience"]="check-list-sql",["Identity:PublicKeyPem"]=key.ExportSubjectPublicKeyInfoPem(),["Identity:SessionEndpoint"]="https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"]="IsolatedSql",["VerificationPersistence:ConnectionString"]=sql.ConnectionString,["VerificationPersistence:ExpectedMachine"]=wrongMachine?"wrong-machine":Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                ["VerificationProgress:Mode"]="Enabled",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",
                ["VerificationLists:Mode"]="Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="3",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=pageKey
            }));
            builder.ConfigureServices(s=>{
                s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(Grants);
                if(!unconfiguredCatalog){s.RemoveAll<IReportGroupOrderingSource>();s.AddSingleton<IReportGroupOrderingSource>(h);}
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(()=>new CheckSession());
            });
        }
        public HttpClient Client()
        {
            var client=CreateClient();var token=new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid","check-list-sql",
                [new Claim("sub","11111111-1111-1111-1111-111111111111"),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key","http-user")],
                DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256)));
            client.DefaultRequestHeaders.Authorization=new("Bearer",token);return client;
        }
        protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)key.Dispose();}
    }
    private sealed class ListHttpGrants(ListHarness h):IAccessGrantSource
    {
        public bool Allowed=true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken token)=>Allowed?h.ReadAsync(actor,token):Task.FromResult<AccessSnapshot?>(new(actor,true,["s01"],[]));
    }
}
