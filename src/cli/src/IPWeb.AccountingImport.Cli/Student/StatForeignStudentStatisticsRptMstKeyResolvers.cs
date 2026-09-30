using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatForeignStudentStatisticsRptMstKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatForeignStudentStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory) : IStatForeignStudentStatisticsRptMstKeyResolver
{
    public string Resolve(string year, string semester, int sourceRowNumber)
    {
        try
        {
            using var connection = connectionFactory.CreateConnection();
            var reportMasterKey = connection.QuerySingleOrDefault<string>(
                """
                SELECT TOP 1 RPT_MST_KEY
                FROM SYS_RPT_MST
                WHERE YEAR = @Year AND SEMESTER = @Semester AND ACTIVE = 'Y'
                ORDER BY RPT_MST_KEY
                """,
                new { Year = year, Semester = semester });

            if (!string.IsNullOrWhiteSpace(reportMasterKey))
            {
                return reportMasterKey.Trim();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, StatForeignStudentStatisticsField.Year.ToString()),
            ]);
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, StatForeignStudentStatisticsField.Year.ToString()),
        ]);
    }
}
