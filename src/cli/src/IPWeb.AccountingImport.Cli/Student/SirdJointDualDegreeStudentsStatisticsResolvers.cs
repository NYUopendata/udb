using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdJointDualDegreeStudentsStatisticsEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdJointDualDegreeStudentsStatisticsEduSystemResolver : ISirdJointDualDegreeStudentsStatisticsEduSystemResolver
{
    private readonly ISirdJointDualDegreeStudentsStatisticsReferenceQueryService queryService;
    public DapperSirdJointDualDegreeStudentsStatisticsEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdJointDualDegreeStudentsStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdJointDualDegreeStudentsStatisticsEduSystemResolver(ISirdJointDualDegreeStudentsStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.EducationSystemName.ToString()),
            ]);
        }

        var lookupValue = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{lookupValue}'.", sourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.EducationSystemName.ToString()),
        ]);
    }
}

public interface ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver
{
    string Mode { get; }

    string Resolve(int year, int semester, int sourceRowNumber);
}

public sealed class DapperSirdJointDualDegreeStudentsStatisticsRptMstKeyResolver : ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver
{
    private readonly ISirdJointDualDegreeStudentsStatisticsReferenceQueryService queryService;
    public DapperSirdJointDualDegreeStudentsStatisticsRptMstKeyResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdJointDualDegreeStudentsStatisticsReferenceQueryService(connectionFactory)) { }
    public DapperSirdJointDualDegreeStudentsStatisticsRptMstKeyResolver(ISirdJointDualDegreeStudentsStatisticsReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("ReportMasterLookupUnavailable", ex.Message, sourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.Year.ToString()),
            ]);
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("ReportMasterLookupNotFound", $"Cannot resolve report master key for {year}/{semester}.", sourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.Year.ToString()),
        ]);
    }
}
