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
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));
        var rules = Assert.Single(outcome.StageTraces, trace => trace.Stage == "ApplyBusinessRules");
        Assert.Equal((3, 3), (rules.InputCount, rules.OutputCount));
        var shape = Assert.Single(outcome.StageTraces, trace => trace.Stage == "ShapeTarget");
        Assert.Equal((3, 33), (shape.InputCount, shape.OutputCount));
        Assert.Equal(1, persistence.CommitCount);
        Assert.Equal(Enumerable.Range(0, 33), persistence.CapturedWritePlan.Rows.Select(static row => row.RptSeq));
        Assert.Equal(33, persistence.CapturedWritePlan.Rows.Select(static row => row.TemporaryForeignStudentKey).Distinct().Count());
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "PERCENTAGE" && row.Grade == "-" && row.IdentityStatus == "NormalTotal");
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "G" && row.Gender == "Male");
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.IdentityStatus == "ForeignTotal" && row.Gender == "Male" && row.Count == 4);
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.IdentityStatus == "ForeignTotal" && row.Gender == "Female" && row.Count == 6);
        Assert.Contains(persistence.CapturedWritePlan.Rows, row => row.DataType == "NATION" && row.Grade == "191" && row.Gender == "Female");
    }

    /// <summary>
    /// 測試目標：確認空資料會被 Seed Validate 擋下，無論是否明確指定 sheet 都不提交。
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("學3-5")]
    public void Header_only_sheet_fails_validation_without_commit(string? sheetName)
    {
        var path = TestWorkbookFactory.CreateWorkbook([GraduateHeaders], "學3-5", "empty.xlsx");
        var persistence = new RecordingPersistence();
        var outcome = CreateImporter(persistence).Import(CreateRequest(path, sheetName));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, static issue => issue.Code == "MissingDataRows");
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Equal(0, persistence.CommitCount);
    }

    /// <summary>
    /// 測試目標：確認多 sheet 中任何一張驗證或規則失敗，都不提交其他成功資料。
    /// </summary>
    [Theory]
    [InlineData(true, "MissingDataRows")]
    [InlineData(false, "TotalMismatch")]
    public void Invalid_sheet_prevents_commit_of_entire_workbook(bool empty, string issueCode)
    {
        var invalidRow = GraduateRow.ToArray();
        invalidRow[7] = "999";
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            ("學3-5", [GraduateHeaders, GraduateRow]),
            ("學3-7", empty ? [GradeHeaders] : [GradeHeaders, [.. invalidRow.Take(7), "191", .. invalidRow.Skip(7)]]),
        ], "invalid-multi.xlsx");
        var persistence = new RecordingPersistence();
        var outcome = CreateImporter(persistence).Import(CreateRequest(path));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == issueCode);
        Assert.Equal(empty ? 1 : 2, outcome.SourceRowCount);
        Assert.Equal(0, persistence.CommitCount);
        Assert.DoesNotContain(outcome.StageTraces, static trace => trace.Stage == "PrepareWrite");
    }

    /// <summary>
    /// 測試目標：確認指定 sheet 僅匯入該表，未指定則在沒有支援名稱時使用第一張表。
    /// </summary>
    [Theory]
    [InlineData("學3-5", "學3-5")]
    [InlineData("自訂表", null)]
    public void Sheet_selection_preserves_explicit_and_fallback_behavior(string validName, string? selectedName)
    {
        var path = TestWorkbookFactory.CreateWorkbook(
        [
            (validName, [GraduateHeaders, GraduateRow]),
            ("其他表", [["無效表頭"]]),
        ], "selection.xlsx");
        var persistence = new RecordingPersistence();
        var outcome = CreateImporter(persistence).Import(CreateRequest(path, selectedName));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(8, outcome.PreparedRowCount);
        Assert.Equal(1, persistence.CommitCount);
    }

    /// <summary>
    /// 測試目標：確認缺檔由 ReadSource 映射成失敗結果，不從公共入口逸出例外。
    /// </summary>
    [Fact]
    public void Missing_file_returns_read_failure_without_commit()
    {
        var persistence = new RecordingPersistence();
        var outcome = CreateImporter(persistence).Import(CreateRequest(Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.xlsx")));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, static issue => issue.Code == "FileNotFound");
        Assert.Empty(outcome.StageTraces);
        Assert.Equal(0, persistence.CommitCount);
    }

    /// <summary>
    /// 測試目標：確認提交例外由 Seed 映射成失敗，不宣告 Commit 或 ProjectResult 成功。
    /// </summary>
    [Fact]
    public void Commit_exception_returns_seed_failure()
    {
        var path = TestWorkbookFactory.CreateWorkbook([GraduateHeaders, GraduateRow], "學3-5", "commit-error.xlsx");
        var persistence = new RecordingPersistence { CommitException = new IOException("test commit failure") };
        var outcome = CreateImporter(persistence).Import(CreateRequest(path));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, static issue => issue.Code == "UnexpectedImportError");
        Assert.Equal(1, persistence.CommitCount);
        Assert.Equal("PrepareWrite", outcome.StageTraces.Last().Stage);
        Assert.Null(outcome.Persistence);
    }

    /// <summary>後段 profile 目標容量失敗時，整份來源不得產生 write plan 或 Commit。</summary>
    [Theory]
    [InlineData(true, "DepartmentId")]
    [InlineData(false, "Grade")]
    public void Late_Shape_capacity_failure_prevents_entire_plan(bool department, string field)
    {
        string[] late = [.. GraduateRow.Take(7), "191", .. GraduateRow.Skip(7)];
        late[department ? 2 : 7] = department ? new string('X', 13) : "1234";
        var path = TestWorkbookFactory.CreateWorkbook([
            ("學3-5", [GraduateHeaders, GraduateRow]),
            ("學3-7", [GradeHeaders, late]),
        ], "late-shape.xlsx");
        var persistence = new RecordingPersistence();
        var outcome = CreateImporter(persistence).Import(CreateRequest(path));
        Assert.False(outcome.Success);
        Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Contains(outcome.Issues, issue => issue.Code == "FieldTooLong" && issue.Field == field && issue.SourceRowNumber == 2);
        Assert.Null(outcome.Persistence);
        Assert.Null(persistence.CapturedWritePlan);
        Assert.Equal(0, persistence.CommitCount);
    }

    /// <summary>跨 sheet 結構錯誤優先於規則錯誤，Validate 失敗時不查任何對照。</summary>
    [Fact]
    public void Late_structural_empty_sheet_precedes_rules_and_lookup()
    {
        var early = GraduateRow.ToArray();
        early[0] = "invalid-year";
        var path = TestWorkbookFactory.CreateWorkbook([
            ("學3-5", [GraduateHeaders, early]),
            ("學3-7", [GradeHeaders]),
        ], "late-structural.xlsx");
        var university = new CountingUniversityResolver();
        var master = new CountingMasterResolver();
        var persistence = new RecordingPersistence();
        var outcome = new StatForeignStudentStatisticsImporter(new(), university, master, persistence).Import(CreateRequest(path));
        Assert.False(outcome.Success);
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.Contains(outcome.Issues, static issue => issue.Code == "MissingDataRows" && issue.Field == null && issue.SourceRowNumber == null);
        Assert.DoesNotContain(outcome.Issues, static issue => issue.Code == "InvalidYear");
        Assert.Equal(0, university.Calls);
        Assert.Equal(0, master.Calls);
        Assert.Null(outcome.Persistence);
        Assert.Null(persistence.CapturedWritePlan);
        Assert.Equal(0, persistence.CommitCount);
    }

    private sealed class CountingUniversityResolver : IUniversityKeyResolver
    {
        public string Mode => "Stub";
        public int Calls { get; private set; }
        public string Resolve(string universityId, int sourceRowNumber) { Calls++; return "UNI"; }
    }

    private sealed class CountingMasterResolver : IStatForeignStudentStatisticsRptMstKeyResolver
    {
        public int Calls { get; private set; }
        public string Resolve(string year, string semester, int sourceRowNumber) { Calls++; return "MST"; }
    }

    private static readonly string[] GraduateHeaders =
    [
        "學年度", "學校代碼", "科系代碼", "科系名稱", "日夜別", "等級別", "國別代碼",
        "合計", "合計男", "合計女", "外國學生", "外國學生男", "外國學生女",
        "僑生", "僑生男", "僑生女", "港澳生", "港澳生男", "港澳生女",
        "大陸地區來臺學位生", "大陸地區來臺學位生男", "大陸地區來臺學位生女",
    ];

    private static readonly string[] GradeHeaders = [.. GraduateHeaders.Take(7), "年級別", .. GraduateHeaders.Skip(7)];
    private static readonly string[] GraduateRow =
    ["114", "0001", "01111001", "教育學系", "D", "B", "392", "10", "4", "6", "4", "1", "3", "2", "1", "1", "1", "1", "0", "3", "1", "2"];

    private static StatForeignStudentStatisticsImportRequest CreateRequest(string path, string? sheetName = null)
        => new(path, sheetName, true, "json");

    private static StatForeignStudentStatisticsImporter CreateImporter(IStatForeignStudentStatisticsPersistence persistence)
        => new(new StatForeignStudentStatisticsWorksheetReader(), new StubUniversityResolver(), new StubReportMasterKeyResolver(), persistence);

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

        public int CommitCount { get; private set; }

        public Exception? CommitException { get; init; }

        public StatForeignStudentStatisticsPersistenceResult Commit(
            StatForeignStudentStatisticsWritePlan writePlan,
            StatForeignStudentStatisticsImportRequest request)
        {
            CommitCount++;
            if (CommitException is not null)
            {
                throw CommitException;
            }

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
