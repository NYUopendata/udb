using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.IntegrationTests;
public sealed class StatAccommodationStatusImporterTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "縣市名稱", "申請學校宿舍人數",
        "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女",
        "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例"];
    /// <summary>測試目標：兩profile校區來源單plan一次commit，保留校8尾端空白sheet與Grade。</summary>
    [Fact]
    public void Combined_profiles_use_seed_and_one_commit()
    {
        var all = Make("校8 ", "臺北市"); var freshmen = Make("校9", "新北市");
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(), new University(), new References(), persistence);
            var result = importer.Import(new([new(all, "校8 ", "N", "1", all + ".manifest.json"), new(freshmen, "校9", "1")]));
            Assert.True(result.Success);
            Assert.Equal(2, result.SourceRowCount);
            Assert.Equal(2, result.PreparedRowCount);
            Assert.Equal(1, persistence.Calls);
            Assert.Equal(["N", "1"], persistence.Plan!.Rows.Select(r => r.Grade));
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage));
            Assert.All(persistence.Plan.Rows, r => Assert.Equal(66.7m, r.ResidencePercent));
        }
        finally { Delete(all); Delete(freshmen); }
    }
    /// <summary>測試目標：混合profile後一來源查詢失敗時整批零commit。</summary>
    [Fact]
    public void Failure_in_second_profile_commits_nothing()
    {
        var all = Make("校8 ", "臺北市"); var freshmen = Make("校9", "新北市");
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(), new University(), new References(true), persistence);
            var result = importer.Import(new([new(all, "校8 ", "N", "1", all + ".manifest.json"), new(freshmen, "校9", "1")]));
            Assert.False(result.Success);
            Assert.Equal(0, persistence.Calls);
            var issue = Assert.Single(result.Issues);
            Assert.Equal("ReferenceLookupUnavailable", issue.Code);
            Assert.Equal("CountyName", issue.Field);
            Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit");
        }
        finally { Delete(all); Delete(freshmen); }
    }
    [Fact]
    public void Late_percent_capacity_failure_stops_before_Prepare_and_Commit()
    {
        var all = Make("校8 ", "臺北市");
        var freshmen = TestWorkbookFactory.CreateWorkbook([Headers, ["114", "0001", "新北市", "20", "3", "4", "5", "6", "7", "8", "999999.99995"]], "校9", "住宿.xlsx");
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new StatAccommodationStatusImporter(new OpenXmlWorksheetReader(), new University(), new References(), persistence);
            var result = importer.Import(new([new(all, "校8 ", "N", "1", all + ".manifest.json"), new(freshmen, "校9", "1")]));
            Assert.False(result.Success);
            var issue = Assert.Single(result.Issues);
            Assert.Equal(("InvalidPercent", 2, "ResidencePercent"), (issue.Code, issue.SourceRowNumber, issue.Field));
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules"], result.StageTraces.Select(t => t.Stage));
            Assert.Equal(0, persistence.Calls);
            Assert.Null(persistence.Plan);
        }
        finally { Delete(all); Delete(freshmen); }
    }
    private static readonly string[] Fields=["學年度", "設立別", "學校類別", "學校名稱", "縣市名稱", "申請學校宿舍人數", "自有宿舍住宿人數小計", "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數小計", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女", "學生校外租屋人數小計", "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例", "學校代碼"];
    private static string Make(string sheet, string county)
    {
        if (sheet != "校8 ") return TestWorkbookFactory.CreateWorkbook([Headers, ["114", "0001", county, "20", "3", "4", "5", "6", "7", "8", "66.7"]], sheet, "住宿.xlsx");
        string[] fixedHeaders = ["原始列號", "原始列序", ..Fields, "存在欄位順序"];
        string[] values = ["114", "公立", "一般", "學校", county, "20", "7", "3", "4", "11", "5", "6", "15", "7", "8", "66.7", "0001"];
        var sourceHeaders = Enumerable.Range(1, 5).Select(n => n == 5 ? Fields : Enumerable.Repeat("header" + n, 17).ToArray()).ToArray();
        var sourceTemporary = TestWorkbookFactory.CreateWorkbook([..sourceHeaders, values], sheet, "source.xlsx");
        var flat = new[] { "6", "0" }.Concat(values).Append(JsonSerializer.Serialize(Fields)).ToArray();
        var output = TestWorkbookFactory.CreateWorkbook([fixedHeaders, flat], sheet, "normalized.xlsx");
        var source = Path.Combine(Path.GetDirectoryName(output)!, "source.xlsx");
        File.Copy(sourceTemporary, source); Delete(sourceTemporary);
        var policy = new { columns = Fields.Select((h,i) => new {sourceColumn=i+1,targetHeader=h}), sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1,2,3,4,5},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,object>{{"0",new{policy="finite-raw-lexeme",formatCode="General"}}}};
        var mapping = new {id="school-stat-accommodation-status-all-114",fileNamePattern=".*",sheetName=sheet,sourceHeaders,headers=fixedHeaders,physicalProjection=policy};
        var config=output+".config.json"; File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        object[] Cells(string[] row,int n)=>row.Select((v,j)=>(object)new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var ledger=new[]{new{sourceRow=6,sourceRowOrdinal=0,sourceValues=values,sourceCells=Cells(values,6),outputs=Fields.Select((h,j)=>new{outputRow=2,targetHeader=h,sourceCoordinate=$"{(char)('A'+j)}6",value=values[j]}).ToArray(),omittedCells=Array.Empty<object>()}};
        var headerLedger=sourceHeaders.Select((row,i)=>new{sourceRow=i+1,sourceValues=row,sourceCells=Cells(row,i+1)}).ToArray();
        File.WriteAllText(output+".manifest.json",JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet=sheet,configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet=sheet,headers=fixedHeaders,dataRowCount=1,sourceRowCount=1,sourceHeaderRows=new[]{1,2,3,4,5},sourceHeaderLedger=headerLedger,sourceHeaderMergedRanges=Array.Empty<string>(),sourceDataStartRow=6,sourceLastRowNumber=6,sourcePhysicalRowNumbers=new[]{1,2,3,4,5,6},sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        return output;
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));

    private static void Delete(string file) => Directory.Delete(Path.GetDirectoryName(file)!, true);
    private sealed class RecordingPersistence : IStatAccommodationStatusPersistence
    {
        public int Calls { get; private set; }
        public StatAccommodationStatusWritePlan? Plan { get; private set; }
        public StatAccommodationStatusPersistenceResult Commit(StatAccommodationStatusWritePlan plan, StatAccommodationStatusImportRequest request)
        { Calls++; Plan = plan; return new("test", plan.Rows.Count, plan.Rows.Count, false); }
    }
    private sealed class University : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "UNI-" + id;
    }
    private sealed class References(bool failSecond = false) : IStatAccommodationStatusReferenceQueryService
    {
        public StatAccommodationStatusReportMasterKeyDto? GetReportMasterKey(string year, string semester) => new("RPTMST1141");
        public StatAccommodationStatusCountyIdDto? GetCountyId(string name)
            => failSecond && name == "新北市" ? throw new InvalidOperationException("lookup unavailable") : new(name == "臺北市" ? "01" : "02");
    }
}
