using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：flat-header TVEDB 匯入會走學制名稱 lookup，並補空白學籍分組與英文簡稱正規化。
    /// </summary>
    [Fact]
    public void Import_flat_headers_uses_name_lookup_and_canonicalizes_blank_group_and_short_name()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學2-3(大漢也要匯)",
            [
                ["學年度", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制班別", "學籍分組", "畢業授予學位-中文名稱", "畢業授予學位-英文名稱-全稱", "畢業授予學位-英文名稱-簡稱", "畢業生數-小計", "畢業生數-男", "畢業生數-女", "備註"],
                ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "", "理學博士學位", "Doctor of Philosophy", "Ph. D.", "3", "2", "1", ""],
                ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "碩士在職專班", "(空白)", "理學碩士學位", "Master of Science", "M. S.", "10", "3", "7", ""],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string>
                {
                    ["博士班"] = "SYSDET-RD1",
                    ["碩士在職專班"] = "SYSDET-RNM2",
                }))
            .Import(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
                path,
                "學2-3(大漢也要匯)",
                true,
                "json",
                SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO", writePlan.TableName);
        Assert.Equal(2, writePlan.Rows.Count);
        Assert.Equal(("TVEDB", "UNI-0022", "SYSDET-RD1", "-", "Ph.D.", 2, 1), (
            writePlan.Rows[0].DataSource,
            writePlan.Rows[0].UniversityKey,
            writePlan.Rows[0].EducationSystemId,
            writePlan.Rows[0].DepartmentGroup,
            writePlan.Rows[0].DegreeEnglishShortName,
            writePlan.Rows[0].GraduationMaleCount,
            writePlan.Rows[0].GraduationFemaleCount));
        Assert.Equal(("SYSDET-RNM2", "(空白)", "M.S.", 3, 7), (
            writePlan.Rows[1].EducationSystemId,
            writePlan.Rows[1].DepartmentGroup,
            writePlan.Rows[1].DegreeEnglishShortName,
            writePlan.Rows[1].GraduationMaleCount,
            writePlan.Rows[1].GraduationFemaleCount));
    }

    /// <summary>
    /// 測試目標：raw HEDB grouped-header workbook 可在 reader 內攤平，並優先用學制代碼做 lookup。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_reads_hedb_sheet_and_uses_code_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學20-2(含停辦)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)"],
                ["學年度", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "學籍分組", "畢業授予學位", "", "", "畢業總人數", "", "", "備註", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "中文名稱", "英文名稱", "", "", "", "", "", ""],
                ["", "", "", "", "", "", "", "", "", "", "全稱", "簡稱", "小計", "男", "女", "", ""],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "68", "20", "48", "", "一般系所"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RB1"] = "SYSDET-RB1" },
                    byName: new Dictionary<string, string> { ["學士班"] = "SYSDET-RB1" }))
            .Import(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
                path,
                "學20-2(含停辦)",
                true,
                "json",
                SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(1, outcome.PreparedRowCount);
        Assert.Equal(
            ("HEDB", "UNI-0001", "文學院", "02322008", "中國文學系", "SYSDET-RB1", "-", "文學學士", "Bachelor of Arts", "B.A.", 20, 48),
            persistence.LastWritePlan!.Rows.Select(static row => (
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.DepartmentGroup,
                row.DegreeChineseName,
                row.DegreeEnglishName,
                row.DegreeEnglishShortName,
                row.GraduationMaleCount,
                row.GraduationFemaleCount)).Single());
    }

    /// <summary>
    /// 測試目標：缺少必要 header 時應在 Validate 階段失敗，且不會進入 PrepareWrite。
    /// </summary>
    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "學校名稱", "學院", "", "單位名稱", "學制名稱", "學籍分組", "畢業授予學位中文名稱", "畢業授予學位英文名稱全稱", "畢業授予學位英文名稱簡稱", "畢業總人數男", "畢業總人數女"],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "學士班", "", "文學學士", "Bachelor of Arts", "B.A.", "20", "48"],
            ]);

        var outcome = SirdCollegeGrandPeopleStatisticsAndDegreeInfoImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver())
            .Import(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest(
                path,
                "工作表1",
                true,
                "json",
                SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedEduSystemResolver(
        IReadOnlyDictionary<string, string>? byCode = null,
        IReadOnlyDictionary<string, string>? byName = null) : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
    {
        private readonly IReadOnlyDictionary<string, string> _byCode = byCode ?? new Dictionary<string, string>();
        private readonly IReadOnlyDictionary<string, string> _byName = byName ?? new Dictionary<string, string>();

        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            if (!string.IsNullOrWhiteSpace(educationSystemCode) && _byCode.TryGetValue(educationSystemCode, out var keyByCode))
            {
                return new ResolvedEduSystem(keyByCode, educationSystemCode, educationSystemName);
            }

            if (_byName.TryGetValue(educationSystemName, out var keyByName))
            {
                return new ResolvedEduSystem(keyByName, educationSystemCode ?? string.Empty, educationSystemName);
            }

            return new ResolvedEduSystem("SYSDET-DEFAULT", educationSystemCode ?? string.Empty, educationSystemName);
        }
    }

    private sealed class RecordingPersistence : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
    {
        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan? LastWritePlan { get; private set; }

        public SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(
            SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan writePlan,
            SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
