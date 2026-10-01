using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class MoePartTimeStudentAssistantRoleTests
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
        => Assert.Null(typeof(MoePartTimeStudentAssistantImporter).Assembly.GetType("IPWeb.AccountingImport.Cli.Student.MoePartTimeStudentAssistantValueParser"));

    [Fact]
    public void Shape_owns_fixed_expansion_including_zeros()
    {
        var batch = new MoePartTimeStudentAssistantShapeTargetStage().Execute(Rules(Source()));
        Assert.Equal(2, batch.Rows.Count);
        Assert.Equal(0, batch.Rows[0].Count);
        Assert.All(batch.Rows, row => Assert.Equal("UNI-0001", row.UniversityKey));
    }

    [Fact]
    public void Source_provenance_failure_precedes_row_failures()
    {
        var source = Source() with { FilePath = "/tmp/unclassified/input.xlsx", Rows = [new(9, [])] };
        var error = Assert.Throws<MoePartTimeStudentAssistantImportException>(() => Rules(source));
        Assert.Equal("UnsupportedDataSource", Assert.Single(error.Issues).Code);
    }

    [Fact]
    public void Missing_school_precedes_invalid_numeric_value()
    {
        var cells = Source().Rows[0].Cells.ToArray();
        cells[2] = "invalid";
        var source = Source() with { Rows = [new(9, cells)] };
        var error = Assert.Throws<MoePartTimeStudentAssistantImportException>(() => new MoePartTimeStudentAssistantApplyBusinessRulesStage(new University(false)).Execute(new MoePartTimeStudentAssistantValidateStage().Execute(source)));
        Assert.Equal("UniversityLookupNotFound", Assert.Single(error.Issues).Code);
        Assert.Equal(9, error.Issues[0].SourceRowNumber);
    }

    [Fact]
    public void Infra_COUNT_matches_production_nullable_Int32()
        => Assert.Equal(typeof(int?), typeof(MoePartTimeStudentAssistantDataModel).GetProperty("COUNT")!.PropertyType);

    [Theory]
    [InlineData("高教司", "HEDB")]
    [InlineData("技職司", "TVEDB")]
    public void Shape_preserves_two_school_source_order_and_every_measure(string pathToken, string dataSource)
    {
        var source = Source();
        var second = source.Rows[0].Cells.ToArray();
        second[1] = "0002";
        for (var index = 2; index < second.Length; index++)
            second[index] = "99";
        source = source with { FilePath = $"/tmp/{pathToken}/input.xlsx", Rows = [source.Rows[0], new(10, second)] };
        var ruled = Rules(source);
        Assert.Equal(2, ruled.Rows.Count);
        var batch = new MoePartTimeStudentAssistantShapeTargetStage().Execute(ruled);
        Assert.Equal(4, batch.Rows.Count);
        Assert.All(batch.Rows.Take(2), row => Assert.Equal("UNI-0001", row.UniversityKey));
        Assert.All(batch.Rows.Skip(2), row => { Assert.Equal("UNI-0002", row.UniversityKey); Assert.Equal(99, row.Count); });
        Assert.All(batch.Rows, row => Assert.Equal(dataSource, row.DataSource));
    }

    [Fact]
    public void Infra_null_COUNT_is_preserved_as_DBNull()
    {
        var table = MoePartTimeStudentAssistantDataTable.Create([new(0, "000000000001", 1, 113, "HEDB", "UNI-0001", "AWARD", null, "Y", "N", "2026/10/01 00:00:00", "Robot", 1)]);
        Assert.Equal(DBNull.Value, table.Rows[0]["COUNT"]);
    }

    private static MoePartTimeStudentAssistantBusinessRulesResult Rules(MoePartTimeStudentAssistantSourceWorkbook source)
        => new MoePartTimeStudentAssistantApplyBusinessRulesStage(new University()).Execute(new MoePartTimeStudentAssistantValidateStage().Execute(source));

    private static MoePartTimeStudentAssistantSourceWorkbook Source()
        => new("/tmp/高教司/input.xlsx", "Sheet1", ["學年度", "學校代碼", "獎助生人數", "勞僱型學生兼任助理人數"], [new(9, ["113", "0001", "0", "17"])], "importexcel_flat_headers");

    private sealed class University(bool found = true) : IUniversityKeyResolver
    {
        public string Mode => "Legacy";
        public string Resolve(string universityId, int sourceRowNumber) => found ? $"UNI-{universityId}" : string.Empty;
    }
}
