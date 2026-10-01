using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatUniversityRegistrationRateStatisticsPeriodKeyResolver
    : IStatUniversityRegistrationRateStatisticsPeriodKeyResolver
{
    private readonly IStatUniversityRegistrationRateStatisticsPeriodQueryService references;

    public DapperStatUniversityRegistrationRateStatisticsPeriodKeyResolver(IDbConnectionFactory connectionFactory)
        : this(new DapperStatUniversityRegistrationRateStatisticsPeriodQueryService(connectionFactory)) { }

    public DapperStatUniversityRegistrationRateStatisticsPeriodKeyResolver(IStatUniversityRegistrationRateStatisticsPeriodQueryService references)
        => this.references = references;

    public string Resolve(string year, string semester, int sourceRowNumber)
    {
        try
        {
            var periodKey = references.GetPeriod(year, semester)?.Key;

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
