using Dapper;

namespace IPWeb.ReportImport.Cli.Queries;

public sealed record StatStudentStatisticsPeriodKeyDto(string Key);

public interface IStatStudentStatisticsPeriodQueryService
{
    StatStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester);
}

public sealed class DapperStatStudentStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatStudentStatisticsPeriodQueryService
{
    public StatStudentStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
            SELECT RPT_MST_KEY
            FROM SYS_RPT_MST
            WHERE ACTIVE = 'Y' AND YEAR = @Year AND SEMESTER = @Semester
            """,
            new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
}
