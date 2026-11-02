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

namespace IPWeb.ResearchImport.TeacherResearchSponsor.Tests;

public sealed class TeacherResearchSponsorPipelineTests
{
    [Theory, Trait("BDD","B06")]
    [InlineData("missing","UniversityNotFound")]
    [InlineData("ambiguous","UniversityLookupAmbiguous")]
    [InlineData("unavailable","UniversityLookupUnavailable")]
    public void GivenUnusableSchoolReference_WhenRead_ThenLocateErrorAndNeverWrite(string mode,string code)
    {
        using var f=new WorkbookFixture();var port=new CapturePersistence();
        var result=new TeacherResearchSponsorImporter(new SchoolQuery{Mode=mode},port).Import(f.Request());
        Assert.False(result.Success);var issue=Assert.Single(result.Issues);
        Assert.Equal(code,issue.Code);Assert.Equal(2,issue.SourceRowNumber);Assert.Contains("0001",issue.Message);Assert.Equal(0,port.Calls);
    }
    [Theory, Trait("BDD","B06")]
    [InlineData("1","0001")][InlineData("1R03","1R03")]
    public void GivenSourceCode_WhenQueried_ThenSharedNormalizationAndExactLookup(string source,string expected)
    {
        using var f=new WorkbookFixture();f.SetCell("B2",source);var query=new SchoolQuery();
        Assert.True(new TeacherResearchSponsorImporter(query,new CapturePersistence()).Import(f.Request()).Success);
        Assert.Equal(expected,query.LastCode);
    }
    [Theory, Trait("BDD","B19")]
    [InlineData(true,"1.0",true)]
    [InlineData(false,"1.0",false)]
    [InlineData(true,"1.5",false)]
    [InlineData(false,"1.5",false)]
    public void GivenOriginalNumericOrText_WhenNormalizedAsText_ThenOnlyNumericUsesLegacyValue(bool numeric,string raw,bool success)
    {
        using var f=new WorkbookFixture();
        f.SetAmount(raw,numeric);
        var result=new TeacherResearchSponsorImporter(new SchoolQuery(),new JsonTeacherResearchSponsorPersistence()).Import(f.Request());
        Assert.True(result.Success);
        if(success)
        {
            using var json=JsonDocument.Parse(File.ReadAllText(f.Output));
            Assert.Equal(1,json.RootElement.GetProperty("writePlan").GetProperty("Rows")[0].GetProperty("DOLLAR").GetInt32());
        }
        else Assert.Contains(result.Warnings,w=>w.Code=="InvalidAmountZeroed");
    }

