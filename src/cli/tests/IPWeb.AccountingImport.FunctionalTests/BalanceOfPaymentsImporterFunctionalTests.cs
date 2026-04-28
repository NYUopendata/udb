using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class BalanceOfPaymentsImporterFunctionalTests
{
    [Fact]
    public void Importer_constructor_does_not_accept_legacy_pipeline_executor_after_seed_adoption()
    {
        var constructorParameters = typeof(BalanceOfPaymentsImporter)
            .GetConstructors()
            .SelectMany(static constructor => constructor.GetParameters());

        Assert.DoesNotContain(constructorParameters, parameter => parameter.ParameterType == typeof(TrackedPipelineExecutor));
    }

    [Fact]
    public void Import_normalized_headers_creates_balance_of_payments_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-10.normalized.xlsx",
            "財2-10",
            [
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "各項收入", "各項支出", "本期餘絀", "累積餘絀"],
                ["113", "私立", "一般大學", "1", "測試大學", "1000", "900", "100", "500"],
                ["113", "私立", "一般大學", "12", "第二大學", "400", "450", "-50", "20"],
            ]);

        var persistence = new RecordingBalanceOfPaymentsPersistence();
        var outcome = BalanceOfPaymentsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["0001"] = "UT-0001",
                    ["0012"] = "UT-0012",
                }))
            .Import(new ImportRequest(path, "財2-10", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_BALANCE_OF_PAYMENTS", persistence.LastWritePlan!.TableName);
        Assert.Equal("ACCOUNTING", persistence.LastWritePlan.Rows[0].DataSource);
        Assert.Equal("UT-0001", persistence.LastWritePlan.Rows[0].UniversityKey);
        Assert.Equal(1000m, persistence.LastWritePlan.Rows[0].Income);
        Assert.Equal(900m, persistence.LastWritePlan.Rows[0].Expenditure);
        Assert.Equal(100m, persistence.LastWritePlan.Rows[0].SurplusOrDeficit);
        Assert.Equal(500m, persistence.LastWritePlan.Rows[0].AccumulatedProfitAndLoss);
        Assert.Equal(-50m, persistence.LastWritePlan.Rows[1].SurplusOrDeficit);
    }

    [Fact]
    public void Import_missing_accumulated_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處私校財2-10-missing-header.xlsx",
            "財2-10",
            [
                ["學年度", "學校代碼", "各項收入", "各項支出", "本期餘絀"],
                ["113", "1", "1000", "900", "100"],
            ]);

        var persistence = new RecordingBalanceOfPaymentsPersistence();
        var outcome = BalanceOfPaymentsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財2-10", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == BalanceOfPaymentsField.AccumulatedProfitAndLoss.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingBalanceOfPaymentsPersistence : IBalanceOfPaymentsPersistence
    {
        public BalanceOfPaymentsWritePlan? LastWritePlan { get; private set; }

        public BalanceOfPaymentsPersistenceResult Commit(BalanceOfPaymentsWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new BalanceOfPaymentsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
