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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed class ConfigurationListHttpTests
{
    [Fact]
    public async Task Http_lists_use_real_scoped_sql_and_same_resources_as_get_without_writes()
    {
        await using var f = await Fixture.Create(); var before = await f.Snapshot();
        var first = await f.Get("reportConfigs", "?pageSize=1"); var item = Assert.Single(first.GetProperty("reportConfigs").EnumerateArray());
        Assert.Equal(f.Parent + "/reportConfigs/c1", item.GetProperty("name").GetString());
        var single = await f.Get("reportConfigs/c1"); Assert.Equal(single.ToString(), item.ToString());
        var second = await f.Get("reportConfigs", "?pageSize=2&pageToken=" + first.GetProperty("nextPageToken").GetString());
        Assert.Equal(2, second.GetProperty("reportConfigs").GetArrayLength()); Assert.Equal("", second.GetProperty("nextPageToken").GetString());
        Assert.False(second.GetProperty("reportConfigs")[1].TryGetProperty("displayOrder", out _));
        var filtered = await f.Get("reportConfigs", "?filter=" + Uri.EscapeDataString("section = \"second\" AND state = \"CLOSED\""));
        Assert.Equal(f.Parent + "/reportConfigs/c2", Assert.Single(filtered.GetProperty("reportConfigs").EnumerateArray()).GetProperty("name").GetString());
        var stages = await f.Get("stages"); Assert.Equal(2, stages.GetProperty("verificationStages").GetArrayLength());
        Assert.Equal((await f.Get("stages/first")).ToString(), stages.GetProperty("verificationStages")[0].ToString());
        Assert.Equal(before, await f.Snapshot()); Assert.Equal(0, await f.Audits());
        using var scope = f.Host.Services.CreateScope(); Assert.IsType<SqlConfigurationListRepository>(scope.ServiceProvider.GetRequiredService<IConfigurationListRepository>());
    }

    [Theory]
    [InlineData(false, 200)]
    [InlineData(true, 400)]
    public async Task Restart_with_shared_key_continues_token_but_replacement_key_invalidates_it(bool replaceKey, int status)
    {
        await using var f = await Fixture.Create(); var token = (await f.Get("reportConfigs", "?pageSize=1")).GetProperty("nextPageToken").GetString();
        await f.Restart(replaceKey);
        var result = await f.Get("reportConfigs", "?pageSize=2&pageToken=" + token, status);
        if (status == 200) Assert.Equal(2, result.GetProperty("reportConfigs").GetArrayLength());
        Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData("scope", 400)]
    [InlineData("revoked", 403)]
    [InlineData("cross-period", 403)]
    public async Task Saved_token_does_not_bypass_scope_changes(string variant, int status)
    {
        await using var f = await Fixture.Create(); var token = (await f.Get("reportConfigs", "?pageSize=1")).GetProperty("nextPageToken").GetString();
        if (variant == "scope") f.Grants.ConfigIds = ["c1"];
        if (variant == "revoked") f.Grants.Granted = false;
        if (variant == "cross-period") f.Grants.Parent = "verificationPeriods/other";
        await f.Get("reportConfigs", "?pageToken=" + token, status); Assert.Equal(0, await f.Audits());
        if (variant == "scope") Assert.Single((await f.Get("reportConfigs")).GetProperty("reportConfigs").EnumerateArray());
    }

    [Fact]
    public async Task School_gets_only_first_stage_and_cannot_list_management_configs()
    {
        await using var f = await Fixture.Create(); f.Grants.Role = BusinessRole.School;
        var stage = Assert.Single((await f.Get("stages")).GetProperty("verificationStages").EnumerateArray());
        Assert.Equal(f.Parent + "/stages/first", stage.GetProperty("name").GetString()); Assert.True(stage.GetProperty("requiresSignature").GetBoolean());
        await f.Get("reportConfigs", "?pageSize=x", 403); Assert.Equal(0, await f.Audits());
    }

    private sealed class Grants : IAccessGrantSource
    {
        public string Parent = ""; public bool Granted = true; public BusinessRole Role = BusinessRole.Workgroup;
        public string[] ConfigIds = ["c1", "c2", "c3"];
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
        {
            List<ResourceGrant> grants = [];
            if (Granted)
            {
                grants.Add(new(Role, VerificationOperation.ListReportConfigs, Parent, true)); grants.Add(new(Role, VerificationOperation.ListVerificationStages, Parent, true));
                grants.AddRange(ConfigIds.Select(x => new ResourceGrant(Role, VerificationOperation.ReadReportConfig, Parent + "/reportConfigs/" + x, true)));
                foreach (var stage in new[] { "first", "second" }) grants.Add(new(Role, VerificationOperation.ReadVerificationStage, Parent + "/stages/" + stage, true));
            }
            return Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], grants));
        }
    }
    private sealed class Host(Grants grants, byte[] paginationKey) : WebApplicationFactory<Program>
    {
        private readonly RSA identityKey = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string,string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "verification-list-sql",
                ["Identity:PublicKeyPem"] = identityKey.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationLists:Mode"] = "Enabled", ["VerificationLists:DefaultPageSize"] = "50", ["VerificationLists:MaximumPageSize"] = "200",
                ["VerificationLists:TokenLifetimeSeconds"] = "300", ["VerificationLists:TokenKeyBase64"] = Convert.ToBase64String(paginationKey)
            }));
            builder.ConfigureServices(s => { s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(grants); s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session()); });
        }
        public string Token() => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "verification-list-sql",
            [new Claim("sub", "11111111-1111-1111-1111-111111111111"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-user")],
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(identityKey), SecurityAlgorithms.RsaSha256)));
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) identityKey.Dispose(); }
        private sealed class Session : HttpMessageHandler
        { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
    }
    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase db; private byte[] key = RandomNumberGenerator.GetBytes(32);
        public string Period { get; } = "fixture-list-http-" + Guid.NewGuid().ToString("N"); public string Parent => "verificationPeriods/" + Period;
        public Grants Grants { get; } = new(); public Host Host { get; private set; } public HttpClient Client { get; private set; }
        private Fixture(IsolatedSqlDatabase database)
        { db = database; Grants.Parent = Parent; Host = new(Grants, key); Client = Host.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", Host.Token()); }
        public async Task Restart(bool replaceKey)
        { Client.Dispose(); await Host.DisposeAsync(); if (replaceKey) key = RandomNumberGenerator.GetBytes(32); Host = new(Grants, key); Client = Host.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", Host.Token()); }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
                (@p,'first','2026-01-01','2026-02-01'),(@p,'second','2026-02-01','2026-03-01');
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,DisplayOrder,CreatedAtUtc,CatalogRevision) VALUES
                (@p,'c1','r1','first','OPEN',NULL,1,'2025-12-31',N'v1'),
                (@p,'c2','r2','second','CLOSED','2026-02-02',2,'2025-12-31',N'v1'),
                (@p,'c3','r3','first','OPEN',NULL,NULL,NULL,NULL);
                """); return f;
        }
        public async Task<JsonElement> Get(string collection, string query = "", int status = 200)
        {
            using var response = await Client.GetAsync("/v1/" + Parent + "/" + collection + query);
            Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); return json.RootElement.Clone();
        }
        public async Task<string> Snapshot() => (string)(await Scalar("SELECT * FROM verification.ReportConfig WHERE PeriodId=@p ORDER BY ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        private async Task<object?> Scalar(string sql) { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); return await cmd.ExecuteScalarAsync(); }
        private async Task Execute(string sql) { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); await cmd.ExecuteNonQueryAsync(); }
        public async ValueTask DisposeAsync() { Client.Dispose(); await Host.DisposeAsync(); await Execute("DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;"); }
    }
}