    [Fact, Trait("BDD","B20")]
    public void GivenHashBoundButDifferentNormalizedValue_WhenRead_ThenRejectBeforeLookup()
    {
        using var f=new WorkbookFixture();f.SetAmount("100",true,"99");
        var query=new SchoolQuery();var result=new TeacherResearchSponsorImporter(query,new CapturePersistence()).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="SourceCellMismatch");Assert.Equal(0,query.Calls);
    }
    [Fact, Trait("BDD","B17")]
    public void GivenRealWorkbook_WhenPreviewed_ThenNineRowsWithoutDatabaseWrites()
    {
        using var f=new WorkbookFixture();
        var result=new TeacherResearchSponsorImporter(new SchoolQuery(),new JsonTeacherResearchSponsorPersistence(),()=>new(2026,10,4,12,34,56)).Import(f.Request());
        Assert.True(result.Success,string.Join(";",result.Issues.Select(i=>i.Message)));
        Assert.Equal(9,result.PreparedRowCount); Assert.Equal(1,result.SourceRowCount);
        Assert.False(result.Persistence!.HasDatabaseSideEffects); Assert.Equal(0,result.Persistence.CommittedRowCount);
        Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},result.StageTraces.Select(t=>t.Stage));
        using var json=JsonDocument.Parse(File.ReadAllText(f.Output));
        var rows=json.RootElement.GetProperty("writePlan").GetProperty("Rows").EnumerateArray().ToArray();
        Assert.Equal(9,rows.Length);
        Assert.All(rows,r=>Assert.Equal("2026/10/04 12:34:56",r.GetProperty("TRX_DATE").GetString()));
        Assert.All(rows,r=>Assert.Equal(0,r.GetProperty("RPT_SEQ").GetInt32()));
    }

    [Fact, Trait("BDD","B10")]
    public void GivenWarningsAndWriteFailure_WhenImported_ThenWarningsRemainWithFailure()
    {
        using var f=new WorkbookFixture(warn:true);
        var port=new CapturePersistence { Fail=true };
        var result=new TeacherResearchSponsorImporter(new SchoolQuery(),port).Import(f.Request());
        Assert.False(result.Success); Assert.Equal(1,port.Calls); Assert.Single(result.Warnings);
        Assert.Contains(result.Issues,i=>i.Code=="CommitRejected");
        Assert.Equal("PrepareWrite",result.StageTraces.Last().Stage); Assert.Null(result.Persistence);
    }

    [Fact, Trait("BDD","B11")]
    public void GivenTwoImports_WhenSameImporterReused_ThenWarningsDoNotLeak()
    {
        using var first=new WorkbookFixture(warn:true); using var second=new WorkbookFixture();
        var importer=new TeacherResearchSponsorImporter(new SchoolQuery(),new CapturePersistence());
        var a=importer.Import(first.Request());var b=importer.Import(second.Request());
        Assert.True(a.Success); Assert.True(b.Success); Assert.Single(a.Warnings);Assert.Empty(b.Warnings);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GivenTamperedSource_WhenImported_ThenRejectBeforeQueries(bool original)
    {
        using var f=new WorkbookFixture(); File.AppendAllText(original?f.Original:f.Normalized,"tamper");
        var schools=new SchoolQuery(); var port=new CapturePersistence();
        var result=new TeacherResearchSponsorImporter(schools,port).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="InvalidSourceManifest");
        Assert.Equal(0,schools.Calls);Assert.Equal(0,port.Calls);
    }

    [Fact]
    public void GivenExistingOutput_WhenImported_ThenNeverOverwrite()
    {
        using var f=new WorkbookFixture();File.WriteAllText(f.Output,"preserve");
        var query=new SchoolQuery();
        var result=new TeacherResearchSponsorImporter(query,new JsonTeacherResearchSponsorPersistence()).Import(f.Request());
        Assert.False(result.Success);Assert.Contains(result.Issues,i=>i.Code=="OutputInputCollision");
        Assert.Equal("preserve",File.ReadAllText(f.Output));Assert.Equal(0,query.Calls);
    }

    [Fact]
    public void GivenPersistenceSchema_WhenMaterialized_ThenSixteenOrderedColumnsAndNullableMatch()
    {
        using var table=TeacherResearchSponsorDataTable.Create([]);
        Assert.Equal(new[]{"RPT_SEQ","RESEARCH_SPONSOR_KEY","RESEARCH_SPONSOR_SERIAL_KEY","YEAR","DATA_SOURCE","UNIVERSITY_KEY","DEPARTMENT_ID","ISCED_ID","DEPARTMENT_NAME","DIRECTOR_TYPE","DIRECTOR","PROJECT_ID","PROJECT_NAME","SPONSOR","DOLLAR","HAVE_DATA","ACTIVE","TRX_DATE","TRX_USER_KEY","TRX_USER_SERIAL_KEY"},table.Columns.Cast<System.Data.DataColumn>().Select(c=>c.ColumnName));
        Assert.Equal(typeof(int),table.Columns["DOLLAR"]!.DataType);
        Assert.Equal(new[]{"DEPARTMENT_ID","ISCED_ID","DIRECTOR","PROJECT_ID"},table.Columns.Cast<System.Data.DataColumn>().Where(c=>c.AllowDBNull).Select(c=>c.ColumnName));
    }

    private sealed class SchoolQuery : IUniversityQueryService
    {
        public string Mode {get;init;} = "";
        public string? LastCode {get;private set;}
        public int Calls {get;private set;}
        public UniversityKeyDto? GetUniversityKey(string code)=>throw new InvalidOperationException("Wrong CURRENT lookup");
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string code)
        {
            Calls++;LastCode=code;
            if(Mode=="missing")return null;
            if(Mode=="ambiguous")throw new InvalidOperationException("Sequence contains more than one element");
            if(Mode=="unavailable")throw new IOException("Reference unavailable");
            return new("U0001","測試大學");
        }
    }
    private sealed class CapturePersistence : ITeacherResearchSponsorPersistence
    {
        public int Calls {get;private set;}
        public bool Fail {get;init;}
        public TeacherResearchSponsorPersistenceResult Commit(TeacherResearchSponsorWritePlan plan,ImportRequest request)
        {
            Calls++; if(Fail) throw new AccountingImportException([new("CommitRejected","Injected failure",null,null)]);
            return new("capture",plan.Rows.Length,0,null,false);
        }
    }
    private sealed class WorkbookFixture : IDisposable
    {
        private readonly string directory=Path.Combine(Path.GetTempPath(),"research5-tests-"+Guid.NewGuid().ToString("N"));
        public string Original=>Path.Combine(directory,"高教-original.xlsx");
        public string Normalized=>Path.Combine(directory,"normalized.xlsx");
        public string Manifest=>Path.Combine(directory,"manifest.json");
        public string Output=>Path.Combine(directory,"preview.json");
        public WorkbookFixture(bool warn=false)
        {
            Directory.CreateDirectory(directory);
            var headers=TeacherResearchSponsorBehaviorTests.Headers;
            var rows=new[]{headers,new[]{"113","0001","測試大學","00123","學系","專任教師","計畫甲"}.Concat(Enumerable.Repeat(warn?"-5":"0",9)).ToArray()};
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
        public void SetCell(string reference,string value)
        {
            foreach(var path in new[]{Original,Normalized})
            {
                using var doc=SpreadsheetDocument.Open(path,true);var sheet=doc.WorkbookPart!.WorksheetParts.Single();
                var cell=sheet.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value==reference);
                cell.DataType=CellValues.InlineString;cell.CellValue=null;cell.InlineString=new InlineString(new Text(value));sheet.Worksheet.Save();
            }
            File.WriteAllText(Manifest,JsonSerializer.Serialize(new{sourcePath=Original,sourceSha256=Hash(Original),outputSha256=Hash(Normalized)}));
        }
        public void SetAmount(string raw,bool numeric,string? normalizedValue=null)
        {
            foreach(var path in new[]{Original,Normalized})
            {
                using var doc=SpreadsheetDocument.Open(path,true);
                var sheet=doc.WorkbookPart!.WorksheetParts.Single();
                var cell=sheet.Worksheet.Descendants<Cell>().Single(c=>c.CellReference!.Value=="H2");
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
