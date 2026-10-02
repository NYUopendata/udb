using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TeacherTeachingRatioImporterFunctionalTests
{
    [Fact]
    public void Import_flattened_headers_creates_ratio_and_allocation_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "校17.專兼任教師授課比率-以「校」統計.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"],
                ["113", "下", "1043", "481", "226", "60", "63", "0.8518072289156626", "0.14819277108433734"],
            ]);

        var persistence = new RecordingTeacherTeachingRatioPersistence();
        var outcome = TeacherTeachingRatioImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["1043"] = "UNI-1043" }),
                new ResolvedPeriodKeyResolver())
            .Import(new TeacherTeachingRatioImportRequest(path, "工作表1", true, "json", TeacherTeachingRatioPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(5, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_REGULAR_ADJUNCT_TEACHER_RATIO", writePlan.PrimaryTableName);
        Assert.Equal("SIRD_REGULAR_COURSE_TEACHING_ALLOCATION", writePlan.DetailTableName);

        var ratio = writePlan.RatioRows.Single();
        Assert.Equal(0, ratio.RptSeq);
        Assert.Equal(1, ratio.SerialNumber);
        Assert.Equal("113-S20-1043-2", ratio.Id);
        Assert.Equal("MOE", ratio.DataSource);
        Assert.Equal("PERIOD-113-2", ratio.PeriodKey);
        Assert.Equal("UNI-1043", ratio.UniversityKey);
        Assert.Equal(85.18m, ratio.FullTimeTeacherTeachingRatio);
        Assert.Equal(14.82m, ratio.PartTimeTeacherTeachingRatio);

        Assert.Equal(
            [
                ("Full", "Required", 481),
                ("Full", "Elective", 226),
                ("Part", "Required", 60),
                ("Part", "Elective", 63),
            ],
            writePlan.AllocationRows.Select(static row => (row.TeacherType, row.CourseType, row.Allocation)).ToArray());
    }

    [Fact]
    public void Import_course_network_header_block_flattens_to_legacy_command_shape()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "課程網校17原始資料.xlsx",
            "校17",
            [
                ["校17.學校課程數由專兼任教師授課數及其比率-以「校」統計(每年3月、10月)", "", "", "", "", "", "", "", "", "", "", ""],
                ["學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "全校課程數", "", "", "", "", ""],
                ["", "", "", "", "", "", "專任教師授課數", "", "兼任教師授課數", "", "由專任教師授課比率(%)", "由兼任教師授課比率(%)"],
                ["", "", "", "", "", "", "必修", "選修", "必修", "選修", "", ""],
                ["114", "上", "私立", "技專校院", "1043", "大仁科技大學", "725", "272", "184", "94", "0.7819607843137255", "0.21803921568627452"],
            ]);

        var persistence = new RecordingTeacherTeachingRatioPersistence();
        var outcome = TeacherTeachingRatioImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["1043"] = "UNI-1043" }),
                new ResolvedPeriodKeyResolver())
            .Import(new TeacherTeachingRatioImportRequest(path, "校17", true, "json", TeacherTeachingRatioPersistenceTarget.Json));

        Assert.True(outcome.Success);
        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("114-S20-1043-1", writePlan.RatioRows[0].Id);
        Assert.Equal(78.20m, writePlan.RatioRows[0].FullTimeTeacherTeachingRatio);
        Assert.Equal(21.80m, writePlan.RatioRows[0].PartTimeTeacherTeachingRatio);
        Assert.Equal(4, writePlan.AllocationRows.Count);
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "校17-missing-header.xlsx",
            "工作表1",
            [
                ["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率"],
                ["113", "下", "1043", "481", "226", "60", "63", "0.8518072289156626"],
            ]);

        var outcome = TeacherTeachingRatioImporter.CreateDefault(
                new RecordingTeacherTeachingRatioPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedPeriodKeyResolver())
            .Import(new TeacherTeachingRatioImportRequest(path, "工作表1", true, "json", TeacherTeachingRatioPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == TeacherTeachingRatioField.PartTimeTeacherAllocationRatio.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver : IPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => $"PERIOD-{year}-{semester}";
    }

    private sealed class RecordingTeacherTeachingRatioPersistence : ITeacherTeachingRatioPersistence
    {
        public TeacherTeachingRatioWritePlan? LastWritePlan { get; private set; }

        public TeacherTeachingRatioPersistenceResult Commit(TeacherTeachingRatioWritePlan writePlan, TeacherTeachingRatioImportRequest request)
        {
            LastWritePlan = writePlan;
            return new TeacherTeachingRatioPersistenceResult(
                "json",
                writePlan.PrimaryTableName,
                writePlan.DetailTableName,
                writePlan.RatioRows.Count + writePlan.AllocationRows.Count,
                writePlan.RatioRows.Count + writePlan.AllocationRows.Count,
                request.OutputPath,
                false);
        }
    }
}
