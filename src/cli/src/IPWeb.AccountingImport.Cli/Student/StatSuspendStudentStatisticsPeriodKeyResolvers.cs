using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatSuspendStudentStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatSuspendStudentStatisticsPeriodKeyResolver(IStatSuspendStudentStatisticsPeriodQueryService queryService)
    : IStatSuspendStudentStatisticsPeriodKeyResolver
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
            throw new StatSuspendStudentStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatSuspendStudentStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatSuspendStudentStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatSuspendStudentStatisticsField.Semester.ToString()),
        ]);
    }
}
