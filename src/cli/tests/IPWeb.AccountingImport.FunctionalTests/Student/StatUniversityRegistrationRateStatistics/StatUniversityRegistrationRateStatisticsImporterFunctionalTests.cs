using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatUniversityRegistrationRateStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：raw workbook 不做列過濾；所有有效資料列都會進入 write plan，且 nullable 欄位應保持 null。
    /// </summary>
    [Fact]
    public void Import_raw_header_block_keeps_all_rows_and_preserves_nullable_fields()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-3.xlsx",
            "學12-3",
        [
            ["大專校院新生註冊率"],
            ["單位：%"],
            [
                "學年度",
                "設立別",
                "學校類別",
                "學校名稱",
                "新生註冊率\n(含境外生)",
                "各學制招生特色說明",
                "學校代號",
                "核定總量招生名額",
                "新生保留入學資格人數",
                "實際註冊人數",
                "境外新生實際註冊人數",
                "核定擴充新生招生名額",
            ],
            [
                "114",
                "公立",
                "一般大學",
                "國立政治大學",
                "83.333333333333",
                "學校特色 O&#39;Brien",
                "0001",
                "24",
                "0",
                "20",
                "1",
                "0",
            ],
            [
                "114",
                "公立",
                "一般大學",
                "國立政治大學",
                "96.812080536912",
                "",
                "0001",
                "48",
                "0",
                "46",
                "",
                "1",
            ],
            [],
            ["註", "footer"],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatUniversityRegistrationRateStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatUniversityRegistrationRateStatisticsImportRequest(
                path,
                "學12-3",
                true,
                "json",
                StatUniversityRegistrationRateStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.NotNull(persistence.LastWritePlan);
        Assert.Equal(2, persistence.LastWritePlan.Rows.Count);

        var first = persistence.LastWritePlan.Rows[0];
        Assert.Equal("STAT", first.DataSource);
        Assert.Equal("UNI-0001", first.UniversityKey);
        Assert.Equal("學校特色 O''Brien", first.Features);
        Assert.Equal(83.3333m, first.RegisterPercent);
        Assert.Equal(1, first.ForeignRegisterCount);

        var second = persistence.LastWritePlan.Rows[1];
        Assert.Null(second.Features);
        Assert.Null(second.ForeignRegisterCount);
        Assert.Equal(96.8121m, second.RegisterPercent);
    }

    /// <summary>
    /// 測試目標：缺少必要 header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-3.normalized.xlsx",
            "學12-3",
        [
            [
                "學年度",
                "新生註冊率(含境外生)",
                "各校招生特色說明",
                "核定總量招生名額",
                "新生保留入學資格人數",
                "實際註冊人數",
                "境外新生實際註冊人數",
            ],
            ["114", "83.333333333333", "特色", "24", "0", "20", "1"],
        ]);

        var outcome = StatUniversityRegistrationRateStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatUniversityRegistrationRateStatisticsImportRequest(
                path,
                "學12-3",
                true,
                "json",
                StatUniversityRegistrationRateStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" &&
                                                issue.Field == StatUniversityRegistrationRateStatisticsField.UniversityId.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatUniversityRegistrationRateStatisticsPersistence
    {
        public StatUniversityRegistrationRateStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatUniversityRegistrationRateStatisticsPersistenceResult Commit(
            StatUniversityRegistrationRateStatisticsWritePlan writePlan,
            StatUniversityRegistrationRateStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StatUniversityRegistrationRateStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
