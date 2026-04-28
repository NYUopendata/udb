using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateAllIncomesImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_no_longer_exposes_legacy_pipeline_executor()
    {
        var constructorParameters = typeof(PrivateAllIncomesImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters())
            .ToArray();

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_expand_legacy_income_order_with_year_type_and_percent_rounding()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-6.normalized.xlsx",
            "財2-6",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "學雜費收入金額", "學雜費收入%", "推廣及產學收入金額", "推廣及產學收入%", "補助收入金額", "補助收入%", "受贈收入金額", "受贈收入%", "利息收入金額", "利息收入%", "投資、基金及附屬機構收益金額", "投資、基金及附屬機構收益%", "其他收入金額", "其他收入%", "合計金額", "合計%"],
                ["113", "私立", "一般大學", "12", "示範大學", "1,000", "16.690000000000001", "900", "15.5", "800", "14.25", "700", "13.75", "600", "12.5", "500", "11.25", "400", "10", "4,900", "100.00000000000001"],
            ]);

        var persistence = new RecordingPrivateAllIncomesPersistence();
        var outcome = PrivateAllIncomesImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0012"] = "UT-0012" }))
            .Import(new ImportRequest(path, "財2-6", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(8, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_PRIVATE_ALL_INCOMES", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["TUITION", "INDUSTRY", "GRANTS", "RECEIVED", "INTEREST", "INVEST", "OTHER", "TOTAL"], persistence.LastWritePlan.Rows.Select(static row => row.IncomesType));
        Assert.Equal([1000m, 900m, 800m, 700m, 600m, 500m, 400m, 4900m], persistence.LastWritePlan.Rows.Select(static row => row.Nt));
        Assert.Equal([16.69m, 15.5m, 14.25m, 13.75m, 12.5m, 11.25m, 10m, 100m], persistence.LastWritePlan.Rows.Select(static row => row.IncomesPercent));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal(113, row.Year));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("SY", row.YearType));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("ACCOUNTING", row.DataSource));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("UT-0012", row.UniversityKey));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("Y", row.HaveData));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("N", row.Active));
    }

    [Fact]
    public void Import_missing_total_percent_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-6-missing-header.xlsx",
            "財2-6",
            [
                ["學年度", "學校代碼", "學雜費收入金額", "學雜費收入%", "推廣及產學收入金額", "推廣及產學收入%", "補助收入金額", "補助收入%", "受贈收入金額", "受贈收入%", "利息收入金額", "利息收入%", "投資、基金及附屬機構收益金額", "投資、基金及附屬機構收益%", "其他收入金額", "其他收入%", "合計金額"],
                ["113", "1", "100", "10", "90", "9", "80", "8", "70", "7", "60", "6", "50", "5", "40", "4", "490"],
            ]);

        var persistence = new RecordingPrivateAllIncomesPersistence();
        var outcome = PrivateAllIncomesImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-6", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == PrivateAllIncomesField.TotalPercent.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingPrivateAllIncomesPersistence : IPrivateAllIncomesPersistence
    {
        public PrivateAllIncomesWritePlan? LastWritePlan { get; private set; }

        public PrivateAllIncomesPersistenceResult Commit(PrivateAllIncomesWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new PrivateAllIncomesPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
