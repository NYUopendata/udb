using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatForeignStudentStatisticsImporterIntegrationTests
{
    /// <summary>
    /// 測試目標：確認 importer 在未指定 sheet 時，會自動聚合 normalized workbook 內三張 foreign 統計表並一次產出單一 write plan。
    /// </summary>
    [Fact]
    public void Import_without_sheet_aggregates_supported_foreign_sheets()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ("學3-1~4", (IReadOnlyList<IReadOnlyList<string>>)
            [
                [
                    "學年度", "設立別", "學校類別", "學校名稱", "科系名稱", "日夜別", "等級別",
                    "合計", "合計男", "合計女", "日間學制境外學位生比例", "學校代碼", "科系代碼", "在學總學生",
                    "外籍生", "外籍生男", "外籍生女", "僑生", "僑生男", "僑生女",
                    "港澳生", "港澳生男", "港澳生女",
                    "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女",
                    "備註",
                ],
                [
                    "114", "公立", "一般", "國立政治大學", "教育學系", "D", "B",
                    "20", "8", "12", "10.50", "0001", "01111001", "200",
                    "10", "4", "6", "5", "2", "3",
                    "3", "1", "2",
                    "2", "1", "1",
                    "",
                ],
            ]),
            ("學3-5", (IReadOnlyList<IReadOnlyList<string>>)
            [
                ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "國別代碼", "合計", "合計男", "合計女", "外國學生", "外國學生男", "外國學生女", "僑生", "僑生男", "僑生女", "港澳生", "港澳生男", "港澳生女", "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女"],
                ["114", "0001", "01111001", "教育學系", "D", "B", "392", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"],
            ]),
            ("學3-7", (IReadOnlyList<IReadOnlyList<string>>)
            [
                ["學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "國別代碼", "年級別", "合計", "合計男", "合計女", "外國學生", "外國學生男", "外國學生女", "僑生", "僑生男", "僑生女", "港澳生", "港澳生男", "港澳生女", "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女"],
                ["114", "0001", "01111001", "教育學系", "D", "B", "392", "191", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"],
            ]),
        ], "統計處學生類外籍生.multi-sheet.xlsx");

        var persistence = new RecordingPersistence();
        var importer = new StatForeignStudentStatisticsImporter(
            new StatForeignStudentStatisticsWorksheetReader(),
            new StubUniversityResolver(),
            new StubReportMasterKeyResolver(),
            persistence);

        var outcome = importer.Import(new StatForeignStudentStatisticsImportRequest(
            FilePath: path,
            SheetName: null,
            DryRun: true,
            OutputFormat: "json",
            Target: StatForeignStudentStatisticsPersistenceTarget.Json,
            OutputPath: "out.json"));

        Assert.True(
            outcome.Success,
            string.Join("; ", outcome.Issues.Select(issue => $"{issue.Code}:{issue.Field}@{issue.SourceRowNumber}:{issue.Message}")));
        Assert.Equal(3, outcome.SourceRowCount);
        Assert.Equal(33, outcome.PreparedRowCount);
        Assert.Equal("STAT_FOREIGN_STUDENT_STATISTICS", outcome.TableName);
        Assert.NotNull(persistence.CapturedWritePlan);
        Assert.Equal(33, persistence.CapturedWritePlan!.Rows.Count);
        Assert.Contains(outcome.StageTraces, trace => trace.Stage == "ReadSource[學3-1~4]");
        Assert.Contains(outcome.StageTraces, trace => trace.Stage == "ReadSource[學3-5]");
        Assert.Contains(outcome.StageTraces, trace => trace.Stage == "ReadSource[學3-7]");
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "PERCENTAGE" && row.Grade == "-" && row.IdentityStatus == "NormalTotal");
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "G" && row.Gender == "Male");
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.IdentityStatus == "ForeignTotal" && row.Gender == "Male" && row.Count == 4);
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.IdentityStatus == "ForeignTotal" && row.Gender == "Female" && row.Count == 6);
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.Gender == "Female");
    }

    private sealed class StubUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Stub";

        public string Resolve(string universityId, int sourceRowNumber)
            => $"UNI-{universityId}";
    }

    private sealed class StubReportMasterKeyResolver : IStatForeignStudentStatisticsRptMstKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber)
            => $"RPTMST-{year}-{semester}";
    }

    private sealed class RecordingPersistence : IStatForeignStudentStatisticsPersistence
    {
        public StatForeignStudentStatisticsWritePlan? CapturedWritePlan { get; private set; }

        public StatForeignStudentStatisticsPersistenceResult Commit(
            StatForeignStudentStatisticsWritePlan writePlan,
            StatForeignStudentStatisticsImportRequest request)
        {
            CapturedWritePlan = writePlan;
            return new StatForeignStudentStatisticsPersistenceResult(
                Provider: "test",
                TableName: writePlan.TableName,
                PreparedRowCount: writePlan.Rows.Count,
                CommittedRowCount: writePlan.Rows.Count,
                ArtifactPath: request.OutputPath,
                HasDatabaseSideEffects: false);
        }
    }
}
