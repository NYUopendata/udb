using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdJointDualDegreeStudentsStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：flat-header TVEDB 匯入會走學制名稱 lookup，並展開 male/female 兩筆 target rows。
    /// </summary>
    [Fact]
    public void Import_flat_headers_uses_name_lookup_and_expands_gender_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學9、10",
            [
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處代碼)", "單位名稱", "學制班別", "合作學校國別代碼", "合作學校國別(地區)", "合作學校中文名稱", "合作學校英文名稱", "授予學位", "修讀本國男", "修讀本國女", "修讀對方男", "修讀對方女", "累計本國男", "累計本國女", "累計對方男", "累計對方女"],
                ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "學士及碩士", "1", "2", "3", "4", "5", "6", "7", "8"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "學9、10",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS", writePlan.TableName);
        Assert.Equal(2, writePlan.Rows.Count);
        Assert.Equal(("TVEDB", "UNI-0022", "SYSDET-T4DAY", "013", "九州大學", "Kyushu University", "4", "Male", 1, 3, 5, 7), (
            writePlan.Rows[0].DataSource,
            writePlan.Rows[0].UniversityKey,
            writePlan.Rows[0].SystemId,
            writePlan.Rows[0].Area,
            writePlan.Rows[0].CooperationName,
            writePlan.Rows[0].CooperationEnglishName,
            writePlan.Rows[0].Degree,
            writePlan.Rows[0].Gender,
            writePlan.Rows[0].NativeCount,
            writePlan.Rows[0].OppositeCount,
            writePlan.Rows[0].TotalNativeCount,
            writePlan.Rows[0].TotalOppositeCount));
        Assert.Equal(("Female", 2, 4, 6, 8), (
            writePlan.Rows[1].Gender,
            writePlan.Rows[1].NativeCount,
            writePlan.Rows[1].OppositeCount,
            writePlan.Rows[1].TotalNativeCount,
            writePlan.Rows[1].TotalOppositeCount));
    }

    /// <summary>
    /// 測試目標：normalized TVEDB flat workbook 把 synthetic blank 欄位置於尾端時，仍可正確讀取 female counts。
    /// </summary>
    [Fact]
    public void Import_normalized_flat_headers_with_trailing_synthetic_blanks_reads_female_counts()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類-normalized.xlsx",
            "學9、10",
            [
                ["學年度", "學期", "學校代碼", "學校名稱", "學院名稱", "單位代碼", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "授予學位", "修讀本國男", "修讀本國女", "修讀對方男", "修讀對方女", "累計本國男", "累計本國女", "累計對方男", "累計對方女", "學制代碼", "單位類別"],
                ["113", "上", "0022", "國立臺灣科技大學", "人文社會學院", "02311003", "應用外語系", "四技(日)", "013", "日本", "九州大學", "Kyushu University", "學士及碩士", "1", "2", "3", "4", "5", "6", "7", "8", string.Empty, string.Empty],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "學9、10",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal(("TVEDB", "SYSDET-T4DAY", "Male", 1, 3, 5, 7), (
            writePlan.Rows[0].DataSource,
            writePlan.Rows[0].SystemId,
            writePlan.Rows[0].Gender,
            writePlan.Rows[0].NativeCount,
            writePlan.Rows[0].OppositeCount,
            writePlan.Rows[0].TotalNativeCount,
            writePlan.Rows[0].TotalOppositeCount));
        Assert.Equal(("Female", 2, 4, 6, 8), (
            writePlan.Rows[1].Gender,
            writePlan.Rows[1].NativeCount,
            writePlan.Rows[1].OppositeCount,
            writePlan.Rows[1].TotalNativeCount,
            writePlan.Rows[1].TotalOppositeCount));
    }

    /// <summary>
    /// 測試目標：raw HEDB grouped-header workbook 可在 reader 內攤平，並優先用學制代碼做 lookup。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_reads_hedb_sheet_and_uses_code_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學6(上下)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學6.日間學制修讀雙聯學制學生數、合作案件數統計"],
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "合作學校國別代碼", "合作學校國別(地區)", "合作學校中文名稱", "合作學校英文名稱", "授予學位", "修讀學生數", "修讀學生數", "修讀學生數", "修讀學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "本國學生", "本國學生", "對方學校學生", "對方學校學生", "本國學生", "本國學生", "對方學校學生", "對方學校學生", ""],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "男", "女", "男", "女", "男", "女", "男", "女", ""],
                ["113", "1", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RB1", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "1", "2", "3", "4", "5", "6", "7", "8", "一般系所"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RB1"] = "SYSDET-RB1" },
                    byName: new Dictionary<string, string> { ["學士班"] = "SYSDET-RB1" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "學6(上下)",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ("HEDB", "UNI-0001", "文學院", "02322008", "中國文學系", "SYSDET-RB1", "425", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "4", "Male", 1, 3, 5, 7),
            persistence.LastWritePlan!.Rows.Select(static row => (
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.SystemId,
                row.Area,
                row.CooperationName,
                row.CooperationEnglishName,
                row.Degree,
                row.Gender,
                row.NativeCount,
                row.OppositeCount,
                row.TotalNativeCount,
                row.TotalOppositeCount)).First());
        Assert.Equal(("Female", 2, 4, 6, 8), (
            persistence.LastWritePlan!.Rows[1].Gender,
            persistence.LastWritePlan!.Rows[1].NativeCount,
            persistence.LastWritePlan!.Rows[1].OppositeCount,
            persistence.LastWritePlan!.Rows[1].TotalNativeCount,
            persistence.LastWritePlan!.Rows[1].TotalOppositeCount));
    }

    /// <summary>
    /// 測試目標：HEDB `TB8/不分系所` 且單位代碼空白時，CLI 會沿用 legacy 規則把系所代碼落成 `N/A`。
    /// </summary>
    [Fact]
    public void Import_blank_department_id_uses_legacy_na_fallback()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學6(上下)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學9、學10.雙聯學制學生人數、合作案件數統計"],
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "合作學校國別代碼", "合作學校國別(地區)", "合作學校中文名稱", "合作學校英文名稱", "授予學位", "修讀學生數", "修讀學生數", "修讀學生數", "修讀學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "本國學生", "本國學生", "對方學校學生", "對方學校學生", "本國學生", "本國學生", "對方學校學生", "對方學校學生", ""],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "男", "女", "男", "女", "男", "女", "男", "女", ""],
                ["113", "1", "0006", "國立中興大學", "工學院", string.Empty, "不分系所", "TB8", "不分學制", "425", "美國", "美國辛辛納提大學", "University of Cincinnati", "2", "0", "0", "0", "0", "0", "0", "0", "0", "NULL"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0006"] = "UNI-0006" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["TB8"] = "SYSDET-TB8" },
                    byName: new Dictionary<string, string> { ["不分學制"] = "SYSDET-TB8" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "學6(上下)",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.All(writePlan.Rows, row =>
        {
            Assert.Equal("N/A", row.DepartmentId);
            Assert.Equal("N/A", row.IscedId);
            Assert.Equal("N/A", row.ExternalDepartmentId);
        });
        Assert.Equal(("SYSDET-TB8", "425", "2", "Male"), (
            writePlan.Rows[0].SystemId,
            writePlan.Rows[0].Area,
            writePlan.Rows[0].Degree,
            writePlan.Rows[0].Gender));
    }

    /// <summary>
    /// 測試目標：HEDB 合作學校中文名稱空白時，CLI 會沿用 legacy 規則把中文名落成 `無`。
    /// </summary>
    [Fact]
    public void Import_blank_cooperation_name_uses_legacy_wu_fallback()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學6(上下)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學9、學10.雙聯學制學生人數、合作案件數統計"],
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "學院", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "合作學校國別代碼", "合作學校國別(地區)", "合作學校中文名稱", "合作學校英文名稱", "授予學位", "修讀學生數", "修讀學生數", "修讀學生數", "修讀學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "已取得學位之累計學生數", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "本國學生", "本國學生", "對方學校學生", "對方學校學生", "本國學生", "本國學生", "對方學校學生", "對方學校學生", ""],
                ["", "", "", "", "", "", "", "", "", "", "", "", "", "", "男", "女", "男", "女", "男", "女", "男", "女", ""],
                ["113", "1", "0031", "國立宜蘭大學", "人文及管理學院", "02311001", "外國語文學系", "RB1", "學士班", "425", "美國", string.Empty, "The University of Michigan-Dearborn, Michigan", "4", "0", "0", "0", "0", "1", "0", "0", "0", "一般系所"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0031"] = "UNI-0031" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RB1"] = "SYSDET-RB1" },
                    byName: new Dictionary<string, string> { ["學士班"] = "SYSDET-RB1" }),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "學6(上下)",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.All(writePlan.Rows, row =>
        {
            Assert.Equal("無", row.CooperationName);
            Assert.Equal("The University of Michigan-Dearborn, Michigan", row.CooperationEnglishName);
        });
        Assert.Equal(("425", "4", 1, "Male"), (
            writePlan.Rows[0].Area,
            writePlan.Rows[0].Degree,
            writePlan.Rows[0].TotalNativeCount,
            writePlan.Rows[0].Gender));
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
                ["學年度", "學期", "學校代碼", "學院名稱", "單位名稱", "學制名稱", "國別代碼", "國別名稱", "中文名稱", "英文名稱", "修讀本國男", "修讀本國女", "修讀對方男", "修讀對方女", "累計本國男", "累計本國女", "累計對方男", "累計對方女"],
                ["113", "1", "0001", "文學院", "中國文學系", "學士班", "425", "美國", "加州州立大學溪口分校", "CALIFORNIA STATE UNIVERSITY, CHICO", "1", "2", "3", "4", "5", "6", "7", "8"],
            ]);

        var outcome = SirdJointDualDegreeStudentsStatisticsImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver(),
                new ResolvedRptMstKeyResolver("RPTMST1131"))
            .Import(new SirdJointDualDegreeStudentsStatisticsImportRequest(
                path,
                "工作表1",
                true,
                "json",
                SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdJointDualDegreeStudentsStatisticsField.DepartmentId.ToString());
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
        IReadOnlyDictionary<string, string>? byName = null) : ISirdJointDualDegreeStudentsStatisticsEduSystemResolver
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

    private sealed class ResolvedRptMstKeyResolver(string key) : ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : ISirdJointDualDegreeStudentsStatisticsPersistence
    {
        public SirdJointDualDegreeStudentsStatisticsWritePlan? LastWritePlan { get; private set; }

        public SirdJointDualDegreeStudentsStatisticsPersistenceResult Commit(
            SirdJointDualDegreeStudentsStatisticsWritePlan writePlan,
            SirdJointDualDegreeStudentsStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdJointDualDegreeStudentsStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
