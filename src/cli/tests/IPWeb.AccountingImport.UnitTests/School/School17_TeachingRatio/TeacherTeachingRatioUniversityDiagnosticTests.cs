using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherTeachingRatioUniversityDiagnosticTests
{
    private static TeacherTeachingRatioValidatedSourceWorkbook Source(params (int Row, string UniversityId)[] rows)
    {
        var fields = Enum.GetValues<TeacherTeachingRatioField>();
        var map = fields.Select((f, i) => (f, i)).ToDictionary(x => x.f, x => x.i);
        var data = rows.Select(r => new TeacherTeachingRatioWorksheetRow(r.Row, ["114", "1", r.UniversityId, "1", "2", "3", "4", "0.5", "0.5"])).ToArray();
        return new(new("技專.xlsx", "data", fields.Select(f => f.ToString()).ToArray(), data, "flat"), map);
    }

    private static TeacherTeachingRatioApplyBusinessRulesStage Stage(params string[] unknownIds)
    {
        var universities = Substitute.For<IUniversityKeyResolver>();
        universities.Resolve(Arg.Any<string>(), Arg.Any<int>()).Returns(c => unknownIds.Contains(c.ArgAt<string>(0)) ? "" : "UNI-" + c.ArgAt<string>(0));
        var periods = Substitute.For<IPeriodKeyResolver>();
        periods.Resolve(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>()).Returns("P");
        return new(universities, periods);
    }

    [Fact]
    public void Unknown_university_is_skipped_with_diagnostic_and_known_rows_are_kept()
    {
        var result = Stage("1085").Execute(Source((2, "0001"), (3, "1085")));
        Assert.Equal(new[] { 2 }, result.Rows.Select(r => r.SourceRowNumber));
        var d = Assert.Single(result.Diagnostics ?? []);
        Assert.Equal(("UniversityNotFoundSkipped", 3, "UniversityId"), (d.Code, d.SourceRowNumber, d.Field));
        Assert.Contains("1085", d.Message);
    }

    [Fact]
    public void University_diagnostics_flow_through_shape_and_plan()
    {
        var result = Stage("1085").Execute(Source((2, "0001"), (3, "1085")));
        var batch = new TeacherTeachingRatioShapeTargetStage().Execute(result);
        Assert.Equal(result.Diagnostics, batch.Diagnostics);
    }
}
