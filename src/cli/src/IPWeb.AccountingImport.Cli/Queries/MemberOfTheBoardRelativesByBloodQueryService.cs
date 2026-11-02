using Dapper;
namespace IPWeb.AccountingImport.Cli.Queries;

public interface IMemberOfTheBoardRelativesByBloodQueryService { MemberOfTheBoardRelativesByBloodUniversityRow? FindUniversity(string id); }
public sealed record MemberOfTheBoardRelativesByBloodUniversityRow(string? UniversityKey, string UniversityId, bool IsOld, string? State);
public sealed class DapperMemberOfTheBoardRelativesByBloodQueryService(IDbConnectionFactory factory) : IMemberOfTheBoardRelativesByBloodQueryService
{
    private IReadOnlyList<MemberOfTheBoardRelativesByBloodUniversityRow>? _rows;
    public MemberOfTheBoardRelativesByBloodUniversityRow? FindUniversity(string id)
    {
        if (_rows is null)
        {
            using var connection = factory.CreateConnection();
            _rows = connection.Query<MemberOfTheBoardRelativesByBloodUniversityRow>("""
    SELECT u.UNIVERSITY_KEY AS UniversityKey,u.UNIVERSITY_ID AS UniversityId,
     CASE WHEN u.IS_OLD='Y' THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsOld,m.UNIVERSITY_STATE AS State
    FROM SYS_B_UNIVERSITY u
    LEFT JOIN SSYS_COMBOBOX_LIST sl ON u.UNIVERSITY_KIND=sl.DATA_ID AND sl.DATA_TYPE='build_type'
    LEFT JOIN SSYS_COMBOBOX_LIST sl1 ON u.UNIVERSITY_TYPE=sl1.DATA_ID AND sl1.DATA_TYPE='university_type'
    LEFT JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL m ON u.UNIVERSITY_ID=m.STAT_UNIVERSITY_ID
    WHERE u.ACTIVE='Y' ORDER BY UNIVERSITY_ID
    """).ToArray();
        }
        return _rows.FirstOrDefault(row => row.UniversityId == id);
    }
}
