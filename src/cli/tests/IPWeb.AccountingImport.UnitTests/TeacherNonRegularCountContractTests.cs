using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularCountContractTests
{
    private readonly TeacherNonRegularCountContractBoundary _boundary = new();

    [Theory]
    [InlineData("fd04033afcfaf4a34b2c6110fb2b33e723fb3a1fa8b91c3448fddbc9635dd9e9",
        "teacher-nonregular-count-114-tvedb", "工作表1", 2, 219)]
    [InlineData("fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc",
        "teacher-nonregular-count-114-hedb-main", "工作表2", 2, 222)]
    [InlineData("67ccc74cec06ffc644b84ee0984510e17c3747bbcf1f7d50dac0ce9d84a6ca52",
        "teacher-nonregular-count-114-hedb-correction", "工作表1", 2, 6)]
    public void T11_RED_01_approved_normalized_source_is_accepted(
        string sha, string configId, string sheet, int firstRow, int count)
        => Assert.True(_boundary.VerifyNormalizedContract(sha, configId,
            sheet, TeacherNonRegularCountContractBoundary.Headers, firstRow, count));

    [Fact]
    public void T11_RED_02_wrong_source_or_sheet_is_rejected()
    {
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            "wrong-sha", "teacher-nonregular-count-114-hedb-main", "工作表2",
            TeacherNonRegularCountContractBoundary.Headers, 2, 222));
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            "fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc",
            "teacher-nonregular-count-114-hedb-main", "工作表1",
            TeacherNonRegularCountContractBoundary.Headers, 2, 222));
    }

    [Fact]
    public void T11_RED_03_correction_supersedes_1125_adds_1085_and_excludes_1195()
    {
        var rows = _boundary.ReconcileSources([
            Source("tvedb", 2, "0022", "專案教學人員", "136", "2", "1.47"),
            Source("hedb-main", 64, "1125", "專案教學人員", "136", "2", "1.4705882352941175"),
            Source("hedb-main", 65, "1195", "專案教學人員", "60", "16", "26.666666666666668"),
            Source("hedb-correction", 2, "1085", "專案教學人員", "136", "2", "1.47"),
            Source("hedb-correction", 3, "1125", "專案教學人員", "60", "16", "26.67")]);
        Assert.Equal(5, rows.Count);
        Assert.Equal(3, rows.Count(x => x.Status == "ready"));
        var superseded = Assert.Single(rows, x => x.Original.SourceId == "hedb-main"
            && x.Original.OriginalCells[3] == "1125");
        Assert.Equal("superseded", superseded.Status);
        Assert.Equal(3, superseded.RelatedSourceRowNumber);
        Assert.Equal(64, Assert.Single(rows, x => x.Original.SourceId == "hedb-correction"
            && x.Original.OriginalCells[3] == "1125").RelatedSourceRowNumber);
        Assert.Equal("excluded", Assert.Single(rows, x => x.Original.OriginalCells[3] == "1195").Status);
        Assert.Equal(136, Assert.Single(rows, x => x.Original.OriginalCells[3] == "1085")
            .Target?.RegularTeacher);
        Assert.All(rows.Where(x => x.Status == "ready"), x => Assert.Equal("MOE", x.Target?.DataSource));
    }

    [Theory]
    [InlineData("2.3800000000000003", "2.38")]
    [InlineData("26.666666666666668", "26.67")]
    [InlineData("20.00", "20")]
    [InlineData("0", "0")]
    [InlineData("7.8003120124804995E-2", "0.08")]
    public void T11_RED_04_percentage_points_are_rounded_to_plain_decimal(
        string raw, string expected)
    {
        string? actual = null;
        var error = Record.Exception(() => actual = _boundary.FormatRatio(raw));
        Assert.Null(error);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void T11_RED_05_same_business_values_ignore_published_existing_row()
    {
        var row = Target("26.67");
        Assert.Equal("ignored", _boundary.ClassifyExisting(row, row with { Ratio = "26.670" }));
    }

    [Fact]
    public void T11_RED_06_different_business_values_reject_existing_row()
    {
        Assert.Equal("rejected", _boundary.ClassifyExisting(Target("26.67"),
            Target("26.67") with { NonRegularTeacher = 15 }));
    }

    [Fact]
    public void T11_RED_07_excluded_issue_preserves_full_original_row_and_reason()
    {
        var row = Source("hedb-main", 65, "1195", "專案教學人員", "60", "16", "26.666666666666668");
        var json = _boundary.ProjectIssues([new(row, "excluded", "核定排除 1195", null)]);
        Assert.Contains("1195", json);
        Assert.Contains("26.666666666666668", json);
        Assert.Contains("核定排除", json);
    }

    [Theory]
    [InlineData("0022")]
    [InlineData("1R02")]
    public void T11_08_four_character_uppercase_alphanumeric_school_code_is_preserved(string code)
    {
        var row = Assert.Single(_boundary.ReconcileSources([
            Source("tvedb", 2, code, "專案教學人員", "136", "2", "1.47")]));
        Assert.Equal(code, row.Target?.UniversityId);
        Assert.Equal(code, row.Original.OriginalCells[3]);
    }

    [Theory]
    [InlineData("022")]
    [InlineData("1r02")]
    [InlineData("1R|2")]
    [InlineData("12345")]
    public void T11_09_malformed_school_code_is_rejected_without_padding(string code)
        => Assert.Throws<TeacherNonRegularCountValidationException>(() => _boundary.ReconcileSources([
            Source("tvedb", 2, code, "專案教學人員", "136", "2", "1.47")]));

    private static TeacherNonRegularCountSourceRow Source(string source, int line,
        string universityId, string kind, string regular, string nonRegular, string ratio)
        => new(source, line, ["114", "私立", "一般大學", universityId, "測試學校", kind,
            regular, nonRegular, "1", "0", "1", "0", ratio]);

    private static TeacherNonRegularCountTargetRow Target(string ratio)
        => new("1125", "0000000BA38B", "MOE", "Project", 60, 16, 0, 0, 8, 8, ratio);
}
