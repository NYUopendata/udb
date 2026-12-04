using System.IO.Compression;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class CollegeSchoolDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Theory]
    [InlineData("示範學院", "無", "無", 0)]
    [InlineData("示範技術學院", "C1", "無", 1)]
    [InlineData("示範學院", "無", "工程學院", 1)]
    [InlineData("示範學院", "C1", "工程學院", 1)]
    [InlineData("示範大學", "C1", "工程學院", 0)]
    public async Task CollegeSchoolErrorPersistsWithCollegeKeyAndOriginalValues(
        string schoolName, string collegeId, string collegeName, int expected)
    {
        var original = ImportCommitDatabaseTests.Prepared();
        var p = original.Package;
        void Change(string sheet, Dictionary<string, string?> changes) => p = p with
        {
            Tables = p.Tables.Select(t => t.Schema.Name != sheet ? t : new StandardSourceTable(t.Schema,
                t.Rows.Select(r => new StandardSourceRow(r.Schema, r.RowNumber,
                    r.Schema.Headers.Select((h, i) => changes.GetValueOrDefault(h, r.Values[i])))).ToArray())).ToArray()
        };
        Change("學校", new() { ["學校中文名稱"] = schoolName });
        foreach (var sourceSheet in new[] { "學系", "學制", "學院主管", "院聘教師", "系所主管", "系聘教師" })
            Change(sourceSheet, new() { ["校庫學院唯一識別碼"] = collegeId, ["學院名稱"] = collegeName });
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
        Assert.Equal(1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
        await using (var values = new SqlCommand("SELECT CUSTOMIEZ_COLLEGE_ID,COLLEGE_NAME FROM dbo.SYS_B_COLLEGE", c))
        await using (var reader = await values.ExecuteReaderAsync())
        {
            Assert.True(await reader.ReadAsync());
            Assert.Equal(collegeId, reader.GetString(0));
            Assert.Equal(collegeName, reader.GetString(1));
            Assert.False(await reader.ReadAsync());
        }
        const string errorSql = """
            SELECT COUNT(*) FROM dbo.SBR_IMPORT_ERROR E
            JOIN dbo.SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=E.UNIVERSITY_KEY
            JOIN dbo.SYS_B_COLLEGE C ON C.COLLEGE_KEY=E.DATA_KEY AND C.UNIVERSITY_KEY=U.UNIVERSITY_KEY
            WHERE E.TABLE_NAME='SYS_B_COLLEGE' AND E.ERROR_DATA_FORM='U_COLLEGE'
            AND E.ERROR_DATA_KIND='ERROR_COL' AND E.COMMENT=N'學校本身為學院時，校庫學院唯一識別碼及學院名稱須皆為無'
            """;
        Assert.Equal(expected, await Count(errorSql));
        Assert.Equal(expected, await Count("SELECT COUNT(*) FROM dbo.ULIST_IMPORT_ISSUE WHERE CODE='UL-R25'"));
        using var archive = new ZipArchive(new MemoryStream(saved.ReportArchive), ZipArchiveMode.Read);
        using var bytes = new MemoryStream();
        using (var entry = archive.GetEntry("import-result.xlsx")!.Open()) await entry.CopyToAsync(bytes);
        bytes.Position = 0;
        using var workbook = SpreadsheetDocument.Open(bytes, false);
        var part = workbook.WorkbookPart!;
        var sheet = part.Workbook!.Descendants<Sheet>().Single(s => s.Name == "Issues");
        var rows = ((WorksheetPart)part.GetPartById(sheet.Id!)).Worksheet!.Descendants<Row>()
            .Select(r => r.Elements<Cell>().Select(cell => cell.InnerText).ToArray())
            .Where(row => row.Length > 10 && row[7] == "UL-R25").ToArray();
        Assert.Equal(expected, rows.Length);
        if (expected == 1)
        {
            var row = Assert.Single(rows);
            Assert.Equal(college.SourceRowId, row[0]);
            Assert.Equal("學校本身為學院時，校庫學院唯一識別碼及學院名稱須皆為無", row[9]);
            Assert.Equal("Quality", row[10]);
        }
        var replay = await store.CommitAsync(prepared, request, (_, _, _) => throw new Exception("MustNotRebuild"));
        Assert.True(replay.AlreadyImported);
        Assert.Equal(saved.ReportArchive, replay.ReportArchive);
        Assert.Equal(expected, await Count(errorSql));
        Assert.Equal(1, await Count("SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY"));
    }
}
