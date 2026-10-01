using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record StatSuspendStudentStatisticsPeriodKeyDto(string Key);

public interface IStatSuspendStudentStatisticsPeriodQueryService
{
    StatSuspendStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester);
}

public sealed class DapperStatSuspendStudentStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatSuspendStudentStatisticsPeriodQueryService
{
    public StatSuspendStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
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
