using System.Text.Json;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherEmploymentCounselorContractTests
{
    private readonly TeacherEmploymentCounselorContractBoundary _boundary = new();

    [Theory]
    [InlineData(TeacherEmploymentCounselorContractBoundary.ApprovedTechSourceSha256, "teacher-employment-counselor-113-tvedb-third", 584)]
    [InlineData(TeacherEmploymentCounselorContractBoundary.ApprovedHedbSourceSha256, "teacher-employment-counselor-113-hedb-third", 450)]
    public void T8_01_approved_flat_source_is_accepted(string sha, string mapping, int count)
    {
        Assert.True(_boundary.VerifyNormalizedContract(sha,
            TeacherEmploymentCounselorContractBoundary.ApprovedConfigSha256,
            mapping, TeacherEmploymentCounselorContractBoundary.Headers, 2, count));
    }

    [Theory]
    [InlineData("wrong-sha", "teacher-employment-counselor-113-tvedb-third", 584)]
    [InlineData(TeacherEmploymentCounselorContractBoundary.ApprovedTechSourceSha256, "wrong-mapping", 584)]
    [InlineData(TeacherEmploymentCounselorContractBoundary.ApprovedTechSourceSha256, "teacher-employment-counselor-113-tvedb-third", 583)]
    public void T8_02_unapproved_source_contract_is_rejected(string sha, string mapping, int count)
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(sha,
            TeacherEmploymentCounselorContractBoundary.ApprovedConfigSha256,
            mapping, TeacherEmploymentCounselorContractBoundary.Headers, 2, count));
    }

    [Fact]
    public void T8_03_same_width_wrong_header_is_rejected()
    {
        var headers = TeacherEmploymentCounselorContractBoundary.Headers.ToArray();
        headers[5] = "證照";
        Assert.False(_boundary.HasExpectedHeaders(headers));
    }

    [Theory]
    [InlineData("TVEDB", "上", "專任", "是", "Full", "Y")]
    [InlineData("TVEDB", "下", "兼任", "否", "Part", "N")]
    [InlineData("HEDB", "1", "Full", "Y", "Full", "Y")]
    [InlineData("HEDB", "2", "Part", "N", "Part", "N")]
    public void T8_04_valid_rows_map_one_raw_row_and_keep_zero(
        string source, string semester, string kind, string license,
        string expectedKind, string expectedLicense)
    {
        var result = _boundary.ProcessRows([Row(source: source, semester: semester,
            kind: kind, license: license, counselor: "0", employment: "2")]);
        var row = Assert.Single(result);
        Assert.Equal("ready", row.Status);
        Assert.Equal(25, row.Original.OriginalRowNumber);
        Assert.Equal(expectedKind, row.Target!.ServiceKind);
        Assert.Equal(expectedLicense, row.Target.HaveLicense);
        Assert.Equal(0, row.Target.Counselor);
        Assert.Equal(2, row.Target.EmploymentCounselor);
    }

    [Theory]
    [InlineData("", "是", "5", "2", "專兼任")]
    [InlineData("未知", "是", "5", "2", "專兼任")]
    [InlineData("專任", "", "5", "2", "是否具有專業證照")]
    [InlineData("專任", "未知", "5", "2", "是否具有專業證照")]
    [InlineData("專任", "是", "", "2", "輔導人員數")]
    [InlineData("專任", "是", "1.5", "2", "輔導人員數")]
    [InlineData("專任", "是", "5", "-2", "就業輔導人員數")]
    public void T8_05_invalid_classification_or_count_rejects_only_that_row(
        string kind, string license, string counselor, string employment, string field)
    {
        var result = _boundary.ProcessRows([Row(kind: kind, license: license,
            counselor: counselor, employment: employment), Row(rowNumber: 26)]);
        Assert.Equal(2, result.Count);
        Assert.Equal("rejected", result[0].Status);
        Assert.Contains(field, result[0].錯誤原因);
        Assert.Equal(25, result[0].Original.OriginalRowNumber);
        Assert.Equal(kind, result[0].Original.ServiceKind);
        Assert.Equal(license, result[0].Original.HaveLicense);
        Assert.Equal(counselor, result[0].Original.Counselor);
        Assert.Equal("ready", result[1].Status);
    }

    [Fact]
    public void T8_06_source_natural_key_collision_rejects_with_both_line_numbers()
    {
        var target = Target(25);
        var exception = Assert.Throws<InvalidDataException>(() =>
            _boundary.ValidatePreparedNaturalKeys([target, target with { OriginalRowNumber = 26 }]));
        Assert.Contains("25", exception.Message);
        Assert.Contains("26", exception.Message);
    }

    [Fact]
    public void T8_07_existing_key_is_ignored_without_count_update()
    {
        var incoming = new TeacherEmploymentCounselorProcessRow(Row(), "ready", "", Target(25));
        var existing = Target(25) with { Counselor = 99 };
        var plan = _boundary.PlanAgainstExisting([incoming], [existing]);
        Assert.Equal(0, plan.Written);
        Assert.Equal(1, plan.Ignored);
        var row = Assert.Single(plan.Rows);
        Assert.Equal("ignored", row.Status);
        Assert.Contains("保留既存值", row.錯誤原因);
        Assert.Equal(99, existing.Counselor);
    }

    [Fact]
    public void T8_08_partial_existing_only_adds_missing_rows()
    {
        var first = new TeacherEmploymentCounselorProcessRow(Row(), "ready", "", Target(25));
        var second = new TeacherEmploymentCounselorProcessRow(Row(rowNumber: 26, license: "否"),
            "ready", "", Target(26) with { HaveLicense = "N" });
        var plan = _boundary.PlanAgainstExisting([first, second], [Target(25)]);
        Assert.Equal(1, plan.Written);
        Assert.Equal(1, plan.Ignored);
        Assert.Equal(["ignored", "written"], plan.Rows.Select(r => r.Status));
    }

    [Fact]
    public void T8_09_process_result_json_has_original_values_and_reason()
    {
        var row = new TeacherEmploymentCounselorProcessRow(Row(), "ignored", "自然鍵已存在，忽略", Target(25));
        using var doc = JsonDocument.Parse(_boundary.ProjectResultJson([row], "committed"));
        Assert.True(doc.RootElement.TryGetProperty("rows", out var rows));
        var item = rows[0];
        Assert.Equal(25, item.GetProperty("sourceRowNumber").GetInt32());
        Assert.Equal("專任", item.GetProperty("originalValues").GetProperty("專兼任").GetString());
        Assert.Equal("5", item.GetProperty("originalValues").GetProperty("輔導人員數").GetString());
        Assert.Equal("ignored", item.GetProperty("status").GetString());
        Assert.Contains("忽略", item.GetProperty("錯誤原因").GetString());
    }

    [Fact]
    public void T8_10_sql_failure_projects_rolled_back_status()
    {
        var row = new TeacherEmploymentCounselorProcessRow(Row(), "rolled_back", "SQL 故障，已回滾", Target(25));
        using var doc = JsonDocument.Parse(_boundary.ProjectResultJson([row], "rolled_back"));
        Assert.True(doc.RootElement.TryGetProperty("transactionStatus", out var status));
        Assert.Equal("rolled_back", status.GetString());
        Assert.True(doc.RootElement.TryGetProperty("rows", out var rows));
        Assert.Equal("rolled_back", rows[0].GetProperty("status").GetString());
    }

    private static TeacherEmploymentCounselorSourceRow Row(
        int rowNumber = 25, string source = "TVEDB", string semester = "上",
        string kind = "專任", string license = "是", string counselor = "5", string employment = "2") =>
        new(rowNumber, source, "113", semester, "0022", "測試大學", kind, license, counselor, employment);

    private static TeacherEmploymentCounselorTargetRow Target(int rowNumber) =>
        new(rowNumber, "TVEDB", "00001F02B420", "000000000001", "Full", "Y", 5, 2);
}
