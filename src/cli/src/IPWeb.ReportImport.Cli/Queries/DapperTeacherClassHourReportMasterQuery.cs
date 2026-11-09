using Dapper;
using IPWeb.ReportImport.Cli.Teacher;

namespace IPWeb.ReportImport.Cli.Queries;

public sealed class DapperTeacherClassHourReportMasterQuery(IDbConnectionFactory factory) : ITeacherClassHourReportMasterQuery
{
    public const string Sql = """
        SELECT DISTINCT RPT_MST_KEY
        FROM SYS_RPT_MST
        WHERE [YEAR] = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'
        """;

    public string? GetReportMasterKey(string year, string semester)
    {
        using var connection = factory.CreateConnection();
        return connection.QuerySingleOrDefault<string>(Sql, new { Year = year, Semester = semester });
    }
}
