using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface IStatForeignStudentStatisticsRptMstKeyResolver
{
    string Resolve(string year, string semester, int sourceRowNumber);
}

public sealed class DapperStatForeignStudentStatisticsRptMstKeyResolver(IStatForeignStudentStatisticsReportMasterQueryService queryService) : IStatForeignStudentStatisticsRptMstKeyResolver
{
    public string Resolve(string year, string semester, int sourceRowNumber)
    {
        try
        {
            var reportMasterKey = queryService.GetReportMasterKey(year, semester)?.Key;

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
