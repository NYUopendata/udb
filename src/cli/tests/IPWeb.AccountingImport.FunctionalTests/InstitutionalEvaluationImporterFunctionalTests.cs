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
    public void Import_tvedb_cycle2_1150626_profile_creates_exact_changed_key_write_plan()
    {
        var rows = CreateTvedbCycle2Rows();
        var keys = Enumerable.Range(1, 20)
            .ToDictionary(index => index.ToString("0000"), index => $"TV-{index:0000}");
        var path = TestWorkbookFactory.CreateWorkbook("技專-校務評鑑二週期結果-1150626_ImportExcel.xlsx", "校務評鑑", rows);
        var persistence = new RecordingPersistence();

        var outcome = InstitutionalEvaluationImporter.CreateDefault(persistence, new Resolver(keys)).Import(
            new InstitutionalEvaluationImportRequest(
                path,
                "校務評鑑",
                true,
                "json",
                Profile: InstitutionalEvaluationImportProfile.TvedbCycle2_1150626));

        Assert.True(outcome.Success);
        Assert.Equal(100, outcome.SourceRowCount);
        Assert.Equal(100, outcome.PreparedRowCount);
        Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], outcome.StageTraces.Select(trace => trace.Stage));
        Assert.NotNull(persistence.WritePlan);
        Assert.All(persistence.WritePlan.Rows, row =>
        {
            Assert.Equal(2, row.CycleSequence);
            Assert.Equal(113, row.CycleStart);
            Assert.Equal(117, row.CycleEnd);
            Assert.Equal("TVEDB", row.DataSource);
            Assert.Equal("N", row.Active);
        });
        Assert.Equal(20, persistence.WritePlan.Rows.Select(row => row.UniversityKey).Distinct().Count());
        Assert.Equal(69, persistence.WritePlan.Rows.Count(row => row.Value == "通過"));
        Assert.Equal(11, persistence.WritePlan.Rows.Count(row => row.Value == "有條件通過"));
        Assert.Equal(20, persistence.WritePlan.Rows.Count(row => row.Category == "備註" && row.Value == "-"));
    }

    [Fact]
    public void Import_tvedb_cycle2_profile_rejects_incomplete_school_set()
    {
        var rows = CreateTvedbCycle2Rows(schoolCount: 19);
        var keys = Enumerable.Range(1, 19)
            .ToDictionary(index => index.ToString("0000"), index => $"TV-{index:0000}");
        var path = TestWorkbookFactory.CreateWorkbook("技專-incomplete_ImportExcel.xlsx", "校務評鑑", rows);

        var outcome = InstitutionalEvaluationImporter.CreateDefault(new RecordingPersistence(), new Resolver(keys)).Import(
            new InstitutionalEvaluationImportRequest(
                path,
                "校務評鑑",
                true,
                "json",
                Profile: InstitutionalEvaluationImportProfile.TvedbCycle2_1150626));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "UnexpectedRowCount");
        Assert.Contains(outcome.Issues, issue => issue.Code == "UnexpectedUniversityCount");
        Assert.Null(outcome.Persistence);
    }

    [Fact]
    public void Import_tvedb_cycle2_profile_rejects_value_from_another_profile()
    {
        var rows = CreateTvedbCycle2Rows();
        rows[1] = new[] { "2", "113", "117", "0001", "測試科大1", "校務治理與發展策略", "通過-效期六年" };
        var keys = Enumerable.Range(1, 20)
            .ToDictionary(index => index.ToString("0000"), index => $"TV-{index:0000}");
        var path = TestWorkbookFactory.CreateWorkbook("技專-invalid-value_ImportExcel.xlsx", "校務評鑑", rows);

        var outcome = InstitutionalEvaluationImporter.CreateDefault(new RecordingPersistence(), new Resolver(keys)).Import(
            new InstitutionalEvaluationImportRequest(
                path,
                "校務評鑑",
                true,
                "json",
                Profile: InstitutionalEvaluationImportProfile.TvedbCycle2_1150626));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidRecognitionResult");
        Assert.Null(outcome.Persistence);
    }

    [Theory]
    [InlineData("未通過")]
    [InlineData("-")]
    public void Import_tvedb_cycle2_profile_rejects_values_outside_the_governed_changed_batch(string value)
    {
        var rows = CreateTvedbCycle2Rows();
        rows[1] = new[] { "2", "113", "117", "0001", "測試科大1", "校務治理與發展策略", value };
        var keys = Enumerable.Range(1, 20)
            .ToDictionary(index => index.ToString("0000"), index => $"TV-{index:0000}");
        var path = TestWorkbookFactory.CreateWorkbook("技專-out-of-batch-value_ImportExcel.xlsx", "校務評鑑", rows);

        var outcome = InstitutionalEvaluationImporter.CreateDefault(new RecordingPersistence(), new Resolver(keys)).Import(
            new InstitutionalEvaluationImportRequest(
                path,
                "校務評鑑",
                true,
                "json",
                Profile: InstitutionalEvaluationImportProfile.TvedbCycle2_1150626));

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidRecognitionResult");
        Assert.DoesNotContain(outcome.Issues, issue => issue.Code == "UnexpectedValueDistribution");
        Assert.Null(outcome.Persistence);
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

    [Fact]
    public void Command_rejects_unknown_institutional_evaluation_profile()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = InstitutionalEvaluationCommand.Run(
            ["institutional-evaluation", "import", "--file", "ignored.xlsx", "--profile", "unknown-profile"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Contains("InvalidInstitutionalEvaluationProfile", output.ToString(), StringComparison.Ordinal);
        Assert.Equal(string.Empty, error.ToString());
    }

    [Fact]
    public void Command_rejects_profile_option_without_value()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = InstitutionalEvaluationCommand.Run(
            ["institutional-evaluation", "import", "--file", "ignored.xlsx", "--profile"],
            output,
            error);

        Assert.Equal(2, exitCode);
        Assert.Contains("InvalidInstitutionalEvaluationProfile", output.ToString(), StringComparison.Ordinal);
        Assert.Equal(string.Empty, error.ToString());
    }

    private static List<IReadOnlyList<string>> CreateTvedbCycle2Rows(int schoolCount = 20)
    {
        string[] categories =
        [
            "校務治理與發展策略",
            "教師教學品質之確保與支援",
            "學生學習品質之確保與成效提升",
            "自我改善與精進",
        ];
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "週期", "起", "迄", "學校代碼", "學校名稱", "項目", "值" },
        };
        var evaluationIndex = 0;
        for (var index = 1; index <= schoolCount; index++)
        {
            var universityId = index.ToString("0000");
            var name = $"測試科大{index}";
            foreach (var category in categories)
            {
                rows.Add(new[]
                {
                    "2", "113", "117", universityId, name, category,
                    evaluationIndex++ < 11 ? "有條件通過" : "通過",
                });
            }
            rows.Add(new[] { "2", "113", "117", universityId, name, "備註", "-" });
        }
        return rows;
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
