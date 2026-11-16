using Dapper;

namespace IPWeb.ReportImport.Cli.Queries;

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
                SELECT RPT_MST_KEY
                FROM SYS_RPT_MST
                WHERE ACTIVE = 'Y' AND YEAR = @Year AND SEMESTER = @Semester
                """,
            new { Year = year, Semester = semester });
        return key is null ? null : new StatUniversityRegistrationRateStatisticsPeriodKeyDto(key);
    }
}
