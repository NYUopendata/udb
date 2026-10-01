using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoePartTimeStudentAssistantAvgSalaryRoleTests
{
    [Fact]
    public void Rules_preserve_one_source_grain()
        => Assert.Single(Rules(Source()).Rows);

    [Fact]
    public void Ruled_data_has_no_target_discriminator()
    {
        var type = Rules(Source()).Rows[0].GetType();
        foreach (var name in new[] { "AssistantType", "SalaryType", "Category", "Type" })
            Assert.Null(type.GetProperty(name));
    }

    [Fact]
    public void Report_only_parser_has_no_extra_public_business_entry()
        => Assert.Null(typeof(MoePartTimeStudentAssistantAvgSalaryImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.MoePartTimeStudentAssistantAvgSalaryValueParser"));

    [Fact]
    public void Shape_owns_fixed_expansion_including_zeros()
    {
        var batch = new MoePartTimeStudentAssistantAvgSalaryShapeTargetStage().Execute(Rules(Source()));
        Assert.Equal(12, batch.Rows.Count);
        Assert.Equal(0, batch.Rows[0].Count);
        Assert.All(batch.Rows, row => Assert.Equal("UNI-0001", row.UniversityKey));
    }

    [Fact]
    public void Source_provenance_failure_precedes_row_failures()
    {
        var source = Source() with { FilePath = "/tmp/unclassified/input.xlsx", Rows = [new(9, [])] };
        var error = Assert.Throws<MoePartTimeStudentAssistantAvgSalaryImportException>(() => Rules(source));
        Assert.Equal("UnsupportedDataSource", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Missing_school_precedes_invalid_numeric_value()
    {
        var cells = Source().Rows[0].Cells.ToArray();
        cells[6] = "invalid";
        var source = Source() with { Rows = [new(9, cells)] };
        var error = Assert.Throws<MoePartTimeStudentAssistantAvgSalaryImportException>(() => new MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(new University(false)).Execute(new MoePartTimeStudentAssistantAvgSalaryValidateStage().Execute(source)));
        Assert.Equal("UniversityLookupNotFound", Assert.Single(error.Issues).Code);
        Assert.Equal(9, error.Issues[0].SourceRowNumber);
    }

    [Theory]
    [InlineData("高教司", "HEDB")]
    [InlineData("技職司", "TVEDB")]
    public void Shape_preserves_two_school_source_order_and_every_measure(string pathToken, string dataSource)
    {
        var source = Source();
        var second = source.Rows[0].Cells.ToArray();
        second[3] = "0002";
        for (var index = 6; index < second.Length; index++)
            second[index] = "99";
        source = source with { FilePath = $"/tmp/{pathToken}/input.xlsx", Rows = [source.Rows[0], new(10, second)] };
        var ruled = Rules(source);
        Assert.Equal(2, ruled.Rows.Count);
        var batch = new MoePartTimeStudentAssistantAvgSalaryShapeTargetStage().Execute(ruled);
        Assert.Equal(24, batch.Rows.Count);
        Assert.All(batch.Rows.Take(12), row => Assert.Equal("UNI-0001", row.UniversityKey));
        Assert.All(batch.Rows.Skip(12), row => { Assert.Equal("UNI-0002", row.UniversityKey); Assert.Equal(99, row.Count); });
        Assert.All(batch.Rows, row => Assert.Equal(dataSource, row.DataSource));
    }

    [Fact]
    public void Typed_source_counts_cannot_be_mutated_through_dictionary_port()
    {
        var counts = Rules(Source()).Rows[0].Counts;
        var mutablePort = Assert.IsAssignableFrom<IDictionary<MoePartTimeStudentAssistantAvgSalaryField, int>>(counts);
        Assert.Throws<NotSupportedException>(() => mutablePort[MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count] = 999);
    }

    private static MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult Rules(MoePartTimeStudentAssistantAvgSalarySourceWorkbook source)
        => new MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(new University()).Execute(new MoePartTimeStudentAssistantAvgSalaryValidateStage().Execute(source));

    private static MoePartTimeStudentAssistantAvgSalarySourceWorkbook Source()
        => new("/tmp/高教司/input.xlsx", "Sheet1", MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.LegacyHeaders, [new(9, ["113", "公立", "一般大學", "0001", "A", "12 個月", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11"])], "importexcel_flat_headers");

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? $"UNI-{universityId}" : string.Empty;
    }
}
