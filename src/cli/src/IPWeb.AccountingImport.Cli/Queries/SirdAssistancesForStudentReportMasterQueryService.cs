using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record SirdAssistancesForStudentReportMasterKeyDto(string Key);

public interface ISirdAssistancesForStudentReportMasterQueryService
{
    SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester);
}

public sealed class DapperSirdAssistancesForStudentReportMasterQueryService(IDbConnectionFactory connectionFactory)
    : ISirdAssistancesForStudentReportMasterQueryService
{
    public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string year, string semester)
    {
        using var connection = connectionFactory.CreateConnection();
        var key = connection.QuerySingleOrDefault<string>(
            """
            SELECT TOP 1 RPT_MST_KEY
            FROM SYS_RPT_MST
            WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'
            """, new { Year = year, Semester = semester });
        return key is null ? null : new(key);
    }
}
