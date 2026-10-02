using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class SirdParticipationStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：flat-header TVEDB 匯入會走學制名稱 lookup 並展開四筆 participation rows。
    /// </summary>
    [Fact]
    public void Import_flat_headers_uses_name_lookup_and_expands_four_detail_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "技專-學生類.xlsx",
            "學15",
            [
                ["學年度", "學校代碼(統計處)", "學校名稱", "學制班別", "學生在學情況", "參與競賽獲獎人次", "學生論文出版及展演活動-篇數(場數)", "學生論文出版及展演活動-人次", "在學學生出席國際會議人次"],
                ["113", "0022", "國立臺灣科技大學", "四技(日)", "在學學生", "71", "2", "3", "4"],
                ["113", "0022", "國立臺灣科技大學", "博士班", "當學年度畢業生", "21", "46", "32", "34"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingSirdParticipationStatisticsPersistence();
        var outcome = SirdParticipationStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }),
                new ResolvedEduSystemResolver(
                    byName: new Dictionary<string, string>
                    {
                        ["四技(日)"] = "SYSDET-TV010",
                        ["博士班"] = "SYSDET-TV009",
                    }),
                new ResolvedRptMstResolver())
            .Import(new SirdParticipationStatisticsImportRequest(path, "學15", true, "json", SirdParticipationStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(8, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        var rulesTrace=Assert.Single(outcome.StageTraces, t=>t.Stage=="ApplyBusinessRules");
        var shapeTrace=Assert.Single(outcome.StageTraces, t=>t.Stage=="ShapeTarget");
        Assert.Equal((2,2),(rulesTrace.InputCount,rulesTrace.OutputCount));
        Assert.Equal((2,8),(shapeTrace.InputCount,shapeTrace.OutputCount));
        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("SIRD_PARTICIPATION_STATISTICS", writePlan.TableName);
        Assert.Equal(8, writePlan.Rows.Count);
        Assert.Equal("RPTMST1132", writePlan.Rows[0].ReportMasterKey);
        Assert.Equal("TVEDB", writePlan.Rows[0].DataSource);
        Assert.Equal("UNI-0022", writePlan.Rows[0].UniversityKey);
        Assert.Equal("SYSDET-TV010", writePlan.Rows[0].SystemId);
        Assert.Equal("INSTUDY", writePlan.Rows[0].InSchool);
        Assert.Equal("Competition", writePlan.Rows[0].Item);
        Assert.Equal(71, writePlan.Rows[0].Count);
        Assert.Equal("SYSDET-TV009", writePlan.Rows[4].SystemId);
        Assert.Equal("GRADUATE", writePlan.Rows[4].InSchool);
        Assert.Equal("Competition", writePlan.Rows[4].Item);
        Assert.Equal(21, writePlan.Rows[4].Count);
        Assert.Equal("InternationalConference", writePlan.Rows[7].Item);
        Assert.Equal(34, writePlan.Rows[7].Count);
    }

    /// <summary>
    /// 測試目標：raw HEDB grouped-header workbook 可在 reader 內攤平，並優先用學制代碼做 lookup。
    /// </summary>
    [Fact]
    public void Import_raw_grouped_header_block_reads_hedb_sheet_and_uses_code_lookup()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教-114【校庫】學生類.xlsx",
            "學19",
            [
                ["學15.在學學生參與競賽、論文出版等成效-以「校、學制」統計(10月)\n因避免資料遺漏，本表蒐集全部學生在學情況資料，但網站只呈現【在學學生】"],
                ["學年度", "學校代碼(統計處)", "學校名稱", "學制代碼", "學制班別", "學生在學情況", "參與競賽獲獎人次", "學生論文出版及展演活動", "", "在學學生出席國際會議人次"],
                ["", "", "", "", "", "", "", "篇數\n(場數)", "人次"],
                ["113", "0001", "國立政治大學", "RD1", "博士班", "INSTUDY", "6", "80", "42", "0"],
                [],
                ["註", "footer"],
            ]);

        var persistence = new RecordingSirdParticipationStatisticsPersistence();
        var outcome = SirdParticipationStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedEduSystemResolver(
                    byCode: new Dictionary<string, string> { ["RD1"] = "SYSDET-RD1" },
                    byName: new Dictionary<string, string> { ["博士班"] = "SYSDET-RD1" }),
                new ResolvedRptMstResolver())
            .Import(new SirdParticipationStatisticsImportRequest(path, "學19", true, "json", SirdParticipationStatisticsPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(4, outcome.PreparedRowCount);
        Assert.Equal(
        [
            ("HEDB", "UNI-0001", "SYSDET-RD1", "INSTUDY", "Competition", "-", "-", 6),
            ("HEDB", "UNI-0001", "SYSDET-RD1", "INSTUDY", "Thesis", "-", "ARTICLES", 80),
            ("HEDB", "UNI-0001", "SYSDET-RD1", "INSTUDY", "Thesis", "-", "PUBLISHING", 42),
            ("HEDB", "UNI-0001", "SYSDET-RD1", "INSTUDY", "InternationalConference", "-", "-", 0),
        ],
        persistence.LastWritePlan!.Rows.Select(static row => (
            row.DataSource,
            row.UniversityKey,
            row.SystemId,
            row.InSchool,
            row.Item,
            row.Area,
            row.Articles,
            row.Count)).ToArray());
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
                ["學年度", "學校代碼", "學校名稱", "學制名稱", "學生在學情況", "", "學生論文出版及展演活動-篇數(場數)", "學生論文出版及展演活動-人次", "在學學生出席國際會議人次"],
                ["113", "0001", "國立政治大學", "博士班", "INSTUDY", "6", "80", "42", "0"],
            ]);

        var outcome = SirdParticipationStatisticsImporter.CreateDefault(
                new RecordingSirdParticipationStatisticsPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()),
                new ResolvedEduSystemResolver(),
                new ResolvedRptMstResolver())
            .Import(new SirdParticipationStatisticsImportRequest(path, "工作表1", true, "json", SirdParticipationStatisticsPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == SirdParticipationStatisticsField.CompetitionCount.ToString());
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
        IReadOnlyDictionary<string, string>? byName = null) : ISirdParticipationEduSystemResolver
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

    private sealed class ResolvedRptMstResolver : ISirdParticipationRptMstKeyResolver
    {
        public string Mode => "Dapper";

        public string Resolve(int year, int semester, int sourceRowNumber) => $"RPTMST{year}{semester}";
    }

    private sealed class RecordingSirdParticipationStatisticsPersistence : ISirdParticipationStatisticsPersistence
    {
        public SirdParticipationStatisticsWritePlan? LastWritePlan { get; private set; }

        public SirdParticipationStatisticsPersistenceResult Commit(
            SirdParticipationStatisticsWritePlan writePlan,
            SirdParticipationStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new SirdParticipationStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
