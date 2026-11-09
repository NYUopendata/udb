using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherProfessionalCounselorTests
{
    [Theory]
    [InlineData("HEDB")]
    [InlineData("TVEDB")]
    public void Both_sources_use_annual_counts_without_dividing_equivalents(string source)
    {
        var rows = Parse(Row("8", "3"), source);
        TeacherProfessionalCounselorReferences.Resolve(rows, _ => "000000000001", (y, s) =>
        { Assert.Equal("115", y); Assert.Equal("0", s); return "000000000002"; });
        Assert.Equal(8, rows[0].Target!.FullTimeCount);
        Assert.Equal(3, rows[0].Target!.PartTimeEquivalentCount);
        Assert.Equal(source, rows[0].Target!.DataSource);
    }

    [Theory]
    [InlineData("")]
    [InlineData("NULL")]
    [InlineData("--")]
    [InlineData("無資料")]
    public void Missing_values_default_to_zero_with_original_row_evidence(string value)
    {
        var row = Parse(Row("8", value))[0];
        Assert.Equal("ready", row.Status);
        Assert.Equal(0, row.Target!.PartTimeEquivalentCount);
        Assert.Equal("warning", Assert.Single(row.Diagnostics).Disposition);
        Assert.Equal(54, row.Diagnostics[0].OriginalSourceRowNumber);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("2147483648")]
    [InlineData("9999999999999999999999999999999999999999")]
    [InlineData("1e3")]
    public void Invalid_numbers_reject_whole_row_instead_of_defaulting_or_rounding(string value)
    {
        var row = Parse(Row(value, "2"))[0];
        Assert.Equal("rejected", row.Status);
        Assert.Null(row.Target);
        Assert.Equal("error", Assert.Single(row.Diagnostics).Disposition);
    }

    [Fact]
    public void Duplicates_reject_entire_group_but_other_school_survives()
    {
        var rows = new TeacherProfessionalCounselorContractBoundary().Parse([Row("2", "3"), Row("2", "4"), Row("1", "0", "0002")], "HEDB");
        Assert.Equal(new[] { "rejected", "rejected", "ready" }, rows.Select(r => r.Status));
    }

    [Fact]
    public void Missing_school_is_row_error_and_missing_annual_period_blocks_batch()
    {
        var rows = Parse(Row("1", "2"));
        TeacherProfessionalCounselorReferences.Resolve(rows, _ => null, (_, _) => "000000000001");
        Assert.Equal("rejected", rows[0].Status);
        rows = Parse(Row("1", "2"));
        Assert.Throws<InvalidDataException>(() => TeacherProfessionalCounselorReferences.Resolve(rows, _ => "000000000001", (_, _) => null));
        Assert.Contains("全年", rows[0].Diagnostics[0].Reason);
    }

    [Fact]
    public void Command_help_and_bad_arguments_do_not_require_database()
    {
        Assert.Equal(0, TeacherProfessionalCounselorCommand.Run([TeacherProfessionalCounselorCommand.Name, "--help"], TextWriter.Null, TextWriter.Null));
        Assert.Equal(64, TeacherProfessionalCounselorCommand.Run([TeacherProfessionalCounselorCommand.Name, "import", "--source", "wrong"], TextWriter.Null, TextWriter.Null));
    }

    private static ProfessionalCounselorRow[] Parse(WorksheetRow row, string source = "HEDB")
        => new TeacherProfessionalCounselorContractBoundary().Parse([row], source);
    private static WorksheetRow Row(string full, string part, string school = "0001")
        => new(2, ["115", school, "測試大學", full, part]) { OriginalSourceRowNumber = 54, OriginalSourceCells = ["115", school, "測試大學", full, part] };
}
