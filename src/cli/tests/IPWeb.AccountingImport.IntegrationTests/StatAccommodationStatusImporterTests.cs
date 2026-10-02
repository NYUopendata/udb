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
            var result = importer.Import(new([new(all, "校8", "N"), new(freshmen, "校9", "1")]));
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
            var result = importer.Import(new([new(all, "校8", "N"), new(freshmen, "校9", "1")]));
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
            var result = importer.Import(new([new(all, "校8", "N"), new(freshmen, "校9", "1")]));
            Assert.False(result.Success);
            var issue = Assert.Single(result.Issues);
            Assert.Equal(("InvalidPercent", 2, "ResidencePercent"), (issue.Code, issue.SourceRowNumber, issue.Field));
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules"], result.StageTraces.Select(t => t.Stage));
            Assert.Equal(0, persistence.Calls);
            Assert.Null(persistence.Plan);
        }
        finally { Delete(all); Delete(freshmen); }
    }
    private static string Make(string sheet, string county)
        => TestWorkbookFactory.CreateWorkbook([Headers, ["114", "0001", county, "20", "3", "4", "5", "6", "7", "8", "66.7"]], sheet, "住宿.xlsx");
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
