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
    public async Task ProductBatchOperation_http_reads_actual_admission_without_executing_or_admitting()
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());var source=new OperationAccess(f.Parent);
        await using var host=new OperationHttpHost(source);using var client=host.Client();var before=await f.Facts();var domain=await f.F.Facts();
        var data=await HistoryHttp(client,operation.Journal.Name);Assert.False(data.GetProperty("done").GetBoolean());var m=data.GetProperty("metadata");
        Assert.Equal(2,m.GetProperty("pendingCount").GetInt32());Assert.Equal("type.googleapis.com/udb.verification.v1.BatchRespondReportChecksMetadata",m.GetProperty("@type").GetString());
        Assert.Equal(data.ToString(),(await HistoryHttp(client,operation.Journal.Name)).ToString());
        using(var scope=host.Services.CreateScope())Assert.IsType<SqlBatchRespondRepository>(scope.ServiceProvider.GetRequiredService<IBatchRespondRepository>());
        Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Fact]
    public async Task ProductBatchOperation_http_partial_result_remains_historical_after_real_withdrawal()
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());var executor=Executor(f);
        var first=await executor.ExecuteAsync(f.F.Actor,Attempt(operation));Assert.Equal(BatchItemExecutionStatus.Applied,first.Status);
        var last=await executor.ExecuteAsync(f.F.Actor,Attempt(first.Operation!,1,BatchItemFailure.Denied));Assert.Equal(BatchItemExecutionStatus.Applied,last.Status);
        var withdrawn=await f.F.Repo.ExecuteAsync(f.F.Actor,await f.F.Write(PreUploadCheckOperation.Withdraw));Assert.Equal(PreUploadCheckWriteStatus.Committed,withdrawn.Status);
        var before=await f.Facts();var domain=await f.F.Facts();await using var host=new OperationHttpHost(new(f.Parent));using var client=host.Client();
        var data=await HistoryHttp(client,operation.Journal.Name);Assert.True(data.GetProperty("done").GetBoolean());Assert.False(data.TryGetProperty("error",out _));
        var m=data.GetProperty("metadata");Assert.Equal(1,m.GetProperty("succeededCount").GetInt32());Assert.Equal(1,m.GetProperty("failedCount").GetInt32());Assert.Equal(7,m.GetProperty("failedRequests").GetProperty("1").GetProperty("code").GetInt32());
        var result=data.GetProperty("response").GetProperty("successfulResults")[0];Assert.Equal(0,result.GetProperty("index").GetInt32());Assert.Equal("COMPLETED",result.GetProperty("reportCheck").GetProperty("state").GetString());
        Assert.Equal("PENDING",(await f.F.Read())!.Check.State);Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Fact]
    public async Task ProductBatchOperation_http_corrupt_journal_is_not_empty_or_terminal_operation()
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());await f.F.Execute("DELETE verification.BatchRespondItem WHERE PeriodId=@p AND ItemIndex=1");
        var before=await f.Facts();var domain=await f.F.Facts();await using var host=new OperationHttpHost(new(f.Parent));using var client=host.Client();
        await HistoryHttp(client,operation.Journal.Name,503,"BATCH_OPERATION_DATA_UNAVAILABLE");Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ProductBatchOperation_http_revocation_during_sql_wait_hides_data_or_absence(bool missing)
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());var name=missing?f.Parent+"/operations/missing":operation.Journal.Name;
        var access=new OperationAccess(f.Parent);await using var host=new OperationHttpHost(access);using var client=host.Client();await HistoryHttp(client,name,missing?404:200,missing?"RESOURCE_NOT_FOUND":null);
        await using var c=await f.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f.F,c,t);
        var pending=HistoryHttp(client,name,403,"ACCESS_DENIED");
        try{await Task.Delay(200);Assert.False(pending.IsCompleted);access.Active=false;}finally{await t.RollbackAsync();}await pending;
    }
    [Fact]
    public async Task ProductBatchOperation_http_timeout_then_poll_recovers_without_writes()
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());await using var host=new OperationHttpHost(new(f.Parent),true);using var client=host.Client();await HistoryHttp(client,operation.Journal.Name);
        var before=await f.Facts();var domain=await f.F.Facts();await using var c=await f.F.Db.OpenAsync();await using var t=(SqlTransaction)await c.BeginTransactionAsync();await HistorySchoolLock(f.F,c,t);
        try{await HistoryHttp(client,operation.Journal.Name,503,"PERSISTENCE_UNAVAILABLE");}finally{await t.RollbackAsync();}
        await HistoryHttp(client,operation.Journal.Name);Assert.Equal(before,await f.Facts());Assert.Equal(domain,await f.F.Facts());
    }
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task ProductBatchOperation_http_requires_identity_and_exact_parent(bool anonymous)
    {
        await using var f=await BatchFixture.Create();var operation=await f.Admit(await f.Request());var access=new OperationAccess(f.Parent){Active=false};await using var host=new OperationHttpHost(access);using var client=host.Client();if(anonymous)client.DefaultRequestHeaders.Authorization=null;
        var before=await f.Facts();await HistoryHttp(client,operation.Journal.Name+"?actor=spoof",anonymous?401:403,anonymous?"IDENTITY_REQUIRED":"ACCESS_DENIED");Assert.Equal(before,await f.Facts());
    }
    private sealed class OperationAccess(string parent):IAccessGrantSource
    {
        public volatile bool Active=true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor,CancellationToken ct)
            =>Task.FromResult<AccessSnapshot?>(new(actor,true,["s1"],[new(BusinessRole.School,VerificationOperation.ReadBatchOperation,parent,Active)]));
    }
    private sealed class OperationHttpHost(OperationAccess access,bool shortTimeout=false):WebApplicationFactory<Program>
    {
        private readonly RSA key=RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!);
            if(shortTimeout){connection.CommandTimeout=1;connection.MaxPoolSize=1;connection.ApplicationName="batch-operation-http-timeout";}
            builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>
            {
                ["Identity:Profile"]="Udb",["Identity:Issuer"]="https://identity.example.invalid",["Identity:Audience"]="batch-operation-sql",["Identity:PublicKeyPem"]=key.ExportSubjectPublicKeyInfoPem(),["Identity:SessionEndpoint"]="https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"]="IsolatedSql",["VerificationPersistence:ConnectionString"]=connection.ConnectionString,["VerificationPersistence:ExpectedMachine"]=Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),["VerificationPersistence:IdempotencyRetentionSeconds"]="300",
                ["VerificationBatch:Mode"]="Enabled",["VerificationBatch:MaximumItems"]="10",
                ["VerificationLists:Mode"]="Enabled",["VerificationLists:DefaultPageSize"]="2",["VerificationLists:MaximumPageSize"]="10",["VerificationLists:TokenLifetimeSeconds"]="300",["VerificationLists:TokenKeyBase64"]=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            }));builder.ConfigureServices(s=>{s.RemoveAll<IAccessGrantSource>();s.AddSingleton<IAccessGrantSource>(access);s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(()=>new Session());});
        }
        public HttpClient Client()
        {
            var client=CreateClient();var token=new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid","batch-operation-sql",[new Claim("sub",Guid.NewGuid().ToString("D")),new Claim("auth_ver","22222222-2222-2222-2222-222222222222"),new Claim("user_key","school-reader")],DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(new RsaSecurityKey(key),SecurityAlgorithms.RsaSha256)));client.DefaultRequestHeaders.Authorization=new("Bearer",token);return client;
        }
        protected override void Dispose(bool disposing){base.Dispose(disposing);if(disposing)key.Dispose();}
        private sealed class Session:HttpMessageHandler
        {protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));}
    }
}
