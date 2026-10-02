using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatSystemRegistrationRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatSystemRegistrationRateStatisticsPeriodKeyResolver
    : IStatSystemRegistrationRateStatisticsPeriodKeyResolver
{
    private readonly IStatSystemRegistrationRateStatisticsPeriodQueryService references;

    public DapperStatSystemRegistrationRateStatisticsPeriodKeyResolver(IDbConnectionFactory connectionFactory)
        : this(new DapperStatSystemRegistrationRateStatisticsPeriodQueryService(connectionFactory)) { }

    public DapperStatSystemRegistrationRateStatisticsPeriodKeyResolver(IStatSystemRegistrationRateStatisticsPeriodQueryService references)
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
            throw new StatSystemRegistrationRateStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatSystemRegistrationRateStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatSystemRegistrationRateStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatSystemRegistrationRateStatisticsField.Semester.ToString()),
        ]);
    }
}
