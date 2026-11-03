using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Teacher;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class StatTeacherIntegrationPeriodSqlTests
{
    [TeacherPeriodLocalSqlFact]
    public void Period_service_materializes_native_SQL_integers_as_ordered_comparison_strings()
    {
        var value = Environment.GetEnvironmentVariable("IPWEB_TEACHER_TEST_CONNECTION")!;
        var settings = new SqlConnectionStringBuilder(value);
        Assert.Matches(@"^127\.0\.0\.1,\d+$", settings.DataSource);
        Assert.StartsWith("IPWEB_", settings.InitialCatalog);
        using var connection = new SqlConnection(value); connection.Open();
        Assert.Equal(settings.InitialCatalog, connection.QuerySingle<string>("SELECT DB_NAME()"));
        var native = connection.Query<NativePeriod>("SELECT PERIOD_KEY AS PeriodKey, [YEAR] AS Year, SEMESTER AS Semester FROM SYS_B_PERIOD ORDER BY PERIOD_KEY").ToArray();
        Assert.NotEmpty(native);
        var expected = native.Select(p => new StatTeacherIntegrationPeriod(p.PeriodKey,
            p.Year.ToString(CultureInfo.InvariantCulture), p.Semester.ToString(CultureInfo.InvariantCulture))).ToArray();
        var actual = new StatTeacherIntegrationPeriodQueryService(new SqlConnectionFactory(value)).ReadPeriods();
        Assert.Equal(expected, actual);
    }

    private sealed class NativePeriod
    {
        public string PeriodKey { get; set; } = "";
        public int Year { get; set; }
        public int Semester { get; set; }
    }
}

public sealed class TeacherPeriodLocalSqlFactAttribute : FactAttribute
{
    public TeacherPeriodLocalSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IPWEB_TEACHER_TEST_CONNECTION")))
            Skip = "Requires explicitly configured isolated loopback SQL fixture with SYS_B_PERIOD INT reference rows.";
    }
}
