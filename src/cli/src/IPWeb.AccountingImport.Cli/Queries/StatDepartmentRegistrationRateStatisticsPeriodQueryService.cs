using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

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
                SELECT PERIOD_KEY
                FROM SYS_B_PERIOD
                WHERE YEAR = @Year AND SEMESTER = @Semester
                """,
            new { Year = year, Semester = semester });
        return key is null ? null : new StatDepartmentRegistrationRateStatisticsPeriodKeyDto(key);
    }
}
