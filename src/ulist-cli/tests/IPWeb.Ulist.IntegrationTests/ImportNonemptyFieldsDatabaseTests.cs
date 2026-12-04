using System.Data;
using System.Globalization;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.IntegrationTests;

public sealed class ImportNonemptyFieldsDatabaseTests : IAsyncLifetime
{
    private readonly ImportCommitDatabaseTests database=new();
    public Task InitializeAsync()=>database.InitializeAsync();
    public Task DisposeAsync()=>database.DisposeAsync();

    [Fact]
    [Trait("CaseId", "R14")]
    public async Task NonemptyHedbFieldsKeepRawTraceAndOnlyLegacySupportedValuesAreStored()
    {
        var root=Path.Combine(AppContext.BaseDirectory,"Fixtures","nonempty-fields-package");
        var package=new StandardImportPackageReader().Read(Path.Combine(root,"standard.xlsx"),Path.Combine(root,"manifest.json"),
            new(114,1,"third","synthetic-nonempty-fields"));
        var raw=File.ReadLines(Path.Combine(root,"provenance.jsonl")).Select(s=>JsonSerializer.Deserialize<JsonElement>(s))
            .Where(r=>r.GetProperty("disposition").GetString()=="emitted").ToDictionary(r=>r.GetProperty("standard_sheet").GetString()!);
        var unit=Assert.Single(package.Tables.Single(t=>t.Schema.Name=="行政單位").Rows);
        var department=Assert.Single(package.Tables.Single(t=>t.Schema.Name=="學系").Rows);
        var program=Assert.Single(package.Tables.Single(t=>t.Schema.Name=="學制").Rows);
        foreach(var (row,column,rawColumn,expected) in new[]{(unit,"傳真分機",10,"991"),(department,"傳真分機",13,"992"),
            (department,"系統補充",15,"對內招生"),(department,"單位類別",16,"特殊專班"),
            (program,"系統補充",17,"不分系"),(program,"單位類別",18,"院設班別")})
        {
            Assert.Equal(" "+expected+" ",raw[row.Schema.Name].GetProperty("raw_values")[rawColumn].GetString());
            Assert.Equal(expected,row.Text(column));
            Assert.Equal(row.SourceRowId,raw[row.Schema.Name].GetProperty("source_row_id").GetString());
        }
        var references=new ImportReferenceSnapshot("000000000001",[new("000000000002","B","B")],[]);
        var campuses=new CampusComparison(new(114,1,"second",references.PeriodKey,[]),[],[]);
        var plan=new ImportCandidatePlanner(new ImportStorageContract()).Build(package,references,campuses,DateTimeOffset.UnixEpoch);
        var prepared=new PreparedImport(package,references,campuses,plan);
        var connection=await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("ULIST_CONTAINER_CONNECTION_FILE")!);
        var output=Path.Combine(Path.GetTempPath(),"ulist-nonempty-fields-"+Guid.NewGuid().ToString("N"));
        try
        {
            var result=await new CommitImportService(new SqlImportBatchStore(connection),new CommittedImportReport())
                .ExecuteAsync(ImportCommitIdentity.Create(package,new(),[],null),_=>Task.FromResult(prepared),output);
            Assert.True(result.ReportPublished);
            await using var c=await ContainerDatabaseTests.OpenAsync();
            foreach(var (table,key,source,extension) in new[]{("SYS_B_UNIT","UNIT_KEY",unit,"011"),("SYS_B_DEPARTMENT","DEPARTMENT_KEY",department,"012")})
            {
                // Table/key are fixed test literals, source and batch are parameters.
                await using var q=new SqlCommand($"SELECT t.* FROM dbo.{table} t JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=t.{key} WHERE m.TARGET_TABLE=@table AND m.BATCH_ID=@batch AND m.SOURCE_ROW_ID=@source",c);
                q.Parameters.Add("@table",SqlDbType.NVarChar,128).Value=table;
                q.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=package.Scope.BatchId;
                q.Parameters.Add("@source",SqlDbType.NVarChar,128).Value=source.SourceRowId;
                await using var reader=await q.ExecuteReaderAsync();Assert.True(await reader.ReadAsync());
                Assert.Equal(extension,reader["EXTENSION"]);Assert.Equal(table=="SYS_B_UNIT"?"8765-4321":"87654321",reader["FAX"]);
                for(var i=0;i<reader.FieldCount;i++)
                    Assert.DoesNotContain(Convert.ToString(reader.GetValue(i),CultureInfo.InvariantCulture),new[]{"991","992","對內招生","特殊專班"});
                Assert.False(await reader.ReadAsync());
            }
            await using(var q=new SqlCommand("SELECT Additional,SchoolSystemType,STATUS FROM dbo.SYS_B_DEP_DET",c))
            await using(var reader=await q.ExecuteReaderAsync())
            {Assert.True(await reader.ReadAsync());Assert.Equal("不分系",reader[0]);Assert.Equal("院設班別",reader[1]);Assert.Equal("Y",reader[2]);Assert.False(await reader.ReadAsync());}
            using var document=SpreadsheetDocument.Open(Path.Combine(output,"import-result.xlsx"),false);
            Assert.Empty(new OpenXmlValidator().Validate(document));
            var part=document.WorkbookPart!;var accepted=part.Workbook!.Sheets!.Elements<Sheet>().Single(s=>s.Name=="Accepted");
            var rows=((WorksheetPart)part.GetPartById(accepted.Id!)).Worksheet!.Descendants<Row>().Skip(1).ToArray();
            Assert.Equal(4,rows.Length);
            foreach(var source in new[]{unit,department,program})
                Assert.Single(rows,r=>r.Elements<Cell>().First().InnerText==source.SourceRowId);
        }
        finally{if(Directory.Exists(output))Directory.Delete(output,true);}
    }
}
