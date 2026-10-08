using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherNonRegularCountIssueTests
{
    private readonly TeacherNonRegularCountContractBoundary _boundary = new();

    [Fact]
    public void Invalid_source_value_keeps_all_original_cells()
    {
        var row = Source("tvedb", 2, "0022", "專案教學人員") with
        { OriginalCells = ["114", "私立", "一般大學", "0022", "測試學校", "專案教學人員",
            "not-an-integer", "2", "1", "0", "1", "0", "1.47"] };
        var error = Assert.Throws<TeacherNonRegularCountValidationException>(
            () => _boundary.ReconcileSources([row]));
        var issue = Assert.Single(error.Issues);
        Assert.Equal("tvedb", issue.Source);
        Assert.Equal(2, issue.SourceRowNumber);
        Assert.Equal(13, issue.OriginalCells.Count);
        Assert.Equal("not-an-integer", issue.OriginalCells[6]);
    }

    [Theory]
    [InlineData(5, "未知教師類別")]
    [InlineData(12, "bad-ratio")]
    public void Invalid_category_or_ratio_keeps_original_cells(int cellIndex, string value)
    {
        var source = Source("tvedb", 8, "0022", "專案教學人員");
        var cells = source.OriginalCells.ToArray();
        cells[cellIndex] = value;
        var issue = Assert.Single(Assert.Throws<TeacherNonRegularCountValidationException>(
            () => _boundary.ReconcileSources([source with { OriginalCells = cells }])).Issues);
        Assert.Equal(8, issue.SourceRowNumber);
        Assert.Equal(value, issue.OriginalCells[cellIndex]);
        Assert.Equal(13, issue.OriginalCells.Count);
    }

    [Fact]
    public void Unknown_correction_key_keeps_correction_original_row()
    {
        var row = Source("hedb-correction", 5, "1099", "專案教學人員");
        var issue = Assert.Single(Assert.Throws<TeacherNonRegularCountValidationException>(
            () => _boundary.ReconcileSources([row])).Issues);
        Assert.Equal("hedb-correction", issue.Source);
        Assert.Equal(5, issue.SourceRowNumber);
        Assert.Equal(13, issue.OriginalCells.Count);
    }

    [Fact]
    public void Duplicate_source_key_reports_both_original_rows()
    {
        var error = Assert.Throws<TeacherNonRegularCountValidationException>(
            () => _boundary.ReconcileSources([
                Source("tvedb", 2, "0022", "專案教學人員"),
                Source("tvedb", 3, "0022", "專案教學人員")]));
        Assert.Equal([2, 3], error.Issues.Select(x => x.SourceRowNumber).ToArray());
        Assert.All(error.Issues, x => Assert.Equal(13, x.OriginalCells.Count));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("ambiguous")]
    public void Missing_or_ambiguous_source_master_reports_all_school_rows(string mode)
    {
        var rows = new[] { Process(2, "0022", "Project"), Process(3, "0022", "Technical") };
        var error = Assert.Throws<TeacherNonRegularCountValidationException>(
            () => TeacherNonRegularCountImporter.PrepareUniversityKeys(rows, new FakeUniversities(mode)));
        Assert.Equal([2, 3], error.Issues.Select(x => x.SourceRowNumber).ToArray());
        Assert.All(error.Issues, x => Assert.Equal(13, x.OriginalCells.Count));
    }

    [Fact]
    public void Resolved_natural_key_collision_reports_both_original_rows()
    {
        var rows = new[] { Process(2, "0022", "Project"), Process(3, "0023", "Project") };
        var error = Assert.Throws<TeacherNonRegularCountValidationException>(
            () => TeacherNonRegularCountImporter.PrepareUniversityKeys(rows, new FakeUniversities("collision")));
        Assert.Equal([2, 3], error.Issues.Select(x => x.SourceRowNumber).ToArray());
        Assert.All(error.Issues, x => Assert.Equal(13, x.OriginalCells.Count));
    }

    private static TeacherNonRegularCountSourceRow Source(string source, int line,
        string universityId, string kind)
        => new(source, line, ["114", "私立", "一般大學", universityId, "測試學校", kind,
            "136", "2", "1", "0", "1", "0", "1.47"]);

    private static TeacherNonRegularCountProcessRow Process(int line, string universityId,
        string teacherType)
        => new(Source("tvedb", line, universityId, "專案教學人員"), "ready", "",
            new(universityId, "", "MOE", teacherType, 136, 2, 1, 0, 1, 0, "1.47"));

    private sealed class FakeUniversities(string mode) : IUniversityQueryService
    {
        public UniversityKeyDto? GetUniversityKey(string universityId)
            => mode switch
            {
                "missing" => null,
                "ambiguous" => throw new InvalidOperationException("Sequence contains more than one element"),
                _ => new UniversityKeyDto("0000000BA38B", "測試學校")
            };

        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId)
            => throw new NotSupportedException();
    }
}
