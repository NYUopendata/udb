using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record StatForeignStudentStatisticsReportMasterKeyDto(string Key);

public interface IStatForeignStudentStatisticsReportMasterQueryService
{
    StatForeignStudentStatisticsReportMasterKeyDto? GetReportMasterKey(string year, string semester);
}

public sealed class DapperStatForeignStudentStatisticsReportMasterQueryService(IDbConnectionFactory connectionFactory)
    : IStatForeignStudentStatisticsReportMasterQueryService
{
    public StatForeignStudentStatisticsReportMasterKeyDto? GetReportMasterKey(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
            SELECT TOP 1 RPT_MST_KEY
            FROM SYS_RPT_MST
            WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'
            ORDER BY RPT_MST_KEY
            """,
            new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
}
