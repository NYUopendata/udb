using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class SirdAssistancesForStudentImporterTests
{
    private static readonly string[] Fields=["學年度","學期","學校代碼","學校名稱","助學措施類別","補助人數(次)男","補助人數(次)女","教育部補助經費(A)男","教育部補助經費(A)女","學校自籌經費(B)男","學校自籌經費(B)女"];
    private static readonly string[] Headers=["原始列號","原始列序",..Fields,"存在欄位順序"];
    private static readonly string[] TechnicalHeaders=["學年度","學校代碼","學校名稱","系所","學制","助學措施類別","補助人數(次)-男","補助人數(次)-女","教育部補助經費-男","教育部補助經費-女","學校自籌經費-男","學校自籌經費-女","經費總和-男","經費總和-女"];
    /// <summary>測試目標：真實xlsx經七階段後只提交一次，完整保留audit與兩性別。</summary>
    [Fact]
    public void Full_pipeline_commits_once_and_traces_all_roles()
    {
        var request=Fixture(true);var file=request.FilePath;
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(), new University(), new Report(), persistence);
            var result = importer.Import(request);
            Assert.True(result.Success);
            Assert.Equal(1, persistence.Calls);
            Assert.Equal(2, result.SourceRowCount);
            Assert.Equal(2, result.PreparedRowCount);
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage));
            Assert.Equal(["Male", "Female"], persistence.Plan!.Rows.Select(r => r.Gender));
            Assert.All(persistence.Plan.Rows, r => { Assert.Equal("Y", r.HaveData); Assert.Equal("N", r.Active); Assert.Equal("Robot", r.TransactionUserKey); });
        }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    /// <summary>測試目標：表頭失敗或period查無皆零提交，Seed保留停止階段。</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Precommit_failure_never_calls_persistence(bool badHeader)
    {
        var request=Fixture(true);var file=request.FilePath;
        if(badHeader){var root=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(request.SourceManifestPath!))!;root["headers"]=new System.Text.Json.Nodes.JsonArray("bad");File.WriteAllText(request.SourceManifestPath!,root.ToJsonString());}
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(), new University(), new Report(!badHeader), persistence);
            var result = importer.Import(request);
            Assert.False(result.Success);
            Assert.Equal(0, persistence.Calls);
            Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit");
            Assert.Contains(result.Issues, i => i.Code == (badHeader ? "InvalidNormalizedInput" : "ReportMasterLookupNotFound"));
        }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    private static SirdAssistancesForStudentImportRequest Fixture(bool higher=false)
    {
        var originalHeaders=higher?Fields.Concat(new[]{"經費總和(C=A+B)男","經費總和(C=A+B)女"}).ToArray():TechnicalHeaders;
        string[] raw=higher?["113","1","0001","校名","B","2","3","4","5","6","7","10","12"]:["113","0001","校名","系所甲","學制甲","生活助學金","2","3","4","5","6","7","10","12"];
        var rawRows=new List<string[]>{raw,raw.ToArray()};if(!higher){rawRows[1][3]="系所乙";rawRows[1][4]="學制乙";var excluded=raw.ToArray();excluded[5]="大專校院弱勢學生助學金";rawRows.Add(excluded);}
        var sheetName=higher?"工作表1":"工作表2";var profile=higher?"higher-non-a":"technical-non-a";
        var source=TestWorkbookFactory.CreateWorkbook([originalHeaders,..rawRows],sheetName,"original.xlsx");
        var columns=(higher?Enumerable.Range(1,11).Select(n=>new{sourceColumn=n,targetHeader=Fields[n-1]}):new[]{new{sourceColumn=1,targetHeader=Fields[0]},new{sourceColumn=2,targetHeader=Fields[2]},new{sourceColumn=3,targetHeader=Fields[3]}}.Concat(Enumerable.Range(6,7).Select(n=>new{sourceColumn=n,targetHeader=Fields[n-2]}))).ToArray();
        var present=columns.Select(c=>c.targetHeader).ToArray();
        var constants=higher?Array.Empty<object>():new object[]{new{targetHeader="學期",value="1",reason="profile-metadata"}};
        var flat=rawRows.Select((row,i)=>{var values=Fields.Select(h=>h=="學期"&&!higher?"1":row[columns.Single(c=>c.targetHeader==h).sourceColumn-1]);return new[]{(i+2).ToString(),i.ToString()}.Concat(values).Append(JsonSerializer.Serialize(present)).ToArray();}).ToArray();
        var output=TestWorkbookFactory.CreateWorkbook([Headers,..flat],sheetName,"normalized.xlsx");
        var policy=new{columns,sourceRowHeader="原始列號",sourceRowOrdinalHeader="原始列序",rowInventoryPolicy="physical-rows",presenceHeader="存在欄位順序",formulaPolicy="reject",mergedPolicy="declared-header-only",headerRows=new[]{1},headerMergedRanges=Array.Empty<string>(),blankRowPolicy="stop-and-report-remainder",blankTailPolicy="stop-when-blank-column-index-exceeds-physical-cell-count",numericFormats=new Dictionary<string,object>{{"0",new{policy="finite-raw-lexeme",formatCode="General"}}},constantColumns=constants,absentColumns=Array.Empty<string>()};
        var mapping=new{id="school-sird-assistances-"+profile+"-113-1",fileNamePattern=".*",sheetName,sourceHeaders=new[]{originalHeaders},headers=Headers,physicalProjection=policy};var config=output+".config.json";File.WriteAllText(config,JsonSerializer.Serialize(new{schema="ipweb.school.normalization-config.v1",mappings=new[]{mapping}}));
        object[] Cells(string[] row,int n)=>row.Select((v,j)=>(object)new{coordinate=$"{(char)('A'+j)}{n}",column=j+1,rawValue=v,value=v,physicalBlank=false,numberFormatId=0,numberFormatCode="General",type="inlineStr"}).ToArray();
        var ledger=rawRows.Select((row,i)=>new{sourceRow=i+2,sourceRowOrdinal=i,sourceValues=row,sourceCells=Cells(row,i+2),outputs=columns.Select(c=>new{outputRow=i+2,targetHeader=c.targetHeader,sourceCoordinate=$"{(char)('A'+c.sourceColumn-1)}{i+2}",value=row[c.sourceColumn-1]}).ToArray(),omittedCells=Enumerable.Range(1,row.Length).Where(n=>!columns.Any(c=>c.sourceColumn==n)).Select(n=>new{coordinate=$"{(char)('A'+n-1)}{i+2}",reason="not-selected-column"}).ToArray(),derivedColumns=higher?Array.Empty<object>():new object[]{new{outputRow=i+2,targetHeader="學期",value="1",reason="profile-metadata"}},missingColumns=Array.Empty<object>()}).ToArray();
        var manifest=output+".manifest.json";File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.normalized-sheet.v1",normalizationMode="physicalProjection",sourcePath=source,sourceSha256=Hash(source),sourceSheet=sheetName,configPath=config,configSha256=Hash(config),configId=mapping.id,configMapping=mapping,outputPath=output,outputSha256=Hash(output),outputSheet=sheetName,headers=Headers,dataRowCount=rawRows.Count,sourceRowCount=rawRows.Count,sourceHeaderRows=new[]{1},sourceHeaderLedger=new[]{new{sourceRow=1,sourceValues=originalHeaders,sourceCells=Cells(originalHeaders,1)}},sourceHeaderMergedRanges=Array.Empty<string>(),sourceDataStartRow=2,sourceLastRowNumber=rawRows.Count+1,sourcePhysicalRowNumbers=Enumerable.Range(1,rawRows.Count+1).ToArray(),sourceRowLedger=ledger,excludedRows=Array.Empty<object>()}));
        return new(output,sheetName,higher?"HEDB":"TVEDB",SourceProfile:profile,SourceManifestPath:manifest);
    }
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    private sealed class RecordingPersistence : ISirdAssistancesForStudentPersistence
    {
        public int Calls { get; private set; }
        public SirdAssistancesForStudentWritePlan? Plan { get; private set; }
        public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan plan, SirdAssistancesForStudentImportRequest request)
        { Calls++; Plan = plan; return new("test", plan.Rows.Count, plan.Rows.Count, false); }
    }
    private sealed class University : IUniversityKeyResolver
    {
        public string Mode => "test";
        public string Resolve(string id, int row) => "UNI-" + id;
    }
    private sealed class Report(bool missing = false) : ISirdAssistancesForStudentReportMasterQueryService
    {
        public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester) => missing ? null : new("RPTMST" + year + semester);
    }
}
