using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class PrivateCurrentExpenditureImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_no_longer_exposes_legacy_pipeline_executor()
    {
        var constructorParameters = typeof(PrivateCurrentExpenditureImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters())
            .ToArray();

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_expand_legacy_expenditure_order_with_year_type_and_percent_rounding()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-7.normalized.xlsx",
            "財2-7",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "人事費支出(含退休撫卹+超額年金)金額", "人事費支出(含退休撫卹+超額年金)%", "業務費(不含折舊及攤銷)金額", "業務費(不含折舊及攤銷)%", "折舊及攤銷金額", "折舊及攤銷%", "獎學金支出金額", "獎學金支出%", "補助弱勢清寒學生之助學性支出金額", "補助弱勢清寒學生之助學性支出%", "建築物及設備之維護費用金額", "建築物及設備之維護費用%", "利息費用金額", "利息費用%", "各項投資、基金及附屬機構損失金額", "各項投資、基金及附屬機構損失%", "其他校務支出金額", "其他校務支出%", "合計金額", "合計%"],
                ["113", "私立", "一般大學", "12", "示範大學", "1,000", "58.330000000000002", "900", "22.99", "800", "9.1300000000000008", "700", "2.16", "600", "3.59", "500", "2.37", "400", "0.09", "300", "0.3", "200", "1.04", "5,400", "100.00000000000001"],
            ]);

        var persistence = new RecordingPrivateCurrentExpenditurePersistence();
        var outcome = PrivateCurrentExpenditureImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0012"] = "UT-0012" }))
            .Import(new ImportRequest(path, "財2-7", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(10, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, 9], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["PERSONNEL", "AGENCY", "DEPRECIATION", "SCHOLARSHIP", "SUBSIDIZE", "MAINTENANCE", "INTEREST_EXPENSE", "INVESTMENT_LOSS", "OTHER", "TOTAL"], persistence.LastWritePlan.Rows.Select(static row => row.CurrentExpenditureType));
        Assert.Equal([1000m, 900m, 800m, 700m, 600m, 500m, 400m, 300m, 200m, 5400m], persistence.LastWritePlan.Rows.Select(static row => row.Nt));
        Assert.Equal([58.33m, 22.99m, 9.13m, 2.16m, 3.59m, 2.37m, 0.09m, 0.3m, 1.04m, 100m], persistence.LastWritePlan.Rows.Select(static row => row.ExpenditurePercent));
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
            "會計處私校財2-7-missing-header.xlsx",
            "財2-7",
            [
                ["學年度", "學校代碼", "人事費支出(含退休撫卹+超額年金)金額", "人事費支出(含退休撫卹+超額年金)%", "業務費(不含折舊及攤銷)金額", "業務費(不含折舊及攤銷)%", "折舊及攤銷金額", "折舊及攤銷%", "獎學金支出金額", "獎學金支出%", "補助弱勢清寒學生之助學性支出金額", "補助弱勢清寒學生之助學性支出%", "建築物及設備之維護費用金額", "建築物及設備之維護費用%", "利息費用金額", "利息費用%", "各項投資、基金及附屬機構損失金額", "各項投資、基金及附屬機構損失%", "其他校務支出金額", "其他校務支出%", "合計金額"],
                ["113", "1", "100", "10", "90", "9", "80", "8", "70", "7", "60", "6", "50", "5", "40", "4", "30", "3", "20", "2", "540"],
            ]);

        var persistence = new RecordingPrivateCurrentExpenditurePersistence();
        var outcome = PrivateCurrentExpenditureImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-7", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == PrivateCurrentExpenditureField.TotalPercent.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingPrivateCurrentExpenditurePersistence : IPrivateCurrentExpenditurePersistence
    {
        public PrivateCurrentExpenditureWritePlan? LastWritePlan { get; private set; }

        public PrivateCurrentExpenditurePersistenceResult Commit(PrivateCurrentExpenditureWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new PrivateCurrentExpenditurePersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
