using System.Text.Json;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularSalaryContractTests
{
    private readonly TeacherNonRegularSalaryContractBoundary _boundary = new();

    private static TeacherNonRegularSalarySourceRow Source(int line = 7,
        string kind = "專案教學人員", string salary = "0", string ratio = "0",
        string universityId = "0007", string source = "TVEDB")
    {
        string[] cells = ["114", "公立", "一般大學", universityId, "測試大學", kind,
            salary, ratio, "12345", "100", "23456", "90.125", "34567", "80"];
        return new(line, source == "TVEDB"
            ? TeacherNonRegularSalaryContractBoundary.TvedbSourceSha256
            : TeacherNonRegularSalaryContractBoundary.HedbSourceSha256,
            source == "TVEDB" ? "教10" : "★教10-給校庫 (修正)", cells, cells);
    }

    private static TeacherNonRegularSalaryTargetRow Target(string rank = "PROF",
        string key = "00001820B2E6", string salary = "無", string ratio = "無")
        => new(7, "0007", key, "HEDB", "Project", rank, salary, ratio);

    private static TeacherNonRegularSalaryProcessRow Ready(params TeacherNonRegularSalaryTargetRow[] targets)
        => new(Source(source: "HEDB"), "ready", "", targets.Length == 0 ? [Target()] : targets, []);

    [Theory]
    [InlineData("TVEDB", 7, 119)]
    [InlineData("HEDB", 5, 148)]
    public void T10_RED_01_approved_source_contract_is_accepted(string source, int firstRow, int count)
    {
        var sha = source == "TVEDB" ? TeacherNonRegularSalaryContractBoundary.TvedbSourceSha256
            : TeacherNonRegularSalaryContractBoundary.HedbSourceSha256;
        var id = source == "TVEDB" ? TeacherNonRegularSalaryContractBoundary.TvedbConfigId
            : TeacherNonRegularSalaryContractBoundary.HedbConfigId;
        var sheet = source == "TVEDB" ? "教10" : "★教10-給校庫 (修正)";
        Assert.True(_boundary.VerifyNormalizedContract(sha, id, sheet,
            TeacherNonRegularSalaryContractBoundary.Headers, firstRow, count));
    }

    [Fact]
    public void T10_RED_02_one_original_row_expands_to_four_formal_ranks_and_kinds()
    {
        var row = Assert.Single(_boundary.ProcessRows("TVEDB", [Source()]));
        Assert.Equal(7, row.Original.OriginalRowNumber);
        Assert.Equal(["PROF", "AP", "Asst Prof", "INSTRUCTOR"],
            row.Targets.Select(x => x.ContractRank).ToArray());
        Assert.All(row.Targets, x => Assert.Equal("Project", x.TeacherKind));
    }

    [Fact]
    public void T10_RED_12_wrong_sheet_or_range_is_rejected_before_processing()
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            TeacherNonRegularSalaryContractBoundary.HedbSourceSha256,
            TeacherNonRegularSalaryContractBoundary.HedbConfigId,
            "教10-舊版", TeacherNonRegularSalaryContractBoundary.Headers, 5, 148));
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            TeacherNonRegularSalaryContractBoundary.TvedbSourceSha256,
            TeacherNonRegularSalaryContractBoundary.TvedbConfigId,
            "教10", TeacherNonRegularSalaryContractBoundary.Headers, 5, 121));
    }

    [Fact]
    public void T10_RED_03_tvedb_zero_is_converted_per_cell_and_ratio_is_percentage_points()
    {
        var row = Assert.Single(_boundary.ProcessRows("TVEDB", [Source(salary: "0", ratio: "76.5")]));
        Assert.Equal("無", row.Targets[0].AvgSalary);
        Assert.Equal("76.5", row.Targets[0].AvgRatio);
        Assert.Equal("90.13", row.Targets[2].AvgRatio);
    }

    [Fact]
    public void T10_RED_04_hedb_literal_wu_remains_literal()
    {
        var row = Assert.Single(_boundary.ProcessRows("HEDB", [Source(line: 5,
            salary: "無", ratio: "無", source: "HEDB")]));
        Assert.Equal("無", row.Targets[0].AvgSalary);
        Assert.Equal("無", row.Targets[0].AvgRatio);
        Assert.Equal("HEDB", row.Targets[0].DataSource);
    }

    [Fact]
    public void T10_RED_13_hedb_numeric_salary_with_wu_ratio_rejects_source_batch()
    {
        var rows = _boundary.ProcessRows("HEDB", [
            Source(line: 5, salary: "12345", ratio: "無", source: "HEDB"),
            Source(line: 6, salary: "無", ratio: "無", source: "HEDB")]);
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Equal("rejected", row.Status));
        Assert.Contains("比率", rows[0].Reason);
    }

    [Theory]
    [InlineData("專業技術人員", "Technical")]
    [InlineData("專業技術教師", "TechnicalTeacher")]
    public void T10_RED_14_other_approved_teacher_kinds_map_to_formal_codes(string sourceKind, string formalKind)
    {
        var row = Assert.Single(_boundary.ProcessRows("TVEDB", [Source(kind: sourceKind)]));
        Assert.All(row.Targets, target => Assert.Equal(formalKind, target.TeacherKind));
    }

    [Theory]
    [InlineData("", "100")]
    [InlineData("-1", "100")]
    [InlineData("abc", "100")]
    [InlineData("100", "-0.1")]
    [InlineData("100", "abc")]
    [InlineData("100", "")]
    public void T10_RED_05_invalid_numeric_rejects_whole_source_batch(string salary, string ratio)
    {
        var rows = _boundary.ProcessRows("TVEDB", [Source(salary: salary, ratio: ratio), Source(line: 8)]);
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Equal("rejected", row.Status));
        Assert.All(rows, row => Assert.Empty(row.Targets));
    }

    [Fact]
    public void T10_RED_06_unknown_kind_skips_only_its_original_row()
    {
        var rows = _boundary.ProcessRows("TVEDB", [Source(kind: "未知類別"), Source(line: 8)]);
        Assert.Equal(2, rows.Count);
        Assert.Equal("rejected", rows[0].Status);
        Assert.Equal("ready", rows[1].Status);
        Assert.Equal(4, rows[1].Targets.Count);
    }

    [Fact]
    public void T10_RED_07_missing_school_skips_only_its_original_row()
    {
        var second = new TeacherNonRegularSalaryProcessRow(
            Source(line: 8, universityId: "1001", source: "HEDB"), "ready", "",
            [Target() with { OriginalRowNumber = 8, UniversityId = "1001" }], []);
        var rows = _boundary.ResolveSchools([Ready(), second],
            id => id == "1001" ? "CURRENT1001" : null);
        Assert.Equal(2, rows.Count);
        Assert.Equal("rejected", rows[0].Status);
        Assert.Contains("學校", rows[0].Reason);
        Assert.Equal("ready", rows[1].Status);
        Assert.Equal("CURRENT1001", rows[1].Targets[0].UniversityKey);
    }

    [Fact]
    public void T10_RED_08_partial_existing_adds_only_missing_rank_and_reports_difference()
    {
        var incoming = Ready(Target(), Target("AP", salary: "12,345", ratio: "100"));
        var plan = _boundary.PlanAgainstExisting([incoming], [Target(salary: "99,999")]);
        Assert.Equal(1, plan.Written);
        Assert.Equal(1, plan.Ignored);
        Assert.Contains("金額", Assert.Single(plan.Rows).Reason);
    }

    [Fact]
    public void T10_RED_09_old_0007_key_does_not_suppress_new_key()
    {
        var plan = _boundary.PlanAgainstExisting([Ready()],
            [Target(key: "0000000A4983")]);
        Assert.Equal(1, plan.Written);
        Assert.Equal(0, plan.Ignored);
    }

    [Fact]
    public void T10_RED_15_same_natural_key_is_ignored_without_mutating_existing_value()
    {
        var existing = Target(salary: "99,999", ratio: "88");
        var plan = _boundary.PlanAgainstExisting([Ready()], [existing]);
        Assert.Equal(0, plan.Written);
        Assert.Equal(1, plan.Ignored);
        Assert.Equal("99,999", existing.AvgSalary);
        Assert.Contains("金額", Assert.Single(plan.Rows).Reason);
        Assert.Contains("比率", Assert.Single(plan.Rows).Reason);
    }

    [Fact]
    public void T10_B16_tvedb_zero_conversion_retains_source_cell_in_process_result()
    {
        var row = Assert.Single(_boundary.ProcessRows("TVEDB", [Source()]));
        using var doc = JsonDocument.Parse(_boundary.ProjectResultJson([row], "preview"));
        var conversions = doc.RootElement.GetProperty("businessTransformations").EnumerateArray().ToArray();
        Assert.Equal(2, conversions.Length);
        Assert.All(conversions, item =>
        {
            Assert.Equal(7, item.GetProperty("sourceRowNumber").GetInt32());
            Assert.Equal("0", item.GetProperty("sourceValue").GetString());
            Assert.Equal("無", item.GetProperty("targetValue").GetString());
        });
    }

    [Fact]
    public void T10_B17_candidate_raw_rows_are_exposed_only_by_explicit_json_preview()
    {
        var row = Assert.Single(_boundary.ProcessRows("TVEDB", [Source()]));
        var prepared = Assert.Single(_boundary.ResolveSchools([row], _ => "00001820B2E6"));
        using var normal = JsonDocument.Parse(_boundary.ProjectResultJson([prepared], "preview"));
        Assert.False(normal.RootElement.TryGetProperty("previewRows", out _));
        using var detail = JsonDocument.Parse(_boundary.ProjectResultJson([prepared], "preview", true));
        var preview = detail.RootElement.GetProperty("previewRows").EnumerateArray().ToArray();
        Assert.Equal(4, preview.Length);
        Assert.Equal("00001820B2E6", preview[0].GetProperty("UNIVERSITY_KEY").GetString());
        Assert.Equal("無", preview[0].GetProperty("AVG_SALARY").GetString());
        Assert.Equal("Out", preview[0].GetProperty("OFFICIAL_POST").GetString());
    }

    [Fact]
    public void T10_RED_10_issues_group_original_values_and_four_rank_results()
    {
        var ignored = Ready() with { Status = "ignored", Reason = "自然鍵已存在" };
        var rejected = Ready() with { Original = Source(line: 8, source: "HEDB"),
            Status = "rejected", Reason = "教師類別無效", Targets = [] };
        using var doc = JsonDocument.Parse(_boundary.ProjectResultJson([ignored, rejected], "committed"));
        Assert.True(doc.RootElement.TryGetProperty("issues", out var issueElement));
        var issues = issueElement.EnumerateArray().ToArray();
        Assert.Equal(2, issues.Length);
        Assert.Equal([7, 8], issues.Select(x => x.GetProperty("sourceRowNumber").GetInt32()).ToArray());
        Assert.Equal(14, issues[0].GetProperty("originalValues").EnumerateObject().Count());
        Assert.Equal(4, issues[1].GetProperty("ranks").GetArrayLength());
        Assert.Equal("PROF", issues[1].GetProperty("ranks")[0].GetProperty("rank").GetString());
        Assert.Equal("rejected", issues[1].GetProperty("ranks")[0].GetProperty("status").GetString());
    }

    [Fact]
    public void T10_RED_11_sql_failure_rolls_back_one_source_and_returns_nonzero()
    {
        var result = _boundary.RunSourceBatch([Ready()], _ => throw new IOException("synthetic SQL failure"));
        Assert.NotEqual(0, result.ExitCode);
        Assert.Equal("rolled_back", result.TransactionStatus);
        Assert.Equal("rolled_back", Assert.Single(result.Rows).Status);
    }
}
