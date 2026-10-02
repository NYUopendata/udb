using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class DapperUniversityQueryService(IDbConnectionFactory connectionFactory) : IUniversityQueryService
{
    public const string CurrentUniversityKeySql = """
        SELECT DISTINCT u.UNIVERSITY_KEY,u.UNIVERSITY_NAME
        FROM SYS_B_UNIVERSITY u
        WHERE RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4)=@UniversityId
          AND u.ACTIVE='Y'
          AND (u.IS_OLD IS NULL OR u.IS_OLD <> 'Y')
          AND EXISTS (
              SELECT 1 FROM OPENDATA_B_SBRD_UNIVERSITY_MTL m
              WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID
                AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT'
          )
        """;

    public UniversityKeyDto? GetUniversityKey(string universityId)
    {
        using var connection = connectionFactory.CreateConnection();
        return connection.QuerySingleOrDefault<UniversityKeyDto>(
            CurrentUniversityKeySql,
            new { UniversityId = universityId });
    }
}
