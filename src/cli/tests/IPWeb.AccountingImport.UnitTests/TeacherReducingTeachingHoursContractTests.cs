using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherReducingTeachingHoursContractTests
{
    private readonly TeacherReducingTeachingHoursContractBoundary _boundary = new();
    private static readonly string[] Headers = ["學年度", "學期", "學校代碼", "學校名稱",
        "學系代碼", "學系名稱", "聘書職級", "兼任行政職或執行專案計畫", "論文指導教授",
        "教學、研究、服務績效卓著者", "新進或擔任客、講座", "課程安排因素",
        "申請休假、進修或研究等", "借調或合聘教師", "其他"];

    [Theory]
    [InlineData("nvarchar", 300, true)]
    [InlineData("varchar", 150, false)]
    [InlineData("nvarchar", 200, false)]
    public void T21_CHANGE_01_target_department_storage_must_preserve_unicode(
        string sqlType, int maxLengthBytes, bool expected)
        => Assert.Equal(expected, _boundary.IsUnicodeDepartmentStorage(sqlType, maxLengthBytes));

    [Fact]
    public void T21_CHANGE_02_department_name_keeps_compatibility_codepoints()
    {
        var source = Source("TVEDB", 1172, "113", "下", "1041", "副教授");
        var cells = source.OriginalCells.ToArray();
        cells[5] = " 半導體材料與製程學士學位學程 ";
        var row = Assert.Single(_boundary.Shape(source with { OriginalCells = cells },
            "00001F02B421", "CURRENT-KEY1"), x => x.Reasons == 1);
        Assert.Equal("半導體材料與製程學士學位學程", row.DepartmentName);
        Assert.Contains('\uf9be', row.DepartmentName);
    }

    [Theory]
    [InlineData("5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec",
        "teacher-reducing-teaching-hours-114-tvedb", "教21-1", 8, 4208)]
    [InlineData("fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4",
        "teacher-reducing-teaching-hours-114-moe", "Sheet1", 2, 7404)]
    public void T21_RED_01_approved_flat_source_contract_accepts(
        string sha, string id, string sheet, int first, int count)
        => Assert.True(_boundary.VerifyNormalizedContract(sha, id, sheet, Headers, first, count));

    [Theory]
    [InlineData("wrong-sha", "teacher-reducing-teaching-hours-114-moe", "Sheet1", 2, 7404)]
    [InlineData("fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4",
        "teacher-reducing-teaching-hours-114-moe", "Wrong", 2, 7404)]
    public void T21_RED_02_wrong_source_or_sheet_rejects(
        string sha, string id, string sheet, int first, int count)
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            sha, id, sheet, Headers, first, count));

    [Fact]
    public void T21_RED_03_manifest_hashes_and_full_row_lineage_accept()
    {
        const string manifest = """{"schema":"ipweb.teacher.normalized-sheet.v1","sourceSha256":"fe51bae69b850832f1e7c19c1825c530aba3d5e56b7da3fb6b32473f7b380fd4","sourceSheet":"Sheet1","configId":"teacher-reducing-teaching-hours-114-moe","configSha256":"mapping-sha","outputSha256":"flat-sha","validationReportSha256":"report-sha","dataRowCount":7404,"sourceRowMapping":{"kind":"contiguous","sourceStartRow":2,"outputStartRow":2,"count":7404}}""";
        const string report = """{"schema":"ipweb.teacher.normalization-validation.v1","success":true,"checks":[{"passed":true}]}""";
        Assert.True(_boundary.VerifyArtifactContract(manifest, report,
            "mapping-sha", "flat-sha", "report-sha", Enumerable.Range(2, 7404).ToArray()));
    }

    [Theory]
    [InlineData("TVEDB", "113", "下", "0022", "副教授", "Associate Prof")]
    [InlineData("MOE", "113", "2", "1085", "講師", "lecturer")]
    public void T21_RED_04_one_source_row_shapes_eight_reasons_and_rank(
        string source, string year, string semester, string school, string rank, string expectedClass)
    {
        var rows = _boundary.Shape(Source(source, 12, year, semester, school, rank),
            "00001F02B421", "CURRENT-KEY1");
        Assert.Equal(8, rows.Count);
        Assert.Equal(Enumerable.Range(1, 8), rows.Select(x => x.Reasons));
        Assert.Equal([4.5m, 0m, 3m, 0m, 0m, 0m, 0m, 0m], rows.Select(x => x.Hours).ToArray());
        Assert.All(rows, x => Assert.Equal((source, "00001F02B421", "CURRENT-KEY1", expectedClass, "N"),
            (x.DataSource, x.PeriodKey, x.UniversityKey, x.Class, x.Active)));
    }

    [Fact]
    public void T21_RED_05_float_representation_only_canonicalizes_to_two_decimals()
    {
        var row = Source("MOE", 20, "113", "2", "1085", "教授");
        var cells = row.OriginalCells.ToArray();
        cells[7] = "4.220000000000001";
        var shaped = _boundary.Shape(row with { OriginalCells = cells }, "00001F02B421", "CURRENT-KEY1");
        Assert.NotEmpty(shaped);
        Assert.Equal(4.22m, shaped[0].Hours);
    }

    [Theory]
    [InlineData("4.221")]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("NaN")]
    public void T21_RED_06_true_excess_precision_blank_negative_and_text_reject_with_row(string bad)
    {
        var row = Source("MOE", 39, "113", "2", "1085", "教授");
        var cells = row.OriginalCells.ToArray();
        cells[7] = bad;
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            row with { OriginalCells = cells }, "00001F02B421", "CURRENT-KEY1"));
        Assert.Contains("39", ex.Message);
    }

    [Fact]
    public void T21_RED_07_missing_school_reference_rejects_entire_batch()
    {
        var row = Source("TVEDB", 8, "113", "下", "0022", "副教授");
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [row], new Dictionary<string, string> { ["113:2"] = "00001F02B421" },
            new Dictionary<string, string>()));
        Assert.Contains("8", ex.Message);
    }

    [Fact]
    public void T21_RED_08_duplicate_source_department_rank_rejects()
    {
        var row = Source("MOE", 2, "113", "2", "1085", "教授");
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [row, row with { OriginalRowNumber = 3 }],
            new Dictionary<string, string> { ["113:2"] = "00001F02B421" },
            new Dictionary<string, string> { ["1085"] = "CURRENT-KEY1" }));
    }

    [Fact]
    public void T21_GREEN_08_target_key_catches_school_label_and_department_whitespace_variants()
    {
        var row = Source("MOE", 2, "113", "2", "1085", "教授");
        var variant = row.OriginalCells.ToArray();
        variant[3] = "另一個校名";
        variant[5] = " 生物醫學研究所 ";
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [row, row with { OriginalRowNumber = 3, OriginalCells = variant }],
            new Dictionary<string, string> { ["113:2"] = "00001F02B421" },
            new Dictionary<string, string> { ["1085"] = "CURRENT-KEY1" }));
        Assert.Contains("來源鍵", ex.Message);
    }

    [Fact]
    public void T21_GREEN_08_tvedb_subtotal_mismatch_retains_full_original_row()
    {
        var flat = Source("TVEDB", 8, "113", "下", "0022", "副教授").OriginalCells;
        var raw = new[] { flat[0], flat[1], "公立", "技專校院", flat[2], flat[3], flat[4],
            flat[5], flat[6], "999", flat[7], flat[8], flat[9], flat[10], flat[11],
            flat[12], flat[13], flat[14] };
        var source = new TeacherReducingTeachingHoursSourceRow(8, "TVEDB", raw, flat);
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.Shape(source, "00001F02B421", "CURRENT-KEY1"));
        Assert.Equal(raw, Assert.Single(TeacherReducingTeachingHoursValidationError.Issues(ex)!).OriginalCells);
    }

    [Theory]
    [InlineData("same", "ignored")]
    [InlineData("different", "rejected")]
    [InlineData("missing_reason", "rejected")]
    [InlineData("both_keys", "rejected")]
    public void T21_RED_09_existing_complete_group_policy(string state, string expected)
    {
        var incoming = TargetRows("CURRENT-KEY1");
        var old = state is "same" or "different" or "missing_reason" or "both_keys"
            ? TargetRows("OLD-KEY-0001") : [];
        if (state == "different") old[0] = old[0] with { Hours = 99m };
        if (state == "missing_reason") old.RemoveAt(7);
        var current = state == "both_keys" ? TargetRows("CURRENT-KEY1") : [];
        Assert.Equal(expected, _boundary.ClassifyExistingGroup(incoming, old, current));
    }

    [Fact]
    public void T21_RED_10_issue_csv_retains_every_original_cell()
    {
        var original = new[] { "Y113", "S2", "CODE1085", "SCHOOL", "DEP05199001", "DEPARTMENT",
            "RANK", "BAD_HOUR", "R2", "R3", "R4", "R5", "R6", "R7", "R8" };
        var csv = _boundary.ProjectIssuesCsv([new(39, "MOE", "1085", Headers[7], "bad", "非數", original)]);
        Assert.Contains("source_row", csv);
        foreach (var cell in original) Assert.Contains(cell, csv);
    }

    private static TeacherReducingTeachingHoursSourceRow Source(string source, int row,
        string year, string semester, string code, string rank)
        => new(row, source, [year, semester, code, "學校", "05199001", "生物醫學研究所",
            rank, "4.5", "0", "3", "0", "0", "0", "0", "0"]);

    private static List<TeacherReducingTeachingHoursTargetRow> TargetRows(string universityKey)
        => Enumerable.Range(1, 8).Select(reason => new TeacherReducingTeachingHoursTargetRow(
            1, "00001F02B421", "MOE", "1085", universityKey, "05199001",
            "生物醫學研究所", "Prof", reason, reason == 1 ? 4.5m : 0m, "Y")).ToList();
}
