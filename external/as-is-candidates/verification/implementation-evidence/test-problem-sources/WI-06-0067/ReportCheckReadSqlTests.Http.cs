using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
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

public sealed partial class ReportCheckReadSqlTests
{
    [Theory]
    [InlineData("current", "COMPLETED")]
    [InlineData("changed", "RECHECK_REQUIRED")]
    [InlineData("withdrawn", "PENDING")]
    public async Task Product_http_uses_actual_sql_di_and_current_projection_without_writes(string variant, string expected)
    {
        await using var f = await Fixture.Create();
        if (variant == "changed") await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'new-data' WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'");
        if (variant == "withdrawn") await f.Execute("UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'");
        var before = await f.Facts(); var raw = await f.Repo.ReadAsync(f.Name, default);
        await using var host = new CheckHost(f.Name); using var client = host.Client();
        using var response = await client.GetAsync("/v1/" + f.Name); var data = await HttpResult(response, 200);
        Assert.Equal(f.Name, data.GetProperty("name").GetString()); Assert.Equal(expected, data.GetProperty("state").GetString());
        Assert.Equal("first", data.GetProperty("section").GetString()); Assert.Equal(raw!.Check.DataRevision, data.GetProperty("dataRevision").GetString());
        Assert.Equal(raw.Check.ETag, data.GetProperty("etag").GetString()); Assert.Equal("1", data.GetProperty("responseRevision").GetString());
        Assert.Equal(f.Parent + "/reportConfigs/cfg1", data.GetProperty("reportConfig").GetString());
        Assert.Equal("GetReportCheck", Assert.Single(data.GetProperty("allowedActions").EnumerateArray()).GetString());
        if (variant == "current") Assert.Equal(f.Name + "/responses/1", data.GetProperty("currentResponse").GetString());
        else Assert.False(data.TryGetProperty("currentResponse", out _));
        Assert.DoesNotContain("private-comment", data.ToString()); Assert.DoesNotContain("private-actor", data.ToString());
        using var scope = host.Services.CreateScope(); Assert.IsType<SqlReportCheckReadRepository>(scope.ServiceProvider.GetRequiredService<IReportCheckReadRepository>());
        Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits()); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Product_http_distinguishes_known_removal_from_unknown_current_set(bool removed)
    {
        await using var f = await Fixture.Create();
        await f.Execute(removed ? """
            INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,0,SYSUTCDATETIME(),N'empty-set');
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01';
            """ : "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s01'");
        var before = await f.Facts(); await using var host = new CheckHost(f.Name); using var client = host.Client();
        using var response = await client.GetAsync("/v1/" + f.Name);
        await HttpResult(response, removed ? 404 : 503, removed ? "RESOURCE_NOT_FOUND" : "REPORT_CHECK_DATA_UNAVAILABLE");
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Product_http_denied_scope_stops_before_sql_machine_guard()
    {
        await using var f = await Fixture.Create(); await using var host = new CheckHost(f.Name, denied:true, wrongMachine:true); using var client = host.Client();
        using var response = await client.GetAsync("/v1/" + f.Name); await HttpResult(response, 403, "ACCESS_DENIED"); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Product_http_two_timeouts_return_safe_errors_and_same_client_recovers()
    {
        await using var f = await Fixture.Create(); var before = await f.Facts();
        await using var host = new CheckHost(f.Name, shortTimeout:true); using var client = host.Client();
        await using (var c = await f.Db.OpenAsync())
        await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await Hold(c, t, f.Period, stage:true);
            try { for (var i = 0; i < 2; i++) { using var failed = await client.GetAsync("/v1/" + f.Name); await HttpResult(failed, 503, "PERSISTENCE_UNAVAILABLE"); } }
            finally { await t.RollbackAsync(); }
        }
        using var recovered = await client.GetAsync("/v1/" + f.Name); await HttpResult(recovered, 200);
        Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }
    private static async Task<JsonElement> HttpResult(HttpResponseMessage response, int status, string? reason = null)
    {
        Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        var text = await response.Content.ReadAsStringAsync(); Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text);
        using var json = JsonDocument.Parse(text);
        if (reason is not null)
        {
            var error = json.RootElement.GetProperty("error"); Assert.Equal(status, error.GetProperty("code").GetInt32());
            Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
        }
        return json.RootElement.Clone();
    }
    private sealed class CheckHost(string name, bool shortTimeout = false, bool denied = false, bool wrongMachine = false) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var sql = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "");
            if (shortTimeout) { sql.CommandTimeout = 1; sql.MaxPoolSize = 1; sql.ConnectTimeout = 3; sql.ApplicationName = "verification-check-http-" + Guid.NewGuid().ToString("N"); }
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "check-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = sql.ConnectionString,
                ["VerificationPersistence:ExpectedMachine"] = wrongMachine ? "wrong-machine" : Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60"
            }));
            builder.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(new CheckGrants(name, denied));
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new CheckSession());
            });
        }
        public HttpClient Client()
        {
            var client = CreateClient();
            var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "check-sql",
                [new Claim("sub", "11111111-1111-1111-1111-111111111111"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-user")],
                DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
            client.DefaultRequestHeaders.Authorization = new("Bearer", token); return client;
        }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
    }
    private sealed class CheckGrants(string name, bool denied) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], denied ? [] : [new(BusinessRole.School, VerificationOperation.ReadReportCheck, name, true)]));
    }
    private sealed class CheckSession : HttpMessageHandler
    { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
}
