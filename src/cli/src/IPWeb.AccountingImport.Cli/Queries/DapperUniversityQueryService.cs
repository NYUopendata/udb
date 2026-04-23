using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class DapperUniversityQueryService(IDbConnectionFactory connectionFactory) : IUniversityQueryService
{
    private const string Sql = """
        select
            sl.DATA_NAME as BuildType,
            sl1.DATA_NAME as EducationSystem,
            u.UNIVERSITY_KEY as UniversityKey,
            u.UNIVERSITY_ID as UniversityId,
            u.UNIVERSITY_NAME as UniversityName,
            case when u.IS_OLD = 'Y' then cast(1 as bit) else cast(0 as bit) end as IsOld,
            m.UNIVERSITY_STATE as State
        from SYS_B_UNIVERSITY u
        left join SSYS_COMBOBOX_LIST sl
            on u.UNIVERSITY_KIND = sl.DATA_ID and sl.DATA_TYPE = 'build_type'
        left join SSYS_COMBOBOX_LIST sl1
            on u.UNIVERSITY_TYPE = sl1.DATA_ID and sl1.DATA_TYPE = 'university_type'
        left join OPENDATA_B_SBRD_UNIVERSITY_MTL m
            on u.UNIVERSITY_ID = m.STAT_UNIVERSITY_ID
        where u.ACTIVE = 'Y'
        order by u.UNIVERSITY_ID
        """;

    public IReadOnlyList<UniversityDto> ListUniversities()
    {
        using var connection = connectionFactory.CreateConnection();
        return connection.Query<UniversityDto>(Sql).ToArray();
    }
}
