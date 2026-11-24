using System.IdentityModel.Tokens.Jwt;
using System.Net;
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
    public async Task ProductHistory_http_real_response_and_withdrawal_preserve_original_authors_and_removed_history()
    {
        await using var f=await Fixture.Create();var access=new CommandAccess(f.Name);await using var host=new HistoryHttpHost(f,access);using var original=host.Client();var request=await f.Write();
        request=request with{Command=request.Command with{Comment=" 原問題\r\n😀 "}};var first=await CheckHttp(original,request);
        var colleague=Guid.NewGuid();using var reader=host.Client(colleague,"school-colleague");await CheckHttp(reader,await f.Write());
        access.Operation=VerificationOperation.WithdrawReportCheck;await CheckHttp(reader,await f.Write(PreUploadCheckOperation.Withdraw));
        access.Operation=VerificationOperation.ReadCheckResponseHistory;
        var old=await HistoryHttp(reader,first.GetProperty("currentResponse").GetString()!);
        using(var scope=host.Services.CreateScope())Assert.IsType<SqlCheckResponseReadRepository>(scope.ServiceProvider.GetRequiredService<ICheckResponseReadRepository>());
        Assert.Equal(" 原問題\r\n😀 ",old.GetProperty("comment").GetString());Assert.Equal(f.Actor.Subject.ToString("D"),old.GetProperty("actor").GetProperty("subject").GetString());
        Assert.Equal(f.Actor.LegacyUserKey,old.GetProperty("actor").GetProperty("legacyUserKey").GetString());Assert.Equal("https://identity.example.invalid",old.GetProperty("actor").GetProperty("issuer").GetString());
        await f.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c1'; UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=1 WHERE PeriodId=@p; UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p");
        var before=await f.Facts();var list=await HistoryHttp(reader,f.Name+"/responses");var rows=list.GetProperty("responses").EnumerateArray().ToArray();
        Assert.Equal(2,rows.Length);Assert.Equal("2",rows[0].GetProperty("responseRevision").GetString());Assert.Equal(colleague.ToString("D"),rows[0].GetProperty("actor").GetProperty("subject").GetString());Assert.Equal("",rows[0].GetProperty("comment").GetString());
        Assert.Equal(old.ToString(),rows[1].ToString());Assert.Equal(old.ToString(),(await HistoryHttp(reader,HistoryName(f,1))).ToString());Assert.Equal(before,await f.Facts());
        Assert.Equal(2,await f.Count("CheckResponseHistory"));Assert.Equal(3,await f.Audits());
    }
    [Fact]
    public async Task ProductHistory_http_pagination_keeps_first_boundary_after_new_http_response()
    {
        await using var f=await Fixture.Create();var access=new CommandAccess(f.Name);await using var host=new HistoryHttpHost(f,access);using var client=host.Client();
        for(var i=0;i<4;i++)await CheckHttp(client,await f.Write());access.Operation=VerificationOperation.ReadCheckResponseHistory;
        var first=await HistoryHttp(client,f.Name+"/responses?pageSize=2");var token=first.GetProperty("nextPageToken").GetString();Assert.False(string.IsNullOrEmpty(token));
        access.Operation=VerificationOperation.RespondReportCheck;await CheckHttp(client,await f.Write());access.Operation=VerificationOperation.ReadCheckResponseHistory;
        var second=await HistoryHttp(client,f.Name+"/responses?pageSize=3&pageToken="+Uri.EscapeDataString(token!));Assert.Equal(new[]{"2","1"},second.GetProperty("responses").EnumerateArray().Select(x=>x.GetProperty("responseRevision").GetString()));Assert.Equal("",second.GetProperty("nextPageToken").GetString());
        Assert.Equal("5",(await HistoryHttp(client,HistoryName(f,5))).GetProperty("responseRevision").GetString());
        await HistoryHttp(client,f.Name+"/responses?orderBy=responseRevision&pageToken="+Uri.EscapeDataString(token!),400,"REQUEST_INVALID");
    }
    [Fact]
    public async Task ProductHistory_http_known_empty_missing_parent_and_future_response_are_distinct()
    {
        await using var f=await Fixture.Create();var access=new CommandAccess(f.Name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access);using var client=host.Client();
        var list=await HistoryHttp(client,f.Name+"/responses");Assert.Empty(list.GetProperty("responses").EnumerateArray());await HistoryHttp(client,HistoryName(f,1),404,"RESOURCE_NOT_FOUND");
        await HistoryHttp(client,f.Name.Replace("/s1/","/s2/")+"/responses",403,"ACCESS_DENIED");
    }
    [Theory]
    [InlineData("missing-config")][InlineData("missing-history")]
    public async Task ProductHistory_http_unknown_history_data_is_not_empty_success(string fault)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"one");await HistoryRespond(f,"two");
        await f.Execute(fault=="missing-config"?"DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='r1'":"DELETE verification.CheckResponseHistory WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c1' AND ResponseRevision=1");
        var access=new CommandAccess(f.Name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access);using var client=host.Client();var before=await f.Facts();
        await HistoryHttp(client,HistoryName(f,1),503,"CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE");await HistoryHttp(client,f.Name+"/responses",503,"CHECK_RESPONSE_HISTORY_DATA_UNAVAILABLE");Assert.Equal(before,await f.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ProductHistory_http_denial_precedes_query_validation_and_does_not_touch_history(bool authenticated)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"private");var access=new CommandAccess(f.Name);await using var host=new HistoryHttpHost(f,access);using var client=host.Client();if(!authenticated)client.DefaultRequestHeaders.Authorization=null;
        var before=await f.Facts();await HistoryHttp(client,f.Name+"/responses?actor=spoof&pageSize=bad",authenticated?403:401,authenticated?"ACCESS_DENIED":"IDENTITY_REQUIRED");Assert.Equal(before,await f.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ProductHistory_http_revocation_during_real_sql_read_hides_rows_and_absence(bool absent)
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var name=absent?f.Name.Replace("/c1","/missing"):f.Name;
        var access=new CommandAccess(name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access);using var client=host.Client();
        await HistoryHttp(client,name+"/responses/1",absent?404:200,absent?"RESOURCE_NOT_FOUND":null);
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);
        var pending=HistoryHttp(client,name+"/responses/1",403,"ACCESS_DENIED");
        try{await Task.Delay(200);Assert.False(pending.IsCompleted);access.Active=false;}finally{await t.RollbackAsync();}await pending;
    }
    [Fact]
    public async Task ProductHistory_http_real_timeouts_release_pool_then_same_client_recovers()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var access=new CommandAccess(f.Name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access,true);using var client=host.Client();await HistoryHttp(client,HistoryName(f,1));var before=await f.Facts();
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);
        try{for(var i=0;i<2;i++)await HistoryHttp(client,HistoryName(f,1),503,"PERSISTENCE_UNAVAILABLE");}finally{await t.RollbackAsync();}
        await HistoryHttp(client,HistoryName(f,1));Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task ProductHistory_http_cancelled_sql_wait_recovers_without_mutating_history()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"");var access=new CommandAccess(f.Name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access);using var client=host.Client();await HistoryHttp(client,HistoryName(f,1));var before=await f.Facts();
        await using var c=await f.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f,c,t);using var cancel=new CancellationTokenSource();
        var pending=client.GetAsync("/v1/"+HistoryName(f,1),cancel.Token);
        try{await Task.Delay(200);Assert.False(pending.IsCompleted);cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);}finally{cancel.Cancel();await t.RollbackAsync();}
        await HistoryHttp(client,HistoryName(f,1));Assert.Equal(before,await f.Facts());
    }
    [Fact]
    public async Task ProductHistory_http_sql_bigint_max_keeps_exact_resource_identity()
    {
        await using var f=await Fixture.Create();await HistoryRespond(f,"old");
        await f.Execute("UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p AND CheckId='c1'; UPDATE verification.CheckResponseHistory SET ResponseRevision=9223372036854775807 WHERE PeriodId=@p; UPDATE verification.ReportCheck SET ResponseRevision=9223372036854775807 WHERE PeriodId=@p AND CheckId='c1'");
        var access=new CommandAccess(f.Name){Operation=VerificationOperation.ReadCheckResponseHistory};await using var host=new HistoryHttpHost(f,access);using var client=host.Client();var result=await HistoryHttp(client,HistoryName(f,long.MaxValue));Assert.Equal("9223372036854775807",result.GetProperty("responseRevision").GetString());Assert.Equal(HistoryName(f,long.MaxValue),result.GetProperty("name").GetString());
    }
    private static async Task<JsonElement> HistoryHttp(HttpClient client,string name,int status=200,string? reason=null)
    {
        using var response=await client.GetAsync("/v1/"+name);var text=await response.Content.ReadAsStringAsync();Assert.Equal(status,(int)response.StatusCode);Assert.True(response.Headers.CacheControl?.NoStore);Assert.DoesNotContain("SqlException",text);Assert.DoesNotContain("Password",text);
        using var json=JsonDocument.Parse(text);if(reason is not null){var error=json.RootElement.GetProperty("error");Assert.Equal(status,error.GetProperty("code").GetInt32());Assert.Contains(error.GetProperty("details").EnumerateArray(),x=>x.GetProperty("@type").GetString()=="type.googleapis.com/google.rpc.ErrorInfo"&&x.GetProperty("reason").GetString()==reason);}
        return json.RootElement.Clone();
    }
    private sealed class HistoryHttpHost(Fixture f,CommandAccess access,bool shortTimeout=false,Action<IWebHostBuilder>? configure=null):WebApplicationFactory<Program>
    {
        private readonly RSA key=RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!);
            if(shortTimeout){connection.CommandTimeout=1;connection.MaxPoolSize=1;connection.ApplicationName="history-http-timeout";}
            builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
            {
                ["Identity:Profile"]="Udb",["Identity:Issuer"]="https://identity.example.invalid",["Identity:Audience"]="history-sql",["Identity:PublicKeyPem"]=key.ExportSubjectPublicKeyInfoPem(),["Identity:SessionEndpoint"]="https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"]="IsolatedSql",["VerificationPersistence:ConnectionString"]=connection.ConnectionString,["VerificationPersistence:ExpectedMachine"]=Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                ["VerificationProgress:Mode"]="Enabled",["VerificationProgress:MaximumSnapshotAgeSeconds"]="60",["VerificationLists:Mode"]="Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="10",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            }));builder.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(access);s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(()=>new HistorySession());});
            configure?.Invoke(builder);
        }
        public HttpClient Client(Guid? subject=null,string? user=null)
        {
            var client=CreateClient();var token=new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid","history-sql",[new Claim("sub",(subject??f.Actor.Subject).ToString("D")),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key",user??f.Actor.LegacyUserKey)],DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256)));client.DefaultRequestHeaders.Authorization=new("Bearer",token);return client;
        }
        protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)key.Dispose();}
        private sealed class HistorySession:HttpMessageHandler
        {protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));}
    }
}
