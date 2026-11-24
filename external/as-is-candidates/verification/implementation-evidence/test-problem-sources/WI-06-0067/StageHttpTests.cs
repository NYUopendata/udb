using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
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

public sealed class StageHttpTests
{
    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Http_initial_stage_then_report_creation_get_and_close_work_without_seeded_stage(string stage)
    {
        await using var f = await Fixture.Create(); var body = f.Body(); var id = Guid.NewGuid();
        using var created = await f.Client.PostAsJsonAsync(f.CreatePath(stage, id), body);
        Assert.Equal(HttpStatusCode.OK, created.StatusCode); var resource = await Json(created);
        Assert.Equal(f.Name(stage), resource.GetProperty("name").GetString());
        Assert.Equal(stage == "first", resource.GetProperty("requiresSignature").GetBoolean());
        Assert.Equal(stage == "first" ? "SCHOOL" : "INTERNAL", resource.GetProperty("audience").GetString());
        Assert.Equal(DateTimeOffset.Parse(body.openTime), DateTimeOffset.Parse(resource.GetProperty("openTime").GetString()!));
        using var read = await f.Client.GetAsync("/v1/" + f.Name(stage));
        Assert.Equal(HttpStatusCode.OK, read.StatusCode); Assert.Equal(await created.Content.ReadAsStringAsync(), await read.Content.ReadAsStringAsync());
        Assert.Equal(1, await f.StageAudits()); Assert.Equal(1, await f.StageReceipts());
        Assert.Equal(1, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CreateVerificationStage' AND ResourceName LIKE 'verificationPeriods/'+@p+'/%' AND ActorSubject='11111111-1111-1111-1111-111111111111' AND LegacyUserKey=N'http-user' AND Reason=N'Period catalog revision: period-http-v1'"))!);
        using var config = await f.Client.PostAsJsonAsync("/v1/" + f.Parent + "/reportConfigs?reportConfigId=c1&requestId=" + id,
            new { report = "reports/r1", section = stage, displayOrder = 0 });
        Assert.Equal(HttpStatusCode.OK, config.StatusCode); var c = await Json(config);
        using var closed = await f.Client.PostAsJsonAsync("/v1/" + f.Parent + "/reportConfigs/c1:close", new { etag = c.GetProperty("etag").GetString(), reason = "完成期程入口驗證", requestId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode); Assert.Equal("CLOSED", (await Json(closed)).GetProperty("state").GetString());
        Assert.Equal(0, await f.Count("SchoolVerification")); Assert.Equal(0, await f.Count("ReportCheck"));
        using var scope = f.Factory.Services.CreateScope(); Assert.IsType<SqlStageRepository>(scope.ServiceProvider.GetRequiredService<IStageRepository>());
    }

    [Theory]
    [InlineData("school", 403)]
    [InlineData("none", 403)]
    [InlineData("cross-period", 403)]
    [InlineData("revoked", 403)]
    [InlineData("no-token", 401)]
    public async Task Unauthorized_http_create_leaves_real_sql_empty(string variant, int status)
    {
        await using var f = await Fixture.Create(); var path = f.CreatePath("first", Guid.NewGuid());
        if (variant == "school") f.Source.Role = BusinessRole.School;
        if (variant == "none") f.Source.Granted = false;
        if (variant == "cross-period") path = path.Replace(f.Period, "other");
        if (variant == "revoked") f.Source.RevokeAfterFirstLookup = true;
        if (variant == "no-token") f.Client.DefaultRequestHeaders.Authorization = null;
        using var response = await f.Client.PostAsJsonAsync(path, f.Body()); Assert.Equal(status, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore); Assert.Equal(0, f.Factory.Catalog.Calls);
        Assert.Equal(0, await f.Count("VerificationStage")); Assert.Equal(0, await f.StageAudits()); Assert.Equal(0, await f.StageReceipts());
    }

    [Fact]
    public async Task Concurrent_http_retry_returns_original_resource_during_catalog_outage_and_changed_policy_is_rejected()
    {
        await using var f = await Fixture.Create(); var path = f.CreatePath("first", Guid.NewGuid()); var body = f.Body();
        var responses = await Task.WhenAll(f.Client.PostAsJsonAsync(path, body), f.Client.PostAsJsonAsync(path, body));
        using var first = responses[0]; using var second = responses[1]; Assert.Equal(HttpStatusCode.OK, first.StatusCode); Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await second.Content.ReadAsStringAsync());
        f.Factory.Catalog.Unavailable = true;
        using var replay = await f.Client.PostAsJsonAsync(path, body); Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        using var changed = await f.Client.PostAsJsonAsync(path, body with { closeTime = DateTimeOffset.UtcNow.AddDays(4).ToString("O") });
        Assert.Equal(HttpStatusCode.BadRequest, changed.StatusCode); await Reason(changed, "REQUEST_ID_REUSED");
        Assert.Equal(1, await f.Count("VerificationStage")); Assert.Equal(1, await f.StageAudits()); Assert.Equal(1, await f.StageReceipts());
    }

    [Fact]
    public async Task Receipt_sql_fault_is_safe_500_and_rolls_back_before_original_request_retry()
    {
        await using var f = await Fixture.Create(); var path = f.CreatePath("first", Guid.NewGuid()); var body = f.Body();
        await f.Execute("CREATE TRIGGER verification.wi07_stage_http_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51023,'secret-sentinel stage HTTP fault',1; END");
        try
        {
            using var failed = await f.Client.PostAsJsonAsync(path, body); Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
            await Reason(failed, "INTERNAL_ERROR"); Assert.DoesNotContain("secret-sentinel", await failed.Content.ReadAsStringAsync());
        }
        finally { await f.Execute("DROP TRIGGER verification.wi07_stage_http_fault"); }
        Assert.Equal(0, await f.Count("VerificationStage")); Assert.Equal(0, await f.StageAudits()); Assert.Equal(0, await f.StageReceipts());
        using var retried = await f.Client.PostAsJsonAsync(path, body); Assert.Equal(HttpStatusCode.OK, retried.StatusCode);
        Assert.Equal(1, await f.StageAudits()); Assert.Equal(1, await f.StageReceipts());
    }

    [Theory]
    [InlineData(false, 403)]
    [InlineData(true, 409)]
    public async Task Duplicate_fixed_stage_never_overwrites_and_conflict_requires_read(bool read, int expected)
    {
        await using var f = await Fixture.Create(); var body = f.Body();
        using var created = await f.Client.PostAsJsonAsync(f.CreatePath("first", Guid.NewGuid()), body); Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var before = await f.Repo.ReadAsync(f.Name("first")); f.Source.AllowRead = read;
        using var duplicate = await f.Client.PostAsJsonAsync(f.CreatePath("first", Guid.NewGuid()), body with { closeTime = DateTimeOffset.UtcNow.AddDays(4).ToString("O") });
        Assert.Equal(expected, (int)duplicate.StatusCode); await Reason(duplicate, read ? "STAGE_EXISTS" : "ACCESS_DENIED");
        Assert.Equal(before, await f.Repo.ReadAsync(f.Name("first"))); Assert.Equal(1, await f.StageAudits()); Assert.Equal(1, await f.StageReceipts());
    }

    [Theory]
    [InlineData("first", 200)]
    [InlineData("second", 403)]
    public async Task School_can_read_only_granted_first_stage_without_mutation(string stage, int status)
    {
        await using var f = await Fixture.Create();
        using var created = await f.Client.PostAsJsonAsync(f.CreatePath(stage, Guid.NewGuid()), f.Body()); Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var before = await f.Repo.ReadAsync(f.Name(stage)); f.Source.Role = BusinessRole.School;
        using var read = await f.Client.GetAsync("/v1/" + f.Name(stage)); Assert.Equal(status, (int)read.StatusCode);
        Assert.Equal(before, await f.Repo.ReadAsync(f.Name(stage))); Assert.Equal(1, await f.StageAudits());
    }

    [Theory]
    [InlineData("zone")]
    [InlineData("precision")]
    [InlineData("order")]
    public async Task Invalid_time_never_writes_sql(string variant)
    {
        await using var f = await Fixture.Create(); var body = f.Body();
        body = variant switch
        {
            "zone" => body with { openTime = "2027-01-01T00:00:00" },
            "precision" => body with { openTime = "2027-01-01T00:00:00.12345678Z" },
            _ => body with { closeTime = body.openTime }
        };
        using var response = await f.Client.PostAsJsonAsync(f.CreatePath("first", Guid.NewGuid()), body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); await Reason(response, "REQUEST_INVALID");
        Assert.Equal(0, await f.Count("VerificationStage")); Assert.Equal(0, await f.StageAudits()); Assert.Equal(0, f.Factory.Catalog.Calls);
    }

    [Fact]
    public async Task Catalog_outage_on_new_create_does_not_write_and_authorized_missing_get_is_404()
    {
        await using var f = await Fixture.Create(); f.Factory.Catalog.Unavailable = true;
        using var response = await f.Client.PostAsJsonAsync(f.CreatePath("first", Guid.NewGuid()), f.Body());
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode); await Reason(response, "CATALOG_UNAVAILABLE");
        using var read = await f.Client.GetAsync("/v1/" + f.Name("first")); Assert.Equal(HttpStatusCode.NotFound, read.StatusCode); await Reason(read, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await f.StageAudits()); Assert.Equal(0, await f.Count("VerificationStage"));
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response)
    { using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); return json.RootElement.Clone(); }
    private static async Task Reason(HttpResponseMessage response, string reason)
        => Assert.Contains((await Json(response)).GetProperty("error").GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
    private sealed record StageBody(string openTime, string closeTime, string actor = "spoof", string name = "verificationPeriods/spoof/stages/second", bool requiresSignature = false);
    private sealed class Grants : IAccessGrantSource
    {
        public string Parent = ""; public BusinessRole Role = BusinessRole.SystemAdministrator;
        public bool Granted = true; public bool AllowRead = true; public bool RevokeAfterFirstLookup; private int calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            var count = Interlocked.Increment(ref calls); var grants = new List<ResourceGrant>();
            if (Granted && (!RevokeAfterFirstLookup || count == 1))
            {
                grants.Add(new(Role, VerificationOperation.CreateVerificationStage, Parent, true));
                grants.Add(new(Role, VerificationOperation.CreateReportConfig, Parent, true));
                grants.Add(new(Role, VerificationOperation.CloseReportConfig, Parent + "/reportConfigs/c1", true));
                if (AllowRead)
                    foreach (var stage in new[] { "first", "second" }) grants.Add(new(Role, VerificationOperation.ReadVerificationStage, Parent + "/stages/" + stage, true));
            }
            return Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], grants));
        }
    }
    private sealed class Catalog : IPeriodCatalog, IConfigurationCatalog
    {
        public int Calls; public bool Unavailable;
        public Task<PeriodCatalogEntry?> FindAsync(string period, CancellationToken cancellationToken)
        { Interlocked.Increment(ref Calls); if (Unavailable) throw new CatalogUnavailableException(); return Task.FromResult<PeriodCatalogEntry?>(new(period, "period-http-v1", true)); }
        public Task<ConfigurationCatalogEntry?> FindAsync(string period, string report, CancellationToken cancellationToken)
            => Task.FromResult<ConfigurationCatalogEntry?>(new(period, report, "report-http-v1", true, true, ["first", "second"]));
    }
    private sealed class Host(Grants source) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        public bool SessionActive = true;
        public Catalog Catalog { get; } = new();
        public const string Subject = "11111111-1111-1111-1111-111111111111";
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "verification-http-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql",
                ["VerificationPersistence:ConnectionString"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"),
                ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300"
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>(); services.AddSingleton<IAccessGrantSource>(source);
                services.RemoveAll<IConfigurationCatalog>(); services.AddSingleton<IConfigurationCatalog>(Catalog);
                services.RemoveAll<IPeriodCatalog>(); services.AddSingleton<IPeriodCatalog>(Catalog);
                services.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session(this));
            });
        }
        public string Token() => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "verification-http-sql",
            [new Claim("sub", Subject), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-user")],
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class Session(Host owner) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(new HttpResponseMessage(owner.SessionActive ? HttpStatusCode.NoContent : HttpStatusCode.Unauthorized));
        }
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase db;
        public string Period { get; } = "fixture-stage-http-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string Name(string stage) => Parent + "/stages/" + stage;
        public Grants Source { get; } = new(); public Host Factory { get; } public HttpClient Client { get; } public SqlStageRepository Repo { get; }
        private Fixture(IsolatedSqlDatabase database)
        {
            db = database; Repo = new(db, TimeSpan.FromMinutes(5)); Source.Parent = Parent;
            Factory = new(Source); Client = Factory.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", Factory.Token());
        }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); return new(db);
        }
        public StageBody Body() { var now = DateTimeOffset.UtcNow; return new(now.AddDays(-1).ToOffset(TimeSpan.FromHours(8)).ToString("O"), now.AddDays(1).ToString("O")); }
        public string CreatePath(string stage, Guid id) => "/v1/" + Parent + "/stages?verificationStageId=" + stage + "&requestId=" + id;
        public async Task Execute(string sql)
        { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; if (sql.Contains("@p", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@p", Period); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql)
        { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); return await cmd.ExecuteScalarAsync(); }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> StageAudits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CreateVerificationStage' AND ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        public async Task<int> StageReceipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE Operation='CreateVerificationStage' AND ResourceName='verificationPeriods/'+@p"))!;
        public async ValueTask DisposeAsync()
        {
            Client.Dispose(); await Factory.DisposeAsync();
            await Execute("""
                SET XACT_ABORT ON; BEGIN TRANSACTION;
                DELETE verification.ReportConfig WHERE PeriodId=@p;
                DELETE verification.VerificationStage WHERE PeriodId=@p;
                DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
                DELETE verification.IdempotencyRecord WHERE ResourceName='verificationPeriods/'+@p OR ResourceName LIKE 'verificationPeriods/'+@p+'/%';
                COMMIT;
                """);
        }
    }
}
