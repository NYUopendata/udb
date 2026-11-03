using System.Text.Json;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeHourlyFareContractTests
{
    private readonly TeacherPartTimeHourlyFareContractBoundary _boundary = new();

    [Theory]
    [InlineData(TeacherPartTimeHourlyFareContractBoundary.TvedbSha,
        "teacher-part-time-hourly-fare-114-tvedb", "工作表2", 114)]
    [InlineData(TeacherPartTimeHourlyFareContractBoundary.HedbSha,
        "teacher-part-time-hourly-fare-114-hedb", "工作表1", 84)]
    public void T13_RED_01_approved_sources_require_exact_sheet_headers_and_count(
        string sha, string id, string sheet, int count)
        => Assert.True(_boundary.VerifyNormalizedContract(sha, id, sheet,
            TeacherPartTimeHourlyFareContractBoundary.Headers, 2, count));

    [Fact]
    public void T13_RED_02_wrong_source_sha_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            "wrong", "teacher-part-time-hourly-fare-114-tvedb", "工作表2",
            TeacherPartTimeHourlyFareContractBoundary.Headers, 2, 114));

    [Fact]
    public void T13_RED_03_tvedb_source_expands_four_ranks_and_preserves_dash_and_date_width()
    {
        var rows = _boundary.Shape(Source("tvedb", 2, "1018", "日間", "-", "2025-02-01"),
            "period-114-1", "000000001018");
        Assert.Equal(4, rows.Count);
        Assert.Equal(["Prof.", "A.P.", "Asst.Prof.", "lecturer"], rows.Select(x => x.Rank));
        Assert.Equal([1070, 920, 855, 780], rows.Select(x => x.Salary));
        Assert.All(rows, x =>
        {
            Assert.Equal("TVEDB", x.DataSource);
            Assert.Equal("Day", x.Timings);
            Assert.Equal("-", x.SameAsPublicUniversity);
            Assert.Equal("114/02/01", x.Date);
            Assert.Equal("N", x.Active);
            Assert.Equal("Y", x.HaveData);
        });
    }

    [Fact]
    public void T13_RED_04_hedb_source_maps_flag_and_strips_date_note()
    {
        var rows = _boundary.Shape(Source("hedb", 2, "1001", "夜間", "否",
            "2025/8/1(已上傳相關規定檔案)"), "period-114-1", "000000001001");
        Assert.Equal(4, rows.Count);
        Assert.All(rows, x =>
        {
            Assert.Equal("HEDB", x.DataSource);
            Assert.Equal("Night", x.Timings);
            Assert.Equal("N", x.SameAsPublicUniversity);
            Assert.Equal("114/8/1", x.Date);
        });
    }

    [Fact]
    public void First_open_parenthesis_removes_all_following_date_explanation()
    {
        var rows = _boundary.Shape(Source("hedb", 9, "1001", "日間", "是",
            "2025/8/1(第一次說明)(第二次說明)"), "period-114-1", "000000001001");
        Assert.All(rows, x => Assert.Equal("114/8/1", x.Date));
    }

    [Theory]
    [InlineData(7, "")]
    [InlineData(8, "not-an-integer")]
    public void T13_RED_05_invalid_salary_rejects_with_original_row(int column, string value)
    {
        var source = Source("tvedb", 19, "1018", "日間", "-", "2025-02-01");
        var cells = source.OriginalCells.ToArray();
        cells[column] = value;
        var error = Assert.Throws<TeacherPartTimeHourlyFareValidationException>(() =>
            _boundary.Shape(source with { OriginalCells = cells }, "period-114-1", "000000001018"));
        Assert.Equal(19, Assert.Single(error.SourceRows).OriginalRowNumber);
    }

    [Theory]
    [InlineData("wrong-date")]
    [InlineData("2025/2/30")]
    [InlineData("2025/01/01 extra-long-date")]
    public void T13_RED_06_invalid_date_rejects_with_original_row(string value)
    {
        var source = Source("hedb", 11, "1001", "日間", "是", value);
        var error = Assert.Throws<TeacherPartTimeHourlyFareValidationException>(() =>
            _boundary.Shape(source, "period-114-1", "000000001001"));
        Assert.Equal(11, Assert.Single(error.SourceRows).OriginalRowNumber);
    }

    [Fact]
    public void T13_RED_07_duplicate_business_key_in_source_rejects_whole_batch()
    {
        var row = Source("tvedb", 2, "1018", "日間", "-", "2025-02-01");
        Assert.Throws<TeacherPartTimeHourlyFareValidationException>(() =>
            _boundary.ReconcileSources([row, row with { OriginalRowNumber = 3 }],
                "period-114-1", new Dictionary<string, string> { ["1018"] = "000000001018" }));
    }

    [Fact]
    public void T13_RED_08_same_business_values_ignore_existing_active_y()
    {
        var incoming = Target();
        Assert.Equal("ignored", _boundary.ClassifyExisting(incoming, incoming with { Active = "Y" }));
    }

    [Fact]
    public void T13_RED_09_different_salary_rejects_existing_key()
    {
        var incoming = Target();
        Assert.Equal("rejected", _boundary.ClassifyExisting(incoming,
            incoming with { Salary = incoming.Salary + 1, Active = "Y" }));
    }

    [Fact]
    public void T13_RED_10_manifest_checks_all_hashes_and_original_row_mapping()
        => Assert.True(_boundary.VerifyArtifactContract("tvedb", Manifest("output-hash", 2), ValidReport,
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 114).ToArray()));

    [Fact]
    public void T13_RED_11_manifest_bad_row_mapping_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            "tvedb", Manifest("output-hash", 3), ValidReport,
            "config-hash", "output-hash", "report-hash",
            Enumerable.Range(2, 114).ToArray()));

    [Fact]
    public void T13_RED_13_failed_conversion_report_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            "tvedb", Manifest("output-hash", 2), "{\"success\":false,\"checks\":[{\"passed\":false}]}",
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 114).ToArray()));

    [Fact]
    public void T13_RED_12_issue_preserves_all_eleven_source_cells_and_row_number()
    {
        var source = Source("hedb", 11, "1001", "夜間", "否", "2025/8/1(已上傳相關規定檔案)");
        var json = _boundary.ProjectIssues([source], "薪額無效");
        Assert.Contains("\"OriginalRowNumber\":11", json);
        Assert.Contains("1001", json);
        Assert.Contains("薪額無效", json);
        Assert.Contains("2025/8/1(已上傳相關規定檔案)", json);
    }

    private static TeacherPartTimeHourlyFareSourceRow Source(string id, int row, string school,
        string timing, string same, string date)
        => new(id, row, ["114", "上", school, "來源學校", timing, same, date,
            "1070", "920", "855", "780"]);

    private static TeacherPartTimeHourlyFareTargetRow Target()
        => new("period-114-1", "TVEDB", "1018", "000000001018", "Day", "-",
            "114/02/01", "Prof.", 1070, "Y", "N", 1);

    private static string Manifest(string outputHash, int firstSourceRow)
        => JsonSerializer.Serialize(new
        {
            schema = "ipweb.teacher.normalized-sheet.v1",
            configId = "teacher-part-time-hourly-fare-114-tvedb",
            sourceSha256 = TeacherPartTimeHourlyFareContractBoundary.TvedbSha,
            sourceSheet = "工作表2", dataRowCount = 114,
            configSha256 = "config-hash", outputSha256 = outputHash,
            validationReportSha256 = "report-hash",
            sourceRowMapping = new { kind = "contiguous", sourceStartRow = firstSourceRow,
                outputStartRow = 2, count = 114 }
        });

    private const string ValidReport = "{\"success\":true,\"checks\":[{\"passed\":true}]}";
}
