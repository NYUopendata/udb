using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherActualMoreThanBasicHoursContractTests
{
    private readonly TeacherActualMoreThanBasicHoursContractBoundary _sut = new();

    private static readonly string[] TechHeaders = ["學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱",
        "學系代碼", "學系名稱", "聘書職級", "因課程修讀學生人數較多", "因帶領學生校外實習或課程安排",
        "因帶領學生畢業專題或論文指導", "其他"];
    private static readonly string[] MoeHeaders = ["學年度", "學期", "學校代碼", "學校名稱", "學系代碼",
        "學系名稱", "聘書職級", "因課程修讀學生人數較多", "因帶領學生校外實習或課程安排",
        "因帶領學生畢業專題或論文指導", "其他"];

    [Theory]
    [InlineData("TVEDB", "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
        "teacher-actual-more-than-basic-hours-114-tvedb", "教20-1", 8, 5456)]
    [InlineData("MOE", "5517c7a6696078f843f024e55e5b5916a2f24bc3b358ac73b2d509094d5b81e5",
        "teacher-actual-more-than-basic-hours-114-moe", "工作表3", 2, 20497)]
    public void T20_1_RED_01_approved_source_contract_is_accepted(
        string source, string sha, string config, string sheet, int first, int count)
        => Assert.True(_sut.VerifyNormalizedContract(sha, config, sheet,
            source == "TVEDB" ? TechHeaders : MoeHeaders, first, count));

    [Theory]
    [InlineData("sha")]
    [InlineData("sheet")]
    [InlineData("header")]
    [InlineData("row_count")]
    public void T20_1_RED_02_wrong_source_or_structure_rejects(string defect)
    {
        var headers = TechHeaders.ToArray();
        if (defect == "header") headers[8] = "錯誤職級欄";
        Assert.Throws<InvalidDataException>(() => _sut.VerifyNormalizedContract(
            defect == "sha" ? "wrong" : "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
            "teacher-actual-more-than-basic-hours-114-tvedb",
            defect == "sheet" ? "工作表1" : "教20-1", headers, 8,
            defect == "row_count" ? 5455 : 5456));
    }

    [Fact]
    public void T20_1_RED_03_manifest_and_every_original_row_are_verified()
        => Assert.True(_sut.VerifyArtifactContract(Manifest(), Report(), "mapping-sha", "flat-sha",
            "report-sha", Enumerable.Range(8, 5456).ToArray()));

    [Theory]
    [InlineData("mapping")]
    [InlineData("flat")]
    [InlineData("report")]
    [InlineData("lineage")]
    public void T20_1_RED_04_tampered_artifact_rejects(string defect)
        => Assert.Throws<InvalidDataException>(() => _sut.VerifyArtifactContract(
            Manifest(), Report(), defect == "mapping" ? "wrong" : "mapping-sha",
            defect == "flat" ? "wrong" : "flat-sha",
            defect == "report" ? "wrong" : "report-sha",
            defect == "lineage" ? Enumerable.Range(9, 5456).ToArray()
                : Enumerable.Range(8, 5456).ToArray()));

    [Fact]
    public void T20_1_RED_05_tech_preaggregated_row_yields_four_integer_reasons()
    {
        var result = _sut.ShapeGroup([Tech(8, "講師", "1148", "材料系 ", "2", "3", "4", "0")],
            "00001F02B421", "KEY1148");
        Assert.Equal([1, 2, 3, 4], result.Select(x => x.Reason).ToArray());
        Assert.Equal([2, 3, 4, 0], result.Select(x => x.Count).ToArray());
        Assert.All(result, x => Assert.Equal(("Lecturer", "1148", "材料系", "N"),
            (x.Class, x.UniversityId, x.DepartmentName, x.Active)));
    }

    [Fact]
    public void T20_1_RED_06_moe_duplicate_people_aggregate_yes_and_blank()
    {
        var result = _sut.ShapeGroup([Moe(2, "1195", "是", "", "是", ""),
            Moe(3, "1195", "", "是", "", "")], "00001F02B421", "KEY1195");
        Assert.Equal([1, 1, 1, 0], result.Select(x => x.Count).ToArray());
        Assert.All(result, x => Assert.Equal("1195", x.UniversityId));
    }

    [Fact]
    public void T20_1_RED_06B_department_name_trims_edges_but_preserves_source_glyph()
    {
        var result = _sut.ShapeGroup([Tech(33, "教授", "1148", " 資料科學系 ", "0", "1", "0", "0")],
            "00001F02B421", "KEY1148");
        Assert.Equal(4, result.Count);
        Assert.All(result, x => Assert.Equal("資料科學系", x.DepartmentName));
    }

    [Fact]
    public void T20_1_RED_07_assistant_is_excluded_without_losing_source_row()
    {
        var result = _sut.ShapeGroup([Tech(16, "助教", "1148", "原系", "1", "2", "3", "0")],
            "00001F02B421", "KEY1148");
        Assert.Empty(result);
        // Exclusion must be an explicit disposition, not an empty stub result.
        Assert.Contains("excluded", _sut.ProjectIssuesCsv([new(16, "TVEDB", "聘書職級", "助教",
            "excluded", Tech(16, "助教", "1148", "原系", "1", "2", "3", "0").OriginalCells)]));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("")]
    public void T20_1_RED_08_tech_invalid_count_rejects_with_original_row(string count)
    {
        var ex = Assert.Throws<InvalidDataException>(() => _sut.ShapeGroup(
            [Tech(42, "教授", "1148", "原系", count, "0", "0", "0")],
            "00001F02B421", "KEY1148"));
        Assert.Contains("42", ex.Message);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("否")]
    [InlineData(" 是 ")]
    public void T20_1_RED_09_moe_only_yes_or_blank_is_accepted(string invalid)
        => Assert.Throws<InvalidDataException>(() => _sut.ShapeGroup(
            [Moe(51, "1195", invalid, "", "", "")], "00001F02B421", "KEY1195"));

    [Fact]
    public void T20_1_RED_10_tech_duplicate_group_rejects()
    {
        var first = Tech(8, "教授", "1148", "原系", "1", "0", "0", "0");
        Assert.Throws<InvalidDataException>(() => _sut.ShapeGroup(
            [first, first with { OriginalRowNumber = 9 }], "00001F02B421", "KEY1148"));
    }

    [Theory]
    [InlineData("112", "下", "00001F02B421", "KEY1148")]
    [InlineData("113", "上", "00001F02B421", "KEY1148")]
    [InlineData("113", "下", "", "KEY1148")]
    [InlineData("113", "下", "00001F02B421", "")]
    public void T20_1_RED_10B_unapproved_period_or_missing_reference_rejects(
        string year, string semester, string periodKey, string universityKey)
    {
        var row = Tech(84, "教授", "1148", "來源系", "1", "0", "0", "0");
        var cells = row.OriginalCells.ToArray();
        cells[0] = year;
        cells[1] = semester;
        var ex = Assert.Throws<InvalidDataException>(() => _sut.ShapeGroup(
            [row with { OriginalCells = cells }], periodKey, universityKey));
        Assert.Contains("84", ex.Message);
    }

    [Theory]
    [InlineData("same", "ignored")]
    [InlineData("absent", "inserted")]
    [InlineData("partial", "rejected")]
    [InlineData("different", "rejected")]
    public void T20_1_RED_11_whole_four_reason_group_policy(string state, string expected)
    {
        var incoming = Four("CURRENT");
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> existing = state switch
        {
            "same" => incoming.Select(x => x with { Active = "Y" }).ToArray(),
            "partial" => incoming.Take(3).ToArray(),
            "different" => incoming.Select(x => x.Reason == 4 ? x with { Count = 9 } : x).ToArray(),
            _ => []
        };
        Assert.Equal(expected, _sut.ClassifyExistingGroup(incoming, existing));
    }

    [Theory]
    [InlineData("same", "ignored_legacy_key")]
    [InlineData("partial", "rejected")]
    [InlineData("different", "rejected")]
    [InlineData("both_keys", "rejected")]
    public void T20_1_RED_12_0007_old_key_policy(string state, string expected)
    {
        var incoming = Four("CURRENT");
        var old = Four("OLD");
        if (state == "partial") old.RemoveAt(3);
        if (state == "different") old[3] = old[3] with { Count = 9 };
        Assert.Equal(expected, _sut.ClassifyOldKeyGroup("0007", incoming, old,
            state == "both_keys" ? Four("CURRENT") : []));
    }

    [Fact]
    public void T20_1_RED_13_issue_csv_retains_original_cells_and_neutralizes_formula()
    {
        var row = Moe(77, "1195", "=1+1", "", "", "");
        var csv = _sut.ProjectIssuesCsv([new(77, "MOE", "因課程修讀學生人數較多", "=1+1",
            "非旗標", row.OriginalCells)]);
        Assert.Contains("77", csv);
        Assert.Contains("'=1+1", csv);
        foreach (var cell in row.OriginalCells.Where(x => x.Length > 0)) Assert.Contains(cell, csv);
    }

    [Fact]
    public void T20_1_RED_14_public_cli_help_is_reachable()
        => Assert.Equal(0, TeacherActualMoreThanBasicHoursCommand.Run(
            ["teacher-actual-more-than-basic-hours", "--help"], new StringWriter(), new StringWriter()));

    [Fact]
    public void T20_1_RED_15_public_import_accepts_normalized_artifact_bundle_and_invokes_importer()
    {
        var folder = Directory.CreateTempSubdirectory("teacher20-1-red-");
        try
        {
            var paths = InputFiles(folder.FullName);
            var called = false;
            var output = new StringWriter();
            var exit = TeacherActualMoreThanBasicHoursCommand.Run(
                ImportArgs(paths.File, paths.Manifest, paths.Config, paths.ErrorOutput),
                output, new StringWriter(), (received, target) =>
                {
                    called = true;
                    Assert.Equal(paths, received);
                    Assert.Equal("json", target);
                    return (0, "{\"success\":true}");
                });
            Assert.True(called);
            Assert.Equal(0, exit);
            Assert.Contains("\"success\":true", output.ToString());
        }
        finally { folder.Delete(true); }
    }

    [Theory]
    [InlineData("raw_multilevel_excel")]
    [InlineData("missing_manifest")]
    [InlineData("bad_config_extension")]
    public void T20_1_RED_16_public_import_rejects_unapproved_artifacts_without_invoking_importer(
        string defect)
    {
        var folder = Directory.CreateTempSubdirectory("teacher20-1-red-");
        try
        {
            var paths = InputFiles(folder.FullName);
            var file = defect == "raw_multilevel_excel" ? Path.Combine(folder.FullName, "original.xlsx") : paths.File;
            if (defect == "raw_multilevel_excel") File.WriteAllText(file, "raw workbook placeholder");
            var manifest = defect == "missing_manifest" ? Path.Combine(folder.FullName, "missing.manifest.json") : paths.Manifest;
            var config = defect == "bad_config_extension" ? Path.Combine(folder.FullName, "mapping.txt") : paths.Config;
            if (defect == "bad_config_extension") File.WriteAllText(config, "{}");
            var called = false;
            var output = new StringWriter();
            var exit = TeacherActualMoreThanBasicHoursCommand.Run(
                ImportArgs(file, manifest, config, paths.ErrorOutput), output, new StringWriter(),
                (_, _) => { called = true; return (0, "{\"success\":true}"); });
            Assert.False(called);
            Assert.Equal(2, exit);
            Assert.Contains("TeacherActualMoreThanBasicHoursValidationFailed", output.ToString());
            Assert.True(File.Exists(paths.ErrorOutput));
            Assert.Contains("source_row", File.ReadAllText(paths.ErrorOutput));
        }
        finally { folder.Delete(true); }
    }

    private static (string File, string Manifest, string Config, string ErrorOutput) InputFiles(string folder)
    {
        var paths = (File: Path.Combine(folder, "approved.normalized.xlsx"),
            Manifest: Path.Combine(folder, "approved.manifest.json"),
            Config: Path.Combine(folder, "approved.json"),
            ErrorOutput: Path.Combine(folder, "issues.csv"));
        File.WriteAllText(paths.File, "normalized workbook placeholder");
        File.WriteAllText(paths.Manifest, "{}");
        File.WriteAllText(paths.Config, "{}");
        return paths;
    }

    private static string[] ImportArgs(string file, string manifest, string config, string errorOutput)
        => ["teacher-actual-more-than-basic-hours", "import", "--file", file,
            "--manifest", manifest, "--config", config, "--target", "json",
            "--error-output", errorOutput];

    private static TeacherActualMoreThanBasicHoursSourceRow Tech(int row, string rank,
        string school, string department, string a, string b, string c, string d)
        => new(row, ["113", "下", "公立", "技專校院", school, "來源校", "D1", department,
            rank, a, b, c, d], "TVEDB");

    private static TeacherActualMoreThanBasicHoursSourceRow Moe(int row, string school,
        string a, string b, string c, string d)
        => new(row, ["113", "2", school, "來源校", "D1", "來源系", "講師", a, b, c, d], "MOE");

    private static List<TeacherActualMoreThanBasicHoursTargetRow> Four(string key)
        => Enumerable.Range(1, 4).Select(reason => new TeacherActualMoreThanBasicHoursTargetRow(
            1, "00001F02B421", "MOE", "0007", key, "D1", "來源系", "Lecturer",
            reason, reason, "N")).ToList();

    private static string Manifest() => """
        {"schema":"ipweb.teacher.normalized-sheet.v1",
         "configId":"teacher-actual-more-than-basic-hours-114-tvedb",
         "sourceSha256":"5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
         "sourceSheet":"教20-1","configSha256":"mapping-sha","outputSha256":"flat-sha",
         "validationReportSha256":"report-sha","dataRowCount":5456,
         "sourceRowMapping":{"kind":"contiguous","sourceStartRow":8,"outputStartRow":2,"count":5456}}
        """;

    private static string Report() => """
        {"schema":"ipweb.teacher.normalization-validation.v1","success":true,"checks":[{"passed":true}]}
        """;
}
