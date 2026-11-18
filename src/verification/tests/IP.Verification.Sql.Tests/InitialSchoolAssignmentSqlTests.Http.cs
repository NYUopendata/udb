using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Fact]
    public async Task Product_http_initializes_150_schools_and_replays_original_summary_during_source_outage()
    {
        await using var f = await Fixture.Create(150, 10); await using var host = new InitializationHost(f); using var client = host.Client();
        var body = JsonSerializer.Serialize(new { requestId = f.Request.RequestId });
        var result = await InitializeHttp(client, f.Parent, body); var summary = result.GetProperty("initialization");
        Assert.Equal(150, summary.GetProperty("schoolCount").GetInt32()); Assert.Equal("1490", summary.GetProperty("reportCheckCount").GetString());
        Assert.Equal(150, await f.Count("SchoolVerification")); Assert.Equal(1490, await f.Count("ReportCheck"));
        Assert.Equal("http-initial-admin", await f.Scalar("SELECT LegacyUserKey FROM verification.AuditEvent WHERE ResourceName=@parent"));
        Assert.Equal(new Guid("11111111-1111-1111-1111-111111111111"), await f.Scalar("SELECT ActorSubject FROM verification.AuditEvent WHERE ResourceName=@parent"));
        Assert.Equal(0, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
        f.SourceUnavailable = true;
        Assert.Equal(result.ToString(), (await InitializeHttp(client, f.Parent, body)).ToString()); Assert.Equal(1, f.SourceCalls);
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
        f.SourceUnavailable = false;
        await InitializeHttp(client, f.Parent, "{}", 409, "INITIAL_ASSIGNMENTS_EXIST"); Assert.Equal(1, await f.Audits());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Product_http_unauthorized_initialization_never_writes_even_with_malformed_body(bool authenticated)
    {
        await using var f = await Fixture.Create(); f.Allowed = false; await using var host = new InitializationHost(f); using var client = host.Client();
        if (!authenticated) client.DefaultRequestHeaders.Authorization = null;
        await InitializeHttp(client, f.Parent, "{bad-json", authenticated ? 403 : 401, authenticated ? "ACCESS_DENIED" : "IDENTITY_REQUIRED");
        await f.AssertNoWrites(); Assert.Equal(0, f.SourceCalls);
    }
    [Fact]
    public async Task Product_http_unconfigured_real_source_fails_closed_then_configured_source_can_initialize()
    {
        await using var f = await Fixture.Create();
        await using (var missing = new InitializationHost(f, configureSource: false))
        { using var client = missing.Client(); await InitializeHttp(client, f.Parent, "{}", 503, "INITIAL_ASSIGNMENT_SOURCE_UNAVAILABLE"); }
        await f.AssertNoWrites();
        await using var host = new InitializationHost(f); using var ready = host.Client(); await InitializeHttp(ready, f.Parent, "{}"); Assert.Equal(3, await f.Count("SchoolVerification"));
    }
    [Fact]
    public async Task Product_http_configuration_conflict_and_invalid_body_leave_no_partial_rows()
    {
        await using var f = await Fixture.Create(); await using var host = new InitializationHost(f); using var client = host.Client();
        await InitializeHttp(client, f.Parent, "{\"schools\":[]}", 400, "REQUEST_INVALID"); Assert.Equal(0, f.SourceCalls); await f.AssertNoWrites();
        await f.Execute("UPDATE verification.ReportConfig SET ReportId=ReportId WHERE PeriodId=@p AND ConfigId='c1'");
        await InitializeHttp(client, f.Parent, "{}", 409, "INITIAL_ASSIGNMENT_CONFIG_CHANGED"); await f.AssertNoWrites();
        await f.RefreshPlan(); await InitializeHttp(client, f.Parent, "{}"); Assert.Equal(1, await f.Audits());
    }
    [Fact]
    public async Task Product_http_receipt_fault_rolls_back_and_original_request_recovers()
    {
        await using var f = await Fixture.Create(); await using var host = new InitializationHost(f); using var client = host.Client();
        var body = JsonSerializer.Serialize(new { requestId = f.Request.RequestId });
        await f.Execute("CREATE TRIGGER verification.wi07_initial_http_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51023,'secret-sentinel initial HTTP fault',1; END");
        try { await InitializeHttp(client, f.Parent, body, 500, "INTERNAL_ERROR"); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_initial_http_fault"); }
        await f.AssertNoWrites(); await InitializeHttp(client, f.Parent, body); Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }
    [Fact]
    public async Task Product_http_two_real_timeouts_return_503_then_same_client_initializes()
    {
        await using var f = await Fixture.Create(); await using var host = new InitializationHost(f, shortTimeout: true); using var client = host.Client();
        await using (var c = await f.Db.OpenAsync()) await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await HoldStage(c, t, f.Period);
            try { for (var i = 0; i < 2; i++) await InitializeHttp(client, f.Parent, "{}", 503, "PERSISTENCE_UNAVAILABLE"); }
            finally { await t.RollbackAsync(); }
        }
        await f.AssertNoWrites(); await InitializeHttp(client, f.Parent, "{}"); Assert.Equal(1, await f.Audits());
    }
    private static async Task<JsonElement> InitializeHttp(HttpClient client, string parent, string body, int code = 200, string? reason = null)
    {
        using var response = await client.PostAsync("/v1/" + parent + "/schoolVerifications:initialize", new StringContent(body, Encoding.UTF8, "application/json"));
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(code, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text);
        using var json = JsonDocument.Parse(text);
        if (reason is not null)
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(code, error.GetProperty("code").GetInt32());
            Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
            Assert.False(json.RootElement.TryGetProperty("initialization", out _));
        }
        return json.RootElement.Clone();
    }
    private sealed class InitializationHost(Fixture fixture, bool configureSource = true, bool shortTimeout = false) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var connection = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "");
            if (shortTimeout) { connection.CommandTimeout = 1; connection.ConnectTimeout = 3; connection.MaxPoolSize = 1; connection.ApplicationName = "verification-initial-http-fault-test"; }
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "initial-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = connection.ConnectionString,
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationInitialization:Mode"] = "Enabled", ["VerificationInitialization:MaximumSourceAgeSeconds"] = "300"
            }));
            builder.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(fixture);
                if (configureSource) { s.RemoveAll<IInitialSchoolAssignmentSource>(); s.AddSingleton<IInitialSchoolAssignmentSource>(fixture); }
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session());
            });
        }
        public HttpClient Client()
        {
            var c = CreateClient(); var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "initial-sql",
                [new Claim("sub", "11111111-1111-1111-1111-111111111111"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-initial-admin")],
                DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
            c.DefaultRequestHeaders.Authorization = new("Bearer", token); return c;
        }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class Session : HttpMessageHandler
        { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
    }
}
