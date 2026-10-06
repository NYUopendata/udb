using System.Text.Json;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class CashFlowsCommandTests
{
    [Fact]
    public void Invalid_university_lookup_mode_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-1.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "50", "30", "5", "285"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifactPath = Path.Combine(Path.GetTempPath(), $"cash-flows-{Guid.NewGuid():N}.json");

        var exitCode = CashFlowsCommand.Run(
            ["cash-flows", "import", "--file", path, "--sheet", "財2-1", "--target", "json", "--output", artifactPath, "--university-lookup", "invalid"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("InvalidUniversityLookupMode", root.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(root.TryGetProperty("writePlan", out _));
    }

    [Fact]
    public void Json_target_without_output_returns_structured_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-1.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "50", "30", "5", "285"],
            ]);
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = CashFlowsCommand.Run(
            ["cash-flows", "import", "--file", path, "--sheet", "財2-1", "--target", "json"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("MissingOutputPath", root.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(root.TryGetProperty("writePlan", out _));
    }

    [Fact]
    public void Dry_run_rejects_mssql_target_to_prevent_database_side_effects()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = CashFlowsCommand.Run(
            ["cash-flows", "import", "--file", "not-read.xlsx", "--target", "mssql", "--dry-run"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("DryRunTargetConflict", root.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(root.TryGetProperty("writePlan", out _));
    }

    [Fact]
    public void Debug_environment_rejects_mssql_target_before_database_lookup()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var originalEnvironment = Environment.GetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT");

        int exitCode;
        try
        {
            Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT", "Debug");
            exitCode = CashFlowsCommand.Run(
                ["cash-flows", "import", "--file", "not-read.xlsx", "--target", "mssql"],
                output,
                error);
        }
        finally
        {
            Environment.SetEnvironmentVariable("IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT", originalEnvironment);
        }

        Assert.Equal(2, exitCode);
        Assert.Equal(string.Empty, error.ToString());

        using var document = JsonDocument.Parse(output.ToString());
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal("PersistenceTargetNotAllowed", root.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(root.TryGetProperty("writePlan", out _));
    }

    [Fact]
    public void Json_target_requires_legacy_lookup_connection_before_artifact()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-1.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "50", "30", "5", "285"],
            ]);
        var artifactPath = Path.Combine(Path.GetTempPath(), $"cash-flows-{Guid.NewGuid():N}.json");
        using var output = new StringWriter();
        using var error = new StringWriter();
        var originalDirectory = Directory.GetCurrentDirectory();
        var settingsDirectory = Path.Combine(Path.GetTempPath(), "ipweb-accounting-import-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(settingsDirectory);
        File.WriteAllText(
            Path.Combine(settingsDirectory, "appsettings.local.json"),
            """
            {
              "ConnectionStrings": {
                "Opendata": ""
              }
            }
            """);

        int exitCode;
        try
        {
            Directory.SetCurrentDirectory(settingsDirectory);
            exitCode = CashFlowsCommand.Run(
                ["cash-flows", "import", "--file", path, "--sheet", "財2-1", "--target", "json", "--output", artifactPath],
                output,
                error);
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
        }

        Assert.Equal(2, exitCode);
        Assert.False(File.Exists(artifactPath));

        using var summaryDocument = JsonDocument.Parse(output.ToString());
        var summary = summaryDocument.RootElement;
        Assert.False(summary.GetProperty("success").GetBoolean());
        Assert.Equal("UniversityLookupUnavailable", summary.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.False(summary.TryGetProperty("writePlan", out _));
    }
}
