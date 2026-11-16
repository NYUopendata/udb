using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatStudentRetentionRateStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：學16 normalized workbook 應只展開有 retention rate 的 system rows，且 DATA_SOURCE 固定為 `STUDB`。
    /// </summary>
    [Fact]
    public void Import_normalized_headers_expands_all_five_systems_and_defaults_studb_datasource()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "學基庫學生類學16.normalized.xlsx",
            "學16.學士班以下就學穩定率",
        [
            CreateHeaders(),
            [
                "114", "1R04", "一貫道天皇學院", "0.87555", "", "63.454", "", "",
                "16", "", "8", "", "", "14", "", "5", "", "",
            ],
            ["註", "footer"],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatStudentRetentionRateStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["1R04"] = "UNI-1R04" }),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatStudentRetentionRateStatisticsImportRequest(
                path,
                "學16.學士班以下就學穩定率",
                true,
                "json",
                StatStudentRetentionRateStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(5, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var apply = Assert.Single(outcome.StageTraces, trace => trace.Stage == "ApplyBusinessRules");
        var shape = Assert.Single(outcome.StageTraces, trace => trace.Stage == "ShapeTarget");
        Assert.Equal(1, apply.OutputCount);
        Assert.Equal(1, shape.InputCount);
        Assert.Equal(5, shape.OutputCount);
        Assert.NotNull(persistence.LastWritePlan);
        Assert.Equal(new[] { "4R", "4T", "2R", "2T", "5" }, persistence.LastWritePlan.Rows.Select(r => r.SystemId));

        var first = persistence.LastWritePlan.Rows[0];
        Assert.Equal("STUDB", first.DataSource);
        Assert.Equal("UNI-1R04", first.UniversityKey);
        Assert.Equal("4R", first.SystemId);
        Assert.Equal(87.56m, first.ExRetentionRate);

        var second = persistence.LastWritePlan.Rows[2];
        Assert.Equal("2R", second.SystemId);
        Assert.Equal("2", second.Level);
        Assert.Equal(63.45m, second.ExRetentionRate);
    }

    /// <summary>
    /// 測試目標：缺少必要 header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "學基庫學生類學16.missing-header.xlsx",
            "學16.學士班以下就學穩定率",
        [
            [
                "學年度",
                "學校名稱",
                "前一學年度就學穩定率學士班(日間)",
                "前一學年度1年級學生人數學士班(日間)",
                "當學年度2年級學生人數學士班(日間)",
            ],
            ["114", "國立政治大學", "0.991", "100", "99"],
        ]);

        var outcome = StatStudentRetentionRateStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatStudentRetentionRateStatisticsImportRequest(
                path,
                "學16.學士班以下就學穩定率",
                true,
                "json",
                StatStudentRetentionRateStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" &&
                                                issue.Field == StatStudentRetentionRateStatisticsField.UniversityId.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    [Fact]
    public void Late_row_count_overflow_stops_before_any_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook("學基庫學16-late-overflow.xlsx", "學16.學士班以下就學穩定率",
        [
            CreateHeaders(),
            ["114", "0001", "學校", "0.5", "", "", "", "", "10", "", "", "", "", "5", "", "", "", ""],
            ["114", "0001", "學校", "0.5", "", "", "", "", "2147483648.0", "", "", "", "", "1", "", "", "", ""],
        ]);
        var persistence = new RecordingPersistence();
        var result = StatStudentRetentionRateStatisticsImporter.CreateDefault(persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string,string> { ["0001"] = "UNI-0001" }),
            new ResolvedPeriodKeyResolver("PERIOD-114-1")).Import(new(path, "學16.學士班以下就學穩定率", true, "json",
                StatStudentRetentionRateStatisticsPersistenceTarget.Json, "output.json"));
        Assert.False(result.Success);
        var issue = Assert.Single(result.Issues);
        Assert.Equal("InvalidCount", issue.Code);
        Assert.Equal(3, issue.SourceRowNumber);
        Assert.Equal("ExFreshmanBachelorDay", issue.Field);
        Assert.DoesNotContain(result.StageTraces, trace => trace.Stage == "PrepareWrite" || trace.Stage == "Commit");
        Assert.Null(persistence.LastWritePlan);
    }

    private static string[] CreateHeaders()
        =>
        [
            "學年度",
            "學校代碼",
            "學校名稱",
            "前一學年度就學穩定率學士班(日間)",
            "前一學年度就學穩定率學士班(進修)",
            "前一學年度就學穩定率二專(日間)",
            "前一學年度就學穩定率二專(進修)",
            "前一學年度就學穩定率五專(含7)",
            "前一學年度1年級學生人數學士班(日間)",
            "前一學年度1年級學生人數學士班(進修)",
            "前一學年度1年級學生人數二專(日間)",
            "前一學年度1年級學生人數二專(進修)",
            "前一學年度1年級學生人數五專(含7)",
            "當學年度2年級學生人數學士班(日間)",
            "當學年度2年級學生人數學士班(進修)",
            "當學年度2年級學生人數二專(日間)",
            "當學年度2年級學生人數二專(進修)",
            "當學年度2年級學生人數五專(含7)",
        ];

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatStudentRetentionRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatStudentRetentionRateStatisticsPersistence
    {
        public StatStudentRetentionRateStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatStudentRetentionRateStatisticsPersistenceResult Commit(
            StatStudentRetentionRateStatisticsWritePlan writePlan,
            StatStudentRetentionRateStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StatStudentRetentionRateStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
