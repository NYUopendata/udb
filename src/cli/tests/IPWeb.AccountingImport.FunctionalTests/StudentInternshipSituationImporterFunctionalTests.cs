using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StudentInternshipSituationImporterFunctionalTests
{
    [Fact]
    public void Import_flat_headers_creates_situation_stats_and_hours_write_plan()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學20.學生實習情形.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "寒假實習人次男", "寒假實習人次女", "寒假實習總時數", "暑假實習人次男", "暑假實習人次女", "暑假實習總時數", "全學期/單一學期實習人次男", "全學期/單一學期實習人次女", "全學期/單一學期實習總時數", "學期期間實習人次男", "學期期間實習人次女", "學期期間實習總時數", "全學年實習人次男", "全學年實習人次女", "全學年實習總時數"],
                ["113", "0001", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"],
            ]);

        var persistence = new RecordingStudentInternshipSituationPersistence();
        var outcome = StudentInternshipSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem> { ["學士班"] = new("SYS-UG", "UG", "學士班") }))
            .Import(new StudentInternshipSituationImportRequest(path, "工作表1", true, "json", StudentInternshipSituationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(16, outcome.PreparedRowCount);
        Assert.Equal((1,1),(outcome.StageTraces[2].InputCount,outcome.StageTraces[2].OutputCount));
        Assert.Equal((1,16),(outcome.StageTraces[3].InputCount,outcome.StageTraces[3].OutputCount));
        Assert.Equal((16,16),(outcome.StageTraces[4].InputCount,outcome.StageTraces[4].OutputCount));
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_SITUATION", writePlan.PrimaryTableName);
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_PERIOD_STATS", writePlan.StatsTableName);
        Assert.Equal("SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS", writePlan.HoursTableName);

        var situation = writePlan.SituationRows.Single();
        Assert.Equal(0, situation.RptSeq);
        Assert.Equal("HEDB", situation.DataSource);
        Assert.Equal("UNI-0001", situation.UniversityKey);
        Assert.Equal("02222031", situation.DepartmentId);
        Assert.Equal("民族學系", situation.DepartmentName);
        Assert.Equal("SYS-UG", situation.SchoolSystemId);
        Assert.Equal(
            "113-S20-0001-02222031-ED38665117EA-3DFD801FEC55",
            situation.Id);

        Assert.Equal(
            [
                ("winter", "Male", 0),
                ("winter", "Female", 0),
                ("summer", "Male", 3),
                ("summer", "Female", 2),
                ("semester", "Male", 0),
                ("semester", "Female", 1),
                ("in_semester", "Male", 0),
                ("in_semester", "Female", 2),
                ("year", "Male", 1),
                ("year", "Female", 12),
            ],
            writePlan.StatRows.Select(static row => (row.Internship, row.Gender, row.Count)).ToArray());

        Assert.Equal(
            [
                ("winter", 0m),
                ("summer", 1600m),
                ("semester", 720m),
                ("in_semester", 800m),
                ("year", 1660m),
            ],
            writePlan.HourRows.Select(static row => (row.Internship, row.TotalHour)).ToArray());
    }

    [Fact]
    public void Import_raw_header_block_flattens_to_legacy_command_shape()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技職學20原始資料.xlsx",
            "學20",
            [
                ["學20.學生實習情形"],
                ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "系所代碼", "系所名稱", "學制班別", "寒假實習", "", "", "暑期實習", "", "", "全學期/單一學期", "", "", "學期期間實習", "", "", "全學年實習", "", ""],
                ["", "", "", "", "", "", "", "", "人次", "", "總時數", "人次", "", "總時數", "人次", "", "總時數", "人次", "", "總時數", "人數", "", "總時數"],
                ["", "", "", "", "", "", "", "", "男", "女", "", "男", "女", "", "男", "女", "", "男", "女", "", "男", "女", ""],
                ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "02311003", "應用外語系", "二技(日)", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12", "1660"],
            ]);

        var persistence = new RecordingStudentInternshipSituationPersistence();
        var outcome = StudentInternshipSituationImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem> { ["二技(日)"] = new("SYS-TW", "TW", "二技(日)") }))
            .Import(new StudentInternshipSituationImportRequest(path, "學20", true, "json", StudentInternshipSituationPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal("TVEDB", persistence.LastWritePlan!.SituationRows[0].DataSource);
        Assert.Equal("02311003", persistence.LastWritePlan.SituationRows[0].DepartmentId);
        Assert.Equal(10, persistence.LastWritePlan.StatRows.Count);
        Assert.Equal(5, persistence.LastWritePlan.HourRows.Count);
        Assert.Equal(3, persistence.LastWritePlan.StatRows.Single(static row => row.Internship == "summer" && row.Gender == "Male").Count);
        Assert.Equal(12, persistence.LastWritePlan.StatRows.Single(static row => row.Internship == "year" && row.Gender == "Female").Count);
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教學20-missing-header.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "寒假實習人次男", "寒假實習人次女", "寒假實習總時數", "暑假實習人次男", "暑假實習人次女", "暑假實習總時數", "全學期/單一學期實習人次男", "全學期/單一學期實習人次女", "全學期/單一學期實習總時數", "學期期間實習人次男", "學期期間實習人次女", "學期期間實習總時數", "全學年實習人次男", "全學年實習人次女"],
                ["113", "0001", "02222031", "民族學系", "學士班", "0", "0", "0", "3", "2", "1600", "0", "1", "720", "0", "2", "800", "1", "12"],
            ]);

        var outcome = StudentInternshipSituationImporter.CreateDefault(
                new RecordingStudentInternshipSituationPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver(new Dictionary<string, ResolvedEduSystem>()))
            .Import(new StudentInternshipSituationImportRequest(path, "工作表1", true, "json", StudentInternshipSituationPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == StudentInternshipSituationField.YearTotalHours.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedEduSystemResolver(IReadOnlyDictionary<string, ResolvedEduSystem> systems) : IEduSystemResolver
    {
        public ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber)
            => systems.TryGetValue(educationSystemName, out var system)
                ? system
                : throw new StudentInternshipSituationImportException(
                [
                    new("EducationSystemLookupNotFound", $"Cannot resolve education system '{educationSystemName}'.", sourceRowNumber, StudentInternshipSituationField.EducationSystemName.ToString()),
                ]);
    }

    private sealed class RecordingStudentInternshipSituationPersistence : IStudentInternshipSituationPersistence
    {
        public StudentInternshipSituationWritePlan? LastWritePlan { get; private set; }

        public StudentInternshipSituationPersistenceResult Commit(
            StudentInternshipSituationWritePlan writePlan,
            StudentInternshipSituationImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StudentInternshipSituationPersistenceResult(
                "json",
                writePlan.PrimaryTableName,
                writePlan.StatsTableName,
                writePlan.HoursTableName,
                writePlan.SituationRows.Count + writePlan.StatRows.Count + writePlan.HourRows.Count,
                writePlan.SituationRows.Count + writePlan.StatRows.Count + writePlan.HourRows.Count,
                request.OutputPath,
                false);
        }
    }
}

