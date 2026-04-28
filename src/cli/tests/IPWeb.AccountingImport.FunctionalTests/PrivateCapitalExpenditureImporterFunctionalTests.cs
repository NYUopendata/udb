using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCapitalExpenditureImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_no_longer_exposes_legacy_pipeline_executor()
    {
        var constructorParameters = typeof(PrivateCapitalExpenditureImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters())
            .ToArray();

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_expand_legacy_capital_expenditure_order_with_year_type()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-8.normalized.xlsx",
            "財2-8",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "機械儀器及設備", "圖書及博物", "無形資產", "土地及土地改良物", "房屋及建築", "其他動產及不動產", "合計"],
                ["113", "私立", "一般大學", "12", "示範大學", "1,000", "900", "800", "700", "600", "(500)", "3,500"],
            ]);

        var persistence = new RecordingPrivateCapitalExpenditurePersistence();
        var outcome = PrivateCapitalExpenditureImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0012"] = "UT-0012" }))
            .Import(new ImportRequest(path, "財2-8", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(7, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["EQUIPMENT", "LIBEARY", "INTANGIBLE", "LAND", "BUILDING", "OTHER", "TOTAL"], persistence.LastWritePlan.Rows.Select(static row => row.CapitalExpenditureType));
        Assert.Equal([1000m, 900m, 800m, 700m, 600m, -500m, 3500m], persistence.LastWritePlan.Rows.Select(static row => row.Nt));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal(113, row.Year));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("SY", row.YearType));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("ACCOUNTING", row.DataSource));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("UT-0012", row.UniversityKey));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("Y", row.HaveData));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("N", row.Active));
    }

    [Fact]
    public void Import_missing_total_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-8-missing-header.xlsx",
            "財2-8",
            [
                ["學年度", "學校代碼", "機械儀器及設備", "圖書及博物", "無形資產", "土地及土地改良物", "房屋及建築", "其他動產及不動產"],
                ["113", "1", "100", "90", "80", "70", "60", "50"],
            ]);

        var persistence = new RecordingPrivateCapitalExpenditurePersistence();
        var outcome = PrivateCapitalExpenditureImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-8", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == PrivateCapitalExpenditureField.TotalAmount.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingPrivateCapitalExpenditurePersistence : IPrivateCapitalExpenditurePersistence
    {
        public PrivateCapitalExpenditureWritePlan? LastWritePlan { get; private set; }

        public PrivateCapitalExpenditurePersistenceResult Commit(PrivateCapitalExpenditureWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new PrivateCapitalExpenditurePersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
