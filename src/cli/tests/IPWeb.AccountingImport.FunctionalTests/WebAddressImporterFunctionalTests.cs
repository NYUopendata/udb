using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class WebAddressImporterFunctionalTests
{
    [Fact]
    public void Import_public_web_address_creates_shared_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-4.normalized.xlsx",
            "財1-4",
            [
                ["年度", "設立別", "學校類別", "學校代碼", "學校名稱", "財務公告網址"],
                ["113", "公立", "一般大學", "1", "測試大學", "https://public.example.edu"],
            ]);

        var persistence = new RecordingWebAddressPersistence();
        var outcome = WebAddressImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0001"] = "UT-0001",
            }))
            .Import(new ImportRequest(path, "財1-4", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        var row = persistence.LastWritePlan!.Rows[0];
        Assert.Equal("ACCOUNTING_WEB_ADDRESS", persistence.LastWritePlan.TableName);
        Assert.Equal(0, row.RptSeq);
        Assert.Equal(113, row.Year);
        Assert.Equal("N/A", row.DataSource);
        Assert.Equal("UT-0001", row.UniversityKey);
        Assert.Equal("https://public.example.edu", row.WebAddress);
    }

    [Fact]
    public void Import_private_web_address_reuses_shared_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計私立財2-4.normalized.xlsx",
            "財2-4(0130已提供)",
            [
                ["年度", "設立別", "學校類別", "學校代碼", "學校名稱", "財務公告網址"],
                ["113", "私立", "一般大學", "12", "第二大學", "https://private.example.edu"],
            ]);

        var persistence = new RecordingWebAddressPersistence();
        var outcome = WebAddressImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0012"] = "UT-0012",
            }))
            .Import(new ImportRequest(path, "財2-4(0130已提供)", true, "json", null));

        Assert.True(outcome.Success);
        var row = persistence.LastWritePlan!.Rows[0];
        Assert.Equal(0, row.RptSeq);
        Assert.Equal(113, row.Year);
        Assert.Equal("UT-0012", row.UniversityKey);
        Assert.Equal("https://private.example.edu", row.WebAddress);
    }

    [Fact]
    public void Import_legacy_header_financial_report_url_maps_to_web_address()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-4-legacy.xlsx",
            "Sheet1",
            [
                ["年度", "學校代碼", "財務報表公告網址"],
                ["113", "9", "https://legacy.example.edu"],
            ]);

        var persistence = new RecordingWebAddressPersistence();
        var outcome = WebAddressImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>
            {
                ["0009"] = "UT-0009",
            }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal("https://legacy.example.edu", persistence.LastWritePlan!.Rows[0].WebAddress);
    }

    [Fact]
    public void Import_missing_university_id_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計國立財1-4-missing-header.xlsx",
            "財1-4",
            [
                ["年度", "學校名稱", "財務公告網址"],
                ["113", "測試大學", "https://public.example.edu"],
            ]);

        var persistence = new RecordingWebAddressPersistence();
        var outcome = WebAddressImporter.CreateDefault(persistence, new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財1-4", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == WebAddressField.UniversityId.ToString());
        Assert.Null(outcome.Persistence);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingWebAddressPersistence : IWebAddressPersistence
    {
        public WebAddressWritePlan? LastWritePlan { get; private set; }

        public WebAddressPersistenceResult Commit(WebAddressWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new WebAddressPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
