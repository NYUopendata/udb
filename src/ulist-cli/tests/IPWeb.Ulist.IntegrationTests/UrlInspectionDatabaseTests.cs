using System.IO.Compression;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class UrlInspectionDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task EveryUrlFieldUsesRealHttpAndPersistsFailuresAndExcelOutcomes()
    {
        await using var server = new LoopbackHttpServer(line => line.Contains("/missing", StringComparison.Ordinal) ? new(404) : new(200));
        var original = ImportCommitDatabaseTests.Prepared();
        var urls = new Dictionary<string, (string Column, string Url)>
        {
            ["學校"] = ("學校網址", server.BaseUrl + "/ok"),
            ["行政單位"] = ("網址", server.BaseUrl + "/missing"),
            ["學系"] = ("學系網址", server.BaseUrl + "/missing")
        };
        var p = original.Package with { Tables = original.Package.Tables.Select(t => !urls.TryGetValue(t.Schema.Name, out var url) ? t :
            new StandardSourceTable(t.Schema, t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h == url.Column ? url.Url : r.Values[i]))).ToArray())).ToArray() };
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false });
        var inspection = await new InspectImportUrls(new HttpUrlAccessibilityProbe(http)).ExecuteAsync(p);
        Assert.Equal(2, server.Requests.Count); Assert.Equal(3, inspection.Rows.Count);
        var prepared = original with { Package = p, UrlInspection = inspection,
            Plan = new ImportCandidatePlanner(new ImportStorageContract()).Build(p, original.References, original.Campuses, DateTimeOffset.UnixEpoch, inspection) };
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var store = new SqlImportBatchStore(connection);
        var request = ImportCommitIdentity.Create(p, new(), [], null);
        var saved = await store.CommitAsync(prepared, request, (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        await using var query = new SqlCommand("SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR WHERE COMMENT=N'網址回應非成功HTTP狀態，詳見UrlChecks' AND ERROR_DATA_KIND='ERROR_WEBSITE'", c);
        Assert.Equal(2, (int)(await query.ExecuteScalarAsync())!);
        await using var ledger = new SqlCommand("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R23'", c);
        Assert.Equal(2, (int)(await ledger.ExecuteScalarAsync())!);
        using var archive = new ZipArchive(new MemoryStream(saved.ReportArchive), ZipArchiveMode.Read);
        using var bytes = new MemoryStream();
        using (var entry = archive.GetEntry("import-result.xlsx")!.Open()) await entry.CopyToAsync(bytes);
        bytes.Position = 0;
        using var workbook = SpreadsheetDocument.Open(bytes, false);
        var part = workbook.WorkbookPart!;
        var sheet = part.Workbook!.Descendants<Sheet>().Single(s => s.Name == "UrlChecks");
        var rows = ((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>().Skip(1)
            .Select(r => r.Elements<Cell>().Select(cell => cell.InnerText).ToArray()).ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Single(rows, row => row[7] == "學校網址" && row[10] == "Accessible" && row[11] == "200");
        Assert.Equal(2, rows.Count(row => row[10] == "HttpError" && row[11] == "404"));
        using var json = JsonDocument.Parse(archive.GetEntry("import-result.json")!.Open());
        Assert.Equal(3, json.RootElement.GetProperty("UrlInspection").GetProperty("Rows").GetArrayLength());
        var replay = await store.CommitAsync(prepared, request, (_, _, _) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported); Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(2, server.Requests.Count);
    }
}
