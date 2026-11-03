using IPWeb.AccountingImport.Cli.Teacher;
using System.Text.Json;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherUnqualifiedAcadDirectorContractTests
{
    private readonly TeacherUnqualifiedAcadDirectorContractBoundary _boundary = new();

    [Theory]
    [InlineData("423143bdb92ad3ced152f18da30ad567fa9a9c9a4e161e752f4787faa92a563d",
        "teacher-unqualified-acad-director-114-tvedb", "工作表1", 11)]
    [InlineData("0d9a73cf5eb5e3431dffe14fa9df8a166857698cc9e50b5b037551af6302f655",
        "teacher-unqualified-acad-director-114-hedb", "工作表2", 12)]
    public void T12_RED_01_approved_normalized_sources_are_accepted(
        string sha, string id, string sheet, int count)
        => Assert.True(_boundary.VerifyNormalizedContract(sha, id, sheet,
            TeacherUnqualifiedAcadDirectorContractBoundary.Headers, 2, count));

    [Fact]
    public void T12_RED_02_wrong_sha_or_sheet_is_rejected()
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            "wrong", "teacher-unqualified-acad-director-114-hedb", "工作表2",
            TeacherUnqualifiedAcadDirectorContractBoundary.Headers, 2, 12));
    }

    [Theory]
    [InlineData("學術(學院)主管", "Col")]
    [InlineData("學術(系、所、學位學程)主管", "Dept")]
    [InlineData("學術(科)主管", "Div")]
    public void T12_RED_03_manager_type_and_fixed_raw_values_are_shaped(
        string label, string code)
    {
        var target = _boundary.Shape(Source("tvedb", 2, "1083", label, "創新設計學院", ""));
        Assert.Equal("1083", target.UniversityId);
        Assert.Equal("創新設計學院", target.UnitName);
        Assert.Equal(code, target.ManagerType);
        Assert.Equal("MOE", target.DataSource);
        Assert.Equal(1, target.SerialKey);
        Assert.Equal("Y", target.HaveData);
        Assert.Equal("N", target.Active);
        Assert.Equal("", target.Comment);
    }

    [Fact]
    public void T12_RED_04_blank_comment_is_empty_string_and_unknown_manager_is_rejected()
    {
        Assert.Equal("", _boundary.Shape(Source("hedb", 9, "1021",
            "學術(系、所、學位學程)主管", "觀光事業學系", "")).Comment);
        Assert.Throws<TeacherUnqualifiedAcadDirectorValidationException>(() => _boundary.Shape(Source("hedb", 9,
            "1021", "未知類別", "觀光事業學系", "")));
    }

    [Fact]
    public void T12_RED_05_duplicate_natural_key_across_sources_rejects_both_rows()
    {
        Assert.Throws<TeacherUnqualifiedAcadDirectorValidationException>(() => _boundary.ReconcileSources([
            Source("tvedb", 2, "1083", "學術(學院)主管", "創新設計學院", ""),
            Source("hedb", 2, "1083", "學術(學院)主管", "創新設計學院", "")
        ]));
    }

    [Fact]
    public void T12_RED_09_duplicate_natural_key_within_one_source_is_rejected()
    {
        Assert.Throws<TeacherUnqualifiedAcadDirectorValidationException>(() => _boundary.ReconcileSources([
            Source("tvedb", 2, "1083", "學術(學院)主管", "創新設計學院", ""),
            Source("tvedb", 3, "1083", "學術(學院)主管", "創新設計學院", "")
        ]));
    }

    [Theory]
    [InlineData("113", "1083", "創新設計學院")]
    [InlineData("114", "1r08", "創新設計學院")]
    [InlineData("114", "1083", "")]
    public void T12_RED_10_invalid_year_school_code_or_empty_unit_rejects_whole_batch(
        string year, string code, string unit)
    {
        var original = Source("tvedb", 2, code, "學術(學院)主管", unit, "");
        var cells = original.OriginalCells.ToArray();
        cells[0] = year;
        Assert.Throws<TeacherUnqualifiedAcadDirectorValidationException>(() => _boundary.ReconcileSources([
            original with { OriginalCells = cells },
            Source("hedb", 3, "1017", "學術(系、所、學位學程)主管", "資訊管理學系", "現職由代理人擔任")
        ]));
    }

    [Fact]
    public void T12_RED_11_nonempty_comment_change_is_rejected()
    {
        Assert.Equal("rejected", _boundary.ClassifyExisting(
            Target("現職由代理人擔任", "N"),
            Target("不同備註", "Y")));
    }

    [Fact]
    public void T12_RED_12_manifest_source_row_mapping_mismatch_is_rejected()
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            "tvedb", Manifest("same-output-hash", 3), "same-output-hash", [2, 3]));
    }

    [Fact]
    public void T12_RED_13_manifest_output_hash_mismatch_is_rejected()
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(
            "tvedb", Manifest("claimed-output-hash", 2), "actual-output-hash", [2, 3]));
    }

    [Fact]
    public void T12_RED_06_same_business_values_ignore_existing_active_y()
    {
        var target = Target("", "N");
        Assert.Equal("ignored", _boundary.ClassifyExisting(target, target with { Active = "Y" }));
    }

    [Fact]
    public void T12_RED_07_null_comment_is_different_from_empty_string()
    {
        Assert.Equal("rejected", _boundary.ClassifyExisting(Target("", "N"),
            Target(null, "Y")));
    }

    [Fact]
    public void T12_RED_08_issue_preserves_all_eight_source_cells_and_row_number()
    {
        var source = Source("hedb", 2, "1049", "學術(學院)主管", "人文社會學院", "現職由代理人擔任");
        var json = _boundary.ProjectIssues([new(source, "rejected", "來源重鍵", null)]);
        Assert.Contains("人文社會學院", json);
        Assert.Contains("1049", json);
        Assert.Contains("來源重鍵", json);
        Assert.Contains("\"OriginalRowNumber\":2", json);
    }

    private static TeacherUnqualifiedAcadDirectorSourceRow Source(string sourceId, int row,
        string school, string manager, string unit, string comment)
        => new(sourceId, row, ["114", "私立", "一般大學", school, "來源學校", manager, unit, comment]);

    private static TeacherUnqualifiedAcadDirectorTargetRow Target(string? comment, string active)
        => new("1083", "source-key", "創新設計學院", "Col", comment, "MOE", 1, "Y", active);

    private static string Manifest(string outputHash, int firstSourceRow)
        => JsonSerializer.Serialize(new
        {
            schema = "ipweb.teacher.normalized-sheet.v1",
            configId = "teacher-unqualified-acad-director-114-tvedb",
            sourceSha256 = "423143bdb92ad3ced152f18da30ad567fa9a9c9a4e161e752f4787faa92a563d",
            sourceSheet = "工作表1", dataRowCount = 2,
            outputSha256 = outputHash,
            sourceRowMapping = new { kind = "contiguous", sourceStartRow = firstSourceRow,
                outputStartRow = 2, count = 2 }
        });
}
