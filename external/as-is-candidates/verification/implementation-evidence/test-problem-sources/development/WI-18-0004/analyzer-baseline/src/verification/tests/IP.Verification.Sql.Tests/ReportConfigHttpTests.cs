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

public sealed partial class ReportConfigHttpTests
{
    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Create_get_close_http_uses_real_di_repository_and_preserves_school_facts(string stage)
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var before = await f.BusinessRows();
        var path = f.CreatePath(Guid.NewGuid());
        using var created = await f.Client.PostAsJsonAsync(path, CreateBody(stage));
        Assert.Equal(HttpStatusCode.OK, created.StatusCode); var resource = await Json(created);
        Assert.Equal(f.Source.Resource, resource.GetProperty("name").GetString()); Assert.Equal("OPEN", resource.GetProperty("state").GetString());
        Assert.Equal(stage, resource.GetProperty("section").GetString()); Assert.Equal(8, resource.GetProperty("displayOrder").GetInt32());
        using var get = await f.Client.GetAsync("/v1/" + f.Source.Resource);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode); Assert.Equal(await created.Content.ReadAsStringAsync(), await get.Content.ReadAsStringAsync());
        using var close = await f.Client.PostAsJsonAsync("/v1/" + f.Source.Resource + ":close", new CloseBody(resource.GetProperty("etag").GetString()!, "close created", Guid.NewGuid()));
        Assert.Equal(HttpStatusCode.OK, close.StatusCode); var closed = await Json(close);
        Assert.Equal(resource.GetProperty("createTime").GetString(), closed.GetProperty("createTime").GetString());
        Assert.Equal("CLOSED", closed.GetProperty("state").GetString());
        Assert.Equal(before, await f.BusinessRows()); Assert.Equal(1, await f.CreateAudits()); Assert.Equal(1, await f.CreateReceipts());
        await f.AssertCreateActor();
        using var scope = f.Factory.Services.CreateScope(); Assert.IsType<SqlReportConfigCreationRepository>(scope.ServiceProvider.GetRequiredService<IReportConfigCreationRepository>());
    }

    [Theory]
    [InlineData(false, 403)]
    [InlineData(true, 409)]
    public async Task Create_duplicate_report_checks_read_permission_of_actual_existing_config_not_requested_id(bool readExisting, int expected)
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var before = await f.BusinessRows();
        if (readExisting) f.Source.Resource = f.Name;
        using var response = await f.Client.PostAsJsonAsync(f.CreatePath(Guid.NewGuid()), new { report = "reports/report1", section = "first", displayOrder = 8 });
        Assert.Equal(expected, (int)response.StatusCode); await AssertReason(response, readExisting ? "REPORT_CONFIG_EXISTS" : "ACCESS_DENIED");
        Assert.Equal(before, await f.BusinessRows()); Assert.Null(await f.Configs.ReadAsync($"verificationPeriods/{f.Period}/reportConfigs/c3"));
        Assert.Equal(0, await f.CreateAudits()); Assert.Equal(0, await f.CreateReceipts());
    }

    [Fact]
    public async Task Create_concurrent_replay_ignores_unavailable_catalog_after_success_and_rejects_changed_target()
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var id = Guid.NewGuid(); var path = f.CreatePath(id);
        var responses = await Task.WhenAll(f.Client.PostAsJsonAsync(path, CreateBody()), f.Client.PostAsJsonAsync(path, CreateBody()));
        using var one = responses[0]; using var two = responses[1];
        Assert.Equal(HttpStatusCode.OK, one.StatusCode); Assert.Equal(HttpStatusCode.OK, two.StatusCode);
        var original = await one.Content.ReadAsStringAsync(); Assert.Equal(original, await two.Content.ReadAsStringAsync());
        f.Factory.Catalog.Variant = "unavailable";
        using var replay = await f.Client.PostAsJsonAsync(path, CreateBody()); Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(original, await replay.Content.ReadAsStringAsync());
        using var changed = await f.Client.PostAsJsonAsync(path.Replace("reportConfigId=c3", "reportConfigId=c4"), CreateBody());
        Assert.Equal(HttpStatusCode.BadRequest, changed.StatusCode); await AssertReason(changed, "REQUEST_ID_REUSED");
        Assert.Equal(1, await f.CreateAudits()); Assert.Equal(1, await f.CreateReceipts());
    }

    [Theory]
    [InlineData("school")]
    [InlineData("revoked")]
    [InlineData("no-grant")]
    [InlineData("other-period")]
    public async Task Create_denied_real_http_request_does_not_write_or_lookup_catalog(string scenario)
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var before = await f.BusinessRows();
        if (scenario == "school") f.Source.Role = BusinessRole.School;
        if (scenario == "revoked") f.Source.RevokeAfterFirstLookup = true;
        if (scenario == "no-grant") f.Source.CreateParent = null;
        if (scenario == "other-period") f.Source.CreateParent = "verificationPeriods/other";
        using var response = await f.Client.PostAsJsonAsync(f.CreatePath(Guid.NewGuid()), CreateBody());
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode); Assert.Equal(0, f.Factory.Catalog.Calls);
        Assert.Null(await f.Configs.ReadAsync(f.Source.Resource)); Assert.Equal(before, await f.BusinessRows());
        Assert.Equal(0, await f.CreateAudits()); Assert.Equal(0, await f.CreateReceipts());
    }

    [Theory]
    [InlineData("catalog", 503, "CATALOG_UNAVAILABLE")]
    [InlineData("stage", 400, "STAGE_NOT_CONFIGURED")]
    [InlineData("expired", 400, "PERIOD_CLOSED")]
    public async Task Create_dependency_and_policy_failures_preserve_sql(string scenario, int expected, string reason)
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var before = await f.BusinessRows();
        if (scenario == "catalog") f.Factory.Catalog.Variant = "unavailable";
        if (scenario == "stage") await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@period AND Stage='second'; DELETE verification.VerificationStage WHERE PeriodId=@period AND Stage='second'");
        if (scenario == "expired") await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@period");
        using var response = await f.Client.PostAsJsonAsync(f.CreatePath(Guid.NewGuid()), CreateBody("second"));
        Assert.Equal(expected, (int)response.StatusCode); await AssertReason(response, reason);
        Assert.Null(await f.Configs.ReadAsync(f.Source.Resource)); Assert.Equal(before, await f.BusinessRows());
        Assert.Equal(0, await f.CreateAudits()); Assert.Equal(0, await f.CreateReceipts());
    }

    [Fact]
    public async Task Create_real_http_sql_failure_rolls_back_and_same_id_retries_once()
    {
        await using var f = await Fixture.Create(); f.AllowCreate(); var path = f.CreatePath(Guid.NewGuid());
        await f.Execute("CREATE TRIGGER verification.wi07_create_http_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51013,'secret-sentinel create fault',1; END");
        try
        {
            using var failed = await f.Client.PostAsJsonAsync(path, CreateBody()); Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
            Assert.DoesNotContain("secret-sentinel", await failed.Content.ReadAsStringAsync());
        }
        finally { await f.Execute("DROP TRIGGER verification.wi07_create_http_fault"); }
        Assert.Null(await f.Configs.ReadAsync(f.Source.Resource)); Assert.Equal(0, await f.CreateAudits()); Assert.Equal(0, await f.CreateReceipts());
        using var retry = await f.Client.PostAsJsonAsync(path, CreateBody()); Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(1, await f.CreateAudits()); Assert.Equal(1, await f.CreateReceipts());
    }

    private static object CreateBody(string section = "first") => new
    { report = "reports/report2", section, displayOrder = 8, name = "verificationPeriods/other/reportConfigs/spoof", actor = "spoof", state = "CLOSED" };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Get_then_close_uses_server_version_and_reads_current_closed_state(bool secondStage)
    {
        await using var f = await Fixture.Create();
        var name = secondStage ? f.Second : f.Name; f.Source.Resource = name; f.Source.AllowRead = true;
        var original = await f.Configs.ReadAsync(name); var schoolRows = await f.BusinessRows();
        using var get = await f.Client.GetAsync("/v1/" + name);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode); Assert.True(get.Headers.CacheControl?.NoStore);
        var open = await Json(get);
        Assert.Equal("OPEN", open.GetProperty("state").GetString()); Assert.False(open.TryGetProperty("updateTime", out _));
        Assert.Equal(original!.ETag, open.GetProperty("etag").GetString());
        Assert.Equal(original, await f.Configs.ReadAsync(name));
        Assert.Equal(0, await f.CloseAudits()); Assert.Equal(0, await f.CloseReceipts());
        using var close = await f.Client.PostAsJsonAsync("/v1/" + name + ":close",
            new CloseBody(open.GetProperty("etag").GetString()!, "使用GET版本", Guid.NewGuid()));
        Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        using var after = await f.Client.GetAsync("/v1/" + name);
        Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.Equal(await close.Content.ReadAsStringAsync(), await after.Content.ReadAsStringAsync());
        Assert.NotEqual(original.ETag, (await Json(after)).GetProperty("etag").GetString());
        Assert.Equal(schoolRows, await f.BusinessRows()); Assert.Equal(1, await f.CloseAudits()); Assert.Equal(1, await f.CloseReceipts());
    }

    [Theory]
    [InlineData("close-only", 403)]
    [InlineData("other-period", 403)]
    [InlineData("revoked", 403)]
    [InlineData("missing", 404)]
    public async Task Get_denial_or_absence_leaves_real_sql_unchanged(string variant, int expected)
    {
        await using var f = await Fixture.Create(); var original = await f.Configs.ReadAsync(f.Name); var schools = await f.BusinessRows();
        f.Source.AllowRead = variant != "close-only";
        if (variant == "other-period") f.Source.Resource = f.Name.Replace(f.Period, "other");
        if (variant == "revoked") f.Source.RevokeAfterFirstLookup = true;
        var target = f.Name;
        if (variant == "missing") { target = f.Name.Replace("/c1", "/missing"); f.Source.Resource = target; }
        using var response = await f.Client.GetAsync("/v1/" + target);
        Assert.Equal(expected, (int)response.StatusCode);
        await AssertReason(response, expected == 404 ? "RESOURCE_NOT_FOUND" : "ACCESS_DENIED");
        Assert.Equal(original, await f.Configs.ReadAsync(f.Name)); Assert.Equal(schools, await f.BusinessRows());
        Assert.Equal(0, await f.CloseAudits()); Assert.Equal(0, await f.CloseReceipts());
    }

    [Fact]
    public async Task Real_close_http_preserves_school_results_and_serializes_first_and_second_resource_outputs()
    {
        await using var f = await Fixture.Create();
        var check = await f.Responses.ReadAsync(f.Check); Assert.NotNull(check);
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Responses.PersistResponseAsync(f.Actor,
            new(f.Check, check.ETag, check.DataRevision, "問題仍保留", Guid.NewGuid()))).Status);
        var before = await f.BusinessRows();
        var first = await f.Body(f.Name);
        using var response = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", first);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resource = await Json(response);
        Assert.Equal(f.Name, resource.GetProperty("name").GetString());
        Assert.Equal("reports/report1", resource.GetProperty("report").GetString());
        Assert.Equal("first", resource.GetProperty("section").GetString());
        Assert.Equal("CLOSED", resource.GetProperty("state").GetString());
        Assert.Equal(before, await f.BusinessRows());
        var pending = await f.Responses.ReadAsync(f.Check.Replace("s01", "s02"));
        Assert.Equal(ResponseWriteStatus.ReportClosed, (await f.Responses.PersistResponseAsync(f.Actor,
            new(pending!.Name, pending.ETag, pending.DataRevision, "", Guid.NewGuid()))).Status);
        f.Source.Resource = f.Second;
        using var second = await f.Client.PostAsJsonAsync("/v1/" + f.Second + ":close", await f.Body(f.Second));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode); Assert.Equal("second", (await Json(second)).GetProperty("section").GetString());
        Assert.Equal(before, await f.BusinessRows());
        Assert.Equal(2, await f.CloseAudits());
        await f.AssertActorAndReason();
        using var scope = f.Factory.Services.CreateScope();
        Assert.IsType<SqlReportConfigRepository>(scope.ServiceProvider.GetRequiredService<IReportConfigRepository>());
    }

    [Theory]
    [InlineData("school", 403)]
    [InlineData("no-grant", 403)]
    [InlineData("other-period", 403)]
    [InlineData("revoked-before-command", 403)]
    [InlineData("session-revoked", 401)]
    [InlineData("no-token", 401)]
    public async Task Authorization_failures_on_real_endpoint_leave_all_sql_rows_unchanged(string scenario, int expected)
    {
        await using var f = await Fixture.Create(); var before = await f.BusinessRows(); var original = await f.Configs.ReadAsync(f.Name);
        if (scenario == "school") f.Source.Role = BusinessRole.School;
        if (scenario == "no-grant") f.Source.Granted = false;
        if (scenario == "other-period") f.Source.Resource = f.Name.Replace(f.Period, "another-period");
        if (scenario == "revoked-before-command") f.Source.RevokeAfterFirstLookup = true;
        if (scenario == "session-revoked") f.Factory.SessionActive = false;
        if (scenario == "no-token") f.Client.DefaultRequestHeaders.Authorization = null;
        using var response = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", await f.Body(f.Name));
        Assert.Equal(expected, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Equal(original, await f.Configs.ReadAsync(f.Name)); Assert.Equal(before, await f.BusinessRows());
        Assert.Equal(0, await f.CloseAudits()); Assert.Equal(0, await f.CloseReceipts());
    }

    [Fact]
    public async Task Duplicate_http_request_returns_same_resource_without_duplicate_audit_and_changed_payload_is_rejected()
    {
        await using var f = await Fixture.Create(); var body = await f.Body(f.Name);
        var requests = await Task.WhenAll(f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body), f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body));
        using var one = requests[0]; using var two = requests[1];
        Assert.Equal(HttpStatusCode.OK, one.StatusCode); Assert.Equal(HttpStatusCode.OK, two.StatusCode);
        Assert.Equal(await one.Content.ReadAsStringAsync(), await two.Content.ReadAsStringAsync());
        Assert.Equal(1, await f.CloseAudits()); Assert.Equal(1, await f.CloseReceipts());
        using var reuse = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body with { reason = "different" });
        Assert.Equal(HttpStatusCode.BadRequest, reuse.StatusCode); await AssertReason(reuse, "REQUEST_ID_REUSED");
        using var stale = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body with { requestId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode); await AssertReason(stale, "ETAG_MISMATCH");
        Assert.Equal(1, await f.CloseAudits());
    }

    [Fact]
    public async Task Real_sql_failure_returns_safe_http_error_rolls_back_and_same_request_can_retry()
    {
        await using var f = await Fixture.Create(); var body = await f.Body(f.Name); var before = await f.Configs.ReadAsync(f.Name);
        await f.Execute("CREATE TRIGGER verification.wi07_http_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51009,'secret-sentinel SQL fault',1; END");
        try
        {
            using var failed = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body);
            Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
            var text = await failed.Content.ReadAsStringAsync(); Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text);
        }
        finally { await f.Execute("DROP TRIGGER verification.wi07_http_fault"); }
        Assert.Equal(before, await f.Configs.ReadAsync(f.Name)); Assert.Equal(0, await f.CloseAudits()); Assert.Equal(0, await f.CloseReceipts());
        using var retried = await f.Client.PostAsJsonAsync("/v1/" + f.Name + ":close", body);
        Assert.Equal(HttpStatusCode.OK, retried.StatusCode); Assert.Equal(1, await f.CloseAudits()); Assert.Equal(1, await f.CloseReceipts());
    }

    [Fact]
    public async Task Authorized_missing_config_returns_resource_not_found()
    {
        await using var f = await Fixture.Create(); var body = await f.Body(f.Name); f.Source.Resource = f.Name.Replace("/c1", "/missing");
        using var response = await f.Client.PostAsJsonAsync("/v1/" + f.Source.Resource + ":close", body);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode); await AssertReason(response, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await f.CloseAudits());
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response)
    { using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); return json.RootElement.Clone(); }
    private static async Task AssertReason(HttpResponseMessage response, string reason)
        => Assert.Contains((await Json(response)).GetProperty("error").GetProperty("details").EnumerateArray(), x =>
            x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);

    private sealed record CloseBody(string etag, string reason, Guid requestId, string actor = "spoof", string state = "OPEN");
    private sealed class Grants : IAccessGrantSource
    {
        public string Resource = "";
        public BusinessRole Role = BusinessRole.SystemAdministrator;
        public bool Granted = true;
        public bool AllowRead;
        public bool AllowUpdate;
        public string? CreateParent;
        public bool RevokeAfterFirstLookup;
        private int calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            var count = Interlocked.Increment(ref calls);
            var grants = new List<ResourceGrant>();
            if (Granted && (!RevokeAfterFirstLookup || count == 1))
            {
                grants.Add(new(Role, VerificationOperation.CloseReportConfig, Resource, true));
                if (AllowRead) grants.Add(new(Role, VerificationOperation.ReadReportConfig, Resource, true));
                if (AllowUpdate) grants.Add(new(Role, VerificationOperation.UpdateReportConfig, Resource, true));
                if (CreateParent is not null) grants.Add(new(Role, VerificationOperation.CreateReportConfig, CreateParent, true));
            }
            return Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], grants));
        }
    }

    private sealed class Catalog : IConfigurationCatalog
    {
        public int Calls; public string Variant = "ok";
        public Task<ConfigurationCatalogEntry?> FindAsync(string period, string report, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls); if (Variant == "unavailable") throw new CatalogUnavailableException();
            return Task.FromResult<ConfigurationCatalogEntry?>(new(period, report, "catalog-http-v1", true, true, ["first", "second"]));
        }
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
        public string Period { get; } = "fixture-http-" + Guid.NewGuid().ToString("N");
        public string Name => $"verificationPeriods/{Period}/reportConfigs/c1";
        public string Second => $"verificationPeriods/{Period}/reportConfigs/c2";
        public string Check => $"verificationPeriods/{Period}/schoolVerifications/s01/reportChecks/r1";
        public VerificationActor Actor { get; } = new("https://identity.example.invalid", Guid.Parse(Host.Subject), "http-user");
        public Grants Source { get; } = new();
        public Host Factory { get; }
        public HttpClient Client { get; }
        public SqlReportConfigRepository Configs { get; }
        public SqlReportRepository Responses { get; }
        private Fixture(IsolatedSqlDatabase database)
        {
            db = database; Configs = new(db, TimeSpan.FromMinutes(5)); Responses = new(db, TimeSpan.FromMinutes(5));
            Source.Resource = Name; Factory = new(Source); Client = Factory.CreateClient(); Client.DefaultRequestHeaders.Authorization = new("Bearer", Factory.Token());
        }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                  VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),(@period,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@period,'c1','report1','first'),(@period,'c2','report1','second');
                INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s01'),(@period,'s02');
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@period,'s01','r1','report1',N'd1'),(@period,'s02','r1','report1',N'd1');
                """);
            return f;
        }
        public void AllowCreate()
        { Source.CreateParent = $"verificationPeriods/{Period}"; Source.Resource = $"verificationPeriods/{Period}/reportConfigs/c3"; Source.AllowRead = true; }
        public string CreatePath(Guid id) => $"/v1/verificationPeriods/{Period}/reportConfigs?reportConfigId=c3&requestId={id:D}";
        public async Task<int> CreateAudits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CreateReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%'"))!;
        public async Task<int> CreateReceipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE Operation='CreateReportConfig' AND ResourceName='verificationPeriods/'+@period"))!;
        public async Task AssertCreateActor() => Assert.Equal(1, (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CreateReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%' AND ActorIssuer=N'https://identity.example.invalid' AND ActorSubject='11111111-1111-1111-1111-111111111111' AND LegacyUserKey=N'http-user' AND Reason=N'Catalog revision: catalog-http-v1'"))!);
        public async Task<CloseBody> Body(string name) => new((await Configs.ReadAsync(name))!.ETag, "提前Close原因", Guid.NewGuid());
        public async Task Execute(string sql)
        {
            await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql;
            if (sql.Contains("@period", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@period", Period);
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<object?> Scalar(string sql)
        {
            await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@period", Period); return await cmd.ExecuteScalarAsync();
        }
        public async Task<int> CloseAudits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CloseReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%'"))!;
        public async Task<int> CloseReceipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE Operation='CloseReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%'"))!;
        public async Task<string> BusinessRows() => (string)(await Scalar("SELECT c.SchoolId,c.State,c.ResponseRevision,c.CurrentResponseRevision,c.Version,s.RequirementRevision,s.Version AS SchoolVersion FROM verification.ReportCheck c JOIN verification.SchoolVerification s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId WHERE c.PeriodId=@period ORDER BY c.SchoolId FOR JSON PATH,INCLUDE_NULL_VALUES"))!;
        public async Task AssertActorAndReason()
        {
            Assert.Equal(2, (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CloseReportConfig' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%' AND ActorIssuer=N'https://identity.example.invalid' AND ActorSubject='11111111-1111-1111-1111-111111111111' AND LegacyUserKey=N'http-user' AND Reason=N'提前Close原因'"))!);
        }
        public async ValueTask DisposeAsync()
        {
            Client.Dispose(); await Factory.DisposeAsync();
            await Execute("""
                SET XACT_ABORT ON; BEGIN TRANSACTION;
                UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@period;
                DELETE verification.CheckResponseHistory WHERE PeriodId=@period;
                DELETE verification.ReportCheck WHERE PeriodId=@period;
                DELETE verification.SchoolVerification WHERE PeriodId=@period;
                DELETE verification.ReportConfig WHERE PeriodId=@period;
                DELETE verification.VerificationStage WHERE PeriodId=@period;
                DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@period+'/%';
                DELETE verification.IdempotencyRecord WHERE ResourceName='verificationPeriods/'+@period OR ResourceName LIKE 'verificationPeriods/'+@period+'/%';
                COMMIT;
                """);
        }
    }
}
