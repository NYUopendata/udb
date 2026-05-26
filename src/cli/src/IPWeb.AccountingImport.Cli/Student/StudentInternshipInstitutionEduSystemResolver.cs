using Dapper;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed record ResolvedEduSystem(string Key, string Id, string Name);

public interface IEduSystemResolver
{
    ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber);
}

public sealed class DapperEduSystemResolver(IDbConnectionFactory connectionFactory) : IEduSystemResolver
{
    public ResolvedEduSystem Resolve(string educationSystemName, int sourceRowNumber)
    {
        try
        {
            using var connection = connectionFactory.CreateConnection();
            var system = connection.QueryFirstOrDefault<ResolvedEduSystem>(
                """
                SELECT TOP 1
                    SYSTEM_DET_KEY AS [Key],
                    SCHOOL_SYSTEM AS [Id],
                    SYSTEM_NAME AS [Name]
                FROM SYS_SYSTEM_DET
                WHERE LTRIM(RTRIM(SYSTEM_NAME)) = @Name
                ORDER BY SYSTEM_DET_KEY
                """,
                new { Name = educationSystemName.Trim() });

            if (system is not null &&
                !string.IsNullOrWhiteSpace(system.Key) &&
                !string.IsNullOrWhiteSpace(system.Id))
            {
                return system with
                {
                    Key = system.Key.Trim(),
                    Id = system.Id.Trim(),
                    Name = system.Name.Trim(),
                };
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
