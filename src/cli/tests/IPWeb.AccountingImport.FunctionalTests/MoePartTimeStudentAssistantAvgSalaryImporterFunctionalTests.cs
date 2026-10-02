using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoePartTimeStudentAssistantAvgSalaryImporterFunctionalTests
{
    [Fact]
    public void Import_flat_headers_fills_forward_year_and_canonicalizes_month()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教司-學19.normalized.xlsx",
            "學19",
            [
                MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders.ToArray(),
                ["113", "公立", "一般大學", "0001", "國立政治大學", "1個月", "NULL", "1", "2", "3", "4", "5", "", "6", "7", "8", "9", "10"],
                ["", "公立", "一般大學", "0002", "國立清華大學", "12 個月", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantAvgSalaryPersistence();
        var outcome = MoePartTimeStudentAssistantAvgSalaryImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["0001"] = "UNI-0001",
                    ["0002"] = "UNI-0002",
                }))
            .Import(new MoePartTimeStudentAssistantAvgSalaryImportRequest(path, "學19", true, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(24, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ApplyBusinessRules")).OutputCount);
        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).InputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).OutputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "PrepareWrite")).InputCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY", writePlan.TableName);
        Assert.Equal(24, writePlan.Rows.Count);
        Assert.Equal(113, writePlan.Rows[0].Year);
        Assert.Equal("1個月", writePlan.Rows[0].WorkingMonth);
        Assert.Equal("UNI-0002", writePlan.Rows[12].UniversityKey);
        Assert.Equal(113, writePlan.Rows[12].Year);
        Assert.Equal("12個月內", writePlan.Rows[12].WorkingMonth);
        Assert.Equal("獎助生", writePlan.Rows[12].AssistantType);
        Assert.Equal("3000", writePlan.Rows[12].SalaryType);
        Assert.Equal(10, writePlan.Rows[12].Count);
        Assert.Equal("勞僱型學生兼任助理", writePlan.Rows[23].AssistantType);
        Assert.Equal("base", writePlan.Rows[23].SalaryType);
        Assert.Equal(21, writePlan.Rows[23].Count);
    }

    [Fact]
    public void Import_does_not_fill_forward_year_from_skipped_aggregate_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技職司-學19.normalized.xlsx",
            "學19",
            [
                MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders.ToArray(),
                ["112", "公立", "技專校院", "0021", "國立雲林科技大學", "1個月", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"],
                ["113", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty],
                [string.Empty, "私立", "技專校院", "0022", "明新科技大學", "2 個月", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24"],
                [],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantAvgSalaryPersistence();
        var outcome = MoePartTimeStudentAssistantAvgSalaryImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>
                {
                    ["0021"] = "UNI-0021",
                    ["0022"] = "UNI-0022",
                }))
            .Import(new MoePartTimeStudentAssistantAvgSalaryImportRequest(path, "學19", true, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(24, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal(112, writePlan.Rows[0].Year);
        Assert.Equal(112, writePlan.Rows[12].Year);
        Assert.Equal("2個月", writePlan.Rows[12].WorkingMonth);
        Assert.Equal("UNI-0022", writePlan.Rows[12].UniversityKey);
    }

    [Fact]
    public void Import_raw_grouped_header_block_reads_legacy_shape_and_skips_blank_spacer_row()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx",
            "學19",
            [
                ["學19.兼任助理月支領金額情形"],
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "工作月數", "獎助生月支領金額人數", "", "", "", "", "", "勞僱型學生兼任助理月支領金額人數", "", "", "", "", ""],
                ["", "", "", "", "", "", "月領3,000元以下", "月領3,001~6,000元以下", "月領6,001~9,000元以下", "月領9,001~基本工資一半以下", "月領基本工資一半以上~未達基本工資以下", "月領基本工資以上", "月領3,000元以下", "月領3,001~6,000元以下", "月領6,001~9,000元以下", "月領9,001~基本工資一半以下", "月領基本工資一半以上~未達基本工資以下", "月領基本工資以上"],
                ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "12 個月", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantAvgSalaryPersistence();
        var outcome = MoePartTimeStudentAssistantAvgSalaryImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }))
            .Import(new MoePartTimeStudentAssistantAvgSalaryImportRequest(path, "學19", true, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(12, outcome.PreparedRowCount);
        Assert.Equal(
        [
            ("獎助生", "3000", 1, "12個月內", "TVEDB", "UNI-0022"),
            ("獎助生", "6000", 2, "12個月內", "TVEDB", "UNI-0022"),
            ("獎助生", "9000", 3, "12個月內", "TVEDB", "UNI-0022"),
            ("獎助生", "9000-half", 4, "12個月內", "TVEDB", "UNI-0022"),
            ("獎助生", "half-base", 5, "12個月內", "TVEDB", "UNI-0022"),
            ("獎助生", "base", 6, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "3000", 7, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "6000", 8, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "9000", 9, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "9000-half", 10, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "half-base", 11, "12個月內", "TVEDB", "UNI-0022"),
            ("勞僱型學生兼任助理", "base", 12, "12個月內", "TVEDB", "UNI-0022"),
        ],
        persistence.LastWritePlan!.Rows.Select(static row => (row.AssistantType, row.SalaryType, row.Count, row.WorkingMonth, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var headers = MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders.ToArray();
        headers[6] = string.Empty;
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學19-missing-header.xlsx",
            "工作表1",
            [
                headers,
                ["113", "公立", "一般大學", "0001", "國立政治大學", "1個月", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"],
            ]);

        var outcome = MoePartTimeStudentAssistantAvgSalaryImporter.CreateDefault(
                new RecordingMoePartTimeStudentAssistantAvgSalaryPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new MoePartTimeStudentAssistantAvgSalaryImportRequest(path, "工作表1", true, "json", MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingMoePartTimeStudentAssistantAvgSalaryPersistence : IMoePartTimeStudentAssistantAvgSalaryPersistence
    {
        public MoePartTimeStudentAssistantAvgSalaryWritePlan? LastWritePlan { get; private set; }

        public MoePartTimeStudentAssistantAvgSalaryPersistenceResult Commit(
            MoePartTimeStudentAssistantAvgSalaryWritePlan writePlan,
            MoePartTimeStudentAssistantAvgSalaryImportRequest request)
        {
            LastWritePlan = writePlan;
            return new MoePartTimeStudentAssistantAvgSalaryPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
