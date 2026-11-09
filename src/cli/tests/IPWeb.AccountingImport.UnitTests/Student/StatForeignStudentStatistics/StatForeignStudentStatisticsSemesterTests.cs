using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;

/// <summary>Legacy parity (FrmStatForeignStudentStatistics 學期 column): the source semester wins over the default.</summary>
public sealed class StatForeignStudentStatisticsSemesterTests
{
    [Theory]
    [InlineData(null, "1")]
    [InlineData("", "1")]
    [InlineData("  ", "1")]
    [InlineData("1", "1")]
    [InlineData("2", "2")]
    [InlineData(" 上 ", "1")]
    [InlineData("下", "2")]
    public void Source_semester_is_used_and_absent_semester_defaults_to_1(string? raw, string expected)
        => Assert.Equal(expected, StatForeignStudentStatisticsApplyBusinessRulesStage.ParseSemester(raw, 2));

    [Theory]
    [InlineData("3")]
    [InlineData("第2學期")]
    public void Unknown_semester_is_rejected(string raw)
    {
        var error = Assert.Throws<StatForeignStudentStatisticsImportException>(() => StatForeignStudentStatisticsApplyBusinessRulesStage.ParseSemester(raw, 7));
        var issue = Assert.Single(error.Issues);
        Assert.Equal(("InvalidSemester", 7), (issue.Code, issue.SourceRowNumber));
    }
}
