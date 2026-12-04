using System.Data;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class ImportTextRoundTripDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    /// Given：實際Python normalizer產生的合成套件，五位教師同外部ID但姓名含特殊字串。
    /// When：讀取套件、建立候選、交易寫入容器及發布結果Excel。
    /// Then：原文、標準值及資料庫姓名逐字相同，五來源獨立，報告可依來源ID追溯且沒有公式。
    [Fact]
    [Trait("CaseId", "N09")]
    public async Task SpecialTextSurvivesPythonPackageReaderCandidatesDatabaseAndResultTrace()
    {
        string[] expected = ["O'Brien", "<b>系所 & 研究</b>", "ＡＢＣ１２３", "研究😀", "=1+1"];
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "special-text-package");
        var package = new StandardImportPackageReader().Read(Path.Combine(root,"standard.xlsx"), Path.Combine(root,"manifest.json"),
            new(114,1,"third","synthetic-special-text"));
        var sources = package.Tables.Single(t => t.Schema.Name == "系聘教師").Rows;
        Assert.Equal(expected, sources.Select(r => r.Text("教師姓名")));
        var originals = File.ReadLines(Path.Combine(root,"provenance.jsonl")).Select(line => JsonSerializer.Deserialize<JsonElement>(line))
            .Where(r => r.GetProperty("standard_sheet").GetString()=="系聘教師" && r.GetProperty("disposition").GetString()=="emitted").ToArray();
        Assert.Equal(expected, originals.Select(r => r.GetProperty("raw_values")[7].GetString()));
        Assert.Equal(sources.Select(r => r.SourceRowId), originals.Select(r => r.GetProperty("source_row_id").GetString()));
        var references = new ImportReferenceSnapshot("000000000001",[],[]);
        var campuses = new CampusComparison(new(114,1,"second","000000000001",[]),[],[]);
        var plan = new ImportCandidatePlanner(new ImportStorageContract()).Build(package,references,campuses,DateTimeOffset.UnixEpoch);
        var prepared = new PreparedImport(package,references,campuses,plan);
        var connection = await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var output = Path.Combine(Path.GetTempPath(),"ulist-special-text-result-"+Guid.NewGuid().ToString("N"));
        try
        {
            var result = await new CommitImportService(new SqlImportBatchStore(connection),new CommittedImportReport())
                .ExecuteAsync(ImportCommitIdentity.Create(package,new(),[],null),_=>Task.FromResult(prepared),output);
            Assert.True(result.ReportPublished);
            await using var c = await ContainerDatabaseTests.OpenAsync();
            for(var i=0;i<sources.Count;i++)
            {
                var source=sources[i];
                Assert.Equal(expected[i],Assert.Single(plan.Candidates,p=>p.SourceRowId==source.SourceRowId && p.Table=="SYS_B_TEACHER").Values["TEACHER_NAME"]);
                await using var query=new SqlCommand("""
                    SELECT t.TEACHER_NAME FROM dbo.SYS_B_TEACHER t
                    JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.TEACHER_KEY AND m.TARGET_TABLE='SYS_B_TEACHER'
                    WHERE m.BATCH_ID=@batch AND m.SOURCE_ROW_ID=@source
                    """,c);
                query.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=package.Scope.BatchId;
                query.Parameters.Add("@source",SqlDbType.NVarChar,128).Value=source.SourceRowId;
                await using var reader=await query.ExecuteReaderAsync();
                Assert.True(await reader.ReadAsync());Assert.Equal(expected[i],reader.GetString(0));Assert.False(await reader.ReadAsync());
            }
            using var document=SpreadsheetDocument.Open(Path.Combine(output,"import-result.xlsx"),false);
            Assert.Empty(new OpenXmlValidator().Validate(document));
            var part=document.WorkbookPart!;
            var accepted=part.Workbook!.Sheets!.Elements<Sheet>().Single(s=>s.Name=="Accepted");
            var rows=((WorksheetPart)part.GetPartById(accepted.Id!)).Worksheet!.Descendants<Row>().Skip(1).ToArray();
            foreach(var source in sources)
            {
                var row=Assert.Single(rows,r=>r.Elements<Cell>().First().InnerText==source.SourceRowId);
                Assert.Equal("系聘教師",row.Elements<Cell>().ElementAt(5).InnerText);
                Assert.Equal("Accepted",row.Elements<Cell>().ElementAt(7).InnerText);
            }
            Assert.All(part.WorksheetParts.SelectMany(p=>p.Worksheet!.Descendants<Cell>()),cell=>
            { Assert.Null(cell.CellFormula);Assert.Equal(CellValues.InlineString,cell.DataType!.Value); });
            Assert.Equal(5,sources.Select(r=>r.SourceRowId).Distinct().Count());
        }
        finally { if(Directory.Exists(output))Directory.Delete(output,true); }
    }
}
