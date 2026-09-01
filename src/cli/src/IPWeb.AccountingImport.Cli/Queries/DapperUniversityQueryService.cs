using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class DapperUniversityQueryService(IDbConnectionFactory connectionFactory) : IUniversityQueryService
{
    public const string LegacyGetUniversityKeySql = """
        SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
        FROM SYS_B_UNIVERSITY
        WHERE RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)=@UniversityId
        """;

    public const string GetUniversityKeyByNormalizedIdSql = """
        SELECT UNIVERSITY_KEY,UNIVERSITY_NAME
        FROM SYS_B_UNIVERSITY
        WHERE UNIVERSITY_ID = @UniversityId
          AND ACTIVE = 'Y'
          AND ISNULL(IS_OLD, 'N') <> 'Y'
        """;

    public UniversityKeyDto? GetUniversityKey(string universityId)
    {
        using var connection = connectionFactory.CreateConnection();
        return connection.QueryFirstOrDefault<UniversityKeyDto>(
            LegacyGetUniversityKeySql,
            new { UniversityId = universityId });
    }

    public UniversityKeyDto? GetUniversityKeyByNormalizedId(string universityId)
    {
        using var connection = connectionFactory.CreateConnection();
        return connection.QuerySingleOrDefault<UniversityKeyDto>(
            GetUniversityKeyByNormalizedIdSql,
            new { UniversityId = universityId });
    }
}
