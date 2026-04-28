using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class CashFlowsImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption()
    {
        var constructorParameters = typeof(CashFlowsImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters());

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_115_headers_creates_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-1.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "(50)", "30", "5", "185"],
                ["113", "私立", "一般大學", "12", "第二大學", "2,000", "300", "60", "-20", "0", "340"],
            ]);

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
                ["0012"] = "UT-0012",
            }))
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("SY", persistence.LastWritePlan!.Rows[0].YearType);
        Assert.Equal("ACCOUNTING", persistence.LastWritePlan.Rows[0].DataSource);
        Assert.Equal("UT-0001", persistence.LastWritePlan.Rows[0].UniversityKey);
        Assert.Equal(-50, persistence.LastWritePlan.Rows[0].Investment);
        Assert.Equal("ProjectResult", outcome.StageTraces.Last().Stage);
    }

    [Fact]
    public void Import_legacy_single_row_headers_still_maps_fields()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校legacy.xlsx",
            "Sheet1",
            [
                ["年度", "學校代碼", "學校可用資金", "業務活動之淨現金流入(出)", "投資活動之淨現金流入(出)", "融資活動之淨現金流入(出)", "匯率變動影響數", "合計"],
                ["113", "9", "1", "2", "3", "4", "5", "14"],
            ]);

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0009"] = "UT-0009",
            }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal("UT-0009", persistence.LastWritePlan!.Rows[0].UniversityKey);
        Assert.Equal(2, persistence.LastWritePlan.Rows[0].Business);
        Assert.Equal(4, persistence.LastWritePlan.Rows[0].Financing);
        Assert.Equal(14, persistence.LastWritePlan.Rows[0].Total);
    }

    [Fact]
    public void Import_missing_required_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校missing-header.xlsx",
            "財2-1",
            [
                ["學年度", "學校統計處代碼", "私立學校可用資金(單位：千元)"],
                ["113", "1", "100"],
            ]);

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == CashFlowsField.Business.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    /// <summary>
    /// 驗證檔名不含私立/公立學校關鍵字時，YEAR_TYPE 推斷為 N/A。
    /// </summary>
    [Fact]
    public void Import_file_name_without_year_type_keyword_produces_na_year_type()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "report-without-keywords.normalized.xlsx",
            "財2-1",
            [
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "200", "50", "30", "5", "285"],
            ]);

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
            }))
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal("N/A", persistence.LastWritePlan!.Rows[0].YearType);
        Assert.Equal("N/A", persistence.LastWritePlan.Rows[0].DataSource);
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingCashFlowsPersistence : ICashFlowsPersistence
    {
        public CashFlowsWritePlan? LastWritePlan { get; private set; }

        public CashFlowsPersistenceResult Commit(CashFlowsWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new CashFlowsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
