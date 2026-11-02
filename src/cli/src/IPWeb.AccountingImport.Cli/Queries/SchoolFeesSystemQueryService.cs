using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed record SchoolFeesSystemDto(string SYSTEM_DET_KEY);
public interface ISchoolFeesSystemQueryService
{
    SchoolFeesSystemDto? ByCode(string code);
    SchoolFeesSystemDto? ByName(string name);
}

public sealed class SchoolFeesSystemQueryService(IDbConnectionFactory factory) : ISchoolFeesSystemQueryService
{
    public SchoolFeesSystemDto? ByCode(string code)
    {
        using var connection = factory.CreateConnection();
        return connection.QueryFirstOrDefault<SchoolFeesSystemDto>(
            "SELECT SYSTEM_DET_KEY FROM SYS_SYSTEM_DET WHERE SCHOOL_SYSTEM=@Code", new { Code = code });
    }

    public SchoolFeesSystemDto? ByName(string name)
    {
        using var connection = factory.CreateConnection();
        return connection.QueryFirstOrDefault<SchoolFeesSystemDto>(
            "SELECT SYSTEM_DET_KEY FROM SYS_SYSTEM_DET WHERE SYSTEM_NAME=@Name", new { Name = name });
    }
}
