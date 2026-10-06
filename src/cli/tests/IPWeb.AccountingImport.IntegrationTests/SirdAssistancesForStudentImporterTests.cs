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
    private static readonly string[] Headers = ["學年度", "學期", "學校代碼", "助學措施類別", "補助人數(次)男", "補助人數(次)女",
        "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"];
    /// <summary>測試目標：真實xlsx經七階段後只提交一次，完整保留audit與兩性別。</summary>
    [Fact]
    public void Full_pipeline_commits_once_and_traces_all_roles()
    {
        var file = TestWorkbookFactory.CreateWorkbook([Headers, ["113", "上", "0001", "生活助學金", "3", "4", "100", "200", "300", "400"]], "Sheet1", "assistance.xlsx");
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(), new University(), new Report(), persistence);
            var result = importer.Import(new(file, "Sheet1", "TVEDB",SourceProfile:"technical-non-a",SourceManifestPath:Manifest(file)));
            Assert.True(result.Success);
            Assert.Equal(1, persistence.Calls);
            Assert.Equal(1, result.SourceRowCount);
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
        var file = TestWorkbookFactory.CreateWorkbook([badHeader ? Headers[..^1] : Headers,
            ["113", "1", "0001", "生活助學金", "3", "4", "100", "200", "300", "400"]], "Sheet1", "assistance.xlsx");
        try
        {
            var persistence = new RecordingPersistence();
            var importer = new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(), new University(), new Report(!badHeader), persistence);
            var result = importer.Import(new(file, "Sheet1", "TVEDB",SourceProfile:"technical-non-a",SourceManifestPath:Manifest(file)));
            Assert.False(result.Success);
            Assert.Equal(0, persistence.Calls);
            Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit");
            Assert.Contains(result.Issues, i => i.Code == (badHeader ? "MissingRequiredHeader" : "ReportMasterLookupNotFound"));
        }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    private static string Manifest(string output)
    {
        var source=output+".original.xlsx";File.Copy(output,source);var manifest=output+".manifest.json";
        string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{schema="ipweb.school.assistances.source-manifest.v2",profile="technical-non-a",dataSource="TVEDB",sourcePath=source,sourceSha256=Hash(source),outputPath=output,outputSha256=Hash(output),period=new{year="113",semester="1"}}));return manifest;
    }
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
