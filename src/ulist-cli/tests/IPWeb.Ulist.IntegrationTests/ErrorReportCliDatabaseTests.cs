using System.Diagnostics;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.TestSupport;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.IntegrationTests;

public sealed class ErrorReportCliDatabaseTests : IAsyncLifetime
{
    private readonly ImportCliProcessDatabaseTests fixture = new();
    private readonly LoopbackHttpServer http = new();
    private readonly string root = Path.Combine(Path.GetTempPath(), "ulist-error-cli-" + Guid.NewGuid().ToString("N"));
    private string connection = "";
    private string Input => Path.Combine(AppContext.BaseDirectory, "Fixtures", "html-encoding-package");
    public async Task InitializeAsync()
    {
        await fixture.InitializeAsync(); Directory.CreateDirectory(root);
        connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
    }
    public async Task DisposeAsync() { await fixture.DisposeAsync(); await http.DisposeAsync(); Directory.Delete(root, true); }
    private async Task<(int Exit, JsonElement Result)> Run(string command, string target, string? connectionOverride = null)
    {
        var args = new List<string> { Environment.GetEnvironmentVariable("ULIST_CONTAINER_CLI_DLL")!, command, "--input", Path.Combine(Input, "standard.xlsx"), "--manifest", Path.Combine(Input, "manifest.json"), "--year", "114", "--semester", "1", "--section", "third", "--source", "TVEDB", "--connection-env", "ULIST_ERROR_TEST" };
        if (command == "import") args.AddRange(["--mode", "commit", "--result-dir", target]);
        else args.AddRange(["--batch", "synthetic-html-encoding", "--output-dir", target]);
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var a in args) start.ArgumentList.Add(a);
        start.Environment["ULIST_ERROR_TEST"] = connectionOverride ?? connection;
        start.Environment["ULIST_CONTAINER_HTTP_TEST_PROXY"] = http.BaseUrl;
        foreach (var key in new[] { "HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY", "http_proxy", "https_proxy", "all_proxy" }) start.Environment[key] = http.BaseUrl;
        start.Environment["NO_PROXY"] = ""; start.Environment["no_proxy"] = "";
        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); } catch { process.Kill(true); await process.WaitForExitAsync(); throw; }
        Assert.Equal("", await stderr); var text = await stdout;
        Assert.DoesNotContain(new SqlConnectionStringBuilder(connection).Password, text);
        return (process.ExitCode, JsonSerializer.Deserialize<JsonElement>(text));
    }

    [Fact]
    public async Task ActualImportThenReadOnlyExportPreservesRejectedOriginalsAndArchivedUrlsWithoutWritesOrHttp()
    {
        var imported = await Run("import", Path.Combine(root, "import")); Assert.Equal(2, imported.Exit);
        await using (var c = await ContainerDatabaseTests.OpenAsync())
        await using (var q = new SqlCommand("""
            CREATE LOGIN error_report_reader WITH PASSWORD='SyntheticReportA9!', CHECK_POLICY=OFF;
            CREATE USER error_report_reader FOR LOGIN error_report_reader;
            ALTER ROLE db_datareader ADD MEMBER error_report_reader;
            DENY INSERT,UPDATE,DELETE,EXECUTE TO error_report_reader;
            """, c)) await q.ExecuteNonQueryAsync();
        var readonlyConnection = new SqlConnectionStringBuilder(connection) { UserID = "error_report_reader", Password = "SyntheticReportA9!" }.ConnectionString;
        var before = await ImportCliProcessDatabaseTests.Snapshot(); var calls = http.Requests.Count;
        var output = Path.Combine(root, "export");
        var exported = await Run("export-errors", output, readonlyConnection);
        Assert.True(exported.Exit == 0, exported.Result.GetRawText()); Assert.Equal("Created", exported.Result.GetProperty("Status").GetString());
        Assert.Equal(4, exported.Result.GetProperty("RejectedSources").GetInt32());
        Assert.Equal(before, await ImportCliProcessDatabaseTests.Snapshot()); Assert.Equal(calls, http.Requests.Count);
        using var document = SpreadsheetDocument.Open(Path.Combine(output, "supplemental", "tvedb.xlsx"), false);
        var wb = document.WorkbookPart!;
        string[][] Rows(string name)
        {
            var sheet = wb.Workbook!.Sheets!.Elements<Sheet>().Single(s => s.Name == name);
            return ((WorksheetPart)wb.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>().Skip(1).Select(r => r.Elements<Cell>().Select(c => c.InnerText).ToArray()).ToArray();
        }
        var rejectedNames = Rows("拒絕列原值").Where(r => r[11] == "教師姓名").Select(r => r[12]).ToArray();
        Assert.Equal(new[] { "&amp;", "&nbsp;", "&#123;", "&#x4E00;" }.Order(), rejectedNames.Order());
        Assert.Equal(5, Rows("來源問題").Count(r => r[10] == "UL-R26"));
        Assert.NotEmpty(Rows("網址檢查紀錄"));
        Assert.True(File.Exists(Path.Combine(output, "tvedb_total.xlsx")));
        Assert.NotEmpty(Directory.GetFiles(Path.Combine(output, "tvedb"), "*.xlsx", SearchOption.AllDirectories));
        var again = await Run("export-errors", output, readonlyConnection); Assert.Equal(3, again.Exit);
        await using var cleanup = await ContainerDatabaseTests.OpenAsync(); await using var drop = new SqlCommand("DROP USER error_report_reader; DROP LOGIN error_report_reader", cleanup); await drop.ExecuteNonQueryAsync();
    }
}
