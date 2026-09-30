using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatUniversityRegistrationRateStatisticsPeriodKeyResolver(IDbConnectionFactory connectionFactory)
    : IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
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
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatUniversityRegistrationRateStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatUniversityRegistrationRateStatisticsField.Semester.ToString()),
        ]);
    }
}
