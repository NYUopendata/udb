using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationPeriodTests
{
    [Fact]
    public void Integer_schema_requires_explicit_projection_for_string_record_constructor()
    {
        using var table = new DataTable();
        table.Columns.Add("PeriodKey", typeof(string));
        table.Columns.Add("Year", typeof(int));
        table.Columns.Add("Semester", typeof(int));
        table.Rows.Add("000000000001", 114, 1);
        using var reader = table.CreateDataReader();
        Assert.True(reader.Read());
        Assert.Throws<InvalidOperationException>(() => reader.GetRowParser<StatTeacherIntegrationPeriod>());
    }

    [Theory]
    [InlineData("114", "1")]
    [InlineData("-2147483648", "2147483647")]
    public void Query_projection_preserves_int_text_and_has_matching_Dapper_constructor(string year, string semester)
    {
        Assert.Contains("CONVERT(varchar(11), [YEAR]) AS Year", StatTeacherIntegrationPeriodQueryService.Sql);
        Assert.Contains("CONVERT(varchar(11), SEMESTER) AS Semester", StatTeacherIntegrationPeriodQueryService.Sql);
        Assert.Contains("ORDER BY PERIOD_KEY", StatTeacherIntegrationPeriodQueryService.Sql);
        using var table = new DataTable();
        table.Columns.Add("PeriodKey", typeof(string)); table.Columns.Add("Year", typeof(string)); table.Columns.Add("Semester", typeof(string));
        table.Rows.Add("000000000001", year, semester);
        using var reader = table.CreateDataReader(); Assert.True(reader.Read());
        Assert.Equal(new StatTeacherIntegrationPeriod("000000000001", year, semester), reader.GetRowParser<StatTeacherIntegrationPeriod>()(reader));
    }
}
