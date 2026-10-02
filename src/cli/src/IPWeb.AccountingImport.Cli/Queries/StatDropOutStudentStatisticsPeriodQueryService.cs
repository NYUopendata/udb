using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record StatDropOutStudentStatisticsPeriodKeyDto(string Key);

public interface IStatDropOutStudentStatisticsPeriodQueryService
{
    StatDropOutStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester);
}

public sealed class DapperStatDropOutStudentStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatDropOutStudentStatisticsPeriodQueryService
{
    public StatDropOutStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
            SELECT PERIOD_KEY
            FROM SYS_B_PERIOD
            WHERE YEAR = @Year AND SEMESTER = @Semester
            """,
            new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
}
