using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class CashFlowsImporterFunctionalTests
{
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
        var outcome = CashFlowsImporter.CreateDefault(persistence, new EchoUniversityKeyResolver())
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal("SY", persistence.LastWritePlan!.Rows[0].YearType);
        Assert.Equal("ACCOUNTING", persistence.LastWritePlan.Rows[0].DataSource);
        Assert.Equal("0001", persistence.LastWritePlan.Rows[0].UniversityKey);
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
        var outcome = CashFlowsImporter.CreateDefault(persistence, new EchoUniversityKeyResolver())
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal("0009", persistence.LastWritePlan!.Rows[0].UniversityKey);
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
        var outcome = CashFlowsImporter.CreateDefault(persistence, new EchoUniversityKeyResolver())
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader");
        Assert.Null(outcome.Persistence);
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class EchoUniversityKeyResolver : IUniversityKeyResolver
    {
        public string Mode => "Test";

        public string Resolve(string universityId, int sourceRowNumber) => universityId;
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
