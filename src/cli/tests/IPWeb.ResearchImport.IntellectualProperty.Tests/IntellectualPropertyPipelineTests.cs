using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;

namespace IPWeb.ResearchImport.IntellectualProperty.Tests;

public sealed class IntellectualPropertyPipelineTests
{
    [Theory, Trait("BDD","B19")]
    [InlineData(true,"1.0900000000000001",true)]
    [InlineData(false,"1.0900000000000001",false)]
    [InlineData(true,"1.001",false)]
    [InlineData(false,"1.001",false)]
    public void GivenOriginalNumericOrText_WhenNormalizedAsText_ThenOnlyNumericUsesLegacyValue(bool numeric,string raw,bool success)
    {
        using var f=new WorkbookFixture();
        f.SetAmount(raw,numeric);
        var result=new IntellectualPropertyImporter(new SchoolQuery(),new JsonIntellectualPropertyPersistence()).Import(f.Request());
        Assert.Equal(success,result.Success);
        if(success)
        {
            using var json=JsonDocument.Parse(File.ReadAllText(f.Output));
            Assert.Equal(1.09m,json.RootElement.GetProperty("writePlan").GetProperty("Rows")[0].GetProperty("DOLLAR").GetDecimal());
        }
        else Assert.Contains(result.Issues,i=>i.Code=="AmountPrecisionExceeded");
    }

