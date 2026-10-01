using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatSuspendStudentStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：raw `學13` grouped-header workbook 應展成 detail rows，並同步產生 university summary write plan。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_expands_detail_and_university_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學13.xlsx",
            "學13",
        [
            ["大專校院及宗教研修學院學生休學人數"],
            ["單位：人"],
            [
                "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間/進修", "等級別", "性別", "學生總人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數", "於學期底處於休學狀態之人數",
                "於學期底處於休學狀態之人數", "學校代號", "科系代號(113版)",
            ],
            [
                "", "", "", "", "", "", "", "", "",
                "總計", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學生自請休學原因", "學生自請休學原因", "學生自請休學原因", "學生自請休學原因",
                "學校勒令休學原因", "學校勒令休學原因", "", "",
            ],
            [
                "", "", "", "", "", "", "", "", "",
                "", "傷病", "經濟困難", "就讀學校、科系不符期待", "學業成績不佳", "工作", "懷孕", "育嬰", "兵役", "出國", "論文撰寫",
                "就學環境", "家務或家人照顧", "考試訓練", "其他", "違反校規", "其他", "", "",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
                "49", "8", "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "0", "1", "0", "0001", "01111001",
            ],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatSuspendStudentStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedPeriodKeyResolver("PERIOD-114-2"))
            .Import(new StatSuspendStudentStatisticsImportRequest(
                path,
                "學13",
                true,
                "json",
                StatSuspendStudentStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ApplyBusinessRules").OutputCount);
        Assert.Equal(34, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").OutputCount);
        Assert.Equal(34, outcome.StageTraces.Single(t => t.Stage == "PrepareWrite").InputCount);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(34, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.NotNull(persistence.LastWritePlan);
        Assert.Equal(17, persistence.LastWritePlan.DetailRows.Count);
        Assert.Equal(17, persistence.LastWritePlan.UniversityRows.Count);

        var studentTotal = persistence.LastWritePlan.DetailRows.Single(row => row.IdentityStatus == "Normal");
        Assert.Equal(49, studentTotal.Count);

        var violate = persistence.LastWritePlan.UniversityRows.Single(row => row.Factor == "N015");
        Assert.Equal("UniversityOrderedSuspend", violate.SuspendStatus);
        Assert.Equal(1, violate.Count);
    }

    /// <summary>
    /// 測試目標：缺少必要 reason header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_reason_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學13.normalized.xlsx",
            "學13",
        [
            [
                "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日間/進修", "等級別", "性別", "學生總人數",
                "於學期底處於休學狀態之人數總計", "學生自請休學原因傷病", "學生自請休學原因經濟困難",
                "學生自請休學原因就讀學校、科系不符期待", "學生自請休學原因學業成績不佳", "學生自請休學原因工作", "學生自請休學原因懷孕",
                "學生自請休學原因育嬰", "學生自請休學原因兵役", "學生自請休學原因出國", "學生自請休學原因論文撰寫",
                "學生自請休學原因就學環境", "學生自請休學原因家務或家人照顧", "學生自請休學原因考試訓練",
                "學校勒令休學原因違反校規", "學校勒令休學原因其他", "學校代碼", "科系代碼",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "D", "女",
                "49", "8", "0", "0", "0", "0", "6", "0", "1", "0", "0", "0", "0", "0", "0", "1", "0", "0001", "01111001",
            ],
        ]);

        var outcome = StatSuspendStudentStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver("PERIOD-114-2"))
            .Import(new StatSuspendStudentStatisticsImportRequest(
                path,
                "學13",
                true,
                "json",
                StatSuspendStudentStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" &&
                                                 issue.Field == StatSuspendStudentStatisticsField.SelfOther.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    [Fact]
    public void Late_bad_subtotal_stops_the_whole_batch_before_prepare_or_persistence()
    {
        var headers = Headers();
        string[] first = ["113", "公立", "一般大學", "學校", "教育學系", "D", "B", "女", "49", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0001", "01111001"];
        var last = first.ToArray();
        last[StatSuspendStudentStatisticsHeaderMapBuilder.Build(headers)[StatSuspendStudentStatisticsField.SuspendTotal]] = "1";
        var path = TestWorkbookFactory.CreateWorkbook("late-bad-status.xlsx", "學13", [headers, first, last]);
        var persistence = new RecordingPersistence();
        var outcome = StatSuspendStudentStatisticsImporter.CreateDefault(persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
            new ResolvedPeriodKeyResolver("PERIOD-113-2"))
            .Import(new(path, "學13", true, "json", StatSuspendStudentStatisticsPersistenceTarget.Json, "out.json"));
        Assert.False(outcome.Success);
        Assert.Equal("SuspendTotalMismatch", Assert.Single(outcome.Issues).Code);
        Assert.Equal(3, outcome.Issues[0].SourceRowNumber);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Null(persistence.LastWritePlan);
        Assert.DoesNotContain(outcome.StageTraces, t => t.Stage == "PrepareWrite" || t.Stage == "Commit");
    }

    private static string[] Headers()
        =>
        [
            "學年度",
            "設立別",
            "學校類別",
            "學校名稱",
            "科系名稱",
            "日間/進修",
            "等級別",
            "性別",
            "學生總人數",
            "於學期底處於休學狀態之人數總計",
            "學生自請休學原因傷病",
            "學生自請休學原因經濟困難",
            "學生自請休學原因就讀學校、科系不符期待",
            "學生自請休學原因學業成績不佳",
            "學生自請休學原因工作",
            "學生自請休學原因懷孕",
            "學生自請休學原因育嬰",
            "學生自請休學原因兵役",
            "學生自請休學原因出國",
            "學生自請休學原因論文撰寫",
            "學生自請休學原因就學環境",
            "學生自請休學原因家務或家人照顧",
            "學生自請休學原因考試訓練",
            "學生自請休學原因其他",
            "學校勒令休學原因違反校規",
            "學校勒令休學原因其他",
            "學校代碼",
            "科系代碼",
        ];

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatSuspendStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatSuspendStudentStatisticsPersistence
    {
        public StatSuspendStudentStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatSuspendStudentStatisticsPersistenceResult Commit(
            StatSuspendStudentStatisticsWritePlan writePlan,
            StatSuspendStudentStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            var total = writePlan.DetailRows.Count + writePlan.UniversityRows.Count;
            return new StatSuspendStudentStatisticsPersistenceResult(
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
