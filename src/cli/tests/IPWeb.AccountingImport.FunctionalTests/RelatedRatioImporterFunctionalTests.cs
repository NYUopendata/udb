using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class RelatedRatioImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption()
    {
        var constructorParameters = typeof(RelatedRatioImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters());

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_expands_each_source_row_to_four_ratio_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-5.normalized.xlsx",
            "財1-5",
            [
                ["年度", "設立別", "學校類別", "學校代碼", "基金名稱", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)", "營運活動淨現金流量占流動負債比率(%)"],
                ["113", "公立", "一般大學", "1", "校務基金", "25", "50", "75", "100"],
            ]);

        var persistence = new RecordingRelatedRatioPersistence();
        var outcome = RelatedRatioImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
            }))
            .Import(new ImportRequest(path, "財1-5", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(4, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_RELATED_RATIO", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["TotalIncome", "Debts", "Quick", "CashFlow"], persistence.LastWritePlan.Rows.Select(static row => row.RatioType));
        Assert.Equal([25m, 50m, 75m, 100m], persistence.LastWritePlan.Rows.Select(static row => row.AccountingPercent));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("N/A", row.DataSource));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("UT-0001", row.UniversityKey));
    }

    [Fact]
    public void Import_legacy_100_headers_multiply_fraction_like_import_excel()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-5-legacy.xlsx",
            "Sheet1",
            [
                ["年度", "學校代碼", "學雜費收入占總收入比率100", "負債占資產比率100", "速動比率100", "營運活動淨現金流量占流動負債比率100"],
                ["113", "9", "0.25", "0.5", "0.75", "1"],
            ]);

        var persistence = new RecordingRelatedRatioPersistence();
        var outcome = RelatedRatioImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0009"] = "UT-0009",
            }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal([25m, 50m, 75m, 100m], persistence.LastWritePlan!.Rows.Select(static row => row.AccountingPercent));
    }

    [Fact]
    public void Import_missing_required_ratio_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-5-missing-header.xlsx",
            "財1-5",
            [
                ["年度", "學校代碼", "學雜費收入占總收入比率(%)", "負債占資產比率(%)", "速動比率(%)"],
                ["113", "1", "25", "50", "75"],
            ]);

        var persistence = new RecordingRelatedRatioPersistence();
        var outcome = RelatedRatioImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財1-5", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == RelatedRatioField.CashFlowPercent.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingRelatedRatioPersistence : IRelatedRatioPersistence
    {
        public RelatedRatioWritePlan? LastWritePlan { get; private set; }

        public RelatedRatioPersistenceResult Commit(RelatedRatioWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new RelatedRatioPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
