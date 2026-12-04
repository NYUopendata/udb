using System.IO.Compression;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class UniversityTeacherDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData(null, false, 1)]
    [InlineData("行政教師", false, 0)]
    [InlineData("院聘教師", false, 0)]
    [InlineData("系聘教師", false, 0)]
    [InlineData("系聘教師", true, 1)]
    public async Task SchoolTeacherRequirementPersistsOneSchoolErrorAndReportWithoutRejectingSchool(
        string? onlySheet, bool wrongTeacher, int expected)
    {
        var original = ImportCommitDatabaseTests.Prepared();
        var p = original.Package;
        string[] teacherSheets = ["行政教師", "院聘教師", "系聘教師"];
        var tables = p.Tables.Select(t => !teacherSheets.Contains(t.Schema.Name) ? t : new StandardSourceTable(t.Schema,
            t.Schema.Name != onlySheet ? [] : t.Rows.Take(1).Select(r => !wrongTeacher ? r : new StandardSourceRow(r.Schema, r.RowNumber,
                r.Schema.Headers.Select((h, i) => h == "校庫學系唯一識別碼" ? "absent" : r.Values[i]))).ToArray())).ToArray();
        var retained = tables.SelectMany(t => t.Rows).Select(r => r.SourceRowId).ToHashSet();
        p = p with { Tables = tables,
            Origins = p.Origins.Where(x => retained.Contains(x.Key) || x.Value.Disposition != "emitted").ToDictionary(x => x.Key, x => x.Value) };
        var prepared = original with { Package = p, Plan = new ImportCandidatePlanner(new ImportStorageContract())
            .Build(p, original.References, original.Campuses, DateTimeOffset.UnixEpoch) };
        var school = Assert.Single(prepared.Plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY");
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
        Assert.Equal(1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        Assert.Equal(expected == 1 ? 0 : 1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER WHERE TEACHER_TYPE='Teacher'"));
        Assert.Equal(wrongTeacher ? 1 : 0, await Count("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER_WRONG WHERE TEACHER_TYPE='Teacher'"));
        Assert.True(await Count("SELECT COUNT(*) FROM dbo.SYS_B_TEACHER WHERE TEACHER_TYPE='Manager'") > 0);
        const string errorSql = """
            SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR E
            JOIN dbo.SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=E.UNIVERSITY_KEY
            WHERE E.DATA_KEY='' AND E.TABLE_NAME='SYS_B_TEACHER' AND E.ERROR_DATA_FORM='U_TEACHER'
            AND E.ERROR_DATA_KIND='ERROR_TEACHER' AND E.COMMENT=N'學校無任何師資'
            """;
        Assert.Equal(expected, await Count(errorSql));
        Assert.Equal(expected, await Count("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R24'"));
        using var archive = new ZipArchive(new MemoryStream(saved.ReportArchive), ZipArchiveMode.Read);
        using var bytes = new MemoryStream();
        using (var entry = archive.GetEntry("import-result.xlsx")!.Open()) await entry.CopyToAsync(bytes);
        bytes.Position = 0;
        using var workbook = SpreadsheetDocument.Open(bytes, false);
        var part = workbook.WorkbookPart!;
        var sheet = part.Workbook!.Descendants<Sheet>().Single(s => s.Name == "Issues");
        var rows = ((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>()
            .Select(r => r.Elements<Cell>().Select(cell => cell.InnerText).ToArray())
            .Where(row => row.Length > 10 && row[7] == "UL-R24").ToArray();
        Assert.Equal(expected, rows.Length);
        if (expected == 1)
        {
            var row = Assert.Single(rows);
            Assert.Equal(school.SourceRowId, row[0]);
            Assert.Equal("學校無任何師資", row[9]);
            Assert.Equal("Quality", row[10]);
        }
        var replay = await store.CommitAsync(prepared, request, (_, _, _) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported);
        Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(expected, await Count(errorSql));
        Assert.Equal(1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
    }
}
