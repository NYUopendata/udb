using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed partial class SchoolProgressListSqlTests
{
    [Fact]
    public async Task Product_http_di_reads_150_sql_schools_and_matches_get_aggregate()
    {
        await using var f=await Fixture.Create(150);
        await using var host=new ListHost(f.Grants,f.Verifier);
        using var client=host.Client();
        var body=await ReadHttp(client,f.Parent,"?pageSize=200");
        using var single=await client.GetAsync("/v1/"+f.Name(1));
        using var detail=JsonDocument.Parse(await single.Content.ReadAsStringAsync());
        var rows=body.GetProperty("schoolVerifications").EnumerateArray().ToArray();
        var states=rows.Select(x=>x.GetProperty("progressState").GetString()).ToArray();
        var listed=rows.Single(x=>x.GetProperty("name").GetString()==f.Name(1));

        Assert.Equal(HttpStatusCode.OK,single.StatusCode);
        Assert.Equal(150,rows.Length);
        Assert.Equal(150,rows.Select(x=>x.GetProperty("name").GetString()).Distinct().Count());
        Assert.Single(rows.Select(x=>x.GetProperty("snapshotTime").GetString()).Distinct());
        Assert.Equal(30,states.Count(x=>x=="NOT_STARTED"));
        Assert.Equal(60,states.Count(x=>x=="IN_PROGRESS"));
        Assert.Equal(30,states.Count(x=>x=="COMPLETED"));
        Assert.Equal(30,states.Count(x=>x=="NOT_REQUIRED"));
        Assert.Equal(Projection(detail.RootElement),Projection(listed));
        Assert.Equal("",body.GetProperty("nextPageToken").GetString());
        Assert.DoesNotContain("reportChecks",body.ToString());
    }

    private static ProgressProjection Projection(JsonElement value) => new(
        value.GetProperty("etag").GetString()!,
        value.GetProperty("totalCount").GetInt32(),
        value.GetProperty("completedCount").GetInt32(),
        value.GetProperty("pendingCount").GetInt32(),
        value.GetProperty("progressState").GetString()!,
        value.GetProperty("signatureState").GetString()!,
        value.GetProperty("signatureRequirementRevision").GetString()!);

    private sealed record ProgressProjection(string ETag,int TotalCount,int CompletedCount,int PendingCount,
        string ProgressState,string SignatureState,string SignatureRequirementRevision);
    [Fact]
    public async Task Product_http_sql_pages_resize_and_invalidate_after_roster_change()
    {
        await using var f=await Fixture.Create();await using var host=new ListHost(f.Grants,f.Verifier);using var client=host.Client();
        var first=await ReadHttp(client,f.Parent,"?pageSize=1");var token=first.GetProperty("nextPageToken").GetString();
        var next=await ReadHttp(client,f.Parent,"?pageSize=200&pageToken="+token);
        await f.Execute("UPDATE verification.PeriodSchoolRosterMember SET StatisticalCode=N'0099' WHERE PeriodId=@p AND SchoolId='s005'");
        await ReadHttp(client,f.Parent,"?pageToken="+token,400,"REQUEST_INVALID");

        Assert.False(string.IsNullOrEmpty(token));
        Assert.Equal(4,next.GetProperty("schoolVerifications").GetArrayLength());
        Assert.Equal("",next.GetProperty("nextPageToken").GetString());
    }
    [Fact]
    public async Task Product_http_sql_filters_in_progress_schools_in_name_order()
    {
        await using var f=await Fixture.Create();
        await using var host=new ListHost(f.Grants,f.Verifier);
        using var client=host.Client();
        var filtered=await ReadHttp(client,f.Parent,"?filter="+Uri.EscapeDataString("state = \"IN_PROGRESS\"")+"&orderBy=name%20desc");

        Assert.Equal(new[]{f.Name(3),f.Name(2)},filtered.GetProperty("schoolVerifications").EnumerateArray().Select(x=>x.GetProperty("name").GetString()));
    }
    [Fact]
    public async Task Product_http_uses_current_school_scope_and_rechecks_revocation()
    {
        await using var f=await Fixture.Create();f.Grants.Names=[f.Name(2)];await using var host=new ListHost(f.Grants,f.Verifier);using var client=host.Client();
        var row=Assert.Single((await ReadHttp(client,f.Parent)).GetProperty("schoolVerifications").EnumerateArray());Assert.Equal(f.Name(2),row.GetProperty("name").GetString());Assert.Equal(10,row.GetProperty("totalCount").GetInt32());
        f.Verifier.OnVerify=_=>{f.Grants.CollectionAllowed=false;return Task.CompletedTask;};await ReadHttp(client,f.Parent,status:403,reason:"ACCESS_DENIED");
    }
    [Theory]
    [InlineData("roster")][InlineData("signature")][InlineData("verifier")]
    public async Task Product_http_refuses_unknown_sql_facts_and_unconfigured_external_evidence(string missing)
    {
        await using var f=await Fixture.Create();if(missing=="roster")await f.Execute("DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p AND SchoolId='s005'");if(missing=="signature")await f.Execute("UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p AND SchoolId='s004'");
        await using var host=new ListHost(f.Grants,missing=="verifier"?null:f.Verifier);using var client=host.Client();await ReadHttp(client,f.Parent,status:503,reason:"SCHOOL_PROGRESS_DATA_UNAVAILABLE");
    }
    [Fact]
    public async Task Product_http_distinguishes_known_empty_roster_from_missing_roster()
    {
        await using var f=await Fixture.Create(0);await using var host=new ListHost(f.Grants,f.Verifier);using var client=host.Client();
        var body=await ReadHttp(client,f.Parent);Assert.Empty(body.GetProperty("schoolVerifications").EnumerateArray());Assert.Equal("",body.GetProperty("nextPageToken").GetString());
        await f.Execute(Fixture.DeleteRoster);await ReadHttp(client,f.Parent,status:503,reason:"SCHOOL_PROGRESS_DATA_UNAVAILABLE");
    }
    [Fact]
    public async Task Product_http_sql_timeout_uses_safe_503_then_same_client_recovers()
    {
        await using var f=await Fixture.Create();await using var host=new ListHost(f.Grants,f.Verifier,shortTimeout:true);using var client=host.Client();
        await using(var c=await f.Db.OpenAsync())await using(var t=(SqlTransaction)await c.BeginTransactionAsync())
        {
            await HoldRoster(c,t,f.Period);
            try
            {
                await ReadHttp(client,f.Parent,status:503,reason:"PERSISTENCE_UNAVAILABLE");
                await ReadHttp(client,f.Parent,status:503,reason:"PERSISTENCE_UNAVAILABLE");
            }
            finally{await t.RollbackAsync();}
        }
        var callsAfterFailures=f.Verifier.Calls;
        var recovered=await ReadHttp(client,f.Parent,"?pageSize=200");
        Assert.Equal(0,callsAfterFailures);
        Assert.Equal(5,recovered.GetProperty("schoolVerifications").GetArrayLength());
    }
    private static async Task<JsonElement> ReadHttp(HttpClient client,string parent,string query="",int status=200,string? reason=null)
    {
        using var response=await client.GetAsync("/v1/"+parent+"/schoolVerifications"+query);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("secret-sentinel",text);Assert.DoesNotContain("SqlException",text);Assert.DoesNotContain("Password",text);
        using var json=JsonDocument.Parse(text);if(reason is not null){var e=json.RootElement.GetProperty("error");Assert.Equal(status,e.GetProperty("code").GetInt32());Assert.Contains(e.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);Assert.DoesNotContain("completedCount",text);Assert.False(json.RootElement.TryGetProperty("schoolVerifications",out _));}return json.RootElement.Clone();
    }
    private sealed class ListHost(Grants grants,ISignatureEvidenceVerifier? verifier,bool shortTimeout=false):WebApplicationFactory<Program>
    {
        private readonly RSA key=RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")??"");
            if(shortTimeout){connection.CommandTimeout=1;connection.MaxPoolSize=1;connection.ConnectTimeout=3;connection.ApplicationName="verification-list-http-fault-test";}
            builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
            {
                ["Identity:Profile"]="Udb",["Identity:Issuer"]="https://identity.example.invalid",["Identity:Audience"]="list-sql",["Identity:PublicKeyPem"]=key.ExportSubjectPublicKeyInfoPem(),["Identity:SessionEndpoint"]="https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"]="IsolatedSql",["VerificationPersistence:ConnectionString"]=connection.ConnectionString,["VerificationPersistence:ExpectedMachine"]=Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                ["VerificationProgress:Mode"]="Enabled",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",
                ["VerificationLists:Mode"]="Enabled",["VerificationLists:DefaultPageSize"]="50",["VerificationLists:MaximumPageSize"]="200",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            }));
            builder.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(grants);if(verifier is not null){s.RemoveAll<ISignatureEvidenceVerifier>();s.AddSingleton(verifier);}s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(()=>new Session());});
        }
        public HttpClient Client()
        {
            var c=CreateClient();var token=new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid","list-sql",[new Claim("sub","11111111-1111-1111-1111-111111111111"),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key","list-user")],DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256)));
            c.DefaultRequestHeaders.Authorization=new("Bearer",token);return c;
        }
        protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)key.Dispose();}
        private sealed class Session:HttpMessageHandler{protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));}
    }
}
