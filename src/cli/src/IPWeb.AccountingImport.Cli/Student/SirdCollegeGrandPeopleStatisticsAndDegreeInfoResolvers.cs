using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public interface ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
{
    string Mode { get; }

    ResolvedEduSystem Resolve(string? educationSystemCode, string educationSystemName, int sourceRowNumber);
}

public sealed class DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver
{
    private readonly ISirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService queryService;
    public DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(IDbConnectionFactory connectionFactory) : this(new DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService(connectionFactory)) { }
    public DapperSirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver(ISirdCollegeGrandPeopleStatisticsAndDegreeInfoReferenceQueryService queryService) => this.queryService = queryService;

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
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName.ToString()),
            ]);
        }

        var token = !string.IsNullOrWhiteSpace(educationSystemCode)
            ? $"{educationSystemCode.Trim()} / {educationSystemName.Trim()}"
            : educationSystemName.Trim();
        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{token}'.", sourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName.ToString()),
        ]);
    }
}
