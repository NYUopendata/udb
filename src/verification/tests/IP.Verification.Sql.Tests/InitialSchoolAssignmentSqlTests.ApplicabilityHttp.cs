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
    public async Task Product_http_changes_one_school_set_and_replays_the_same_result()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        await f.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'c3','r3','first')");
        var school = f.SchoolName(1);
        var source = new ApplicabilityHttpSource(f, school);
        await using var host = new ApplicabilityHost(f, source);
        using var client = host.Client();
        var etag = await Progress(f, school);
        var requestId = Guid.NewGuid();
        var body = JsonSerializer.Serialize(new { desiredReportConfigs = new[] { f.Parent + "/reportConfigs/c1", f.Parent + "/reportConfigs/c2", f.Parent + "/reportConfigs/c3" }, schoolVerificationEtag = etag, reason = "新增該校表冊", requestId });

        var first = await ChangeHttp(client, school, body);
        var replay = await ChangeHttp(client, school, body);
        var newCheck = await f.Scalar("SELECT State FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r3'");
        var changes = await f.Count("SchoolApplicabilityChange");
        using var result = JsonDocument.Parse(first.Body);

        Assert.Equal(200, first.Status);
        Assert.True(first.NoStore);
        Assert.Equal(200, replay.Status);
        Assert.Equal(first.Body, replay.Body);
        Assert.Equal("PENDING", newCheck);
        Assert.Equal(1, changes);
        Assert.Equal(3, result.RootElement.GetProperty("expectedReportCount").GetInt32());
    }

    [Fact]
    public async Task Product_http_denies_missing_exact_management_grant_before_source_or_write()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        var school = f.SchoolName(1);
        var source = new ApplicabilityHttpSource(f, school);
        await using var host = new ApplicabilityHost(f, source) { Allowed = false };
        using var client = host.Client();

        var result = await ChangeHttp(client, school, "{}");
        var changes = await f.Count("SchoolApplicabilityChange");
        using var json = JsonDocument.Parse(result.Body);

        Assert.Equal(403, result.Status);
        Assert.True(result.NoStore);
        Assert.Equal("ACCESS_DENIED", json.RootElement.GetProperty("error").GetProperty("details")[0].GetProperty("reason").GetString());
        Assert.Equal(0, source.Calls);
        Assert.Equal(0, changes);
    }

    [Fact]
    public async Task Product_http_rejects_stale_school_etag_without_changing_membership()
    {
        await using var f = await Fixture.Create();
        await f.Service.InitializeAsync(f.Actor, f.Request);
        var school = f.SchoolName(1);
        var source = new ApplicabilityHttpSource(f, school);
        await using var host = new ApplicabilityHost(f, source);
        using var client = host.Client();
        var body = JsonSerializer.Serialize(new { desiredReportConfigs = new[] { f.Parent + "/reportConfigs/c1" },
            schoolVerificationEtag = "\"" + new string('A', 64) + "\"", reason = "移除表冊", requestId = Guid.NewGuid() });

        var response = await ChangeHttp(client, school, body);
        var changes = await f.Count("SchoolApplicabilityChange");
        var memberCount = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s001'");

        Assert.Equal(409, response.Status);
        Assert.True(response.NoStore);
        Assert.Contains("ETAG_MISMATCH", response.Body);
        Assert.Equal(0, changes);
        Assert.Equal(2, memberCount);
    }

    private static async Task<(int Status, bool NoStore, string Body)> ChangeHttp(HttpClient client, string school, string body)
    {
        using var response = await client.PostAsync("/v1/" + school + ":changeApplicability", new StringContent(body, Encoding.UTF8, "application/json"));
        return ((int)response.StatusCode, response.Headers.CacheControl?.NoStore == true,
            await response.Content.ReadAsStringAsync());
    }

    private sealed class ApplicabilityHttpSource(Fixture fixture, string school) : ISchoolApplicabilitySource
    {
        public int Calls { get; private set; }
        public async Task<SchoolApplicabilitySourceSnapshot?> ReadAsync(string name, IReadOnlyList<string> desired, CancellationToken cancellationToken)
        {
            Calls++;
            if (name != school) return null;
            var ids = desired.Select(x => x[(x.LastIndexOf('/') + 1)..]).ToArray();
            return await ApplicabilitySource(fixture, school, ids);
        }
    }

    private sealed class ApplicabilityHost(Fixture fixture, ApplicabilityHttpSource source) : WebApplicationFactory<Program>, IAccessGrantSource
    {
        private readonly RSA key = RSA.Create(2048);
        public bool Allowed { get; set; } = true;
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "applicability-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationApplicability:Mode"] = "Enabled", ["VerificationApplicability:MaximumSourceAgeSeconds"] = "300"
            }));
            builder.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(this);
                s.RemoveAll<ISchoolApplicabilitySource>(); s.AddSingleton<ISchoolApplicabilitySource>(source);
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session());
            });
        }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [], Allowed
                ? [new(BusinessRole.Workgroup, VerificationOperation.ChangeSchoolApplicability, fixture.SchoolName(1), true)] : []));
        public HttpClient Client()
        {
            var client = CreateClient();
            var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "applicability-sql",
                [new Claim("sub", "11111111-1111-1111-1111-111111111111"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-applicability-admin")],
                DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
            client.DefaultRequestHeaders.Authorization = new("Bearer", token);
            return client;
        }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class Session : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
        }
    }
}
