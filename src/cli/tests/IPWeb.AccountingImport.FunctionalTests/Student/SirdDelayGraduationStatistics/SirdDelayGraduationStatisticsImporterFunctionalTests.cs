using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdDelayGraduationStatisticsImporterFunctionalTests
{
    private static readonly string[] TvedbFlatHeaders =
    [
        "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
        "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
        "延長修業學期數", "小計",
        "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
        "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
        "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
    ];

    private static readonly string[] HedbNormalizedHeaders =
    [
        "學年度", "學期", "學校代碼", "學校名稱", "學院",
        "單位代碼", "單位名稱", "學制代碼", "學制名稱", "性別", "身份類別",
        "延長修業學期數", "小計",
        "因畢業學分未修滿因素", "因未通過畢業門檻(條件)因素", "因修讀雙主修因素",
        "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
        "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素", "單位類別",
    ];

    /// <summary>
    /// 測試目標：TVEDB flat-header workbook (學4) 可成功匯入，且單筆 source row 會展開為 10 筆 factor target rows。
    /// </summary>
    [Fact]
    public void Importer_reads_tvedb_flat_headers_and_expands_ten_factors()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類-delay.xlsx",
            "學4",
            [
                TvedbFlatHeaders,
                [
                    "114", "上", "0022", "國立臺灣科技大學", "人文社會學院",
                    string.Empty, "應用外語系", "二技(日)", "女", "非原住民族學生",
                    "1", "1",
                    "1", "0", "0", "0", "0", "0", "0", "0", "0", "0",
                ],
            ]);

        var persistence = new RecordingPersistence();
        var importer = SirdDelayGraduationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
            new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["二技(日)"] = "SYSDET-T2DAY" }),
            new ResolvedRptMstKeyResolver("RPTMST1141"));

        var outcome = importer.Import(new SirdDelayGraduationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學4",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdDelayGraduationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetDirectoryName(workbookPath)!, $"delay-graduation-out-{Guid.NewGuid():N}.json")));

        Assert.True(outcome.Success, string.Join(", ", outcome.Issues.Select(i => i.Code)));
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(10, outcome.PreparedRowCount);

        var writePlan = Assert.IsType<SirdDelayGraduationStatisticsWritePlan>(persistence.LastWritePlan);
        Assert.Equal(10, writePlan.Rows.Count);

        var firstRow = writePlan.Rows[0];
        Assert.Equal("RPTMST1141", firstRow.ReportMasterKey);
        Assert.Equal("TVEDB", firstRow.DataSource);
        Assert.Equal("UNI-0022", firstRow.UniversityKey);
        Assert.Equal("人文社會學院", firstRow.CollegeName);
        Assert.Equal("N/A", firstRow.IscedId);
        Assert.Equal("N/A", firstRow.DepartmentId);
        Assert.Equal("應用外語系", firstRow.DepartmentName);
        Assert.Equal("SYSDET-T2DAY", firstRow.SystemId);
        Assert.Equal("Female", firstRow.Gender);
        Assert.Equal("N", firstRow.Status);
        Assert.Equal(1, firstRow.DelayTime);
        Assert.Equal("Y", firstRow.HaveData);
        Assert.Equal("N", firstRow.Active);
        Assert.Equal("Robot", firstRow.TransactionUserKey);

        // 10 factors in order: 1,2,3,4,5,6,7,8,9,10
        var factors = writePlan.Rows.Select(r => r.Factor).ToArray();
        Assert.Equal(["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"], factors);

        // Only factor 1 (NotEnough) has count=1; the rest are 0
        Assert.Equal(1, writePlan.Rows[0].Count);
        Assert.All(writePlan.Rows.Skip(1), row => Assert.Equal(0, row.Count));
    }

    /// <summary>
    /// 測試目標：HEDB normalized workbook (含 學制代碼 + 單位類別) 可成功匯入；`因未通過畢業門檻(條件)因素` 欄位被正確識別。
    /// </summary>
    [Fact]
    public void Importer_reads_hedb_normalized_headers_and_recognizes_tiaojian_alias()
    {
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "高教-學生類-delay-normalized.xlsx",
            "學26",
            [
                HedbNormalizedHeaders,
                [
                    "113", "下", "0001", "國立臺灣大學", "理學院",
                    "02322008", "數學系", "B1", "學士班", "男", "Y",
                    "2", "3",
                    "0", "1", "0", "0", "0", "0", "0", "0", "2", "0", "一般",
                ],
            ]);

        var persistence = new RecordingPersistence();
        var importer = SirdDelayGraduationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
            new ResolvedEduSystemResolver(
                byCode: new Dictionary<string, string> { ["B1"] = "SYSDET-B1" }),
            new ResolvedRptMstKeyResolver("RPTMST1132"));

        var outcome = importer.Import(new SirdDelayGraduationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學26",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdDelayGraduationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetDirectoryName(workbookPath)!, $"delay-graduation-hedb-{Guid.NewGuid():N}.json")));

        Assert.True(outcome.Success, string.Join(", ", outcome.Issues.Select(i => i.Code)));
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(10, outcome.PreparedRowCount);

        var writePlan = Assert.IsType<SirdDelayGraduationStatisticsWritePlan>(persistence.LastWritePlan);
        var firstRow = writePlan.Rows[0];
        Assert.Equal("RPTMST1132", firstRow.ReportMasterKey);
        Assert.Equal("HEDB", firstRow.DataSource);
        Assert.Equal("UNI-0001", firstRow.UniversityKey);
        Assert.Equal("理學院", firstRow.CollegeName);
        Assert.Equal("02322008", firstRow.DepartmentId);
        Assert.Equal("數學系", firstRow.DepartmentName);
        Assert.Equal("SYSDET-B1", firstRow.SystemId);
        Assert.Equal("Male", firstRow.Gender);
        Assert.Equal("Y", firstRow.Status);
        Assert.Equal(2, firstRow.DelayTime);
        Assert.Equal(1, writePlan.Rows.Count(r => r.Factor == "1" && r.Count == 0));
        Assert.Equal(1, writePlan.Rows.Count(r => r.Factor == "2" && r.Count == 1));
        Assert.Equal(1, writePlan.Rows.Count(r => r.Factor == "10" && r.Count == 2));
    }

    /// <summary>
    /// 測試目標：缺少必要 header `延長修業學期數` 時應回傳結構化失敗，而不是產生 partial write plan。
    /// </summary>
    [Fact]
    public void Importer_returns_missing_header_failure_when_delay_time_column_absent()
    {
        string[] headersWithoutDelayTime =
        [
            "學年度", "學期", "學校統計處代碼", "學校名稱", "學院",
            "單位代碼(統計處代碼)", "單位名稱", "學制班別", "性別", "身份類別",
            "小計",
            "因畢業學分未修滿因素", "因未通過畢業門檻(修件)因素", "因修讀雙主修因素",
            "因修讀輔系因素", "因修讀跨校學位因素", "因出國學習因素",
            "因修讀教育學程(學分學程)因素", "因病因素", "因個人因素", "其他因素",
        ];
        var workbookPath = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類-delay-nodel.xlsx",
            "學4",
            [
                headersWithoutDelayTime,
                [
                    "114", "上", "0022", "國立臺灣科技大學", "人文社會學院",
                    string.Empty, "應用外語系", "二技(日)", "女", "非原住民族學生",
                    "1", "1", "0", "0", "0", "0", "0", "0", "0", "0", "0",
                ],
            ]);

        var persistence = new RecordingPersistence();
        var importer = SirdDelayGraduationStatisticsImporter.CreateDefault(
            persistence,
            new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
            new ResolvedEduSystemResolver(byName: new Dictionary<string, string> { ["二技(日)"] = "SYSDET-T2DAY" }),
            new ResolvedRptMstKeyResolver("RPTMST1141"));

        var outcome = importer.Import(new SirdDelayGraduationStatisticsImportRequest(
            FilePath: workbookPath,
            SheetName: "學4",
            DryRun: true,
            OutputFormat: "json",
            Target: SirdDelayGraduationStatisticsPersistenceTarget.Json,
            OutputPath: Path.Combine(Path.GetDirectoryName(workbookPath)!, $"delay-graduation-out-{Guid.NewGuid():N}.json")));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, static issue => issue.Code == "MissingRequiredHeader" && issue.Field == "DelayTime");
        Assert.Null(persistence.LastWritePlan);
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedEduSystemResolver(
        IReadOnlyDictionary<string, string>? byCode = null,
        IReadOnlyDictionary<string, string>? byName = null) : ISirdDelayGraduationStatisticsEduSystemResolver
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

    private sealed class ResolvedRptMstKeyResolver(string key) : ISirdDelayGraduationStatisticsRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : ISirdDelayGraduationStatisticsPersistence
    {
        public SirdDelayGraduationStatisticsWritePlan? LastWritePlan { get; private set; }

        public SirdDelayGraduationStatisticsPersistenceResult Commit(
            SirdDelayGraduationStatisticsWritePlan writePlan,
            SirdDelayGraduationStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdDelayGraduationStatisticsPersistenceResult(
                Provider: "json",
                TableName: writePlan.TableName,
                PreparedRowCount: writePlan.Rows.Count,
                CommittedRowCount: writePlan.Rows.Count,
                ArtifactPath: request.OutputPath,
                HasDatabaseSideEffects: false);
        }
    }
}
