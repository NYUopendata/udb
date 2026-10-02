using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatStudentRetentionRateStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatStudentRetentionRateStatisticsPeriodKeyResolver(IStatStudentRetentionRateStatisticsPeriodQueryService queryService)
    : IStatStudentRetentionRateStatisticsPeriodKeyResolver
{
    public string Resolve(string year, string semester, int sourceRowNumber)
    {
        try
        {
            var periodKey = queryService.GetPeriodKey(year, semester)?.Key;

            if (!string.IsNullOrWhiteSpace(periodKey))
            {
                return periodKey.Trim();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatStudentRetentionRateStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatStudentRetentionRateStatisticsField.Semester.ToString()),
        ]);
    }
}
