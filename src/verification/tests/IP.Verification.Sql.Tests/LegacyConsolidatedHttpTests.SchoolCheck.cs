using System.Net;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Sql.Tests;

public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Configured_school_check_get_reads_completed_result_from_legacy_tables()
    {
        var fixture = new SchoolCheckFixture("COMPLETE");
        await using var host = new Host(new Grants(fixture.ConfigName), new LegacyConsolidatedReportConfigRepository(fixture.Database, TimeSpan.FromMinutes(5)), fixture.User, configured: true);
        await using var app = host.WithWebHostBuilder(fixture.Configure);
        using var client = app.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + fixture.Name);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(fixture.Name, json.RootElement.GetProperty("name").GetString());
        Assert.Equal("COMPLETED", json.RootElement.GetProperty("state").GetString());
        Assert.Equal(fixture.ConfigName, json.RootElement.GetProperty("reportConfig").GetString());
        Assert.Equal(fixture.Name + "/responses/1", json.RootElement.GetProperty("currentResponse").GetString());
    }

    [Fact]
    public async Task Configured_school_check_get_rejects_incomplete_assignment_evidence()
    {
        var fixture = new SchoolCheckFixture("INCOMPLETE");
        await using var host = new Host(new Grants(fixture.ConfigName), new LegacyConsolidatedReportConfigRepository(fixture.Database, TimeSpan.FromMinutes(5)), fixture.User, configured: true);
        await using var app = host.WithWebHostBuilder(fixture.Configure);
        using var client = app.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + fixture.Name);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    private sealed class SchoolCheckFixture(string scenario) : IAccessGrantSource
    {
        private readonly string period = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_PERIOD") ?? throw new InvalidOperationException("Owned fixture required.");
        private readonly string form = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_FORM") ?? throw new InvalidOperationException("Owned fixture required.");
        private readonly string school = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_SCHOOL") ?? throw new InvalidOperationException("Owned fixture required.");
        public string User { get; } = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        public LegacyConsolidatedSqlDatabase Database { get; } = new(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("Connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("Machine required."));
        public string ConfigName => $"verificationPeriods/{Encode(period)}/reportConfigs/{Encode(form)}";
        public string Name => $"verificationPeriods/{Encode(period)}/schoolVerifications/{Encode(school)}/reportChecks/{Encode(form)}";
        private string Encode(string value) => new LegacyResourceIdentifier().Encode(value);
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration(ConfigureSettings);
            builder.ConfigureServices(ConfigureAccess);
        }
        private void ConfigureSettings(WebHostBuilderContext context, IConfigurationBuilder config)
            => config.AddInMemoryCollection(new Dictionary<string, string?> { ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "30" });
        private void ConfigureAccess(IServiceCollection services)
        {
            services.RemoveAll<IAccessGrantSource>();
            services.AddSingleton<IAccessGrantSource>(this);
        }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [Encode(school)], [new(BusinessRole.School, VerificationOperation.ReadReportCheck, Name, true)]));
    }
}
