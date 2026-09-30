using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdStudySituationStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：TVEDB flat-header workbook 可成功匯入，且單筆 source row 會展開為 4 筆 target rows。
    /// </summary>
    [Fact]
    public void Importer_reads_tvedb_flat_headers_and_expands_four_study_kinds()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學6、7、8",
            [
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "校際選課人次", "輔系人次", "雙主修人次", "學分學程人次"],
                ["113", "上", "0022", "國立臺灣科技大學", "", "應用外語系", "四技(日)", "男", "1", "2", "3", ""],
            ]);
        var persistence = new RecordingPersistence();
        var importer = SirdStudySituationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
            new ResolvedEduSystemResolver(
                byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
            new ResolvedRptMstKeyResolver("RPTMST1131"));

        var outcome = importer.Import(new SirdStudySituationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學6、7、8",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetTempPath(), $"study-situation-{Guid.NewGuid():N}.json")));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);

        var writePlan = Assert.IsType<SirdStudySituationStatisticsWritePlan>(persistence.LastWritePlan);
        Assert.Collection(
            writePlan.Rows,
            row =>
            {
                Assert.Equal("RPTMST1131", row.ReportMasterKey);
                Assert.Equal("TVEDB", row.DataSource);
                Assert.Equal("UNI-0022", row.UniversityKey);
                Assert.Equal("N/A", row.IscedId);
                Assert.Equal("N/A", row.DepartmentId);
                Assert.Equal("-", row.ExternalDepartmentId);
                Assert.Equal("SYSDET-T4DAY", row.SystemId);
                Assert.Equal("Interscholastic", row.StudyKind);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(1, row.Count);
            },
            row =>
            {
                Assert.Equal("Minor", row.StudyKind);
                Assert.Equal(2, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajor", row.StudyKind);
                Assert.Equal(3, row.Count);
            },
            row =>
            {
                Assert.Equal("Coures", row.StudyKind);
                Assert.Equal(0, row.Count);
                Assert.Equal(1, row.StudySituationSerialKey);
            });
    }

    /// <summary>
    /// 測試目標：TVEDB normalized workbook 會把 synthetic optional 欄位移到尾端，匯入器仍應正確對齊 `學制名稱` / `性別` / count 欄位。
    /// </summary>
    [Fact]
    public void Importer_reads_tvedb_normalized_headers_with_optional_columns_at_tail()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類-normalized.xlsx",
            "學6、7、8",
            [
                ["學年度", "學期", "學校代碼", "學校名稱", "單位代碼", "單位名稱", "學制名稱", "性別", "校際選課人次", "輔系人次", "雙主修人次", "學分學程人次", "學制代碼", "單位類別"],
                ["113", "上", "0022", "國立臺灣科技大學", "", "應用外語系", "四技(日)", "男", "1", "2", "3", "4"],
            ]);
        var persistence = new RecordingPersistence();
        var importer = SirdStudySituationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
            new ResolvedEduSystemResolver(
                byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
            new ResolvedRptMstKeyResolver("RPTMST1131"));

        var outcome = importer.Import(new SirdStudySituationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學6、7、8",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetTempPath(), $"study-situation-normalized-{Guid.NewGuid():N}.json")));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);

        var writePlan = Assert.IsType<SirdStudySituationStatisticsWritePlan>(persistence.LastWritePlan);
        Assert.All(writePlan.Rows, row =>
        {
            Assert.Equal("SYSDET-T4DAY", row.SystemId);
            Assert.Equal("Male", row.Gender);
            Assert.Equal("N/A", row.DepartmentId);
        });
        Assert.Equal(1, writePlan.Rows[0].Count);
        Assert.Equal(2, writePlan.Rows[1].Count);
        Assert.Equal(3, writePlan.Rows[2].Count);
        Assert.Equal(4, writePlan.Rows[3].Count);
    }

    /// <summary>
    /// 測試目標：HEDB raw workbook 可掃描 title rows 後找到 header row，並優先使用 `學制代碼` 做 resolver。
    /// </summary>
    [Fact]
    public void Importer_reads_hedb_title_rows_and_resolves_system_by_code()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "114【校庫】學生類.xlsx",
            "學9(上下)",
            [
                ["本表含研究學院相關資料，已增加單位類別欄位提供區分"],
                ["學6、7 、8.校際選課、輔系、雙主修、學分學程人次"],
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "單位代碼(統計處)", "單位名稱", "學制代碼", "學制班別", "性別", "校際選課人次", "輔系人次", "雙主修人次", "學分學程人次\n(含教育學程及一般學程)", "單位類別"],
                ["113", "2", "0001", "國立政治大學", "02322008", "中國文學系", "RB1", "學士班", "Female", "4", "5", "6", "7", "一般系所"],
            ]);
        var persistence = new RecordingPersistence();
        var importer = SirdStudySituationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
            new ResolvedEduSystemResolver(
                byCode: new Dictionary<string, string> { ["RB1"] = "SYSDET-RB1" }),
            new ResolvedRptMstKeyResolver("RPTMST1132"));

        var outcome = importer.Import(new SirdStudySituationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學9(上下)",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetTempPath(), $"study-situation-{Guid.NewGuid():N}.json")));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);

        var writePlan = Assert.IsType<SirdStudySituationStatisticsWritePlan>(persistence.LastWritePlan);
        Assert.Equal("RPTMST1132", writePlan.Rows[0].ReportMasterKey);
        Assert.Equal("HEDB", writePlan.Rows[0].DataSource);
        Assert.Equal("UNI-0001", writePlan.Rows[0].UniversityKey);
        Assert.Equal("02322008", writePlan.Rows[0].IscedId);
        Assert.Equal("SYSDET-RB1", writePlan.Rows[0].SystemId);
        Assert.Equal("Female", writePlan.Rows[0].Gender);
        Assert.Equal(4, writePlan.Rows[0].Count);
        Assert.Equal("Coures", writePlan.Rows[3].StudyKind);
        Assert.Equal(7, writePlan.Rows[3].Count);
    }

    /// <summary>
    /// 測試目標：缺少必要 header 時應回傳結構化失敗結果，而不是產生 partial write plan。
    /// </summary>
    [Fact]
    public void Importer_returns_missing_header_failure_when_gender_column_absent()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學6、7、8",
            [
                ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "單位代碼(統計處代碼)", "單位名稱", "學制班別", "校際選課人次", "輔系人次", "雙主修人次", "學分學程人次"],
                ["113", "上", "0022", "國立臺灣科技大學", "02311003", "應用外語系", "四技(日)", "1", "2", "3", "4"],
            ]);
        var persistence = new RecordingPersistence();
        var importer = SirdStudySituationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
            new ResolvedEduSystemResolver(
                byName: new Dictionary<string, string> { ["四技(日)"] = "SYSDET-T4DAY" }),
            new ResolvedRptMstKeyResolver("RPTMST1131"));

        var outcome = importer.Import(new SirdStudySituationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學6、7、8",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdStudySituationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetTempPath(), $"study-situation-{Guid.NewGuid():N}.json")));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, static issue => issue.Code == "MissingRequiredHeader" && issue.Field == "Gender");
        Assert.Null(persistence.LastWritePlan);
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedEduSystemResolver(
        IReadOnlyDictionary<string, string>? byCode = null,
        IReadOnlyDictionary<string, string>? byName = null) : ISirdStudySituationStatisticsEduSystemResolver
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

    private sealed class ResolvedRptMstKeyResolver(string key) : ISirdStudySituationStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : ISirdStudySituationStatisticsPersistence
    {
        public SirdStudySituationStatisticsWritePlan? LastWritePlan { get; private set; }

        public SirdStudySituationStatisticsPersistenceResult Commit(
            SirdStudySituationStatisticsWritePlan writePlan,
            SirdStudySituationStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdStudySituationStatisticsPersistenceResult(
                Provider: "json",
                TableName: writePlan.TableName,
                PreparedRowCount: writePlan.Rows.Count,
                CommittedRowCount: writePlan.Rows.Count,
                ArtifactPath: request.OutputPath,
                HasDatabaseSideEffects: false);
        }
    }
}
