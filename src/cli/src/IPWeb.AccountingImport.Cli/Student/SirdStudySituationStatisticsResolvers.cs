using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdStudySituationStatisticsEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdStudySituationStatisticsEduSystemResolver : ISirdStudySituationStatisticsEduSystemResolver
{
    private readonly ISirdStudySituationStatisticsReferenceQueryService queryService;
    public DapperSirdStudySituationStatisticsEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdStudySituationStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdStudySituationStatisticsEduSystemResolver(ISirdStudySituationStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdStudySituationStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdStudySituationStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var lookupValue = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdStudySituationStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{lookupValue}'.", sourceRowNumber, SirdStudySituationStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdStudySituationStatisticsRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdStudySituationStatisticsRptMstKeyResolver : ISirdStudySituationStatisticsRptMstKeyResolver
{
    private readonly ISirdStudySituationStatisticsReferenceQueryService queryService;
    public DapperSirdStudySituationStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdStudySituationStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdStudySituationStatisticsRptMstKeyResolver(ISirdStudySituationStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdStudySituationStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdStudySituationStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdStudySituationStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, SirdStudySituationStatisticsField.Year.ToString()),
        ]);
    }
}