    [Fact, Trait("BDD","B20")]
    public void GivenHashBoundButDifferentNormalizedValue_WhenRead_ThenRejectBeforeLookup()
    {
        using var f=new WorkbookFixture();f.SetAmount("1.0900000000000001",true,"1.09");
        var query=new SchoolQuery();var result=new IntellectualPropertyImporter(query,new CapturePersistence()).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="SourceCellMismatch");Assert.Equal(0,query.Calls);
    }
    [Fact, Trait("BDD","B17")]
    public void GivenRealWorkbook_WhenPreviewed_ThenFortyFourRowsWithoutDatabaseWrites()
    {
        using var f=new WorkbookFixture();
        var result=new IntellectualPropertyImporter(new SchoolQuery(),new JsonIntellectualPropertyPersistence(),()=>new(2026,10,4,12,34,56)).Import(f.Request());
        Assert.True(result.Success,string.Join(";",result.Issues.Select(i=>i.Message)));
        Assert.Equal(44,result.PreparedRowCount); Assert.Equal(5,result.SourceRowCount);
        Assert.False(result.Persistence!.HasDatabaseSideEffects); Assert.Equal(0,result.Persistence.CommittedRowCount);
        Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},result.StageTraces.Select(t=>t.Stage));
        using var json=JsonDocument.Parse(File.ReadAllText(f.Output));
        var rows=json.RootElement.GetProperty("writePlan").GetProperty("Rows").EnumerateArray().ToArray();
        Assert.Equal(44,rows.Length);
        Assert.All(rows,r=>Assert.Equal("2026/10/04 12:34:56",r.GetProperty("TRX_DATE").GetString()));
        Assert.All(rows,r=>Assert.Equal(0,r.GetProperty("RPT_SEQ").GetInt32()));
    }

    [Fact, Trait("BDD","B10")]
    public void GivenWarningsAndWriteFailure_WhenImported_ThenWarningsRemainWithFailure()
    {
        using var f=new WorkbookFixture(warn:true);
        var port=new CapturePersistence { Fail=true };
        var result=new IntellectualPropertyImporter(new SchoolQuery(),port).Import(f.Request());
        Assert.False(result.Success); Assert.Equal(1,port.Calls); Assert.Equal(11,result.Warnings.Length);
        Assert.Contains(result.Issues,i=>i.Code=="CommitRejected");
        Assert.Equal("PrepareWrite",result.StageTraces.Last().Stage); Assert.Null(result.Persistence);
    }

    [Fact, Trait("BDD","B11")]
    public void GivenTwoImports_WhenSameImporterReused_ThenWarningsDoNotLeak()
    {
        using var first=new WorkbookFixture(warn:true); using var second=new WorkbookFixture();
        var importer=new IntellectualPropertyImporter(new SchoolQuery(),new CapturePersistence());
        var a=importer.Import(first.Request());var b=importer.Import(second.Request());
        Assert.True(a.Success); Assert.True(b.Success); Assert.Equal(11,a.Warnings.Length);Assert.Empty(b.Warnings);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GivenTamperedSource_WhenImported_ThenRejectBeforeQueries(bool original)
    {
        using var f=new WorkbookFixture(); File.AppendAllText(original?f.Original:f.Normalized,"tamper");
        var schools=new SchoolQuery(); var port=new CapturePersistence();
        var result=new IntellectualPropertyImporter(schools,port).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="InvalidSourceManifest");
        Assert.Equal(0,schools.Calls);Assert.Equal(0,port.Calls);
    }

    [Fact]
    public void GivenExistingOutput_WhenImported_ThenNeverOverwrite()
    {
        using var f=new WorkbookFixture();File.WriteAllText(f.Output,"preserve");
        var query=new SchoolQuery();
        var result=new IntellectualPropertyImporter(query,new JsonIntellectualPropertyPersistence()).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="OutputInputCollision");
        Assert.Equal("preserve",File.ReadAllText(f.Output));Assert.Equal(0,query.Calls);
    }

    [Fact]
    public void GivenPersistenceSchema_WhenMaterialized_ThenSixteenOrderedColumnsAndNullableMatch()
    {
        using var table=IntellectualPropertyDataTable.Create([]);
        Assert.Equal(new[]{"RPT_SEQ","INTELLECTUAL_KEY","INTELLECTUAL_SERIAL_KEY","DATA_SOURCE","YEAR","UNIVERSITY_KEY","ORGANIZE","DOLLAR","HAVE_DATA","ACTIVE","TRX_DATE","TRX_USER_KEY","TRX_USER_SERIAL_KEY","KIND","COMMENT","REPRESENTATIVE_UNIT"},
            table.Columns.Cast<System.Data.DataColumn>().Select(c=>c.ColumnName));
        Assert.Equal(typeof(decimal),table.Columns["DOLLAR"]!.DataType);
        Assert.Equal(new[]{"ORGANIZE","COMMENT","REPRESENTATIVE_UNIT"},table.Columns.Cast<System.Data.DataColumn>().Where(c=>c.AllowDBNull).Select(c=>c.ColumnName));
    }

    private sealed class SchoolQuery : IUniversityQueryService
    {
        public int Calls {get;private set;}
        public UniversityKeyDto? GetUniversityKey(string code) { Calls++; return new("U0001","測試大學"); }
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string code)=>throw new InvalidOperationException("Wrong lookup");
    }
    private sealed class CapturePersistence : IIntellectualPropertyPersistence
    {
        public int Calls {get;private set;}
        public bool Fail {get;init;}
        public IntellectualPropertyPersistenceResult Commit(IntellectualPropertyWritePlan plan,ImportRequest request)
        {
            Calls++; if(Fail) throw new AccountingImportException([new("CommitRejected","Injected failure",null,null)]);
            return new("capture",plan.Rows.Length,0,null,false);
        }
    }
    private sealed class WorkbookFixture : IDisposable
    {
        private readonly string directory=Path.Combine(Path.GetTempPath(),"research4-tests-"+Guid.NewGuid().ToString("N"));
        public string Original=>Path.Combine(directory,"高教-original.xlsx");
        public string Normalized=>Path.Combine(directory,"normalized.xlsx");
        public string Manifest=>Path.Combine(directory,"manifest.json");
        public string Output=>Path.Combine(directory,"preview.json");
        public WorkbookFixture(bool warn=false)
        {
            Directory.CreateDirectory(directory);
            string[] headers=["年度","學校代碼","學校名稱","代表單位","方式","科技部","經濟部","農委會","內政部","衛生福利部","原子能委員會","勞動部","中研院","故宮博物院","其他部會","不須繳交科發基金之金額"];
            string[] kinds=["現金金額","股票股數","股票股價","其他項目說明","其他合計金額"];
            var rows=new[]{headers}.Concat(kinds.Select((k,i)=>new[]{"113","0001","測試大學","學校",k}
                .Concat(Enumerable.Repeat(i==3?"-":i==4&&warn?"100":"0",11)).ToArray())).ToArray();
            using(var doc=SpreadsheetDocument.Create(Original,SpreadsheetDocumentType.Workbook))
            {
                var workbook=doc.AddWorkbookPart();workbook.Workbook=new Workbook();
                var sheet=workbook.AddNewPart<WorksheetPart>();var data=new SheetData();sheet.Worksheet=new Worksheet(data);
                for(var r=0;r<rows.Length;r++)
                {
                    var row=new Row { RowIndex=(uint)(r+1) };
                    for(var c=0;c<rows[r].Length;c++)row.Append(new Cell {CellReference=$"{(char)('A'+c)}{r+1}",DataType=CellValues.InlineString,InlineString=new InlineString(new Text(rows[r][c]))});
                    data.Append(row);
                }
                workbook.Workbook.Append(new Sheets(new Sheet {Id=workbook.GetIdOfPart(sheet),SheetId=1,Name="Sheet1"}));
                workbook.Workbook.Save();sheet.Worksheet.Save();
            }
            File.Copy(Original,Normalized);
            File.WriteAllText(Manifest,JsonSerializer.Serialize(new{sourcePath=Original,sourceSha256=Hash(Original),outputSha256=Hash(Normalized)}));
        }
        public ImportRequest Request()=>new(Normalized,null,true,"json",Manifest,ReportPersistenceTarget.Json,Output);
        public void SetAmount(string raw,bool numeric,string? normalizedValue=null)
        {
            foreach(var path in new[]{Original,Normalized})
            {
                using var doc=SpreadsheetDocument.Open(path,true);
                var sheet=doc.WorkbookPart!.WorksheetParts.Single();
                var cell=sheet.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value=="F2");
                cell.InlineString=null;cell.CellValue=null;
                if(path==Original&&numeric) {cell.DataType=CellValues.Number;cell.CellValue=new CellValue(raw);}
                else {cell.DataType=CellValues.InlineString;cell.InlineString=new InlineString(new Text(path==Normalized?normalizedValue??raw:raw));}
                sheet.Worksheet.Save();
            }
            File.WriteAllText(Manifest,JsonSerializer.Serialize(new{sourcePath=Original,sourceSha256=Hash(Original),outputSha256=Hash(Normalized)}));
        }
        private static string Hash(string p) {using var f=File.OpenRead(p);return Convert.ToHexString(SHA256.HashData(f));}
        public void Dispose()=>Directory.Delete(directory,true);
    }
}
