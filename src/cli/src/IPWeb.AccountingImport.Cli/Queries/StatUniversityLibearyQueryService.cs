using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;
public interface IStatUniversityLibearyQueryService
{
    string GetUniversityKey(string id);
}

public sealed class DapperStatUniversityLibearyQueryService(IDbConnectionFactory factory) : IStatUniversityLibearyQueryService
{
    public string GetUniversityKey(string id)
    {
        using var connection = factory.CreateConnection();
        return connection.ExecuteScalar<string?>("SELECT UNIVERSITY_KEY FROM SYS_B_UNIVERSITY WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@Id", new { Id = id })?.Trim() ?? "";
    }
}
