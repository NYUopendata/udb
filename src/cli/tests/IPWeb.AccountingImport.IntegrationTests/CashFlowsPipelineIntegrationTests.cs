using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class CashFlowsPipelineIntegrationTests
{
    [Fact]
    public void Full_pipeline_returns_dry_run_write_plan_for_valid_workbook()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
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
        Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], outcome.StageTraces.Select(trace => trace.Stage));
        Assert.True(persistence.LastWritePlan!.DryRun);
        Assert.Single(persistence.LastWritePlan.Rows);
        Assert.Equal("UT-0001", persistence.LastWritePlan.Rows[0].UniversityKey);
        Assert.Equal("json", outcome.Persistence!.Provider);
    }

    [Fact]
    public void Invalid_amount_halts_before_prepare_write_and_commit()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "私立學校可用資金(單位：千元)", "營運活動淨現金流入(出)", "投資活動淨現金流入(出)", "籌資活動淨現金流入(出)", "匯率變動影響數", "小計"],
            ["113", "私立", "一般大學", "1", "測試大學", "not-a-number", "200", "50", "30", "5", "285"],
        ]);

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
            }))
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidAmount");
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "Commit");
        Assert.Null(outcome.Persistence);
    }

    [Fact]
    public void Invalid_xlsx_file_returns_structured_failure()
    {
        var path = Path.Combine(Path.GetTempPath(), $"not-xlsx-{Guid.NewGuid():N}.xlsx");
        File.WriteAllText(path, "not an xlsx");

        var persistence = new RecordingCashFlowsPersistence();
        var outcome = CashFlowsImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-1", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "UnexpectedImportError");
        Assert.Null(outcome.Persistence);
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

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }
}
