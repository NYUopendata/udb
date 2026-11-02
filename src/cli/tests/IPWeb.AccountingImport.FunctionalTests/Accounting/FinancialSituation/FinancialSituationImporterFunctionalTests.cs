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
        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ApplyBusinessRules").OutputCount);
        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").InputCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal("ACCOUNTING_FINANCIAL_SITUATION", persistence.LastWritePlan!.TableName);
        Assert.Equal([0, 1, 2, 3], persistence.LastWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(["IMPROVE", "RECOVER", "INQUIRY", "TRACE"], persistence.LastWritePlan.Rows.Select(static row => row.Situation));
        Assert.Equal([6, 2, 5, 0], persistence.LastWritePlan.Rows.Select(static row => row.Count));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal(113, row.Year));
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
    public void Import_private_cpa_audit_profile_expands_to_shared_financial_situation_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "私立學校-會計處-財2-9.normalized.xlsx",
            "114年全部畫面",
            [
                ["檢查年度", "設立別", "學校類別", "學校名稱", "學校代碼", "受查範圍(學年度)", "未發現重大異常情形", "須持續追蹤改善明細", "備註", "須持續追蹤改善件數", "持續追蹤改善結果說明"],
                ["114", "私立", "一般大學", "東海大學", "1001", "112.113", "", "不動產循環：建議改進事項：2件。\n其他循環：其他事項：1件。", "備註A", "3", "本部尚在追蹤中。"],
                ["114", "私立", "一般大學", "玄奘大學", "1039", "112.113", "V", "", "", "", ""],
                ["114", "私立", "一般大學", "淡江大學", "1005", "112.113", "", "收入循環：2件。", "", "2", "本部尚在追蹤中。"],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["1001"] = "UT-1001",
                    ["1039"] = "UT-1039",
                    ["1005"] = "UT-1005",
                }))
            .Import(new ImportRequest(path, "114年全部畫面", true, "json", null));

        Assert.True(outcome.Success);
        Assert.Equal(8, outcome.PreparedRowCount);
        Assert.Equal(3, outcome.StageTraces.Single(t => t.Stage == "ApplyBusinessRules").OutputCount);
        Assert.Equal(3, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").InputCount);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7], persistence.LastWritePlan!.Rows.Select(static row => row.RptSeq));
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal(114, row.Year));
        Assert.Equal(["NONE", "IMPROVE", "OTHER", "TRACE", "NONE", "NONE", "IMPROVE", "TRACE"], persistence.LastWritePlan.Rows.Select(static row => row.Situation));
        Assert.Equal([0, 2, 1, 0, 1, 0, 2, 0], persistence.LastWritePlan.Rows.Select(static row => row.Count));
        Assert.Equal("不動產循環：建議改進事項：2件。\n其他循環：其他事項：1件。", persistence.LastWritePlan.Rows[3].Factor);
        Assert.Equal("收入循環：2件。", persistence.LastWritePlan.Rows[7].Factor);
        Assert.Equal("本部尚在追蹤中。", persistence.LastWritePlan.Rows[0].Result);
        Assert.Equal("本部尚在追蹤中。", persistence.LastWritePlan.Rows[3].Result);
        Assert.Equal("備註A", persistence.LastWritePlan.Rows[0].Comment);
        Assert.All(persistence.LastWritePlan.Rows, row => Assert.Equal("ACCOUNTING", row.DataSource));
    }

    [Fact]
    public void Import_private_cpa_audit_profile_rejects_partial_detail_count_mismatch()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "私立學校-會計處-財2-9-mismatch.normalized.xlsx",
            "114年全部畫面",
            [
                ["檢查年度", "學校代碼", "受查範圍(學年度)", "未發現重大異常情形", "須持續追蹤改善明細", "須持續追蹤改善件數", "持續追蹤改善結果說明"],
                ["114", "1001", "112.113", "", "建議改進事項：1件。", "3", "本部尚在追蹤中。"],
            ]);

        var persistence = new RecordingFinancialSituationPersistence();
        var outcome = FinancialSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["1001"] = "UT-1001" }))
            .Import(new ImportRequest(path, "114年全部畫面", true, "json", null));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "PrivateCpaAuditCountMismatch");
        Assert.Equal(["ReadSource", "Validate"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Null(persistence.LastWritePlan);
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
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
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
