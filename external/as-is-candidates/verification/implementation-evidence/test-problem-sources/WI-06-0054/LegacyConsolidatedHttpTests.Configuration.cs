using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Configured_consolidated_mode_resolves_legacy_services_and_reads_through_http()
    {
        var fixture = await SeedConfigured("DI_READ");
        await using var host = new Host(new Grants(fixture.Name), fixture.Repository, fixture.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + fixture.Name);
        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        using var scope = host.Services.CreateScope();
        var reader = scope.ServiceProvider.GetRequiredService<IReportConfigRepository>();
        var writer = scope.ServiceProvider.GetRequiredService<IReportConfigCreationRepository>();
        var catalog = scope.ServiceProvider.GetRequiredService<IConfigurationCatalog>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(fixture.Name, document.RootElement.GetProperty("name").GetString());
        Assert.IsType<LegacyConsolidatedReportConfigRepository>(reader);
        Assert.IsType<LegacyConsolidatedCreationRepository>(writer);
        Assert.IsType<LegacyConsolidatedConfigurationCatalog>(catalog);
    }

    [Fact]
    public async Task Unsupported_update_in_consolidated_mode_returns_unavailable_without_changing_form()
    {
        var fixture = await SeedConfigured("DI_DISABLED");
        var before = await fixture.Repository.ReadAsync(fixture.Name) ?? throw new InvalidOperationException("Fixture missing.");
        await using var host = new Host(new Grants(fixture.Name, allowUpdate: true), fixture.Repository, fixture.User, configured: true);
        using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PatchAsJsonAsync("/v1/" + fixture.Name + "?updateMask=displayOrder",
            new { etag = before.ETag, displayOrder = 99 });
        var after = await fixture.Repository.ReadAsync(fixture.Name);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(before, after);
    }

    private async Task<ConfiguredFixture> SeedConfigured(string scenario)
    {
        var database = new LegacyConsolidatedSqlDatabase(CreationVariable("VERIFICATION_CONSOLIDATED_CONNECTION"), CreationVariable("VERIFICATION_SQL_MACHINE"));
        var period = CreationVariable("VERIFICATION_CONSOLIDATED_PERIOD_" + scenario);
        var user = CreationVariable("VERIFICATION_CONSOLIDATED_CATALOG");
        var resource = "r" + Guid.NewGuid().ToString("N");
        await using var connection = await database.OpenAsync();
        using var seed = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,
                PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,RESOURCE_ID)
            VALUES(@key,1,@period,N'First',@report,N'Processing',N'Y',N'2026/11/19 00:00:00',@user,7,@resource)
            """, connection);
        seed.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = Guid.NewGuid().ToString("N")[..12];
        seed.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
        seed.Parameters.Add("@report", SqlDbType.NVarChar, 12).Value = CreationVariable("VERIFICATION_CONSOLIDATED_CREATION_REPORT");
        seed.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = user;
        seed.Parameters.Add("@resource", SqlDbType.VarChar, 63).Value = resource;
        await seed.ExecuteNonQueryAsync();
        return new("verificationPeriods/" + new LegacyResourceIdentifier().Encode(period) + "/reportConfigs/" + resource,
            user, new(database, TimeSpan.FromMinutes(5)));
    }
    private sealed record ConfiguredFixture(string Name, string User, LegacyConsolidatedReportConfigRepository Repository);
}
