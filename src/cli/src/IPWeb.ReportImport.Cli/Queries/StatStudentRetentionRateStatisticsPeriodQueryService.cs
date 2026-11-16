using Dapper;

namespace IPWeb.ReportImport.Cli.Queries;

public sealed record StatStudentRetentionRateStatisticsPeriodKeyDto(string Key);

public interface IStatStudentRetentionRateStatisticsPeriodQueryService
{
    StatStudentRetentionRateStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester);
}

public sealed class DapperStatStudentRetentionRateStatisticsPeriodQueryService(IDbConnectionFactory connectionFactory)
    : IStatStudentRetentionRateStatisticsPeriodQueryService
{
    public StatStudentRetentionRateStatisticsPeriodKeyDto? GetPeriodKey(string year, string semester)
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
