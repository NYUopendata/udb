using IPWeb.AccountingImport.Cli.Configuration;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class CliSettingsTests
{
    [Fact]
    public void LoadDefault_resolves_named_opendata_connection_for_active_environment()
    {
        var originalDirectory = Directory.GetCurrentDirectory();
        var settingsDirectory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-cli-settings", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(settingsDirectory);

        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.json"),
            """
            {
              "EnvironmentName": "Test"
            }
            """);
        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.test.json"),
            """
            {
              "AppSettings": {
                "DefaultConnectionStringName": "HEIP_Conn_Test",
                "opendata": "HEIP_Conn_Test"
              },
              "Persistence": {
                "AllowedTargets": [
                  "json",
                  "mssql"
                ]
              },
              "ConnectionStrings": {
                "HEIP_Conn_Test": "Server=test-default"
              }
            }
            """);
        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.local.json"),
            """
            {
              "ConnectionStrings": {
                "HEIP_Conn_Test": "Server=test-override"
              }
            }
            """);

        try
        {
            Directory.SetCurrentDirectory(settingsDirectory);
            var settings = CliSettings.LoadDefault();

            Assert.Equal("Test", settings.EnvironmentName);
            Assert.Equal("Server=test-override", settings.GetConnectionString("Opendata"));
            Assert.True(settings.IsTargetAllowed(ReportPersistenceTarget.Json));
            Assert.True(settings.IsTargetAllowed(ReportPersistenceTarget.Mssql));
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
            Directory.Delete(settingsDirectory, recursive: true);
        }
    }

    [Fact]
    public void LoadDefault_resolves_named_ulist_connection_for_period_lookup()
    {
        var originalDirectory = Directory.GetCurrentDirectory();
        var settingsDirectory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-cli-settings", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(settingsDirectory);

        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.json"),
            """
            {
              "EnvironmentName": "Production"
            }
            """);
        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.production.json"),
            """
            {
              "AppSettings": {
                "opendata": "HEIP_Conn_Production",
                "ulist": "IP_Conn_Production"
              },
              "ConnectionStrings": {
                "HEIP_Conn_Production": "Server=heip",
                "IP_Conn_Production": "Server=ip"
              }
            }
            """);

        try
        {
            Directory.SetCurrentDirectory(settingsDirectory);
            var settings = CliSettings.LoadDefault();

            Assert.Equal("Server=heip", settings.GetConnectionString("Opendata"));
            Assert.Equal("Server=ip", settings.GetConnectionString("Ulist"));
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
            Directory.Delete(settingsDirectory, recursive: true);
        }
    }

    [Fact]
    public void LoadDefault_keeps_direct_opendata_connection_for_backward_compatibility()
    {
        var originalDirectory = Directory.GetCurrentDirectory();
        var settingsDirectory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-cli-settings", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(settingsDirectory);

        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.json"),
            """
            {
              "EnvironmentName": "Debug",
              "ConnectionStrings": {
                "Opendata": "Server=direct-compat"
              }
            }
            """);

        try
        {
            Directory.SetCurrentDirectory(settingsDirectory);
            var settings = CliSettings.LoadDefault();

            Assert.Equal("Server=direct-compat", settings.GetConnectionString("Opendata"));
            Assert.True(settings.IsTargetAllowed(ReportPersistenceTarget.Json));
            Assert.False(settings.IsTargetAllowed(ReportPersistenceTarget.Mssql));
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
            Directory.Delete(settingsDirectory, recursive: true);
        }
    }
}
