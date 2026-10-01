using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdParticipationEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdParticipationEduSystemResolver : ISirdParticipationEduSystemResolver
{
    private readonly ISirdParticipationReferenceQueryService queryService;
    public DapperSirdParticipationEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdParticipationReferenceQueryService(connectionFactory)) { }
    public DapperSirdParticipationEduSystemResolver(ISirdParticipationReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdParticipationStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdParticipationStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var token = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdParticipationStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{token}'.", sourceRowNumber, SirdParticipationStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdParticipationRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdParticipationRptMstKeyResolver : ISirdParticipationRptMstKeyResolver
{
    private readonly ISirdParticipationReferenceQueryService queryService;
    public DapperSirdParticipationRptMstKeyResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdParticipationReferenceQueryService(connectionFactory)) { }
    public DapperSirdParticipationRptMstKeyResolver(ISirdParticipationReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdParticipationStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdParticipationStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdParticipationStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/2.", sourceRowNumber, SirdParticipationStatisticsField.Year.ToString()),
        ]);
    }
}
