using System.IO.Compression;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class CollegeManagerDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData("Y", "工程學院", "一般系所", 1)]
    [InlineData("Y", "工程學院", "特殊專班", 1)]
    [InlineData("N", "工程學院", "一般系所", 0)]
    [InlineData("Y", "不分院", "一般系所", 0)]
    public async Task RecruitingCollegeWithoutManagerPersistsErrorAndReportEvenWithDepartmentManager(
        string status, string name, string category, int expected)
    {
        var original = ImportCommitDatabaseTests.Prepared();
        var p = original.Package;
        var changes = new Dictionary<string, Dictionary<string, string?>>
        {
            ["學系"] = new() { ["學院名稱"] = name },
            ["學制"] = new() { ["學制狀態"] = status, ["單位類別"] = category },
            ["系所主管"] = new() { ["職稱"] = "主任" }
        };
        p = p with
        {
            Tables = p.Tables.Select(t => t.Schema.Name == "學院主管" ? new StandardSourceTable(t.Schema, []) :
                !changes.TryGetValue(t.Schema.Name, out var values) ? t : new StandardSourceTable(t.Schema,
                    t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                        r.Schema.Headers.Select((h, i) => values.GetValueOrDefault(h, r.Values[i])))).ToArray())).ToArray(),
            Origins = p.Origins.Where(x => x.Value.StandardSheet != "學院主管").ToDictionary(x => x.Key, x => x.Value)
        };
        var prepared = original with { Package = p, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(p, original.References, original.Campuses, DateTimeOffset.UnixEpoch) };
        var college = Assert.Single(prepared.Plan.Candidates, c => c.Table == "SYS_B_COLLEGE");
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var store = new SqlImportBatchStore(connection);
        var request = ImportCommitIdentity.Create(p, new(), [], null);
        var saved = await store.CommitAsync(prepared, request, (receipt, map, ct) => new CommittedImportReport().BuildAsync(prepared, receipt, map, ct));
        await using var c = await ContainerDatabaseTests.OpenAsync();
        async Task<int> Count(string sql)
        {
            await using var q = new SqlCommand(sql, c);
            return (int)(await q.ExecuteScalarAsync())!;
        }
        Assert.Equal(1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_DEP_TEA D JOIN dbo.SYS_B_TEACHER T ON T.TEACHER_KEY=D.TEACHER_KEY WHERE T.TEACHER_TYPE='Manager'"));
        Assert.Equal(0, await Count("SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR WHERE ERROR_DATA_KIND='ERROR_DEP_M'"));
        const string errorSql = """
            SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR E
            JOIN dbo.SYS_B_COLLEGE C ON C.COLLEGE_KEY=E.DATA_KEY AND C.UNIVERSITY_KEY=E.UNIVERSITY_KEY
            WHERE E.TABLE_NAME='SYS_B_COL_TEA' AND E.ERROR_DATA_FORM='C_MANAGER'
            AND E.ERROR_DATA_KIND='ERROR_COL_M' AND E.COMMENT=N'學院無任何學院主管'
            """;
        Assert.Equal(expected, await Count(errorSql));
        Assert.Equal(expected, await Count("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R06'"));
        using var archive = new ZipArchive(new MemoryStream(saved.ReportArchive), ZipArchiveMode.Read);
        using var bytes = new MemoryStream();
        using (var entry = archive.GetEntry("import-result.xlsx")!.Open()) await entry.CopyToAsync(bytes);
        bytes.Position = 0;
        using var workbook = SpreadsheetDocument.Open(bytes, false);
        var part = workbook.WorkbookPart!;
        var sheet = part.Workbook!.Descendants<Sheet>().Single(s => s.Name == "Issues");
        var rows = ((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>()
            .Select(r => r.Elements<Cell>().Select(cell => cell.InnerText).ToArray())
            .Where(row => row.Length > 10 && row[7] == "UL-R06").ToArray();
        Assert.Equal(expected, rows.Length);
        if (expected == 1)
        {
            var row = Assert.Single(rows);
            Assert.Equal(college.SourceRowId, row[0]);
            Assert.Equal("學院無任何學院主管", row[9]);
            Assert.Equal("Quality", row[10]);
        }
        var replay = await store.CommitAsync(prepared, request, (_, _, _) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported);
        Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(expected, await Count(errorSql));
    }
}
