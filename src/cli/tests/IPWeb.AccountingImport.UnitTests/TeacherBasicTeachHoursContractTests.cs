using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Teacher;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherBasicTeachHoursContractTests
{
    private readonly TeacherBasicTeachHoursContractBoundary _boundary = new();

    [Theory]
    [InlineData("TVEDB", "5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
        "teacher-basic-teach-hours-114-tvedb", "教19", 6, 147)]
    [InlineData("MOE", "f576f80fad35e4fad230f3ac283d4db82276486315d582807df0307b3fe80539",
        "teacher-basic-teach-hours-114-moe", "工作表2", 2, 149)]
    public void T19_RED_01_approved_source_and_flat_contract_are_accepted(
        string source, string approvedSha, string approvedConfig, string approvedSheet,
        int firstRow, int rowCount)
    {
        var approvedHeaders = source == "TVEDB"
            ? new[] { "學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱",
                "教授", "副教授", "助理教授", "講師" }
            : new[] { "學年度", "學期", "學校代碼", "學校名稱",
                "教授", "副教授", "助理教授", "講師" };
        Assert.True(_boundary.VerifyNormalizedContract(approvedSha, approvedConfig, approvedSheet,
            approvedHeaders, firstRow, rowCount));
    }

    [Theory]
    [InlineData("sha")]
    [InlineData("sheet")]
    [InlineData("header")]
    [InlineData("row_count")]
    public void T19_RED_02_wrong_source_or_format_rejects(string defect)
    {
        var p = Parameters("TVEDB");
        var headers = p.Headers.ToArray();
        if (defect == "header") headers[6] = "錯欄";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            defect == "sha" ? "wrong" : p.Sha, p.Config,
            defect == "sheet" ? "工作表1" : p.Sheet, headers,
            p.FirstRow, defect == "row_count" ? p.Count - 1 : p.Count));
    }

    [Fact]
    public void T19_RED_03_manifest_report_hashes_and_original_rows_are_verified()
        => Assert.True(_boundary.VerifyArtifactContract(Manifest(), Report(),
            "mapping-sha", "flat-sha", "report-sha", Enumerable.Range(6, 147).ToArray()));

    [Theory]
    [InlineData("mapping")]
    [InlineData("flat")]
    [InlineData("report")]
    [InlineData("lineage")]
    public void T19_RED_04_tampered_artifact_or_source_lineage_rejects(string defect)
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(), Report(), defect == "mapping" ? "bad" : "mapping-sha",
            defect == "flat" ? "bad" : "flat-sha",
            defect == "report" ? "bad" : "report-sha",
            defect == "lineage" ? Enumerable.Range(7, 147).ToArray()
                : Enumerable.Range(6, 147).ToArray()));

    [Theory]
    [InlineData("TVEDB", "113", "下", "00001F02B421", "0022")]
    [InlineData("MOE", "113", "2", "00001F02B421", "1085")]
    public void T19_RED_05_each_original_row_shapes_four_classes_with_lecturer(
        string source, string year, string semester, string period, string school)
    {
        var result = _boundary.Shape(Source(source, 18, year, semester, school), period, "CURRENT-KEY1");
        Assert.Equal(4, result.Count);
        Assert.Equal(["Prof", "Associate Prof", "Assistant Prof", "Lecturer"],
            result.Select(x => x.Class).ToArray());
        Assert.Equal([8m, 9m, 9m, 10.5m], result.Select(x => x.Hours).ToArray());
        Assert.All(result, x => Assert.Equal((source, period, "CURRENT-KEY1", "N"),
            (x.DataSource, x.PeriodKey, x.UniversityKey, x.Active)));
    }

    [Theory]
    [InlineData("112", "下")]
    [InlineData("114", "下")]
    public void T19_RED_06_unapproved_period_rejects_with_original_row(string year, string semester)
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            Source("TVEDB", 26, year, semester, "0022"), "PERIOD-KEY01", "CURRENT-KEY1"));
        Assert.Contains("26", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("—")]
    [InlineData("10.123")]
    [InlineData("123456789.00")]
    public void T19_RED_07_blank_text_excess_scale_or_precision_rejects(string badHour)
    {
        var row = Source("MOE", 39, "113", "2", "1085");
        var cells = row.OriginalCells.ToArray();
        cells[7] = badHour;
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            row with { OriginalCells = cells }, "PERIOD-KEY01", "CURRENT-KEY1"));
        Assert.Contains("39", ex.Message);
        Assert.Contains("講師", ex.Message);
    }

    [Fact]
    public void T19_RED_08_duplicate_source_period_school_rejects()
    {
        var first = Source("MOE", 2, "113", "2", "1085");
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [first, first with { OriginalRowNumber = 3 }], Periods(), Schools()));
    }

    [Theory]
    [InlineData("period")]
    [InlineData("school")]
    public void T19_RED_09_missing_reference_rejects_with_original_row(string missing)
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [Source("TVEDB", 61, "113", "下", "0022")],
            missing == "period" ? new Dictionary<string, string>() : Periods(),
            missing == "school" ? new Dictionary<string, string>() : Schools()));
        Assert.Contains("61", ex.Message);
    }

    [Theory]
    [InlineData("same", "ignored")]
    [InlineData("different", "rejected")]
    [InlineData("missing", "inserted")]
    public void T19_RED_10_existing_value_policy_preserves_or_rejects(string state, string expected)
    {
        var incoming = Target();
        var existing = state switch
        {
            "same" => incoming with { Active = "Y" },
            "different" => incoming with { Hours = incoming.Hours + 0.5m },
            _ => null
        };
        Assert.Equal(expected, _boundary.ClassifyExisting(incoming, existing));
    }

    [Fact]
    public void T19_RED_10B_partial_current_key_class_group_rejects_whole_batch()
    {
        var incoming = FourRows("CURRENT-KEY1");
        var existing = incoming.Take(3).ToArray();
        Assert.Equal("rejected", _boundary.ClassifyCurrentKeyGroup(incoming, existing));
    }

    [Theory]
    [InlineData("same", "ignored_legacy_key")]
    [InlineData("different", "rejected")]
    [InlineData("partial", "rejected")]
    [InlineData("both_keys", "rejected")]
    public void T19_RED_11_old_key_group_policy_never_adds_a_duplicate(string state, string expected)
    {
        var incoming = FourRows("CURRENT-KEY1");
        var old = FourRows("OLD-KEY-0001");
        if (state == "different") old[3] = old[3] with { Hours = 12m };
        if (state == "partial") old.RemoveAt(3);
        var current = state == "both_keys" ? FourRows("CURRENT-KEY1") : [];
        Assert.Equal(expected, _boundary.ClassifyOldKeyGroup("0007", incoming, old, current));
    }

    [Theory]
    [InlineData("MOE")]
    [InlineData("TVEDB")]
    public void T19_RED_12_rejected_row_preserves_every_original_cell_in_issue_csv(string source)
    {
        var original = source == "MOE"
            ? new[] { "Y113", "S2", "CODE1085", "NAME_MOE", "PROF8", "ASSOC9", "ASST9", "LECT_BAD" }
            : new[] { "Y113", "S_DOWN", "PUBLIC", "TVEDB_KIND", "CODE0022", "NAME_TVEDB",
                "PROF8", "ASSOC9", "ASST9", "LECT_BAD" };
        var csv = _boundary.ProjectIssuesCsv([new(65, source, source == "MOE" ? "1085" : "0022",
            "講師", "LECT_BAD", "非數", "113|2|school", "", original)]);
        Assert.Contains("source_row", csv);
        Assert.Contains("65", csv);
        Assert.Contains("講師", csv);
        foreach (var cell in original) Assert.Contains(cell, csv);
    }

    [Theory]
    [InlineData("TVEDB")]
    [InlineData("MOE")]
    public void T19_G3_RED_14_forged_flat_cells_and_matching_manifest_checksums_reject(string source)
    {
        IReadOnlyList<IReadOnlyList<string>> alteredFlatCells = source == "TVEDB"
            ? [new[] { "113", "下", "公立", "技專校院", "0022", "某校", "8", "9", "9", "=1+1" }]
            : [new[] { "113", "2", "1085", "某校", "8", "9", "9", "=1+1" }];
        var forgedChecksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(alteredFlatCells.Select(x => x.ToArray()).ToArray(),
                new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping })))).ToLowerInvariant();
        Assert.Throws<InvalidDataException>(() => TeacherBasicTeachHoursImporter.VerifyApprovedDataChecksum(
            source, forgedChecksum, forgedChecksum, forgedChecksum, alteredFlatCells));
    }

    [Fact]
    public void T19_G3_RED_15_issue_csv_formula_prefix_is_inert_and_original_json_is_exact()
    {
        var cells = new[] { "113", "2", "1085", "某校", "8", "9", "9", "=HYPERLINK(\"https://example.invalid\",\"x\")" };
        var csv = _boundary.ProjectIssuesCsv([new(2, "MOE", "1085", "講師", cells[7],
            "+SUM(1,1)", "@conflict", "-1+1", cells)]);
        Assert.Contains("'=HYPERLINK", csv);
        Assert.Contains("'+SUM", csv);
        Assert.Contains("'@conflict", csv);
        Assert.Contains("'-1+1", csv);
        Assert.Contains(JsonSerializer.Serialize(cells).Replace("\"", "\"\"", StringComparison.Ordinal), csv);
    }

    [Theory]
    [InlineData("--help", 0)]
    [InlineData("import", 64)]
    public void T19_RED_13_public_cli_exposes_help_and_rejects_missing_normalized_input(
        string action, int expectedExit)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var actual = TeacherBasicTeachHoursCommand.Run(["teacher-basic-teach-hours", action], output, error);
        Assert.Equal(expectedExit, actual);
    }

    private static (string Sha, string Config, string Sheet, string[] Headers, int FirstRow, int Count)
        Parameters(string source) => source == "TVEDB"
            ? ("5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
               "teacher-basic-teach-hours-114-tvedb", "教19",
               ["學年度", "學期", "設立別", "學校類別", "學校代碼", "學校名稱",
                "教授", "副教授", "助理教授", "講師"], 6, 147)
            : ("f576f80fad35e4fad230f3ac283d4db82276486315d582807df0307b3fe80539",
               "teacher-basic-teach-hours-114-moe", "工作表2",
               ["學年度", "學期", "學校代碼", "學校名稱", "教授", "副教授", "助理教授", "講師"], 2, 149);

    private static TeacherBasicTeachHoursSourceRow Source(string dataSource, int row,
        string year, string semester, string code)
    {
        string[] common = [year, semester, code, "原校名", "8", "9", "9", "10.5"];
        return new(row, dataSource == "TVEDB"
            ? [year, semester, "公立", "技專校院", code, "原校名", "8", "9", "9", "10.5"]
            : common, dataSource);
    }

    private static Dictionary<string, string> Periods() => new() { ["113:2"] = "00001F02B421",
        ["114:1"] = "00002090C5F2" };
    private static Dictionary<string, string> Schools() => new() { ["0022"] = "CURRENT-KEY1",
        ["1085"] = "CURRENT-KEY2" };
    private static TeacherBasicTeachHoursTargetRow Target() => new(1, "00001F02B421", "MOE",
        "1085", "CURRENT-KEY2", "Prof", 8m, "N");
    private static List<TeacherBasicTeachHoursTargetRow> FourRows(string key) =>
    [new(1, "00001F02B421", "MOE", "0007", key, "Prof", 8m, "Y"),
     new(1, "00001F02B421", "MOE", "0007", key, "Associate Prof", 9m, "Y"),
     new(1, "00001F02B421", "MOE", "0007", key, "Assistant Prof", 9m, "Y"),
     new(1, "00001F02B421", "MOE", "0007", key, "Lecturer", 10m, "Y")];

    private static string Manifest() => """
        {"schema":"ipweb.teacher.normalized-sheet.v1","configId":"teacher-basic-teach-hours-114-tvedb",
         "sourceSha256":"5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
         "sourceSheet":"教19","configSha256":"mapping-sha","outputSha256":"flat-sha",
         "validationReportSha256":"report-sha","dataRowCount":147,
         "sourceRowMapping":{"kind":"contiguous","sourceStartRow":6,"outputStartRow":2,"count":147}}
        """;
    private static string Report() => """{"schema":"ipweb.teacher.normalization-validation.v1","success":true,"checks":[{"passed":true}]}""";
}
