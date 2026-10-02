using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatStudentStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatStudentStatisticsPeriodKeyResolver(IStatStudentStatisticsPeriodQueryService queryService) : IStatStudentStatisticsPeriodKeyResolver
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
            throw new StatStudentStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatStudentStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatStudentStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatStudentStatisticsField.Semester.ToString()),
        ]);
    }
}
