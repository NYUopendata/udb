using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver : ISirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver
{
    private readonly ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService queryService;
    public DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdContinuingEducationAndExchangeStudentsStatisticsEduSystemResolver(ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService queryService) => this.queryService = queryService;

    public string Mode => "Dapper";

    public ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber)
    {
        try
        {
            var resolved = queryService.GetEducationSystem(educationSystemCode, educationSystemName);
            if (resolved is not null && !string.IsNullOrWhiteSpace(resolved.Key))
            {
                return new ResolvedEduSystem(resolved.Key.Trim(), resolved.Id.Trim(), resolved.Name.Trim());
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var lookupValue = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{lookupValue}'.", sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver : ISirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver
{
    private readonly ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService queryService;
    public DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdContinuingEducationAndExchangeStudentsStatisticsRptMstKeyResolver(ISirdContinuingEducationAndExchangeStudentsStatisticsReferenceQueryService queryService) => this.queryService = queryService;

    public string Mode => "Dapper";

    public string Resolve(int year, int semester, int sourceRowNumber)
    {
        try
        {
            var key = queryService.GetReportMasterKey(year, semester)?.Key;

            if (!string.IsNullOrWhiteSpace(key))
            {
                return key.Trim();
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year.ToString()),
        ]);
    }
}
