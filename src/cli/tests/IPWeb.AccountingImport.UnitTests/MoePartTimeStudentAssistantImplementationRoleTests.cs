using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoePartTimeStudentAssistantImplementationRoleTests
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
        => Assert.Null(typeof(MoePartTimeStudentAssistantImplementationImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.MoePartTimeStudentAssistantImplementationValueParser"));

    [Fact]
    public void Shape_owns_fixed_expansion_including_zeros()
    {
        var batch = new MoePartTimeStudentAssistantImplementationShapeTargetStage().Execute(Rules(Source()));
        Assert.Equal(5, batch.Rows.Count);
        Assert.Equal(0, batch.Rows[0].Count);
        Assert.All(batch.Rows, row => Assert.Equal("UNI-0001", row.UniversityKey));
    }

    [Fact]
    public void Source_provenance_failure_precedes_row_failures()
    {
        var source = Source() with { FilePath = "/tmp/unclassified/input.xlsx", Rows = [new(9, [])] };
        var error = Assert.Throws<MoePartTimeStudentAssistantImplementationImportException>(() => Rules(source));
        Assert.Equal("UnsupportedDataSource", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Missing_school_precedes_invalid_numeric_value()
    {
        var cells = Source().Rows[0].Cells.ToArray();
        cells[5] = "invalid";
        var source = Source() with { Rows = [new(9, cells)] };
        var error = Assert.Throws<MoePartTimeStudentAssistantImplementationImportException>(() => new MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(new University(false)).Execute(new MoePartTimeStudentAssistantImplementationValidateStage().Execute(source)));
        Assert.Equal("UniversityLookupNotFound", Assert.Single(error.Issues).Code);
        Assert.Equal(9, error.Issues[0].SourceRowNumber);
    }

    [Theory]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount, "9999999999.5", "AmountOutOfRange")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour, "99999999.995", "HourOutOfRange")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount, "9999999999.5", "AmountOutOfRange")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour, "99999999.995", "HourOutOfRange")]
    public void Decimal_storage_rounding_overflow_is_attributed_before_shape(MoePartTimeStudentAssistantImplementationField field, string raw, string code)
    {
        var source = Source();
        var map = MoePartTimeStudentAssistantImplementationHeaderMapBuilder.Build(source.Headers);
        var cells = source.Rows[0].Cells.ToArray();
        cells[map[field]] = raw;
        source = source with { Rows = [source.Rows[0], new(10, cells)] };
        var issue = Assert.Single(Assert.Throws<MoePartTimeStudentAssistantImplementationImportException>(() => Rules(source)).Issues);
        Assert.Equal(code, issue.Code);
        Assert.Equal(field.ToString(), issue.Field);
        Assert.Equal(10, issue.SourceRowNumber);
    }

    [Theory]
    [InlineData("9999999999.49", "99999999.994", 9999999999d, 99999999.99d)]
    [InlineData("0.5", "0.005", 1d, 0.01d)]
    [InlineData("NULL", "", 0d, 0d)]
    public void Decimal_valid_boundaries_and_original_rounding_are_preserved(string amount, string hour, double expectedAmount, double expectedHour)
    {
        var source = Source();
        var cells = source.Rows[0].Cells.ToArray();
        cells[6] = amount;
        cells[7] = hour;
        source = source with { Rows = [new(9, cells)] };
        var row = new MoePartTimeStudentAssistantImplementationShapeTargetStage().Execute(Rules(source)).Rows[0];
        Assert.Equal((decimal)expectedAmount, row.NT);
        Assert.Equal((decimal)expectedHour, row.Hour);
    }

    [Theory]
    [InlineData("高教司", "HEDB")]
    [InlineData("技職司", "TVEDB")]
    public void Shape_preserves_two_school_source_order_and_every_measure(string pathToken, string dataSource)
    {
        var source = Source();
        var second = source.Rows[0].Cells.ToArray();
        second[3] = "0002";
        for (var index = 5; index < second.Length; index++)
            second[index] = "99";
        source = source with { FilePath = $"/tmp/{pathToken}/input.xlsx", Rows = [source.Rows[0], new(10, second)] };
        var ruled = Rules(source);
        Assert.Equal(2, ruled.Rows.Count);
        var batch = new MoePartTimeStudentAssistantImplementationShapeTargetStage().Execute(ruled);
        Assert.Equal(10, batch.Rows.Count);
        Assert.All(batch.Rows.Take(5), row => Assert.Equal("UNI-0001", row.UniversityKey));
        Assert.All(batch.Rows.Skip(5), row => { Assert.Equal("UNI-0002", row.UniversityKey); Assert.Equal(99, row.Count); });
        Assert.All(batch.Rows, row => Assert.Equal(dataSource, row.DataSource));
    }

    [Theory]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount, "-1", "InvalidAmount")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour, "-1", "InvalidHour")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount, "invalid", "InvalidAmount")]
    [InlineData(MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour, "invalid", "InvalidHour")]
    public void Original_decimal_literal_diagnostics_remain(MoePartTimeStudentAssistantImplementationField field, string raw, string code)
    {
        var source = Source();
        var cells = source.Rows[0].Cells.ToArray();
        cells[MoePartTimeStudentAssistantImplementationHeaderMapBuilder.Build(source.Headers)[field]] = raw;
        source = source with { Rows = [new(9, cells)] };
        var issue = Assert.Single(Assert.Throws<MoePartTimeStudentAssistantImplementationImportException>(() => Rules(source)).Issues);
        Assert.Equal(code, issue.Code);
        Assert.Equal(field.ToString(), issue.Field);
    }

    private static MoePartTimeStudentAssistantImplementationBusinessRulesResult Rules(MoePartTimeStudentAssistantImplementationSourceWorkbook source)
        => new MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(new University()).Execute(new MoePartTimeStudentAssistantImplementationValidateStage().Execute(source));

    private static MoePartTimeStudentAssistantImplementationSourceWorkbook Source()
        => new("/tmp/高教司/input.xlsx", "Sheet1", MoePartTimeStudentAssistantImplementationHeaderMapBuilder.LegacyHeaders, [new(9, ["113", "公立", "一般大學", "0001", "A", "0", "12.5", "1.235", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13"])], "importexcel_flat_headers");

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? $"UNI-{universityId}" : string.Empty;
    }
}
