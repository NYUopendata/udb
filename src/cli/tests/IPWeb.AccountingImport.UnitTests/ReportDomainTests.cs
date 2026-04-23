using IP.Report.Domain.Shared;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class ReportDomainTests
{
    [Theory]
    [InlineData("會計處", "ACCOUNTING")]
    [InlineData("教育部", "MOE")]
    [InlineData("高教深耕", "HEDB")]
    [InlineData("技專校院", "TVEDB")]
    [InlineData("統計處", "STAT")]
    [InlineData("unknown-source", "N/A")]
    public void ReportDataSource_infers_source_id(string sourceText, string expected)
    {
        var dataSource = ReportDataSource.FromText(sourceText);

        Assert.Equal(expected, dataSource.Id);
    }

    [Fact]
    public void ReportYearType_matches_legacy_file_name_only_rules()
    {
        var yearType = ReportYearType.Infer("私立", "公立學校來源.xlsx", ["私立學校可用資金"]);

        Assert.Equal("FY", yearType.Name);
    }

    [Fact]
    public void ReportYearType_unknown_file_name_returns_not_available()
    {
        var yearType = ReportYearType.Infer("私立", "unknown.xlsx", ["私立學校可用資金"]);

        Assert.Equal("N/A", yearType.Name);
    }

    [Fact]
    public void UniversityCode_pads_numeric_id_to_four_digits()
    {
        var code = UniversityCode.FromText("7");

        Assert.Equal("0007", code.Value);
    }

    [Fact]
    public void UniversityCode_preserves_non_numeric_legacy_code()
    {
        var code = UniversityCode.FromText(" A001 ");

        Assert.Equal("A001", code.Value);
    }

    [Fact]
    public void UniversityInfo_reports_missing_key_and_old_school()
    {
        var university = UniversityInfo.Create(
            buildType: "私立",
            educationSystem: "一般大學",
            universityKey: "",
            universityId: "0001",
            universityName: "測試大學",
            isOld: true,
            state: "CURRENT");

        var issues = university.Validate();

        Assert.Contains(issues, issue => issue.Message == "查無此學校基本資料");
        Assert.Contains(issues, issue => issue.Message == "學校代碼已不在最新名單中");
    }
}
