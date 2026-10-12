using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeNotRehireReasonsContractTests
{
    private readonly TeacherPartTimeNotRehireReasonsContractBoundary _boundary = new();

    [Fact]
    public void T16_RED_01_approved_114_flat_source_is_accepted()
        => Assert.True(_boundary.VerifyNormalizedContract(
            TeacherPartTimeNotRehireReasonsContractBoundary.ApprovedSourceSha,
            TeacherPartTimeNotRehireReasonsContractBoundary.ConfigId, "工作表1",
            TeacherPartTimeNotRehireReasonsContractBoundary.Headers, 2, 147));

    [Theory]
    [InlineData("source")]
    [InlineData("sheet")]
    [InlineData("row_count")]
    [InlineData("header")]
    public void T16_RED_02_wrong_source_sheet_row_count_or_header_rejects(string defect)
    {
        var headers = TeacherPartTimeNotRehireReasonsContractBoundary.Headers.ToArray();
        if (defect == "header") headers[6] = "公告專用理由";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            defect == "source" ? "wrong" : TeacherPartTimeNotRehireReasonsContractBoundary.ApprovedSourceSha,
            TeacherPartTimeNotRehireReasonsContractBoundary.ConfigId,
            defect == "sheet" ? "114-教16" : "工作表1", headers, 2,
            defect == "row_count" ? 146 : 147));
    }

    [Fact]
    public void T16_RED_03_each_school_expands_18_reason_codes_and_preserves_zero()
    {
        var targets = _boundary.Shape(Source(2), "0000000AD147");
        Assert.Equal(18, targets.Count);
        Assert.Equal(Enumerable.Range(1, 18).Select(n => n.ToString()), targets.Select(x => x.Reason));
        Assert.Equal([3, 2], targets.Take(2).Select(x => x.Count));
        Assert.All(targets.Skip(2), x => Assert.Equal(0, x.Count));
        Assert.All(targets, x =>
        {
            Assert.Equal(1, x.SerialNumber);
            Assert.Equal(114, x.Year);
            Assert.Equal("MOE", x.DataSource);
            Assert.Equal("0000000AD147", x.UniversityKey);
            Assert.Equal("N", x.Active);
        });
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(6, "1.5")]
    [InlineData(7, "-1")]
    [InlineData(8, "2147483648")]
    [InlineData(5, "9")]
    public void T16_RED_04_bad_integer_or_total_rejects_with_original_row_and_column(int column, string value)
    {
        var row = Source(19);
        var cells = row.OriginalCells.ToArray();
        cells[column] = value;
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.Shape(row with { OriginalCells = cells }, "0000000AD147"));
        Assert.Contains("19", ex.Message);
        Assert.Contains(TeacherPartTimeNotRehireReasonsContractBoundary.Headers[column], ex.Message);
    }

    [Fact]
    public void T16_RED_05_duplicate_school_source_is_rejected()
    {
        var row = Source(2);
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [row, row with { OriginalRowNumber = 3 }],
            new Dictionary<string, string> { ["1001"] = "0000000AD147" }));
    }

    [Fact]
    public void T16_RED_06_missing_school_reference_is_rejected_with_original_row()
    {
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.ReconcileSources([Source(19)], new Dictionary<string, string>()));
        Assert.Contains("19", ex.Message);
    }

    [Fact]
    public void T16_RED_07_same_count_ignores_existing_active_y()
    {
        var row = Target();
        Assert.Equal("ignored", _boundary.ClassifyExisting(row, row with { Active = "Y" }));
    }

    [Fact]
    public void T16_RED_08_different_count_rejects_existing_key()
    {
        var row = Target();
        Assert.Equal("rejected", _boundary.ClassifyExisting(row, row with { Count = 4 }));
    }

    [Fact]
    public void T16_RED_09_old_key_conflict_blocks_current_key_and_names_both_keys()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.EnsureNoOldKeyConflict(
            "0007", "00001820B2E6", new Dictionary<string, int> { ["0000000A4983"] = 18 }));
        Assert.Contains("0000000A4983", ex.Message);
        Assert.Contains("00001820B2E6", ex.Message);
        Assert.Contains("18", ex.Message);
    }

    [Fact]
    public void T16_RED_10_no_old_key_allows_current_key()
        => Assert.True(_boundary.EnsureNoOldKeyConflict(
            "0007", "00001820B2E6", new Dictionary<string, int>()));

    [Fact]
    public void T16_RED_11_issue_csv_has_original_row_school_column_value_reason()
    {
        var csv = _boundary.ProjectIssuesCsv(
            [new TeacherPartTimeNotRehireIssue(19, "1001", "總計", "9", "與理由和不符")]);
        Assert.Contains("source_row,university_id,column_name,raw_value,reason", csv);
        Assert.Contains("19,1001,總計,9,與理由和不符", csv);
    }

    [Fact]
    public void T16_RED_12_manifest_and_report_with_all_hashes_and_row_map_are_accepted()
        => Assert.True(_boundary.VerifyArtifactContract(Manifest(2), ValidReport,
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 147).ToArray()));

    [Theory]
    [InlineData("sourceSha256")]
    [InlineData("configSha256")]
    [InlineData("outputSha256")]
    [InlineData("validationReportSha256")]
    public void T16_RED_13_each_artifact_hash_mismatch_is_rejected(string field)
    {
        var manifest = JsonNode.Parse(Manifest(2))!;
        manifest[field] = "wrong-hash";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            manifest.ToJsonString(), ValidReport, "config-hash", "output-hash", "report-hash",
            Enumerable.Range(2, 147).ToArray()));
    }

    [Fact]
    public void T16_RED_14_bad_original_row_map_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(3), ValidReport, "config-hash", "output-hash", "report-hash",
            Enumerable.Range(2, 147).ToArray()));

    [Fact]
    public void T16_RED_15_failed_conversion_report_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(2), "{\"success\":false,\"checks\":[{\"passed\":false}]}",
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 147).ToArray()));

    private static TeacherPartTimeNotRehireSourceRow Source(int row)
    {
        var reasons = Enumerable.Repeat("0", 18).ToArray();
        reasons[0] = "3";
        reasons[1] = "2";
        return new TeacherPartTimeNotRehireSourceRow(row,
            ["114", "私立", "一般大學", "1001", "東海大學", "5", .. reasons]);
    }

    private static TeacherPartTimeNotRehireTargetRow Target()
        => new(1, 114, "MOE", "1001", "0000000AD147", "1", 3, "N");

    private static string Manifest(int firstSourceRow)
        => JsonSerializer.Serialize(new
        {
            schema = "ipweb.teacher.normalized-sheet.v1",
            configId = TeacherPartTimeNotRehireReasonsContractBoundary.ConfigId,
            sourceSha256 = TeacherPartTimeNotRehireReasonsContractBoundary.ApprovedSourceSha,
            sourceSheet = "工作表1", dataRowCount = 147,
            configSha256 = "config-hash", outputSha256 = "output-hash",
            validationReportSha256 = "report-hash",
            sourceRowMapping = new { kind = "contiguous", sourceStartRow = firstSourceRow,
                outputStartRow = 2, count = 147 }
        });

    private const string ValidReport = "{\"success\":true,\"checks\":[{\"passed\":true}]}";
}
