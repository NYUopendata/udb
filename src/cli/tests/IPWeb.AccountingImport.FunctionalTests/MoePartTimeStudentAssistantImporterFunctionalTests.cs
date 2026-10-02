using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class MoePartTimeStudentAssistantImporterFunctionalTests
{
    [Fact]
    public void Import_flat_headers_expands_each_source_row_into_award_and_labor_write_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教司-學17.兼任助理.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "獎助生人數", "勞僱型學生兼任助理人數"],
                ["113", "0001", "15", "27"],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantPersistence();
        var outcome = MoePartTimeStudentAssistantImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }))
            .Import(new MoePartTimeStudentAssistantImportRequest(path, "工作表1", true, "json", MoePartTimeStudentAssistantPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ApplyBusinessRules")).OutputCount);
        Assert.Equal(outcome.SourceRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).InputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "ShapeTarget")).OutputCount);
        Assert.Equal(outcome.PreparedRowCount, Assert.Single(outcome.StageTraces.Where(trace => trace.Stage == "PrepareWrite")).InputCount);

        var writePlan = persistence.LastWritePlan!;
        Assert.Equal("MOE_PART_TIME_STUDENT_ASSISTANT", writePlan.TableName);
        Assert.Equal(
            [
                (0, "AWARD", 15, "HEDB", "UNI-0001"),
                (1, "LABOR", 27, "HEDB", "UNI-0001"),
            ],
            writePlan.Rows.Select(static row => (row.RptSeq, row.AssistantType, row.Count, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Fact]
    public void Import_raw_title_header_block_reads_legacy_shape_and_infers_tvedb_from_full_path()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "(1階)學17、學18、學19.兼任助理(技職沛妤)-回填.xlsx",
            "學17",
            [
                ["學17.獎助生及勞僱型學生兼任助理人數-以「校」統計"],
                ["學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "獎助生人數(含研究獎助生、附服務負擔助學生)", "勞僱型學生兼任助理人數(含研究助理、教學助理、工讀生)"],
                ["113", "公立", "技專校院", "0022", "國立臺灣科技大學", "9", "12"],
                [],
                ["統計說明", "footer"],
            ]);

        var persistence = new RecordingMoePartTimeStudentAssistantPersistence();
        var outcome = MoePartTimeStudentAssistantImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0022"] = "UNI-0022" }))
            .Import(new MoePartTimeStudentAssistantImportRequest(path, "學17", true, "json", MoePartTimeStudentAssistantPersistenceTarget.Json));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(2, outcome.PreparedRowCount);
        Assert.Equal(
            [
                ("AWARD", 9, "TVEDB", "UNI-0022"),
                ("LABOR", 12, "TVEDB", "UNI-0022"),
            ],
            persistence.LastWritePlan!.Rows.Select(static row => (row.AssistantType, row.Count, row.DataSource, row.UniversityKey)).ToArray());
    }

    [Fact]
    public void Import_missing_required_header_halts_before_prepare_write()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "高教司-學17-missing-header.xlsx",
            "工作表1",
            [
                ["學年度", "學校代碼", "獎助生人數"],
                ["113", "0001", "15"],
            ]);

        var outcome = MoePartTimeStudentAssistantImporter.CreateDefault(
                new RecordingMoePartTimeStudentAssistantPersistence(),
                new ResolvedUniversityKeyResolver(new Dictionary<string, string>()))
            .Import(new MoePartTimeStudentAssistantImportRequest(path, "工作表1", true, "json", MoePartTimeStudentAssistantPersistenceTarget.Json));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "MissingRequiredHeader" && issue.Field == MoePartTimeStudentAssistantField.LaborCount.ToString());
        Assert.Equal(["ReadSource"], outcome.StageTraces.Select(static trace => trace.Stage));
        Assert.DoesNotContain(outcome.StageTraces, trace => trace.Stage == "PrepareWrite");
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingMoePartTimeStudentAssistantPersistence : IMoePartTimeStudentAssistantPersistence
    {
        public MoePartTimeStudentAssistantWritePlan? LastWritePlan { get; private set; }

        public MoePartTimeStudentAssistantPersistenceResult Commit(
            MoePartTimeStudentAssistantWritePlan writePlan,
            MoePartTimeStudentAssistantImportRequest request)
        {
            LastWritePlan = writePlan;
            return new MoePartTimeStudentAssistantPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
