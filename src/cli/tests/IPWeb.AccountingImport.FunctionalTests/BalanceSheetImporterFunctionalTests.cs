using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class BalanceSheetImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption()
    {
        var constructorParameters = typeof(BalanceSheetImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters());

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_creates_balance_sheet_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-3.normalized.xlsx",
            "財2-3",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "負債金額", "資產金額", "負債占資產比率%"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "2,000", "50"],
                ["113", "私立", "一般大學", "12", "第二大學", "(100)", "400", "0.25"],
            ]);

        var persistence = new RecordingBalanceSheetPersistence();
        var outcome = BalanceSheetImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
                ["0012"] = "UT-0012",
            }))
            .Import(new ImportRequest(path, "財2-3", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_BALANCE_SHEET", persistence.LastWritePlan!.TableName);
        Assert.Equal("SY", persistence.LastWritePlan.Rows[0].YearType);
        Assert.Equal("ACCOUNTING", persistence.LastWritePlan.Rows[0].DataSource);
        Assert.Equal("UT-0001", persistence.LastWritePlan.Rows[0].UniversityKey);
        Assert.Equal(1000, persistence.LastWritePlan.Rows[0].Liabilities);
        Assert.Equal(2000, persistence.LastWritePlan.Rows[0].Assets);
        Assert.Equal(50, persistence.LastWritePlan.Rows[0].BalancePercent);
        Assert.Equal(-100, persistence.LastWritePlan.Rows[1].Liabilities);
        Assert.Equal(0.25m, persistence.LastWritePlan.Rows[1].BalancePercent);
    }

    [Fact]
    public void Import_legacy_percent_header_multiplies_fraction_like_import_excel()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-3-legacy.xlsx",
            "Sheet1",
            [
                ["年度", "學校代碼", "負債金額", "資產金額", "負債占資產比率"],
                ["113", "9", "1", "4", "0.25"],
            ]);

        var persistence = new RecordingBalanceSheetPersistence();
        var outcome = BalanceSheetImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0009"] = "UT-0009",
            }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(25, persistence.LastWritePlan!.Rows[0].BalancePercent);
    }

    [Fact]
    public void Import_missing_assets_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-3-missing-header.xlsx",
            "財2-3",
            [
                ["學年度", "學校代碼", "負債金額", "負債占資產比率%"],
                ["113", "1", "100", "25"],
            ]);

        var persistence = new RecordingBalanceSheetPersistence();
        var outcome = BalanceSheetImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-3", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == BalanceSheetField.Assets.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingBalanceSheetPersistence : IBalanceSheetPersistence
    {
        public BalanceSheetWritePlan? LastWritePlan { get; private set; }

        public BalanceSheetPersistenceResult Commit(BalanceSheetWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new BalanceSheetPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
