using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TuitionsFeesIncomeImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption()
    {
        var constructorParameters = typeof(TuitionsFeesIncomeImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters());

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_creates_tuitions_fees_income_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-2.normalized.xlsx",
            "財2-2",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "學雜費收入", "總收入", "學雜費收入占總收入比率%"],
                ["113", "私立", "一般大學", "1", "測試大學", "1,000", "2,000", "50"],
                ["113", "私立", "一般大學", "12", "第二大學", "(100)", "400", "0.25"],
            ]);

        var persistence = new RecordingTuitionsFeesIncomePersistence();
        var outcome = TuitionsFeesIncomeImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
                ["0012"] = "UT-0012",
            }))
            .Import(new ImportRequest(path, "財2-2", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_TUITIONS_FEES_INCOME", persistence.LastWritePlan!.TableName);
        Assert.Equal("SY", persistence.LastWritePlan.Rows[0].YearType);
        Assert.Equal("ACCOUNTING", persistence.LastWritePlan.Rows[0].DataSource);
        Assert.Equal("UT-0001", persistence.LastWritePlan.Rows[0].UniversityKey);
        Assert.Equal(1000, persistence.LastWritePlan.Rows[0].TuitionIncome);
        Assert.Equal(2000, persistence.LastWritePlan.Rows[0].TotalIncome);
        Assert.Equal(50, persistence.LastWritePlan.Rows[0].IncomePercent);
        Assert.Equal(-100, persistence.LastWritePlan.Rows[1].TuitionIncome);
        Assert.Equal(0.25m, persistence.LastWritePlan.Rows[1].IncomePercent);
    }

    [Fact]
    public void Import_legacy_percent_header_multiplies_fraction_like_import_excel()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-2-legacy.xlsx",
            "Sheet1",
            [
                ["年度", "學校代碼", "學雜費收入", "總收入", "學雜費收入占總收入比率"],
                ["113", "9", "1", "4", "0.25"],
            ]);

        var persistence = new RecordingTuitionsFeesIncomePersistence();
        var outcome = TuitionsFeesIncomeImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0009"] = "UT-0009",
            }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(25, persistence.LastWritePlan!.Rows[0].IncomePercent);
    }

    [Fact]
    public void Import_missing_total_income_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-2-missing-header.xlsx",
            "財2-2",
            [
                ["學年度", "學校代碼", "學雜費收入", "學雜費收入占總收入比率%"],
                ["113", "1", "100", "25"],
            ]);

        var persistence = new RecordingTuitionsFeesIncomePersistence();
        var outcome = TuitionsFeesIncomeImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-2", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == TuitionsFeesIncomeField.TotalIncome.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingTuitionsFeesIncomePersistence : ITuitionsFeesIncomePersistence
    {
        public TuitionsFeesIncomeWritePlan? LastWritePlan { get; private set; }

        public TuitionsFeesIncomePersistenceResult Commit(TuitionsFeesIncomeWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new TuitionsFeesIncomePersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
