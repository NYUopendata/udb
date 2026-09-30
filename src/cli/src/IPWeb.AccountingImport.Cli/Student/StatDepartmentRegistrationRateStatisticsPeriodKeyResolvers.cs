using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(IDbConnectionFactory connectionFactory)
    : IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
{
    public string Resolve(string year, string semester, int sourceRowNumber)
    {
        try
        {
            using var connection = connectionFactory.CreateConnection();
            var periodKey = connection.QuerySingleOrDefault<string>(
                """
                SELECT PERIOD_KEY
                FROM SYS_B_PERIOD
                WHERE YEAR = @Year AND SEMESTER = @Semester
                """,
                new { Year = year, Semester = semester });

            if (!string.IsNullOrWhiteSpace(periodKey))
            {
                return periodKey.Trim();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatDepartmentRegistrationRateStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatDepartmentRegistrationRateStatisticsField.Semester.ToString()),
        ]);
    }
}
