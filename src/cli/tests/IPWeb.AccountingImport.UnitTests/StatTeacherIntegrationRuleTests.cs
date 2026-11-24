using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationRuleTests
{
    [Theory]
    [InlineData("教授", "Prof")]
    [InlineData("副教授", "AP")]
    [InlineData("助理教授", "Asst Prof")]
    [InlineData("講師", "Instructor")]
    [InlineData("教官", "Military Instructor")]
    [InlineData("未知", "")]
    [InlineData("Associate Prof", "")]
    public void Rank_mapping_is_canonical_only_after_legacy_source_mapping(string value, string expected)
        => Assert.Equal(expected, Run(Row() with { Rank = value }).Rank);

    [Theory]
    [InlineData("-1", -1)]
    [InlineData("+2", 2)]
    [InlineData("", 0)]
    [InlineData("no", 0)]
    [InlineData("2147483647", int.MaxValue)]
    [InlineData("-2147483648", int.MinValue)]
    [InlineData("2147483648", 0)]
    public void Count_preserves_signed_Int32_and_parse_failure_zero(string value, int expected)
        => Assert.Equal(expected, Run(Row() with { Count = value }).Count);

    [Theory]
    [InlineData("未滿25歲", 2500)]
    [InlineData("25歲至未滿30歲", 2530)]
    [InlineData("30歲至未滿35歲", 3035)]
    [InlineData("35歲至未滿40歲", 3540)]
    [InlineData("40歲至未滿45歲", 4045)]
    [InlineData("45歲至未滿50歲", 4550)]
    [InlineData("50歲至未滿55歲", 5055)]
    [InlineData("55歲至未滿60歲", 5560)]
    [InlineData("60歲至未滿65歲", 6065)]
    [InlineData("65歲以上", 6500)]
    [InlineData("未知", 0)]
    public void Age_preserves_dictionary_and_unknown_zero(string value, int expected)
        => Assert.Equal(expected, Run(Row() with { Age = value }).Age);

    [Theory]
    [InlineData("博士", "D")]
    [InlineData("碩士", "M")]
    [InlineData("學士", "B")]
    [InlineData("副學士", "B1")]
    [InlineData("其他", "O")]
    [InlineData("未知", "")]
    public void Education_preserves_dictionary_and_unknown_empty(string value, string expected)
        => Assert.Equal(expected, Run(Row() with { Education = value }).Education);

    [Theory]
    [InlineData("一般教師", "Normal")]
    [InlineData("專業技術人員", "Technical")]
    [InlineData("專業技術教師", "TechnicalTeacher")]
    [InlineData("專案教學人員", "Project")]
    [InlineData("其他教師", "Other")]
    [InlineData("未知", "")]
    public void Teacher_type_preserves_dictionary_and_unknown_empty(string value, string expected)
        => Assert.Equal(expected, Run(Row() with { TeacherType = value }).TeacherType);

    [Theory]
    [InlineData("/source/統計處/plain.xlsx", "STAT")]
    [InlineData("/高教/技專/統計處/學基庫/plain.xlsx", "STUDB")]
    [InlineData("/plain/source.xlsx", "")]
    public void Source_identity_uses_full_original_path_not_normalized_basename(string path, string expected)
        => DataSourceAssert.Expect(expected, () => Run(Row(), path).DataSource);

    [Fact]
    public void Unknown_enums_preserve_legacy_defaults_without_validation()
    {
        var row = Run(Row() with { Employment = "OtherEmployment", Appointment = "未知", Gender = "other" });
        Assert.Equal(("OtherEmployment", "None", "other"), (row.Employment, row.Appointment, row.Gender));
    }
    [Fact]
    public void Missing_references_remain_null_without_skipping_source_row()
    {
        var source = Source(Row()) with { UniversityKeys = new Dictionary<string, string?>(), Periods = [] };
        var row = Assert.Single(new StatTeacherIntegrationApplyBusinessRulesStage().Execute(source));
        Assert.Null(row.UniversityKey); Assert.Null(row.PeriodKey);
    }
    [Fact]
    public void Period_duplicate_keeps_first_snapshot_match()
    {
        var source = Source(Row()) with { Periods = [new("FIRST", "114", "1"), new("SECOND", "114", "1")] };
        Assert.Equal("FIRST", Assert.Single(new StatTeacherIntegrationApplyBusinessRulesStage().Execute(source)).PeriodKey);
    }
    [Fact]
    public void Empty_department_id_uses_NA_and_alphanumeric_school_is_not_lost()
    {
        var source = Source(Row() with { UniversityId = "1R02", DepartmentId = "" }) with { UniversityKeys = new Dictionary<string, string?> { ["1R02"] = "UNI-R" } };
        var row = Assert.Single(new StatTeacherIntegrationApplyBusinessRulesStage().Execute(source));
        Assert.Equal(("N/A", "UNI-R"), (row.DepartmentId, row.UniversityKey));
    }
    [Fact]
    public void Year_zero_is_preserved_without_new_positive_year_rule()
        => Assert.Equal(0, Run(Row() with { Year = "0" }).Year);

    private static StatTeacherIntegrationBusinessRow Run(StatTeacherIntegrationSourceRow row, string path = "/統計處/raw.xlsx")
        => Assert.Single(new StatTeacherIntegrationApplyBusinessRulesStage().Execute(Source(row) with { OriginalSourcePath = path }));
    private static StatTeacherIntegrationValidatedSource Source(StatTeacherIntegrationSourceRow row)
        => new([row], "/統計處/raw.xlsx", new Dictionary<string, string?> { ["0001"] = "UNI-1" }, [new("PERIOD", "114", "1")]);
    private static StatTeacherIntegrationSourceRow Row()
        => new(2, "114", "公立", "一般", "0001", "學校", "011", "系所", "專任", "TW", "臺灣", "編制內", "未滿25歲", "博士", "一般教師", "教授", "男", "3");
}
