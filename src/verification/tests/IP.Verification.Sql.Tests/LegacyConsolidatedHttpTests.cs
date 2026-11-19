using System.Data;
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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Revoked_management_grant_blocks_replay_of_a_successful_http_close()
    {
        var database = new LegacyConsolidatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("SQL connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("SQL machine required."));
        var catalog = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        var name = await Seed(database, catalog);
        var grants = new Grants(name);
        var repository = new LegacyConsolidatedReportConfigRepository(database, TimeSpan.FromMinutes(5));
        await using var host = new Host(grants, repository, catalog);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var get = await client.GetAsync("/v1/" + name);
        using var document = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
        var body = new { etag = document.RootElement.GetProperty("etag").GetString(), reason = "http close", requestId = Guid.NewGuid() };
        using var close = await client.PostAsJsonAsync("/v1/" + name + ":close", body);
        grants.Allowed = false;
        using var denied = await client.PostAsJsonAsync("/v1/" + name + ":close", body);
        var state = await repository.ReadAsync(name);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.NotNull(state);
        Assert.Equal("CLOSED", state.State);
    }

    private async Task<string> Seed(LegacyConsolidatedSqlDatabase database, string catalog, string? reportKey = null)
    {
        var key = Guid.NewGuid().ToString("N")[..12];
        var resourceId = reportKey is null ? new LegacyResourceIdentifier().Encode(key)
            : "r" + Guid.NewGuid().ToString("N") + new string('a', 30);
        var report = reportKey ?? Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_HTTP_REPORT") ?? throw new InvalidOperationException("HTTP catalog required.");
        await using var connection = await database.OpenAsync();
        using var seed = connection.CreateCommand();
        seed.CommandText = """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            IF NOT EXISTS(SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WITH(UPDLOCK,HOLDLOCK)
                WHERE PERIOD_KEY=@catalog AND SECTION=N'First')
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW(PERIOD_KEY,SECTION,OPEN_AT_UTC,CLOSE_AT_UTC)
                VALUES(@catalog,N'First',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESOURCE_ID)
                VALUES(@key,1,@catalog,N'First',@report,N'Processing',N'Y',N'2026/11/19 00:00:00',@catalog,7,@resource);
            COMMIT;
            """;
        seed.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resourceId;
        seed.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = key;
        seed.Parameters.Add("@catalog", SqlDbType.NVarChar, 12).Value = catalog;
        seed.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = report;
        await seed.ExecuteNonQueryAsync();
        var identifiers = new LegacyResourceIdentifier();
        return $"verificationPeriods/{identifiers.Encode(catalog)}/reportConfigs/{resourceId}";
    }

    private sealed class Grants(string name, string? createParent = null, bool allowUpdate = false) : IAccessGrantSource
    {
        public bool Allowed { get; set; } = true;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            List<ResourceGrant> grants = [];
            if (Allowed)
            {
                grants.Add(new(BusinessRole.SystemAdministrator, VerificationOperation.ReadReportConfig, name, true));
                grants.Add(new(BusinessRole.SystemAdministrator, VerificationOperation.CloseReportConfig, name, true));
                if (allowUpdate)
                    grants.Add(new(BusinessRole.SystemAdministrator, VerificationOperation.UpdateReportConfig, name, true));
                if (createParent is not null)
                    grants.Add(new(BusinessRole.SystemAdministrator, VerificationOperation.CreateReportConfig, createParent, true));
            }
            return Task.FromResult<AccessSnapshot?>(new(actor, true, [], grants));
        }
    }

    private sealed record CreationAdapters(IReportConfigCreationRepository Repository, IConfigurationCatalog Catalog);

    private sealed class Host(Grants grants, IReportConfigRepository repository, string user, CreationAdapters? creation = null, bool configured = false) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration(ConfigureConfiguration);
            builder.ConfigureServices(ConfigureServices);
        }
        private void ConfigureConfiguration(WebHostBuilderContext context, IConfigurationBuilder config)
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid",
                ["Identity:Audience"] = "verification-http-sql", ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(),
                ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = configured ? "LegacyConsolidatedSql" : "Unconfigured",
                ["VerificationPersistence:ConnectionString"] = configured ? Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") : null,
                ["VerificationPersistence:ExpectedMachine"] = configured ? Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") : null,
                ["VerificationPersistence:IdempotencyRetentionSeconds"] = configured ? "300" : null
            });
        }
        private void ConfigureServices(IServiceCollection services)
        {
            services.RemoveAll<IAccessGrantSource>();
            services.AddSingleton<IAccessGrantSource>(grants);
            if (!configured)
            {
                services.RemoveAll<IReportConfigRepository>();
                services.AddSingleton(repository);
            }
            if (creation is not null)
            {
                services.RemoveAll<IReportConfigCreationRepository>();
                services.AddSingleton(creation.Repository);
                services.RemoveAll<IConfigurationCatalog>();
                services.AddSingleton(creation.Catalog);
            }
            services.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session());
        }
        public string Token() => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            "https://identity.example.invalid", "verification-http-sql",
            [new Claim("sub", "11111111-1111-1111-1111-111111111111"),
             new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", user)],
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5),
            new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) key.Dispose();
        }
        private sealed class Session : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
        }
    }
}
