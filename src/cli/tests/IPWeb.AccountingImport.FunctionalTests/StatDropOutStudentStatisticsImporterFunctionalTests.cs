using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatDropOutStudentStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：raw `學14` grouped-header workbook 應展成 detail rows，並同步產生 university summary write plan。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_expands_detail_and_university_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學14.xlsx",
            "學14",
        [
            ["大專校院及宗教研修學院學生退學人數"],
            ["單位：人"],
            [
                "學年度", "學期", "設立別", "學校類別", "學校名稱", "系所名稱", "學制名稱", "日間/進修", "學制", "性別",
                "學生總人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數",
                "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數",
                "學期間退學人數", "學期間退學人數", "學期間退學人數", "學期間退學人數", "學校代號", "科系代號(113版)",
            ],
            [
                "", "", "", "", "", "", "", "", "", "",
                "", "總計", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學", "學生自請退學",
                "學生自請退學", "學生自請退學", "學校勒令退學", "學校勒令退學", "學校勒令退學", "學校勒令退學", "學校勒令退學",
                "學校勒令退學", "", "",
            ],
            [
                "", "", "", "", "", "", "", "", "", "",
                "", "", "小計", "因就讀學校、科系不符期待", "因懷孕", "因育嬰", "因傷病", "因經濟困難",
                "因工作", "其他(不含死亡)", "小計", "因成績不佳或曠課時數過多", "因操行成績低於標準",
                "因逾期未註冊", "因休學逾期未復學", "其他(不含開除學籍及死亡)", "", "",
            ],
            [
                "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
                "49", "8", "7", "0", "0", "1", "0", "0", "6", "0", "1", "1", "0", "0", "0", "0", "0001", "01111001",
            ],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatDropOutStudentStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedPeriodKeyResolver("PERIOD-113-2"))
            .Import(new StatDropOutStudentStatisticsImportRequest(
                path,
                "學14",
                true,
                "json",
                StatDropOutStudentStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ApplyBusinessRules").OutputCount);
        Assert.Equal(26, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").OutputCount);
        Assert.Equal(26, outcome.StageTraces.Single(t => t.Stage == "PrepareWrite").InputCount);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(26, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.NotNull(persistence.LastWritePlan);
        Assert.Equal(13, persistence.LastWritePlan.DetailRows.Count);
        Assert.Equal(13, persistence.LastWritePlan.UniversityRows.Count);

        var studentTotal = persistence.LastWritePlan.DetailRows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal(49, studentTotal.Count);

        var studies = persistence.LastWritePlan.UniversityRows.Single(row => row.Factor == "L008");
        Assert.Equal("UniversityOrderedSuspend", studies.DropoutStatus);
        Assert.Equal(1, studies.Count);
    }

    /// <summary>
    /// 測試目標：缺少必要 reason header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_reason_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學14.normalized.xlsx",
            "學14",
        [
            [
                "學年度", "學期", "設立別", "學校類別", "學校名稱", "科系名稱", "班次", "日夜別", "等級別", "性別",
                "學生總人數", "學期間退學人數總計", "學生自請退學小計", "學生自請退學原因就讀學校、科系不符期待",
                "學生自請退學原因懷孕", "學生自請退學原因育嬰", "學生自請退學原因傷病", "學生自請退學原因經濟困難",
                "學生自請退學原因工作", "學生自請退學原因其他(不含死亡)", "學校勒令退學小計",
                "學校勒令退學原因成績不佳或曠課時數過多", "學校勒令退學原因操行成績低於標準",
                "學校勒令退學原因逾期未註冊", "學校勒令退學原因休學逾期未復學",
                "學校代碼", "科系代碼",
            ],
            [
                "113", "2", "公立", "一般大學", "國立政治大學", "教育學系", "學士班", "D", "B", "女",
                "49", "8", "7", "0", "0", "1", "0", "0", "6", "0", "1", "1", "0", "0", "0", "0001", "01111001",
            ],
        ]);

        var outcome = StatDropOutStudentStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver("PERIOD-113-2"))
            .Import(new StatDropOutStudentStatisticsImportRequest(
                path,
                "學14",
                true,
                "json",
                StatDropOutStudentStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" &&
                                                 issue.Field == StatDropOutStudentStatisticsField.OrderedOther.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    [Fact]
    public void Late_bad_subtotal_stops_the_whole_batch_before_prepare_or_persistence()
    {
        var headers = Headers();
        string[] first = ["113", "2", "公立", "一般大學", "學校", "教育學系", "學士班", "D", "B", "女", "49", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0001", "01111001"];
        var last = first.ToArray();
        last[StatDropOutStudentStatisticsHeaderMapBuilder.Build(headers)[StatDropOutStudentStatisticsField.DropOutTotal]] = "1";
        var path = TestWorkbookFactory.CreateWorkbook("late-bad-status.xlsx", "學14", [headers, first, last]);
        var persistence = new RecordingPersistence();
        var outcome = StatDropOutStudentStatisticsImporter.CreateDefault(persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
            new ResolvedPeriodKeyResolver("PERIOD-113-2"))
            .Import(new(path, "學14", true, "json", StatDropOutStudentStatisticsPersistenceTarget.Json, "out.json"));
        Assert.False(outcome.Success);
        Assert.Equal("DropOutTotalMismatch", Assert.Single(outcome.Issues).Code);
        Assert.Equal(3, outcome.Issues[0].SourceRowNumber);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Null(persistence.LastWritePlan);
        Assert.DoesNotContain(outcome.StageTraces, t => t.Stage == "PrepareWrite" || t.Stage == "Commit");
    }

    private static string[] Headers()
        =>
        [
            "學年度",
            "學期",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "班次",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "學期間退學人數總計",
            "學生自請退學小計",
            "學生自請退學原因就讀學校、科系不符期待",
            "學生自請退學原因懷孕",
            "學生自請退學原因育嬰",
            "學生自請退學原因傷病",
            "學生自請退學原因經濟困難",
            "學生自請退學原因工作",
            "學生自請退學原因其他(不含死亡)",
            "學校勒令退學小計",
            "學校勒令退學原因成績不佳或曠課時數過多",
            "學校勒令退學原因操行成績低於標準",
            "學校勒令退學原因逾期未註冊",
            "學校勒令退學原因休學逾期未復學",
            "學校勒令退學原因其他(不含開除學籍及死亡)",
            "學校代碼",
            "科系代碼",
        ];

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatDropOutStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatDropOutStudentStatisticsPersistence
    {
        public StatDropOutStudentStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatDropOutStudentStatisticsPersistenceResult Commit(
            StatDropOutStudentStatisticsWritePlan writePlan,
            StatDropOutStudentStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            var total = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
            return new StatDropOutStudentStatisticsPersistenceResult(
                "json",
                writePlan.DetailTableName,
                writePlan.UniversityTableName,
                total,
                total,
                request.OutputPath,
                false);
        }
    }
}
