using IPWeb.AccountingImport.Cli.Evaluation;
using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class InstitutionalEvaluationImporterFunctionalTests
{
    [Fact]
    public void Import_fixed_114_dataset_creates_legacy_equivalent_write_plan()
    {
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" },
        };
        var keys = new Dictionary<string, string>();
        for (var index = 1; index <= 10; index++)
        {
            var universityId = index.ToString("0000");
            var name = $"測試大學{index}";
            keys[universityId] = $"UT-{universityId}";
            rows.Add(new[] { "3", "112", "114", universityId, name, "評鑑認可結果", index == 10 ? "通過-效期三年" : "通過-效期六年" });
            rows.Add(new[] { "3", "112", "114", universityId, name, "備註", "-" });
        }

        var path = TestWorkbookFactory.CreateWorkbook("高教_114校務評鑑_ImportExcel.xlsx", "校務評鑑", rows);
        var persistence = new RecordingPersistence();
        var outcome = InstitutionalEvaluationImporter.CreateDefault(persistence, new Resolver(keys)).Import(
            new InstitutionalEvaluationImportRequest(path, "校務評鑑", true, "json"));

        Assert.True(outcome.Success);
        Assert.Equal(20, outcome.PreparedRowCount);
        Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], outcome.StageTraces.Select(trace => trace.Stage));
        var first = Assert.Single(persistence.WritePlan!.Rows.Take(1));
        Assert.Equal("SIRD_INSTITUTIONAL_EVALUATION", persistence.WritePlan.TableName);
        Assert.Equal("HEDB", first.DataSource);
        Assert.Equal("UT-0001", first.UniversityKey);
        Assert.Equal("測試大學1", first.Name);
        Assert.Equal("Y", first.HaveData);
        Assert.Equal("N", first.Active);
        Assert.Equal("Robot", first.TransactionUserKey);
    }

    [Fact]
    public void Import_requires_the_complete_ten_university_pair_set()
    {
        var path = TestWorkbookFactory.CreateWorkbook("高教_incomplete_ImportExcel.xlsx", "校務評鑑",
        [
            new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" },
            new[] { "3", "112", "114", "1", "測試大學", "評鑑認可結果", "通過-效期六年" },
            new[] { "3", "112", "114", "1", "測試大學", "備註", "" },
        ]);

        var outcome = InstitutionalEvaluationImporter.CreateDefault(new RecordingPersistence(), new Resolver(new Dictionary<string, string> { ["0001"] = "UT-0001" })).Import(
            new InstitutionalEvaluationImportRequest(path, "校務評鑑", true, "json"));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "UnexpectedRowCount");
        Assert.Contains(outcome.Issues, issue => issue.Code == "UnexpectedUniversityCount");
        Assert.Null(outcome.Persistence);
    }

    [Fact]
    public void Command_rejects_removed_university_lookup_option()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = InstitutionalEvaluationCommand.Run(
            ["institutional-evaluation", "import", "--file", "ignored.xlsx", "--university-lookup", "legacy"],
            output,
            error);

        Assert.Equal(64, exitCode);
        Assert.Contains("Unsupported option: --university-lookup.", error.ToString(), StringComparison.Ordinal);
    }

    private sealed class Resolver(IReadOnlyDictionary<string, string> keys) : IInstitutionalEvaluationUniversityKeyResolver
    {
        public string Resolve(string universityId, int sourceRowNumber) => keys.GetValueOrDefault(universityId, string.Empty);
    }

    private sealed class RecordingPersistence : IInstitutionalEvaluationPersistence
    {
        public InstitutionalEvaluationWritePlan? WritePlan { get; private set; }

        public InstitutionalEvaluationPersistenceResult Commit(InstitutionalEvaluationWritePlan writePlan, InstitutionalEvaluationImportRequest request)
        {
            WritePlan = writePlan;
            return new InstitutionalEvaluationPersistenceResult("json", writePlan.TableName, writePlan.Rows.Count, writePlan.Rows.Count, request.OutputPath, false);
        }
    }
}
