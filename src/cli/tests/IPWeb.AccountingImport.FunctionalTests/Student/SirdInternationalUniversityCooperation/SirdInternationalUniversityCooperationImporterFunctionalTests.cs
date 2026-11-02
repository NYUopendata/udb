using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdInternationalUniversityCooperationImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：TVEDB flat-header import 會把每筆來源列展開為四種 cooperation ITEM_TYPE，且金額字串可正確 parse。
    /// </summary>
    [Fact]
    public void Import_flat_headers_expands_each_source_row_into_four_item_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專學生類.xlsx",
            "學11",
            [
                ["學年度", "學校代碼(統計處)", "學校名稱", "合作國別(地區)代碼", "合作國別(地區)", "與國外及兩岸大學建立姊妹校數", "建立跨國學位合作(雙聯學制)學校數", "交流計畫件數", "交流計畫金額"],
                ["113", "0022", "國立臺灣科技大學", "009", "印度尼西亞共和國", "7", "6", "17", "12503226.000"],
            ]);

        var persistence = new RecordingSirdInternationalUniversityCooperationPersistence();
        var outcome = SirdInternationalUniversityCooperationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }))
            .Import(new SirdInternationalUniversityCooperationImportRequest(path, "學11", true, "json", SirdInternationalUniversityCooperationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var rulesTrace=Assert.Single(outcome.StageTraces, t=>t.Stage=="ApplyBusinessRules");
        var shapeTrace=Assert.Single(outcome.StageTraces, t=>t.Stage=="ShapeTarget");
        Assert.Equal((1,1),(rulesTrace.InputCount,rulesTrace.OutputCount));
        Assert.Equal((1,4),(shapeTrace.InputCount,shapeTrace.OutputCount));
        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION", writePlan.TableName);
        Assert.Equal(
        [
            (0, "Partner", 7, "TVEDB", "UNI-0022", "009"),
            (1, "DualDegree", 6, "TVEDB", "UNI-0022", "009"),
            (2, "ExchangeProgrammeCount", 17, "TVEDB", "UNI-0022", "009"),
            (3, "ExchangeProgrammeAmount", 12503226, "TVEDB", "UNI-0022", "009"),
        ],
            writePlan.Rows.Select(static row => (row.RptSeq, row.ItemType, row.Count, row.DataSource, row.UniversityKey, row.NationId)).ToArray());
    }

    /// <summary>
    /// 測試目標：HEDB title + grouped-header block compatibility path 可正確讀出 `研8` 形狀。
    /// </summary>
    [Fact]
    public void Import_grouped_headers_reads_legacy_hedb_shape()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "114【校庫】學生類.xlsx",
            "研8",
            [
                ["學11.學校辦理國際合作與交流資料表-以「校」統計"],
                ["學年度", "學校代碼(統計處)", "學校名稱", "合作國別(地區)代碼", "合作國別(地區)", "與國外及兩岸大學建立姊妹校數", "建立跨國學位合作(雙聯學制)學校數", "與國外及兩岸學校進行學術合作交流計畫", "與國外及兩岸學校進行學術合作交流計畫"],
                ["學年度", "學校代碼(統計處)", "學校名稱", "合作國別(地區)代碼", "合作國別(地區)", "與國外及兩岸大學建立姊妹校數", "建立跨國學位合作(雙聯學制)學校數", "件數", "金額"],
                ["113", "0001", "國立政治大學", "101", "澳大利亞", "11", "2", "0", "0"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingSirdInternationalUniversityCooperationPersistence();
        var outcome = SirdInternationalUniversityCooperationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }))
            .Import(new SirdInternationalUniversityCooperationImportRequest(path, "研8", true, "json", SirdInternationalUniversityCooperationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);
        Assert.Equal(
        [
            ("Partner", 11, "HEDB", "UNI-0001"),
            ("DualDegree", 2, "HEDB", "UNI-0001"),
            ("ExchangeProgrammeCount", 0, "HEDB", "UNI-0001"),
            ("ExchangeProgrammeAmount", 0, "HEDB", "UNI-0001"),
        ],
            persistence.LastWritePlan!.Rows.Select(static row => (row.ItemType, row.Count, row.DataSource, row.UniversityKey)).ToArray());
    }

    /// <summary>
    /// 測試目標：缺少 required header 時會在 Validate 前就 fail-stop，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教研8-missing-header.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "合作國別(地區)代碼", "與國外及兩岸大學建立姊妹校數", "建立跨國學位合作(雙聯學制)學校數", "交流計畫件數"],
                ["113", "0001", "101", "11", "2", "0"],
            ]);

        var outcome = SirdInternationalUniversityCooperationImporter.CreateDefault(
                new RecordingSirdInternationalUniversityCooperationPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new SirdInternationalUniversityCooperationImportRequest(path, "工作表1", true, "json", SirdInternationalUniversityCooperationPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    [Theory]
    [InlineData("2147483648")]
    [InlineData("2147483648.1")]
    public void Late_numeric_overflow_is_source_attributed_and_never_committed(string raw)
    {
        var path=TestWorkbookFactory.CreateWorkbook("高教-cooperation-bounds.xlsx","Sheet1",
        [
            ["學年度","學校代碼","國別代碼","姊妹校數","雙聯學制學校數","交流計畫件數","交流計畫金額"],
            ["113","0001","101","0","17","42","99"],
            ["113","0001","101","0","17","42",raw],
        ]);
        var persistence=new RecordingSirdInternationalUniversityCooperationPersistence();
        var outcome=SirdInternationalUniversityCooperationImporter.CreateDefault(persistence,new ResolvedUniversityKeyResolver(new Dictionary<string,string>{["0001"]="UNI-0001"}))
            .Import(new(path,"Sheet1",true,"json",SirdInternationalUniversityCooperationPersistenceTarget.Json));
        Assert.False(outcome.Success);var issue=Assert.Single(outcome.Issues);
        Assert.Equal("InvalidCount",issue.Code);Assert.Equal(3,issue.SourceRowNumber);Assert.Equal("ExchangeProgrammeAmount",issue.Field);
        Assert.Null(persistence.LastWritePlan);Assert.DoesNotContain(outcome.StageTraces,x=>x.Stage is "ShapeTarget" or "PrepareWrite" or "Commit");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingSirdInternationalUniversityCooperationPersistence : ISirdInternationalUniversityCooperationPersistence
    {
        public SirdInternationalUniversityCooperationWritePlan? LastWritePlan { get; private set; }

        public SirdInternationalUniversityCooperationPersistenceResult Commit(
            SirdInternationalUniversityCooperationWritePlan writePlan,
            SirdInternationalUniversityCooperationImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdInternationalUniversityCooperationPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
