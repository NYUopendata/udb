using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherWorkingAfterRetirementContractTests
{
    private readonly TeacherWorkingAfterRetirementContractBoundary _boundary = new();

    [Fact]
    public void T14_RED_01_approved_source_requires_exact_sheet_headers_and_count()
        => Assert.True(_boundary.VerifyNormalizedContract(
            TeacherWorkingAfterRetirementContractBoundary.ApprovedSourceSha,
            "teacher-working-after-retirement-114-moe", "工作表1",
            TeacherWorkingAfterRetirementContractBoundary.Headers, 2, 100));

    [Fact]
    public void T14_RED_02_wrong_source_sha_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            "wrong", "teacher-working-after-retirement-114-moe", "工作表1",
            TeacherWorkingAfterRetirementContractBoundary.Headers, 2, 100));

    [Fact]
    public void T14_RED_02b_wrong_header_is_rejected()
    {
        var headers = TeacherWorkingAfterRetirementContractBoundary.Headers.ToArray();
        headers[7] = "再任專任職員人數";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            TeacherWorkingAfterRetirementContractBoundary.ApprovedSourceSha,
            "teacher-working-after-retirement-114-moe", "工作表1", headers, 2, 100));
    }

    [Fact]
    public void T14_RED_03_source_expands_three_positions_and_preserves_values()
    {
        var rows = _boundary.Shape(Source(2), "0000000AD147");
        Assert.Equal(3, rows.Count);
        Assert.Equal(["regular", "vocational", "research"], rows.Select(x => x.Position));
        Assert.Equal([3, 2, 0], rows.Select(x => x.Count));
        Assert.All(rows, x =>
        {
            Assert.Equal(114, x.Year);
            Assert.Equal(1, x.SerialNumber);
            Assert.Equal("MOE", x.DataSource);
            Assert.Equal("0000000AD147", x.UniversityKey);
            Assert.Equal("N", x.Active);
        });
    }

    [Fact]
    public void T14_RED_04_zero_counts_still_expand_three_positions()
    {
        var row = Source(3, "1002", "0", "0", "0", "0");
        var rows = _boundary.Shape(row, "0000000ADAC1");
        Assert.Equal(3, rows.Count);
        Assert.All(rows, x => Assert.Equal(0, x.Count));
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(6, "1.5")]
    [InlineData(7, "-1")]
    [InlineData(8, "2147483648")]
    [InlineData(5, "9")]
    public void T14_RED_05_invalid_count_or_subtotal_rejects_with_original_row_and_column(
        int column, string value)
    {
        var row = Source(19);
        var cells = row.OriginalCells.ToArray();
        cells[column] = value;
        var ex = Assert.Throws<TeacherWorkingAfterRetirementValidationException>(() =>
            _boundary.Shape(row with { OriginalCells = cells }, "0000000AD147"));
        Assert.Equal(19, Assert.Single(ex.SourceRows).OriginalRowNumber);
        Assert.Contains(TeacherWorkingAfterRetirementContractBoundary.Headers[column], ex.Message);
    }

    [Fact]
    public void T14_RED_06_duplicate_school_in_source_rejects_whole_batch()
    {
        var row = Source(2);
        Assert.Throws<TeacherWorkingAfterRetirementValidationException>(() =>
            _boundary.ReconcileSources([row, row with { OriginalRowNumber = 3 }],
                new Dictionary<string, string> { ["1001"] = "0000000AD147" }));
    }

    [Fact]
    public void T14_RED_07_missing_university_reference_rejects_source_row()
    {
        var row = Source(19);
        var ex = Assert.Throws<TeacherWorkingAfterRetirementValidationException>(() =>
            _boundary.ReconcileSources([row], new Dictionary<string, string>()));
        Assert.Equal(19, Assert.Single(ex.SourceRows).OriginalRowNumber);
    }

    [Fact]
    public void T14_RED_08_same_business_count_ignores_existing_active_y()
    {
        var incoming = Target();
        Assert.Equal("ignored", _boundary.ClassifyExisting(incoming, incoming with { Active = "Y" }));
    }

    [Fact]
    public void T14_RED_09_different_count_rejects_existing_business_key()
    {
        var incoming = Target();
        Assert.Equal("rejected", _boundary.ClassifyExisting(incoming,
            incoming with { Count = incoming.Count + 1, Active = "Y" }));
    }

    [Fact]
    public void T14_RED_10_manifest_checks_all_hashes_and_original_row_mapping()
        => Assert.True(_boundary.VerifyArtifactContract(Manifest(2), ValidReport,
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 100).ToArray()));

    [Theory]
    [InlineData("sourceSha256")]
    [InlineData("configSha256")]
    [InlineData("outputSha256")]
    [InlineData("validationReportSha256")]
    public void T14_RED_10b_each_manifest_hash_mismatch_is_rejected(string field)
    {
        var manifest = JsonNode.Parse(Manifest(2))!;
        manifest[field] = "wrong-hash";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            manifest.ToJsonString(), ValidReport, "config-hash", "output-hash", "report-hash",
            Enumerable.Range(2, 100).ToArray()));
    }

    [Fact]
    public void T14_RED_11_manifest_bad_original_row_mapping_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(3), ValidReport, "config-hash", "output-hash", "report-hash",
            Enumerable.Range(2, 100).ToArray()));

    [Fact]
    public void T14_RED_12_failed_conversion_report_is_rejected()
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            Manifest(2), "{\"success\":false,\"checks\":[{\"passed\":false}]}",
            "config-hash", "output-hash", "report-hash", Enumerable.Range(2, 100).ToArray()));

    [Fact]
    public void T14_RED_13_issue_contains_original_nine_cells_row_and_reason()
    {
        var json = _boundary.ProjectIssues([Source(19)], "小計不符");
        Assert.Contains("\"OriginalRowNumber\":19", json);
        Assert.Contains("1001", json);
        Assert.Contains("小計不符", json);
        Assert.Contains("東海大學", json);
    }

    private static TeacherWorkingAfterRetirementSourceRow Source(int row,
        string school = "1001", string subtotal = "5", string regular = "3",
        string vocational = "2", string research = "0")
        => new(row, ["114", "私立", "一般大學", school, "東海大學",
            subtotal, regular, vocational, research]);

    private static TeacherWorkingAfterRetirementTargetRow Target()
        => new(1, 114, "MOE", "1001", "0000000AD147", "regular", 3, "N");

    private static string Manifest(int firstSourceRow)
        => JsonSerializer.Serialize(new
        {
            schema = "ipweb.teacher.normalized-sheet.v1",
            configId = "teacher-working-after-retirement-114-moe",
            sourceSha256 = TeacherWorkingAfterRetirementContractBoundary.ApprovedSourceSha,
            sourceSheet = "工作表1", dataRowCount = 100,
            configSha256 = "config-hash", outputSha256 = "output-hash",
            validationReportSha256 = "report-hash",
            sourceRowMapping = new { kind = "contiguous", sourceStartRow = firstSourceRow,
                outputStartRow = 2, count = 100 }
        });

    private const string ValidReport = "{\"success\":true,\"checks\":[{\"passed\":true}]}";
}
