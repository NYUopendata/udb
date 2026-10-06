using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class SchoolFeesChargesStandardsTests
{
    private static SchoolFeesResolvedRow Row(string year = "114", string fee = "20075~26340", string key = "UNI-1R03")
        => new(2, year, "1R03", key, "0211", "設計系", "RB1", fee, "NULL", "");

    [Fact]
    public void Rules_preserve_fee_range_and_null_literal()
    {
        var result = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row()]));
        Assert.Equal("20075~26340", Assert.Single(result.Rows).SchoolFees);
        Assert.Equal("NULL", result.Rows[0].MiscellaneousFees);
    }

    [Fact]
    public void Rules_keep_first_resolved_grain_row()
    {
        var result = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row(fee: "first"), Row(fee: "second")]));
        Assert.Equal("first", Assert.Single(result.Rows).SchoolFees);
    }

    [Fact]
    public void Rules_do_not_skip_missing_university()
        => Assert.Equal("", Assert.Single(new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row(key: "")])).Rows).UniversityKey);

    [Theory]
    [InlineData("高教-技專-統計處.xlsx", "STAT")]
    [InlineData("高教.xlsx", "HEDB")]
    [InlineData("技專.xlsx", "TVEDB")]
    [InlineData("unknown.xlsx", "")]
    [InlineData("/來源/高教/unknown.xlsx", "HEDB")]
    public void Rules_preserve_filename_precedence(string name, string source)
        => Assert.Equal(source, Assert.Single(new SchoolFeesApplyBusinessRulesStage().Execute(new(name, [Row()])).Rows).DataSource);

    [Fact]
    public void Invalid_year_fails_instead_of_skipping()
        => Assert.Throws<FormatException>(() => new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row(year: "114x")])));

    [Fact]
    public void Distinct_raw_years_are_not_deduplicated_after_numeric_conversion()
        => Assert.Equal(2, new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row(year: "114"), Row(year: "0114")])).Rows.Count);

    [Fact]
    public void Shape_preserves_empty_remark_and_formats_year_as_text()
    {
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row(year: "0114")]));
        var row = Assert.Single(new SchoolFeesShapeTargetStage().Execute(rules).Rows);
        Assert.Equal("114", row.Year);
        Assert.Equal("", row.Remark);
    }

    [Theory]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Shape_checks_local_cp950_byte_capacity(int characterCount, bool accepted)
    {
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row() with { DepartmentName = new string('學', characterCount) }]));
        if (accepted) Assert.Single(new SchoolFeesShapeTargetStage().Execute(rules).Rows);
        else Assert.Throws<IPWeb.AccountingImport.Cli.Accounting.AccountingImportException>(() => new SchoolFeesShapeTargetStage().Execute(rules));
    }

    [Fact]
    public void Shape_rejects_text_unrepresentable_in_cp950()
    {
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [Row() with { DepartmentName = "😀" }]));
        Assert.Throws<System.Text.EncoderFallbackException>(() => new SchoolFeesShapeTargetStage().Execute(rules));
    }

    [Theory]
    [InlineData("department")]
    [InlineData("remark")]
    [InlineData("fee")]
    public void Shape_replaces_nbsp_only_after_rules(string field)
    {
        const string source = "甲\u00a0乙？?";
        var input = field switch {
            "department" => Row() with { DepartmentName = source },
            "remark" => Row() with { Remark = source },
            _ => Row() with { SchoolFees = source }
        };
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [input]));
        Assert.Null(Record.Exception(() => new SchoolFeesShapeTargetStage().Execute(rules)));
        var row = Assert.Single(new SchoolFeesShapeTargetStage().Execute(rules).Rows);
        Assert.Equal("甲 乙？?", field switch {
            "department" => row.DepartmentName,
            "remark" => row.Remark,
            _ => row.SchoolFees
        });
        Assert.Equal(source, field switch {
            "department" => input.DepartmentName,
            "remark" => input.Remark,
            _ => input.SchoolFees
        });
    }

    [Fact]
    public void Shape_nbsp_mapping_does_not_merge_distinct_raw_department_grains()
    {
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [
            Row() with { DepartmentName = "甲\u00a0乙" }, Row() with { DepartmentName = "甲 乙" }
        ]));
        Assert.Null(Record.Exception(() => new SchoolFeesShapeTargetStage().Execute(rules)));
        var rows = new SchoolFeesShapeTargetStage().Execute(rules).Rows;
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Equal("甲 乙", row.DepartmentName));
    }

    [Fact]
    public void Shape_checks_capacity_after_nbsp_mapping()
    {
        var input = Row() with { DepartmentName = new string('學', 49) + "\u00a0A" };
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [input]));
        Assert.Null(Record.Exception(() => new SchoolFeesShapeTargetStage().Execute(rules)));
        Assert.Equal(new string('學', 49) + " A", Assert.Single(new SchoolFeesShapeTargetStage().Execute(rules).Rows).DepartmentName);
        var tooLong = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [input with { DepartmentName = input.DepartmentName + "B" }]));
        Assert.Throws<IPWeb.AccountingImport.Cli.Accounting.AccountingImportException>(() => new SchoolFeesShapeTargetStage().Execute(tooLong));
    }

    [Theory]
    [InlineData('\uf9e4')]
    [InlineData('\uf969')]
    public void Shape_preserves_compatibility_character_and_checks_sql_storage_capacity(char character)
    {
        var input = Row() with { DepartmentName = new string(character, 50) };
        var rules = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [input]));
        Assert.Null(Record.Exception(() => new SchoolFeesShapeTargetStage().Execute(rules)));
        Assert.Equal(input.DepartmentName, Assert.Single(new SchoolFeesShapeTargetStage().Execute(rules).Rows).DepartmentName);
        var tooLong = new SchoolFeesApplyBusinessRulesStage().Execute(new("高教.xlsx", [input with { DepartmentName = new string(character, 51) }]));
        Assert.Throws<IPWeb.AccountingImport.Cli.Accounting.AccountingImportException>(() => new SchoolFeesShapeTargetStage().Execute(tooLong));
    }
}
