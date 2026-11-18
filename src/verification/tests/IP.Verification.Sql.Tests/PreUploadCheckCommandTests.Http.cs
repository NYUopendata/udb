using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IP.Verification.Application;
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

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Product_http_problem_response_shared_school_withdrawal_and_historical_replay_preserve_actual_actors()
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); await using var host = new CommandHost(f, access); using var client = host.Client();
        var other = await f.OtherFacts(); var request = await f.Write(); request = request with { Command = request.Command with { Comment = "資料待修正\r\n🧪" } };
        var first = await CheckHttp(client, request); Assert.Equal("COMPLETED", first.GetProperty("state").GetString());
        Assert.Empty(first.GetProperty("allowedActions").EnumerateArray()); Assert.Equal("資料待修正\r\n🧪", await f.Scalar("SELECT Comment FROM verification.CheckResponseHistory WHERE PeriodId=@p"));
        Assert.Equal(f.Actor.Subject, await f.Scalar("SELECT ActorSubject FROM verification.CheckResponseHistory WHERE PeriodId=@p"));
        var colleague = Guid.NewGuid(); using var colleagueClient = host.Client(colleague, "school-colleague"); access.Operation = VerificationOperation.WithdrawReportCheck;
        var withdraw = await f.Write(PreUploadCheckOperation.Withdraw); var undone = await CheckHttp(colleagueClient, withdraw);
        Assert.Equal("PENDING", undone.GetProperty("state").GetString()); Assert.False(undone.TryGetProperty("currentResponse", out _));
        Assert.Equal(colleague, await f.Scalar("SELECT ActorSubject FROM verification.AuditEvent WHERE ResourceName=@name AND Operation='WithdrawReportCheck'"));
        Assert.Equal("school-colleague", await f.Scalar("SELECT LegacyUserKey FROM verification.AuditEvent WHERE ResourceName=@name AND Operation='WithdrawReportCheck'"));
        var before = await f.Facts(); Assert.Equal(undone.ToString(), (await CheckHttp(colleagueClient, withdraw)).ToString()); Assert.Equal(before, await f.Facts());
        access.Operation = VerificationOperation.RespondReportCheck;
        Assert.Equal(first.ToString(), (await CheckHttp(client, request)).ToString()); Assert.Equal(before, await f.Facts());
        Assert.Equal("PENDING", (await f.Read())!.Check.State); Assert.Equal(other, await f.OtherFacts());
        Assert.Equal(1, await f.Count("CheckResponseHistory")); Assert.Equal(2, await f.Audits()); Assert.Equal(2, await f.Receipts()); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)][InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Product_http_revocation_blocks_real_success_replay_then_restored_grant_returns_same_result(PreUploadCheckOperation operation)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); await using var host = new CommandHost(f, access); using var client = host.Client();
        if (operation == PreUploadCheckOperation.Withdraw) { await CheckHttp(client, await f.Write()); access.Operation = VerificationOperation.WithdrawReportCheck; }
        var request = await f.Write(operation); var first = await CheckHttp(client, request); var before = await f.Facts(); access.Active = false;
        await CheckHttp(client, request, 403, "ACCESS_DENIED"); Assert.Equal(before, await f.Facts()); access.Active = true;
        Assert.Equal(first.ToString(), (await CheckHttp(client, request)).ToString()); Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Product_http_unauthorized_command_has_no_database_effect(bool authenticated)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name) { Role = BusinessRole.SystemAdministrator };
        await using var host = new CommandHost(f, access); using var client = host.Client(); if (!authenticated) client.DefaultRequestHeaders.Authorization = null;
        var before = await f.Facts(); await CheckHttp(client, await f.Write(), authenticated ? 403 : 401, authenticated ? "ACCESS_DENIED" : "IDENTITY_REQUIRED", "{bad-json");
        Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData(PreUploadCheckOperation.Respond)][InlineData(PreUploadCheckOperation.Withdraw)]
    public async Task Product_http_receipt_fault_rolls_back_and_same_request_recovers(PreUploadCheckOperation operation)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); await using var host = new CommandHost(f, access); using var client = host.Client();
        if (operation == PreUploadCheckOperation.Withdraw) { await CheckHttp(client, await f.Write()); access.Operation = VerificationOperation.WithdrawReportCheck; }
        var request = await f.Write(operation); var before = await f.Facts();
        await f.Execute("CREATE TRIGGER verification.wi08_command_http_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51041,'secret-sentinel HTTP receipt fault',1; END");
        try { await CheckHttp(client, request, 500, "INTERNAL_ERROR"); }
        finally { await f.Execute("DROP TRIGGER verification.wi08_command_http_fault"); }
        Assert.Equal(before, await f.Facts()); await CheckHttp(client, request);
        Assert.Equal(operation == PreUploadCheckOperation.Respond ? 1 : 2, await f.Audits()); Assert.Equal(1, await f.Count("CheckResponseHistory"));
    }

    [Fact]
    public async Task Product_http_real_sql_timeouts_preserve_facts_then_same_request_recovers()
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); await using var host = new CommandHost(f, access, shortTimeout: true); using var client = host.Client();
        var request = await f.Write(); var before = await f.Facts();
        await using (var c = await f.Db.OpenAsync()) await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            using (var cmd = new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p", c, t))
            { cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteScalarAsync(); }
            try { for (var i = 0; i < 2; i++) await CheckHttp(client, request, 503, "PERSISTENCE_UNAVAILABLE"); }
            finally { await t.RollbackAsync(); }
        }
        Assert.Equal(before, await f.Facts()); await CheckHttp(client, request); Assert.Equal(1, await f.Audits());
    }

    [Theory]
    [InlineData("unknown", 503, "REPORT_CHECK_DATA_UNAVAILABLE")][InlineData("submitted", 503, "REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData("closed", 400, "REPORT_CONFIG_CLOSED")][InlineData("ended", 400, "PERIOD_CLOSED")]
    [InlineData("data", 400, "DATA_REVISION_CHANGED")][InlineData("etag", 409, "ETAG_MISMATCH")]
    public async Task Product_http_transaction_precondition_failure_leaves_all_facts_unchanged(string scenario, int code, string reason)
    {
        await using var f = await Fixture.Create(); var access = new CommandAccess(f.Name); await using var host = new CommandHost(f, access); using var client = host.Client(); var request = await f.Write();
        switch (scenario)
        {
            case "unknown": await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=NULL WHERE PeriodId=@p"); break;
            case "submitted": await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p"); break;
            case "closed": await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p"); break;
            case "ended": await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p"); break;
            case "data": request = request with { Command = request.Command with { DataRevision = "different" } }; break;
            case "etag": await f.Execute("UPDATE verification.ReportCheck SET DataRevision=DataRevision WHERE PeriodId=@p AND CheckId='c1'"); break;
        }
        var before = await f.Facts(); await CheckHttp(client, request, code, reason); Assert.Equal(before, await f.Facts());
    }

    private static async Task<JsonElement> CheckHttp(HttpClient client, PreUploadCheckWrite request, int code = 200, string? reason = null, string? rawBody = null)
    {
        var respond = request.Command.Operation == PreUploadCheckOperation.Respond;
        var body = rawBody ?? (respond ? JsonSerializer.Serialize(new { etag = request.Command.ETag, dataRevision = request.Command.DataRevision, comment = request.Command.Comment, requestId = request.RequestId })
            : JsonSerializer.Serialize(new { etag = request.Command.ETag, requestId = request.RequestId }));
        using var response = await client.PostAsync("/v1/" + request.Command.Name + (respond ? ":respond" : ":withdraw"), new StringContent(body, Encoding.UTF8, "application/json"));
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(code, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text);
        using var json = JsonDocument.Parse(text);
        if (reason is not null)
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(code, error.GetProperty("code").GetInt32());
            Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
        }
        return json.RootElement.Clone();
    }

    private sealed class CommandHost(Fixture fixture, CommandAccess access, bool shortTimeout = false) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "");
            if (shortTimeout) { connection.CommandTimeout = 1; connection.MaxPoolSize = 1; connection.ApplicationName = "verification-command-http-fault"; }
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "command-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = connection.ConnectionString,
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300"
            }));
            builder.ConfigureServices(s =>
            { s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(access); s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new CommandSession()); });
        }
        public HttpClient Client(Guid? subject = null, string? user = null)
        {
            var c = CreateClient(); var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "command-sql",
                [new Claim("sub", (subject ?? fixture.Actor.Subject).ToString("D")), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", user ?? fixture.Actor.LegacyUserKey)],
                DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
            c.DefaultRequestHeaders.Authorization = new("Bearer", token); return c;
        }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class CommandSession : HttpMessageHandler
        { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
    }
}
