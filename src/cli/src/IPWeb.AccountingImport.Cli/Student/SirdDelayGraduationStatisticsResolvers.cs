using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdDelayGraduationStatisticsEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdDelayGraduationStatisticsEduSystemResolver : ISirdDelayGraduationStatisticsEduSystemResolver
{
    private readonly ISirdDelayGraduationStatisticsReferenceQueryService queryService;
    public DapperSirdDelayGraduationStatisticsEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdDelayGraduationStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdDelayGraduationStatisticsEduSystemResolver(ISirdDelayGraduationStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdDelayGraduationStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var lookupValue = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{lookupValue}'.", sourceRowNumber, SirdDelayGraduationStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdDelayGraduationStatisticsRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdDelayGraduationStatisticsRptMstKeyResolver : ISirdDelayGraduationStatisticsRptMstKeyResolver
{
    private readonly ISirdDelayGraduationStatisticsReferenceQueryService queryService;
    public DapperSirdDelayGraduationStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdDelayGraduationStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdDelayGraduationStatisticsRptMstKeyResolver(ISirdDelayGraduationStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdDelayGraduationStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, SirdDelayGraduationStatisticsField.Year.ToString()),
        ]);
    }
}
