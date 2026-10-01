using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class StatStudentStatisticsImporterFunctionalTests
{
    /// <summary>
    /// 測試目標：raw `學2-1` grouped-header workbook 應走 shared importer，展開 Graduate/MinorGraduate/DoubleMajorGraduate 六列 detail rows。
    /// </summary>
    [Fact]
    public void Import_raw_graduate_grouped_header_block_expands_shared_stat_student_rows()
    {
        var path = TestWorkbookFactory.CreateWorkbook(
            "統計處學生類學2-1.xlsx",
            "學2-1",
        [
            ["大專校院畢業生"],
            ["單位：人"],
            ["學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "日間∕進修別", "等級別", "總畢業生", "", "", "畢業生取得輔系資格人數", "", "", "畢業生取得雙主修資格人數", "", "", "學校代號", "科系代號"],
            ["", "", "", "", "", "", "", "計", "男", "女", "計", "男", "女", "計", "男", "女", "", ""],
            ["114", "公立", "一般大學", "國立政治大學", "教育學系", "D", "B", "108", "48", "60", "12", "5", "7", "8", "3", "5", "0001", "01111001"],
        ]);

        var persistence = new RecordingPersistence();
        var outcome = StatStudentStatisticsImporter.CreateDefault(
                persistence,
                new ResolvedUniversityKeyResolver(new Dictionary<string, string> { ["0001"] = "UNI-0001" }),
                new ResolvedPeriodKeyResolver("PERIOD-114-2"))
            .Import(new StatStudentStatisticsImportRequest(
                path,
                "學2-1",
                true,
                "json",
                StatStudentStatisticsPersistenceTarget.Json,
                OutputPath: "out.json"));

        Assert.True(outcome.Success);
        Assert.Equal(1, outcome.SourceRowCount);
        Assert.Equal(6, outcome.PreparedRowCount);
        Assert.Equal(
            ["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"],
            outcome.StageTraces.Select(static trace => trace.Stage));

        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ApplyBusinessRules").OutputCount);
        Assert.Equal(1, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").InputCount);
        Assert.Equal(6, outcome.StageTraces.Single(t => t.Stage == "ShapeTarget").OutputCount);
        Assert.NotNull(persistence.LastWritePlan);
        Assert.Collection(
            persistence.LastWritePlan!.Rows,
            row =>
            {
                Assert.Equal("PERIOD-114-2", row.RptMstKey);
                Assert.Equal("UNI-0001", row.UniversityKey);
                Assert.Equal("Graduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(48, row.Count);
            },
            row =>
            {
                Assert.Equal("Graduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(60, row.Count);
            },
            row =>
            {
                Assert.Equal("MinorGraduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(5, row.Count);
            },
            row =>
            {
                Assert.Equal("MinorGraduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(7, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajorGraduate", row.Status);
                Assert.Equal("Male", row.Gender);
                Assert.Equal(3, row.Count);
            },
            row =>
            {
                Assert.Equal("DoubleMajorGraduate", row.Status);
                Assert.Equal("Female", row.Gender);
                Assert.Equal(5, row.Count);
            });
    }

    private sealed class ResolvedUniversityKeyResolver(IReadOnlyDictionary<string, string> keys) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";

        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class ResolvedPeriodKeyResolver(string key) : IStatStudentStatisticsPeriodKeyResolver
    {
        public string Resolve(string year, string semester, int sourceRowNumber) => key;
    }

    private sealed class RecordingPersistence : IStatStudentStatisticsPersistence
    {
        public StatStudentStatisticsWritePlan? LastWritePlan { get; private set; }

        public StatStudentStatisticsPersistenceResult Commit(
            StatStudentStatisticsWritePlan writePlan,
            StatStudentStatisticsImportRequest request)
        {
            LastWritePlan = writePlan;
            return new StatStudentStatisticsPersistenceResult(
                "json",
                writePlan.TableName,
                writePlan.Rows.Count,
                writePlan.Rows.Count,
                request.OutputPath,
                false);
        }
    }
}
