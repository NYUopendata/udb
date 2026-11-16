using Dapper;

namespace IPWeb.ReportImport.Cli.Queries;

public sealed record StatDepartmentRegistrationRateStatisticsPeriodKeyDto(string Key);

public interface IStatDepartmentRegistrationRateStatisticsPeriodQueryService
{
    StatDepartmentRegistrationRateStatisticsPeriodKeyDto? GetPeriod(string year, string semester);
}

public sealed class DapperStatDepartmentRegistrationRateStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatDepartmentRegistrationRateStatisticsPeriodQueryService
{
    public StatDepartmentRegistrationRateStatisticsPeriodKeyDto? GetPeriod(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
                SELECT RPT_MST_KEY
                FROM SYS_RPT_MST
                WHERE ACTIVE = 'Y' AND YEAR = @Year AND SEMESTER = @Semester
                """,
            new { Year = year, Semester = semester });
        return key is null ? null : new StatDepartmentRegistrationRateStatisticsPeriodKeyDto(key);
    }
}
