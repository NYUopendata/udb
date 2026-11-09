using Dapper;
using Microsoft.Data.SqlClient;

namespace IPWeb.ReportImport.Cli.Queries;

public sealed record StatStudentEducationSystemReference(
    string? Dns,
    string? Level);

public sealed class StatStudentEducationSystemSchemaUnsupportedException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
}

public interface IStatStudentEducationSystemReferenceQueryService
{
    IReadOnlyList<StatStudentEducationSystemReference> GetActiveByName(string name);
}

public sealed class DapperStatStudentEducationSystemReferenceQueryService(
    IDbConnectionFactory connectionFactory) : IStatStudentEducationSystemReferenceQueryService
{
    public IReadOnlyList<StatStudentEducationSystemReference> GetActiveByName(string name)
    {
        using var connection = connectionFactory.CreateConnection();
        try
        {
            return connection.Query<StatStudentEducationSystemReference>(
                """
                SELECT DNS AS [Dns], LV AS [Level]
                FROM dbo.SYS_SYSTEM_DET
                WHERE ACTIVE = 'Y'
                  AND LTRIM(RTRIM(SYSTEM_NAME)) = @Name
                ORDER BY SYSTEM_DET_KEY
                """,
                new { Name = name.Trim() }).AsList();
        }
        catch (SqlException ex) when (ex.Number is 207 or 208)
        {
            throw new StatStudentEducationSystemSchemaUnsupportedException(
                "Configured Opendata reference database does not expose dbo.SYS_SYSTEM_DET with DNS/LV columns.",
                ex);
        }
    }
}
