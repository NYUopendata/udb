using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class FinancialSituationImporterFunctionalTests
{
    [Fact]
    public void Import_normalized_headers_expand_only_non_empty_situations_in_legacy_order()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處國立財1-6.normalized.xlsx",
            "財1-6-113年度查核(已更新至115年3月)",
            [
                ["查核年度", "設立別", "學校類別", "學校代碼", "學校名稱", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "本部持續追蹤改善結果說明", "備註"],
                ["113", "國立", "一般大學", "1", "示範大學", "112、113", "", "6", "", "2", "5", "", "本部持續追蹤改善結果說明：已改善完畢。", "備註A"],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UT-0001" }))
            .Import(new ImportRequest(path, "財1-6-113年度查核(已更新至115年3月)", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(4, outcome.PreparedRowCount);
        Assert.Equal("ACCOUNTING_FINANCIAL_SITUATION", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["IMPROVE", "RECOVER", "INQUIRY", "TRACE"], persistence.LastWritePlan.Rows.Select(static row => row.Situation));
        Assert.Equal([6, 2, 5, 0], persistence.LastWritePlan.Rows.Select(static row => row.Count));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Null(row.Factor));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("本部持續追蹤改善結果說明：已改善完畢。", row.Result));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("備註A", row.Comment));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("N", row.Active));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("ACCOUNTING", row.DataSource));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("UT-0001", row.UniversityKey));
    }

    [Fact]
    public void Import_result_and_comment_headers_propagate_to_each_expanded_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處國立財1-6-114.normalized.xlsx",
            "財1-6-114年度查核(已更新至115年3月)",
            [
                ["查核年度", "學校代碼", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "本部持續追蹤改善結果說明", "結果", "備註"],
                ["114", "9", "113、114", "", "1", "", "", "", "", "持續追蹤中", "已改善7件，續追3件", "備註B"],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0009"] = "UT-0009" }))
            .Import(new ImportRequest(path, null, true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.All(persistence.LastWritePlan!.Rows, row => Assert.Equal("已改善7件，續追3件", row.Result));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("備註B", row.Comment));
    }

    [Fact]
    public void Import_trimmed_sheet_name_matches_workbook_sheet_with_trailing_space()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處國立財1-6-trimmed.normalized.xlsx",
            "財1-6-113年度查核(已更新至115年3月) ",
            [
                ["查核年度", "學校代碼", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "本部持續追蹤改善結果說明", "備註"],
                ["113", "1", "112、113", "", "1", "", "", "", "", "已改善完畢", ""],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UT-0001" }))
            .Import(new ImportRequest(path, "財1-6-113年度查核(已更新至115年3月)", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.PreparedRowCount);
    }

    [Fact]
    public void Import_missing_required_trace_header_returns_deterministic_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "會計處國立財1-6-missing-header.normalized.xlsx",
            "財1-6-113年度查核(已更新至115年3月)",
            [
                ["查核年度", "學校代碼", "受查範圍(年度)", "未發現重大異常情形", "建議改進事項(件)", "更正事項(件)", "收回事項(件)", "查明事項(件)", "其他事項(件)", "備註"],
                ["113", "1", "112、113", "", "6", "", "2", "5", "", ""],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new ImportRequest(path, "財1-6-113年度查核(已更新至115年3月)", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == FinancialSituationField.TraceFactor.ToString());
        Assert.Null(outcome.Persistence);
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingFinancialSituationPersistence : IFinancialSituationPersistence
    {
        public FinancialSituationWritePlan? LastWritePlan { get; private set; }

        public FinancialSituationPersistenceResult Commit(FinancialSituationWritePlan writePlan, ImportRequest request)
        {
            LastWritePlan = writePlan;
            return new FinancialSituationPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
