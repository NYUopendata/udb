using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed record ResolvedEduSystem(string Key, string Id, string Name);

public interface IEduSystemResolver
{
    ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber);
}

public sealed class DapperEduSystemResolver : IEduSystemResolver
{
    private readonly IStudentInternshipReferenceQueryService queryService;
    public DapperEduSystemResolver(IDbConnectionFactory connectionFactory)
        : this(new StudentInternshipReferenceQueryService(connectionFactory)) { }
    public DapperEduSystemResolver(IStudentInternshipReferenceQueryService queryService)
        => this.queryService = queryService;

    public ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber)
    {
        try
        {
            var system = queryService.GetEducationSystem(educationSystemName);

            if (system is not null &&
                !string.IsNullOrWhiteSpace(system.Key) &&
                !string.IsNullOrWhiteSpace(system.Id))
            {
                return new ResolvedEduSystem(
                    system.Key.Trim(),
                    system.Id.Trim(),
                    system.Name.Trim());
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("EducationSystemLookupUnavailable", ex.Message, sourceRowNumber, StudentInternshipInstitutionField.EducationSystemName.ToString()),
            ]);
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("EducationSystemLookupNotFound", $"Cannot resolve education system '{educationSystemName}'.", sourceRowNumber, StudentInternshipInstitutionField.EducationSystemName.ToString()),
        ]);
    }
}
