using Dapper;
namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record StudentInternshipEducationSystemDto
{
    public string Key { get; init; } = string.Empty;
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}
public interface IStudentInternshipReferenceQueryService
{
    StudentInternshipEducationSystemDto? GetEducationSystem(string educationSystemName);
}
public sealed class StudentInternshipReferenceQueryService(IDbConnectionFactory connectionFactory) : IStudentInternshipReferenceQueryService
{
    public StudentInternshipEducationSystemDto? GetEducationSystem(string educationSystemName)
    {
        using var connection = connectionFactory.CreateConnection();
        return connection.QueryFirstOrDefault<StudentInternshipEducationSystemDto>(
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
    }
}
