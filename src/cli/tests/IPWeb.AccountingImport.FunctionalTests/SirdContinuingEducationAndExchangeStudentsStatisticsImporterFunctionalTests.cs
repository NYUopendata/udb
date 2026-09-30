using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdContinuingEducationAndExchangeStudentsStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：flat-header TVEDB 匯入會走學制名稱 lookup，並展開 male/female 兩筆 target rows。
    /// </summary>
    [Fact]
    public void Import_flat_headers_uses_name_lookup_and_expands_gender_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學5",
            [
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制班別", "對方學校(機構)國別(地區)代碼", "對方學校(機構)國別(地區)", "對方學校(機構)名稱-中文名稱", "對方學校(機構)名稱-英文名稱", "出國進修、交流期間", "本國學生-男", "本國學生-女"],
                ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "就讀一學期(含)以上未滿一學年(修讀學分者)", "0", "1"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdContinuingEducationAndExchangeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
                path,
                "學5",
                true,
                "json",
                SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS", writePlan.TableName);
        Assert.Equal(2, writePlan.Rows.Count);
        Assert.Equal(("TVEDB", "UNI-0022", "SYSDET-T4DAY", "013", "九州大學", "Kyushu University", "003", "-", "Male", 0), (
            writePlan.Rows[0].DataSource,
            writePlan.Rows[0].UniversityKey,
            writePlan.Rows[0].SystemId,
            writePlan.Rows[0].Nation,
            writePlan.Rows[0].CooperationName,
            writePlan.Rows[0].CooperationEnglishName,
            writePlan.Rows[0].DateType,
            writePlan.Rows[0].LearnChinese,
            writePlan.Rows[0].Gender,
            writePlan.Rows[0].Count));
        Assert.Equal(("Female", 1), (
            writePlan.Rows[1].Gender,
            writePlan.Rows[1].Count));
    }

    /// <summary>
    /// 測試目標：normalized TVEDB flat workbook 若把 synthetic blank 欄位置於尾端，仍可正確讀取 female count。
    /// </summary>
    [Fact]
    public void Import_normalized_flat_headers_with_trailing_synthetic_blanks_reads_female_count()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類-normalized.xlsx",
            "學5",
            [
                ["學年度", "學期", "學校代碼", "學校名稱", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "出國進修、交流期間", "男", "女", "學制代碼", "單位類別"],
                ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "就讀一學期(含)以上未滿一學年(修讀學分者)", "0", "1", string.Empty, string.Empty],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdContinuingEducationAndExchangeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
                path,
                "學5",
                true,
                "json",
                SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal(("TVEDB", "SYSDET-T4DAY", "Male", 0), (
            writePlan.Rows[0].DataSource,
            writePlan.Rows[0].SystemId,
            writePlan.Rows[0].Gender,
            writePlan.Rows[0].Count));
        Assert.Equal(("Female", 1), (
            writePlan.Rows[1].Gender,
            writePlan.Rows[1].Count));
    }

    /// <summary>
    /// 測試目標：raw HEDB grouped-header workbook 可在 reader 內攤平，並優先用學制代碼做 lookup。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_reads_hedb_sheet_and_uses_code_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學8(上下)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學5.日間學制本國學生出國進修交流人數\n因避免資料遺漏，本表蒐集全部學制，但網站只呈現日間學制"],
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別(日間)", "對方學校(機構)國別(地區)代碼", "對方學校(機構)國別(地區)", "對方學校(機構)名稱", "對方學校(機構)名稱", "出國進修、交流期間", "本國學生出國進修、交流人數", "本國學生出國進修、交流人數", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "", "", "中文名稱", "英文名稱", "", "男", "女", ""],
                ["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "003", "1", "0", "一般系所"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdContinuingEducationAndExchangeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RB1"] = "SYSDET-RB1" },
                    byName: new Dictionary<string, string> { ["學士班"] = "SYSDET-RB1" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
                path,
                "學8(上下)",
                true,
                "json",
                SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ("HEDB", "UNI-0001", "文學院", "02322008", "中國文學系", "SYSDET-RB1", "425", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "003", "-", "Male", 1),
            persistence.LastWritePlan!.Rows.Select(static row => (
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.SystemId,
                row.Nation,
                row.CooperationName,
                row.CooperationEnglishName,
                row.DateType,
                row.LearnChinese,
                row.Gender,
                row.Count)).First());
        Assert.Equal(("Female", 0), (
            persistence.LastWritePlan!.Rows[1].Gender,
            persistence.LastWritePlan!.Rows[1].Count));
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
                ["學年度", "學期", "學校代碼", "學院名稱", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "出國進修、交流期間", "男", "女"],
                ["113", "1", "0001", "文學院", "中國文學系", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "003", "1", "0"],
            ]);

        var outcome = SirdContinuingEducationAndExchangeStudentsStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver(),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest(
                path,
                "工作表1",
                true,
                "json",
                SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdContinuingEducationAndExchangeStudentsStatisticsField.DepartmentId.ToString());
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
        IReadOnlyDictionary<string, string>? byName = null) : ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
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

    private sealed class ResolvedRptMstKeyResolver(string key) : ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : ISirdContinuingEducationAndExchangeStudentsStatisticsPersistence
    {
        public SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan? LastWritePlan { get; private set; }

        public SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult Commit(
            SirdContinuingEducationAndExchangeStudentsStatisticsWritePlan writePlan,
            SirdContinuingEducationAndExchangeStudentsStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdContinuingEducationAndExchangeStudentsStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
