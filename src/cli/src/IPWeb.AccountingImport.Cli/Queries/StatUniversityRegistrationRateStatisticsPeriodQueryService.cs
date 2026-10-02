using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record StatUniversityRegistrationRateStatisticsPeriodKeyDto(string Key);

public interface IStatUniversityRegistrationRateStatisticsPeriodQueryService
{
    StatUniversityRegistrationRateStatisticsPeriodKeyDto? GetPeriod(string year, string semester);
}

public sealed class DapperStatUniversityRegistrationRateStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatUniversityRegistrationRateStatisticsPeriodQueryService
{
    public StatUniversityRegistrationRateStatisticsPeriodKeyDto? GetPeriod(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
                SELECT PERIOD_KEY
                FROM SYS_B_PERIOD
                WHERE YEAR = @Year AND SEMESTER = @Semester
                """,
            new { Year = year, Semester = semester });
        return key is null ? null : new StatUniversityRegistrationRateStatisticsPeriodKeyDto(key);
    }
}
