using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatDepartmentRegistrationRateStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：raw workbook 只匯入 Published=1 的列，並在跳過未公布列前不解析其 percent。
    /// </summary>
    [Fact]
    public void Import_raw_header_block_skips_unpublished_rows_before_percent_parse()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-1.xlsx",
            "學12-1",
        [
            ["大專校院各學系(所、學位學程)新生註冊率"],
            ["單位：%"],
            [
                "學年度", "設立別", "學校類別", "學校名稱", "日間/進修", "學制", "系所名稱",
                "新生註冊率\n(含境外生)", "系所招生特色說明", "招生特色說明資訊網", "備註",
                "學校代號", "科系代號", "核定總量招生名額", "新生保留入學資格人數", "實際註冊人數",
                "是否公布註冊率(1:公布 2:不公布)", "境外新生實際註冊人數", "核定擴充新生招生名額",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "D", "B", "教育學系",
                "83.333333333333", "CFP&reg; O'Brien", "https://example.test/one", "",
                "0001", "01111001", "24", "0", "20", "1", "1", "0",
            ],
            [
                "114", "公立", "一般大學", "國立政治大學", "D", "B", "教育學系",
                "not-a-number", "skip", "https://example.test/two", "",
                "0001", "01111001", "0", "0", "0", "2", "", "0",
            ],
            [],
            ["註", "footer"],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatDepartmentRegistrationRateStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatDepartmentRegistrationRateStatisticsImportRequest(
                path,
                "學12-1",
                true,
                "json",
                StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(1, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = Assert.Single(persistence.LastWritePlan!.Rows);
        Assert.Equal("STAT", writePlan.DataSource);
        Assert.Equal("UNI-0001", writePlan.UniversityKey);
        Assert.Equal("教育學系", writePlan.DepartmentName);
        Assert.Equal("CFP&reg; O''Brien", writePlan.Features);
        Assert.Equal(83.33m, writePlan.RegisterPercent);
        Assert.Equal(1, writePlan.ForeignRegisterCount);
    }

    /// <summary>
    /// 測試目標：缺少必要 header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學12-1.normalized.xlsx",
            "學12-1",
        [
            [
                "學年度", "學校代碼", "科系名稱", "日夜別", "等級別", "新生註冊率(含境外生)",
                "系所招生特色說明", "招生特色說明資訊網", "核定總量招生名額", "新生保留入學資格人數",
                "實際註冊人數", "是否公布註冊率(1:公布 2:不公布)", "境外新生實際註冊人數",
            ],
            ["114", "0001", "教育學系", "D", "B", "83.333333333333", "特色", "https://example.test/one", "24", "0", "20", "1", "1"],
        ]);

        var outcome = StatDepartmentRegistrationRateStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver("PERIOD-114-1"))
            .Import(new StatDepartmentRegistrationRateStatisticsImportRequest(
                path,
                "學12-1",
                true,
                "json",
                StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" &&
                                                issue.Field == StatDepartmentRegistrationRateStatisticsField.DepartmentId.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatDepartmentRegistrationRateStatisticsPersistence
    {
        public StatDepartmentRegistrationRateStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatDepartmentRegistrationRateStatisticsPersistenceResult Commit(
            StatDepartmentRegistrationRateStatisticsWritePlan writePlan,
            StatDepartmentRegistrationRateStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StatDepartmentRegistrationRateStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
