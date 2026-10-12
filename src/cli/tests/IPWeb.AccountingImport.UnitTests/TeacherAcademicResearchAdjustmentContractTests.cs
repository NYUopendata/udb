using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherAcademicResearchAdjustmentContractTests
{
    private readonly TeacherAcademicResearchAdjustmentContractBoundary _boundary = new();

    [Fact]
    public void T17_RED_01_approved_source_contract_is_accepted()
        => Assert.True(_boundary.VerifyNormalizedContract(
            TeacherAcademicResearchAdjustmentContractBoundary.ApprovedSourceSha,
            TeacherAcademicResearchAdjustmentContractBoundary.ConfigId,
            "工作表1", TeacherAcademicResearchAdjustmentContractBoundary.Headers, 2, 200));

    [Theory]
    [InlineData("source")]
    [InlineData("sheet")]
    [InlineData("header")]
    [InlineData("rows")]
    public void T17_RED_02_wrong_source_contract_rejects(string defect)
    {
        var headers = TeacherAcademicResearchAdjustmentContractBoundary.Headers.ToArray();
        if (defect == "header") headers[6] = "公告擴充欄";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            defect == "source" ? "wrong" : TeacherAcademicResearchAdjustmentContractBoundary.ApprovedSourceSha,
            TeacherAcademicResearchAdjustmentContractBoundary.ConfigId,
            defect == "sheet" ? "11410公開教17" : "工作表1",
            headers, 2, defect == "rows" ? 199 : 200));
    }

    [Fact]
    public void T17_RED_03_manifest_and_lineage_are_verified()
        => Assert.True(_boundary.VerifyArtifactContract(Manifest(), Report(),
            "config", "output", "report", Enumerable.Range(2, 200).ToArray()));

    [Theory]
    [InlineData("mapping")]
    [InlineData("output")]
    [InlineData("report")]
    [InlineData("source_rows")]
    public void T17_RED_04_tampered_artifact_or_lineage_rejects(string defect)
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(), Report(), defect == "mapping" ? "wrong" : "config",
            defect == "output" ? "wrong" : "output",
            defect == "report" ? "wrong" : "report",
            defect == "source_rows" ? Enumerable.Range(3, 200).ToArray()
                : Enumerable.Range(2, 200).ToArray()));

    [Theory]
    [InlineData("113", "下", "00001F02B421", "否", "-", "-", "N", "-", "-")]
    [InlineData("114", "上", "00002090C5F2", "是", "調高", "全部完成", "Y", "h", "finished")]
    [InlineData("114", "上", "00002090C5F2", "是", "調低", "部分完成", "Y", "l", "partially_finished")]
    public void T17_RED_05_two_periods_and_business_values_shape_one_row(
        string year, string semester, string periodKey, string adjustment,
        string payment, string agreement, string expectedAdjustment,
        string expectedPayment, string expectedAgreement)
    {
        var target = Assert.Single(_boundary.Shape(Source(59, year, semester,
            adjustment, payment, agreement), periodKey, "0000000B9593"));
        Assert.Equal(periodKey, target.PeriodKey);
        Assert.Equal("MOE", target.DataSource);
        Assert.Equal("0000000B9593", target.UniversityKey);
        Assert.Equal((expectedAdjustment, expectedPayment, expectedAgreement),
            (target.Adjustment, target.Payment, target.Agreement));
        Assert.Equal("N", target.Active);
    }

    [Theory]
    [InlineData("114", "下")]
    [InlineData("112", "上")]
    public void T17_RED_06_unapproved_period_rejects_with_original_row(string year, string semester)
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            Source(31, year, semester), "00002090C5F2", "0000000B9593"));
        Assert.Contains("31", ex.Message);
        Assert.Contains("學年度", ex.Message);
    }

    [Theory]
    [InlineData("是(包括配合軍公教員工待遇調整者)", "調高", "全部完成", "是否調整")]
    [InlineData("", "-", "-", "是否調整")]
    [InlineData("否", "", "-", "支給數額調整情形")]
    [InlineData("否", "-", "", "經教師協議同意調整")]
    [InlineData("否", "調高", "-", "支給數額調整情形")]
    [InlineData("是", "-", "-", "支給數額調整情形")]
    [InlineData("是", "調高", "全部同意", "經教師協議同意調整")]
    public void T17_RED_07_bad_business_cell_rejects_with_source_column(
        string adjustment, string payment, string agreement, string column)
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            Source(27, "114", "上", adjustment, payment, agreement),
            "00002090C5F2", "0000000B9593"));
        Assert.Contains("27", ex.Message);
        Assert.Contains(column, ex.Message);
    }

    [Fact]
    public void T17_RED_08_duplicate_source_business_key_rejects()
    {
        var first = Source(2, "113", "下");
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [first, first with { OriginalRowNumber = 3 }], Periods(), Schools()));
    }

    [Fact]
    public void T17_RED_09_missing_school_reference_reports_source_row()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [Source(19, "113", "下")], Periods(), new Dictionary<string, string>()));
        Assert.Contains("19", ex.Message);
    }

    [Fact]
    public void T17_RED_10_missing_period_reference_reports_source_row()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [Source(19, "113", "下")], new Dictionary<string, string>(), Schools()));
        Assert.Contains("19", ex.Message);
    }

    [Fact]
    public void T17_RED_11_same_business_values_ignore_existing_active_y()
        => Assert.Equal("ignored", _boundary.ClassifyExisting(Target(), Target() with { Active = "Y" }));

    [Theory]
    [InlineData("adjustment")]
    [InlineData("payment")]
    [InlineData("agreement")]
    public void T17_RED_12_any_different_business_value_rejects(string field)
    {
        var existing = field switch
        {
            "adjustment" => Target() with { Adjustment = "N" },
            "payment" => Target() with { Payment = "l" },
            _ => Target() with { Agreement = "part" }
        };
        Assert.Equal("rejected", _boundary.ClassifyExisting(Target(), existing));
    }

    [Fact]
    public void T17_RED_13_missing_existing_row_inserts_active_n()
        => Assert.Equal("inserted", _boundary.ClassifyExisting(Target(), null));

    [Fact]
    public void T17_RED_14_old_key_conflict_reports_both_keys()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.EnsureNoOldKeyConflict(
            "1049", "CURRENT-1049", new Dictionary<string, int> { ["OLD-1049"] = 1 }));
        Assert.Contains("CURRENT-1049", ex.Message);
        Assert.Contains("OLD-1049", ex.Message);
    }

    [Fact]
    public void T17_RED_15_issue_csv_preserves_all_required_fields_and_quotes()
    {
        var csv = _boundary.ProjectIssuesCsv([new(59, "1049", "經教師協議同意調整",
            "部分,完成", "異值", "114/1|MOE|CURRENT-1049", "part")]);
        Assert.StartsWith("source_row,university_id,column_name,raw_value,reason,conflict_key,existing_value", csv);
        Assert.Contains("59,1049,經教師協議同意調整,\"部分,完成\",異值,114/1|MOE|CURRENT-1049,part", csv);
    }

    [Fact]
    public void T17_RED_16_cli_requires_normalized_input_and_issue_output()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher17-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var flat = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var issues = Path.Combine(dir, "issues.csv");
            File.WriteAllText(flat, "placeholder");
            File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            using var output = new StringWriter();
            using var error = new StringWriter();
            var exit = TeacherAcademicResearchAdjustmentCommand.Run(
                ["teacher-academic-research-adjustment", "import", "--file", flat,
                    "--manifest", manifest, "--config", config, "--target", "json",
                    "--error-output", issues], output, error);
            Assert.Equal(2, exit);
            Assert.True(File.Exists(issues));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static string Manifest() => """{"schema":"ipweb.teacher.normalized-sheet.v1","configId":"teacher-academic-research-adjustment-114-moe","sourceSha256":"797f3eb2b172044d58103fb6ddaaaed8e54e3eb69b67fef5ecf22c80b9ef0149","sourceSheet":"工作表1","configSha256":"config","outputSha256":"output","validationReportSha256":"report","dataRowCount":200,"sourceRowMapping":{"kind":"contiguous","sourceStartRow":2,"outputStartRow":2,"count":200}}""";

    private static string Report() => """{"success":true,"checks":[{"passed":true}]}""";

    private static TeacherAcademicResearchAdjustmentSourceRow Source(int row,
        string year, string semester, string adjustment = "否", string payment = "-",
        string agreement = "-") => new(row,
        [year, semester, "私立", "一般大學", "1049", "開南大學", adjustment, payment, agreement]);

    private static Dictionary<string, string> Periods() => new()
    {
        ["113:下"] = "00001F02B421", ["114:上"] = "00002090C5F2"
    };

    private static Dictionary<string, string> Schools() => new() { ["1049"] = "0000000B9593" };

    private static TeacherAcademicResearchAdjustmentTargetRow Target() =>
        new(1, "00002090C5F2", "MOE", "1049", "0000000B9593", "Y", "h", "partially_finished", "N");
}
