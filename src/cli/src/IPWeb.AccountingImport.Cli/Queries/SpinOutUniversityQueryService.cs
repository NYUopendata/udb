using System.Collections.Immutable;
using Dapper;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Queries;
public interface ISpinOutUniversityQueryService { ImmutableArray<SpinOutUniversity> LoadSnapshot(); }
public sealed class DapperSpinOutUniversityQueryService(IDbConnectionFactory connectionFactory) : ISpinOutUniversityQueryService
{
 public const string SnapshotSql="""
 SELECT u.UNIVERSITY_ID AS UniversityId, u.UNIVERSITY_KEY AS UniversityKey,
        u.UNIVERSITY_NAME AS UniversityName, sl1.DATA_NAME AS EducationSystem,
        sl.DATA_NAME AS BuildType,
        CASE WHEN u.IS_OLD='Y' THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsOld,
        m.UNIVERSITY_STATE AS State
 FROM SYS_B_UNIVERSITY u
 LEFT JOIN SSYS_COMBOBOX_LIST sl ON u.UNIVERSITY_KIND=sl.DATA_ID AND sl.DATA_TYPE='build_type'
 LEFT JOIN SSYS_COMBOBOX_LIST sl1 ON u.UNIVERSITY_TYPE=sl1.DATA_ID AND sl1.DATA_TYPE='university_type'
 LEFT JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL m ON u.UNIVERSITY_ID=m.STAT_UNIVERSITY_ID
 WHERE u.ACTIVE='Y'
 ORDER BY UNIVERSITY_ID
 """;
 public ImmutableArray<SpinOutUniversity> LoadSnapshot()
 {using var connection=connectionFactory.CreateConnection();return connection.Query<SpinOutUniversity>(SnapshotSql).ToImmutableArray();}
}
