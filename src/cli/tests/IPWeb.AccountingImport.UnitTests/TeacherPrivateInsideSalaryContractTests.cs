using System.Text.Json;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPrivateInsideSalaryContractTests
{
    private readonly TeacherPrivateInsideSalaryContractBoundary _boundary = new();

    private static TeacherPrivateInsideSalarySourceRow Source(int rowNumber = 2,
        string organization = "編制內", string teacherKind = "一般教師",
        string professorSalary = "118770", string professorRatio = "100",
        string universityId = "1001")
    {
        string[] original = ["114", "私立", "一般大學", universityId, "測試大學",
            organization, teacherKind, professorSalary, "1", "95420", "0.9",
            "83720", "0.8", "64850", "0.7"];
        string[] flat = ["114", "私立", "一般大學", universityId, "測試大學",
            organization, teacherKind, professorSalary, professorRatio, "95420", "90.00",
            "83720", "80.00", "64850", "70.00"];
        return new(rowNumber, TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256,
            "工作表1", original, flat);
    }

    private static TeacherPrivateInsideSalaryTargetRow Target(string rank = "PROF",
        string salary = "118,770", string ratio = "100", int rowNumber = 2,
        string universityId = "1001", string universityKey = "S1001")
        => new(rowNumber, universityId, universityKey, rank, salary, ratio);

    private static TeacherPrivateInsideSalaryProcessRow Ready(int rowNumber = 2,
        params TeacherPrivateInsideSalaryTargetRow[] targets)
        => new(Source(rowNumber), "ready", "", targets.Length == 0 ? [Target(rowNumber: rowNumber)] : targets);

    [Fact]
    public void T9_01_approved_flat_contract_is_accepted()
    {
        Assert.True(_boundary.VerifyNormalizedContract(
            TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256,
            TeacherPrivateInsideSalaryContractBoundary.ApprovedConfigId,
            TeacherPrivateInsideSalaryContractBoundary.Headers, 2, 100));
    }

    [Theory]
    [InlineData("wrong-sha", "teacher-private-inside-salary-114-moe-second", 100)]
    [InlineData(TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256, "wrong-map", 100)]
    [InlineData(TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256, "teacher-private-inside-salary-114-moe-second", 99)]
    public void T9_02_wrong_source_mapping_or_count_is_rejected(string sha, string mapping, int count)
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(sha,
            mapping, TeacherPrivateInsideSalaryContractBoundary.Headers, 2, count));
    }

    [Fact]
    public void T9_03_wrong_same_width_header_is_rejected()
    {
        var headers = TeacherPrivateInsideSalaryContractBoundary.Headers.ToArray();
        headers[14] = "錯誤比率欄";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            TeacherPrivateInsideSalaryContractBoundary.ApprovedSourceSha256,
            TeacherPrivateInsideSalaryContractBoundary.ApprovedConfigId, headers, 2, 100));
    }

    [Fact]
    public void T9_04_one_school_maps_four_formal_rank_rows_and_preserves_source_line()
    {
        var result = _boundary.ProcessRows([Source()]);
        var row = Assert.Single(result);
        Assert.Equal("ready", row.Status);
        Assert.Equal(2, row.Original.OriginalRowNumber);
        Assert.Equal(["PROF", "AP", "Asst Prof", "INSTRUCTOR"],
            row.Targets.Select(x => x.ContractRank).ToArray());
        Assert.Equal(["118,770", "95,420", "83,720", "64,850"],
            row.Targets.Select(x => x.AvgSalary).ToArray());
        Assert.Equal(["100", "90.00", "80.00", "70.00"],
            row.Targets.Select(x => x.AvgRatio).ToArray());
    }

    [Theory]
    [InlineData("", "一般教師", "118770", "100", "編制內/外")]
    [InlineData("未知", "一般教師", "118770", "100", "編制內/外")]
    [InlineData("編制內", "未知", "118770", "100", "教師類別")]
    [InlineData("編制內", "一般教師", "", "100", "平均支給數額")]
    [InlineData("編制內", "一般教師", "1.5", "100", "平均支給數額")]
    [InlineData("編制內", "一般教師", "-2", "100", "平均支給數額")]
    [InlineData("編制內", "一般教師", "118770", "", "比率")]
    [InlineData("編制內", "一般教師", "118770", "abc", "比率")]
    [InlineData("編制內", "一般教師", "118770", "-1.00", "比率")]
    public void T9_05_invalid_value_rejects_all_four_ranks_only_for_its_original_row(
        string organization, string kind, string salary, string ratio, string field)
    {
        var result = _boundary.ProcessRows([Source(2, organization, kind, salary, ratio), Source(3)]);
        Assert.Equal(2, result.Count);
        Assert.Equal("rejected", result[0].Status);
        Assert.Contains(field, result[0].Reason);
        Assert.Empty(result[0].Targets);
        Assert.Equal("ready", result[1].Status);
        Assert.Equal(4, result[1].Targets.Count);
    }

    [Fact]
    public void T9_06_missing_school_rejects_only_the_source_row()
    {
        var second = new TeacherPrivateInsideSalaryProcessRow(
            Source(3, universityId: "1002"), "ready", "", [Target(rowNumber: 3, universityId: "1002")]);
        var result = _boundary.ResolveSchools([Ready(2), second],
            id => id == "1001" ? null : "S1002");
        Assert.Equal(2, result.Count);
        Assert.Equal("rejected", result[0].Status);
        Assert.Contains("學校", result[0].Reason);
        Assert.Empty(result[0].Targets);
        Assert.Equal("ready", result[1].Status);
    }

    [Fact]
    public void T9_07_source_internal_natural_key_collision_reports_both_lines()
    {
        var first = Ready(2, Target());
        var second = Ready(3, Target(rowNumber: 3, universityId: "1002"));
        var error = Assert.Throws<InvalidDataException>(() =>
            _boundary.ValidatePreparedNaturalKeys([first, second]));
        Assert.Contains("2", error.Message);
        Assert.Contains("3", error.Message);
    }

    [Fact]
    public void T9_08_existing_key_is_ignored_and_reports_exact_string_difference()
    {
        var incoming = Ready(2, Target());
        var existing = Target(salary: "99,999", ratio: "99.99");
        var plan = _boundary.PlanAgainstExisting([incoming], [existing]);
        Assert.Equal(0, plan.Written);
        Assert.Equal(1, plan.Ignored);
        var row = Assert.Single(plan.Rows);
        Assert.Equal("ignored", row.Status);
        Assert.Contains("金額", row.Reason);
        Assert.Contains("比率", row.Reason);
        Assert.Equal("99,999", existing.AvgSalary);
    }

    [Fact]
    public void T9_09_partial_existing_only_adds_missing_rank()
    {
        var incoming = Ready(2, Target(), Target("AP", "95,420", "90.00"));
        var plan = _boundary.PlanAgainstExisting([incoming], [Target()]);
        Assert.Equal(1, plan.Written);
        Assert.Equal(1, plan.Ignored);
        Assert.Equal(2, Assert.Single(plan.Rows).Targets.Count);
    }

    [Fact]
    public void T9_10_issues_group_ignored_rejected_and_rolled_back_by_original_row()
    {
        var ignored = Ready(2) with { Status = "ignored", Reason = "自然鍵已存在" };
        var rejected = Ready(3) with { Status = "rejected", Reason = "比率無效", Targets = [] };
        var rolledBack = Ready(4) with { Status = "rolled_back", Reason = "SQL 故障" };
        var written = Ready(5) with { Status = "written" };
        using var doc = JsonDocument.Parse(_boundary.ProjectResultJson(
            [ignored, rejected, rolledBack, written], "rolled_back"));
        var root = doc.RootElement;
        Assert.True(root.TryGetProperty("issues", out var issues));
        Assert.Equal([2, 3, 4], issues.EnumerateArray()
            .Select(x => x.GetProperty("sourceRowNumber").GetInt32()).ToArray());
        var rejectedRanks = issues[1].GetProperty("ranks").EnumerateArray().ToArray();
        Assert.Equal(["PROF", "AP", "Asst Prof", "INSTRUCTOR"],
            rejectedRanks.Select(x => x.GetProperty("rank").GetString()).ToArray());
        Assert.All(rejectedRanks, x => Assert.Equal("rejected", x.GetProperty("status").GetString()));
        Assert.True(root.TryGetProperty("totals", out _));
    }

    [Fact]
    public void T9_11_sql_failure_returns_nonzero_and_rolled_back_rows()
    {
        var result = new TeacherPrivateInsideSalaryBatchBoundary().Run([Ready()],
            _ => throw new IOException("simulated SQL failure"));
        Assert.Equal(2, result.ExitCode);
        Assert.Equal("rolled_back", result.TransactionStatus);
        Assert.Equal("rolled_back", Assert.Single(result.Rows).Status);
    }
}
