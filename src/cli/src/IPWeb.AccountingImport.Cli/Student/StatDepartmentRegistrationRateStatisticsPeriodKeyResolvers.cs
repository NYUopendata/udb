using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
    : IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver
{
    private readonly IStatDepartmentRegistrationRateStatisticsPeriodQueryService references;

    public DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(IDbConnectionFactory connectionFactory)
        : this(new DapperStatDepartmentRegistrationRateStatisticsPeriodQueryService(connectionFactory)) { }

    public DapperStatDepartmentRegistrationRateStatisticsPeriodKeyResolver(IStatDepartmentRegistrationRateStatisticsPeriodQueryService references)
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
