using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.ReportImport.Cli.CommandLine;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class CurrentTeacherImportTests
{
    [Theory]
    [InlineData("114")]
    [InlineData("115")]
    public void Promotion_preserves_source_year_in_all_four_ranks(string year)
    {
        var rows=new TeacherPromotionContractBoundary().Expand([new(2,year,"TVEDB","0022","是","專門著作(學術)","14","4","10","0")]);
        Assert.Equal(4,rows.Count);
        Assert.All(rows,r=>Assert.Equal(int.Parse(year),r.Year));
        Assert.Equal(new[]{14,4,10,0},rows.Select(r=>r.Count));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    public void Promotion_rejects_invalid_year(string year)
        => Assert.Throws<InvalidDataException>(()=>new TeacherPromotionContractBoundary().Expand([new(2,year,"TVEDB","0022","是","專門著作(學術)","14","4","10","0")]));

    [Fact]
    public void Current_hourly_fare_retains_roc_date_and_four_salary_amounts()
    {
        var rows=CurrentTeacherImportCommand.CurrentHourlyFareRows(Row("114/02/01"),"tvedb","000000000001","000000000002").ToArray();
        Assert.Equal(new[]{1070,920,855,780},rows.Select(r=>r.Target.Salary));
        Assert.All(rows,r=>{Assert.Equal("114/02/01",r.Target.Date);Assert.Equal("Y",r.Target.SameAsPublicUniversity);Assert.Equal("N",r.Target.Active);});
    }

    [Fact]
    public void Current_hourly_fare_rejects_invalid_calendar_date()
        => Assert.ThrowsAny<Exception>(()=>CurrentTeacherImportCommand.CurrentHourlyFareRows(Row("114/02/30"),"tvedb","000000000001","000000000002").ToArray());

    private static WorksheetRow Row(string date)=>new(2,["115","上","1018","校名","日間","是-相同",date,"1070","920","855","780"]);
}
