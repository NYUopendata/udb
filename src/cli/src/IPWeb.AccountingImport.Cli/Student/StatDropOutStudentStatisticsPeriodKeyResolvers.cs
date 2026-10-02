using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatDropOutStudentStatisticsPeriodKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatDropOutStudentStatisticsPeriodKeyResolver(IStatDropOutStudentStatisticsPeriodQueryService queryService)
    : IStatDropOutStudentStatisticsPeriodKeyResolver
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
            throw new StatDropOutStudentStatisticsImportException(
            [
                new("PeriodLookupUnavailable", ex.Message, sourceRowNumber, StatDropOutStudentStatisticsField.Semester.ToString()),
            ]);
        }

        throw new StatDropOutStudentStatisticsImportException(
        [
            new("PeriodLookupNotFound", $"Cannot resolve period key for {year}/{semester}.", sourceRowNumber, StatDropOutStudentStatisticsField.Semester.ToString()),
        ]);
    }
}
