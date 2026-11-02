using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdGraudatedMasterAndDoctorateThesisImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：TVEDB flat workbook 會展開成 1 master + 13 detail，並保留百分比字串數值。
    /// </summary>
    [Fact]
    public void Import_flat_headers_expands_one_tvedb_row_into_master_and_thirteen_details()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學2-4",
            [
                ["學年度", "學校代碼(統計處)", "學校名稱", "學院名稱", "單位代碼(統計處代碼)", "單位名稱", "學制班別", "學籍分組", "畢業總人數(A)", "畢業生修讀學術倫理教育課程人數及比率-課程必修或畢業條件(A1)", "畢業生修讀學術倫理教育課程人數及比率-自主修讀(A2)", "畢業生修讀學術倫理教育課程人數及比率-無修讀(A3)", "畢業生修讀學術倫理教育課程人數及比率-修習比率(%)", "學位論文-公開件數(C1)", "學位論文-延後公開件數(C2)", "學位論文-不公開件數(C3)", "學位論文-延後及不公開比率(%)", "學位論文考試委員人次-符合各學位考試委員職級之教師或院士(E)", "學位論文考試委員人次-有博士學位且學術有成就(F)", "學位論文考試委員人次-屬稀少或特殊性考試委員(G)", "學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)"],
                ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "", "3", "3", "0", "0", "100%", "2", "1", "0", "33.33%", "15", "0", "0", "0%"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdGraudatedMasterAndDoctorateThesisImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string>
                {
                    ["博士班"] = "SYSDET-RD1",
                }))
            .Import(new SirdGraudatedMasterAndDoctorateThesisImportRequest(
                path,
                "學2-4",
                true,
                "json",
                SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(14, outcome.PreparedRowCount);
        Assert.Equal((1,1),(outcome.StageTraces.Single(t=>t.Stage=="ApplyBusinessRules").InputCount,outcome.StageTraces.Single(t=>t.Stage=="ApplyBusinessRules").OutputCount));
        Assert.Equal((1,14),(outcome.StageTraces.Single(t=>t.Stage=="ShapeTarget").InputCount,outcome.StageTraces.Single(t=>t.Stage=="ShapeTarget").OutputCount));
        Assert.Equal((14,14),(outcome.StageTraces.Single(t=>t.Stage=="PrepareWrite").InputCount,outcome.StageTraces.Single(t=>t.Stage=="PrepareWrite").OutputCount));
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal(1, writePlan.MasterRows.Count);
        Assert.Equal(13, writePlan.DetailRows.Count);
        Assert.Equal(("TVEDB", "UNI-0022", "SYSDET-RD1", "-"), (
            writePlan.MasterRows[0].DataSource,
            writePlan.MasterRows[0].UniversityKey,
            writePlan.MasterRows[0].EducationSystemId,
            writePlan.MasterRows[0].Grouping));
        Assert.Equal(3m, writePlan.DetailRows.Single(static row => row.DataItem == "A").Value);
        Assert.Equal(100m, writePlan.DetailRows.Single(static row => row.DataItem == "B").Value);
        Assert.Equal(33.33m, writePlan.DetailRows.Single(static row => row.DataItem == "D").Value);
        Assert.Equal(0m, writePlan.DetailRows.Single(static row => row.DataItem == "H").Value);
    }

    [Fact]
    public void Late_percentage_overflow_fail_stops_before_shape_and_persistence()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學2-4",
            [
                ["學年度", "學校代碼(統計處)", "學校名稱", "學院名稱", "單位代碼(統計處代碼)", "單位名稱", "學制班別", "學籍分組", "畢業總人數(A)", "畢業生修讀學術倫理教育課程人數及比率-課程必修或畢業條件(A1)", "畢業生修讀學術倫理教育課程人數及比率-自主修讀(A2)", "畢業生修讀學術倫理教育課程人數及比率-無修讀(A3)", "畢業生修讀學術倫理教育課程人數及比率-修習比率(%)", "學位論文-公開件數(C1)", "學位論文-延後公開件數(C2)", "學位論文-不公開件數(C3)", "學位論文-延後及不公開比率(%)", "學位論文考試委員人次-符合各學位考試委員職級之教師或院士(E)", "學位論文考試委員人次-有博士學位且學術有成就(F)", "學位論文考試委員人次-屬稀少或特殊性考試委員(G)", "學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)"],
                ["113", "0022", "國立臺灣科技大學", "人文社會學院", "01116002", "數位學習與教育研究所", "博士班", "", "3", "3", "0", "0", "100%", "2", "1", "0", "33.33%", "15", "0", "0", "79228162514264337593543950335"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdGraudatedMasterAndDoctorateThesisImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(byName: new Dictionary<string, string>
                {
                    ["博士班"] = "SYSDET-RD1",
                }))
            .Import(new SirdGraudatedMasterAndDoctorateThesisImportRequest(
                path,
                "學2-4",
                true,
                "json",
                SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json));

        Assert.False(outcome.Success);
        var issue=Assert.Single(outcome.Issues);
        Assert.Equal(("InvalidMetricValue",2,"ExaminationCommitteeH"),(issue.Code,issue.SourceRowNumber,issue.Field));
        Assert.DoesNotContain(outcome.StageTraces,t=>t.Stage is "ShapeTarget" or "PrepareWrite" or "Commit");
        Assert.Null(persistence.LastWritePlan);
    }

    /// <summary>
    /// 測試目標：raw HEDB grouped-header workbook 可在 reader 內攤平，且學制名稱 lookup 會覆蓋 code lookup。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_reads_hedb_sheet_and_prefers_name_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學20-3",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分，若單位類別無研究學院，表示該表無填報研究學院相關資料"],
                ["學2-4.畢業碩、博士學位論文資料-以「系(所)」統計(每年10月)"],
                ["學年度", "學校代碼(統計處)", "學校名稱", "學院名稱", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "學籍分組", "畢業總人數(A)", "畢業生修讀學術倫理教育課程人數及比率", "", "", "", "學位論文", "", "", "", "學位論文考試委員人次", "", "", "", "單位類別"],
                ["", "", "", "", "", "", "", "", "", "", "課程必修或畢業條件(A1)", "自主修讀(A2)", "無修讀(A3)", "修習比率(%) (B)=[(A1+A2)/A]*100%", "公開件數(C1)", "延後公開件數(C2)", "不公開件數(C3)", "延後及不公開比率(%) (D)=[(C2+C3)/A]*100%", "符合各學位考試委員職級之教師或院士(E)", "有博士學位且學術有成就(F)", "屬稀少或特殊性考試委員(G)", "遴聘稀少或特殊條件之考試委員人次比率(%) (H)=[G/(E+F+G)]*100%", ""],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "RD1", "博士班", "", "9", "6", "0", "3", "", "9", "0", "0", "", "45", "0", "0", "", "一般系所"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingPersistence();
        var outcome = SirdGraudatedMasterAndDoctorateThesisImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RD1"] = "SYSDET-CODE" },
                    byName: new Dictionary<string, string> { ["博士班"] = "SYSDET-NAME" }))
            .Import(new SirdGraudatedMasterAndDoctorateThesisImportRequest(
                path,
                "學20-3",
                true,
                "json",
                SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(14, outcome.PreparedRowCount);
        Assert.Equal(("HEDB", "UNI-0001", "SYSDET-NAME", "-"), (
            persistence.LastWritePlan!.MasterRows[0].DataSource,
            persistence.LastWritePlan.MasterRows[0].UniversityKey,
            persistence.LastWritePlan.MasterRows[0].EducationSystemId,
            persistence.LastWritePlan.MasterRows[0].Grouping));
        Assert.Equal(0m, persistence.LastWritePlan.DetailRows.Single(static row => row.DataItem == "B").Value);
        Assert.Equal(0m, persistence.LastWritePlan.DetailRows.Single(static row => row.DataItem == "D").Value);
        Assert.Equal(0m, persistence.LastWritePlan.DetailRows.Single(static row => row.DataItem == "H").Value);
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
                ["學年度", "學校代碼", "學校名稱", "學院名稱", "", "單位名稱", "學制名稱", "學籍分組", "畢業總人數(A)", "課程必修或畢業條件(A1)", "自主修讀(A2)", "無修讀(A3)", "修習比率(%)(B)", "公開件數(C1)", "延後公開件數(C2)", "不公開件數(C3)", "延後及不公開比率(%)(D)", "符合各學位考試委員職級之教師或院士(E)", "有博士學位且學術有成就(F)", "屬稀少或特殊性考試委員(G)", "遴聘稀少或特殊條件之考試委員人次比率(%)(H)"],
                ["113", "0001", "國立政治大學", "文學院", "02322008", "中國文學系", "博士班", "", "9", "6", "0", "3", "66.67%", "9", "0", "0", "0%", "45", "0", "0", "0%"],
            ]);

        var outcome = SirdGraudatedMasterAndDoctorateThesisImporter.CreateDefault(
                new RecordingPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver())
            .Import(new SirdGraudatedMasterAndDoctorateThesisImportRequest(
                path,
                "工作表1",
                true,
                "json",
                SirdGraudatedMasterAndDoctorateThesisPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdGraudatedMasterAndDoctorateThesisField.DepartmentId.ToString());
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
        IReadOnlyDictionary<string, string>? byName = null) : ISirdGraudatedMasterAndDoctorateThesisEduSystemResolver
    {
        private readonly IReadOnlyDictionary<string, string> _byCode = byCode ?? new Dictionary<string, string>();
        private readonly IReadOnlyDictionary<string, string> _byName = byName ?? new Dictionary<string, string>();

        public string Mode => "Dapper";

        public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
        {
            if (_byName.TryGetValue(educationSystemName, out var keyByName))
            {
                return new ResolvedEduSystem(keyByName, educationSystemCode ?? string.Empty, educationSystemName);
            }

            if (!string.IsNullOrWhiteSpace(educationSystemCode) && _byCode.TryGetValue(educationSystemCode, out var keyByCode))
            {
                return new ResolvedEduSystem(keyByCode, educationSystemCode, educationSystemName);
            }

            return new ResolvedEduSystem("SYSDET-DEFAULT", educationSystemCode ?? string.Empty, educationSystemName);
        }
    }

    private sealed class RecordingPersistence : ISirdGraudatedMasterAndDoctorateThesisPersistence
    {
        public SirdGraudatedMasterAndDoctorateThesisWritePlan? LastWritePlan { get; private set; }

        public SirdGraudatedMasterAndDoctorateThesisPersistenceResult Commit(
            SirdGraudatedMasterAndDoctorateThesisWritePlan writePlan,
            SirdGraudatedMasterAndDoctorateThesisImportRequest request)
        {
            LastWritePlan = writePlan;
            var preparedRowCount = writePlan.MasterRows.Count + writePlan.DetailRows.Count;
            return new SirdGraudatedMasterAndDoctorateThesisPersistenceResult(
                "json",
                writePlan.PrimaryTableName,
                writePlan.DetailTableName,
                preparedRowCount,
                preparedRowCount,
                request.OutputPath,
                false);
        }
    }
}
