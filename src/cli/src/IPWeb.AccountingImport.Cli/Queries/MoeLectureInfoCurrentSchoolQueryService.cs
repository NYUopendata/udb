using Dapper;

namespace IPWeb.AccountingImport.Cli.Queries;
public interface IMoeLectureInfoCurrentSchoolQueryService
{
    bool IsCurrent(string id);
    string? GetCurrentName(string id);
}

public sealed class DapperMoeLectureInfoCurrentSchoolQueryService(IDbConnectionFactory factory) : IMoeLectureInfoCurrentSchoolQueryService
{
    public string? GetCurrentName(string id)
    {
        using var connection = factory.CreateConnection();
        return connection.ExecuteScalar<string?>("""
   SELECT TOP 1 UNIVERSITY_CHT_NAME FROM dbo.SBRD_UNIVERSITY_MTL
   WHERE STAT_UNIVERSITY_ID COLLATE Latin1_General_100_BIN2=@Id AND DATALENGTH(CONVERT(nvarchar(max),STAT_UNIVERSITY_ID))=DATALENGTH(@Id)
    AND UPPER(ACTIVE) COLLATE Latin1_General_100_BIN2='Y' AND DATALENGTH(ACTIVE)=1
    AND UPPER(UNIVERSITY_STATE) COLLATE Latin1_General_100_BIN2='CURRENT' AND DATALENGTH(UNIVERSITY_STATE)=7
    AND UNIVERSITY_TYPE COLLATE Latin1_General_100_BIN2 IN ('Reg','Rel','Tech')
    AND ((UNIVERSITY_TYPE COLLATE Latin1_General_100_BIN2 IN ('Reg','Rel') AND DATALENGTH(UNIVERSITY_TYPE)=3) OR (UNIVERSITY_TYPE COLLATE Latin1_General_100_BIN2='Tech' AND DATALENGTH(UNIVERSITY_TYPE)=4))
   ORDER BY STAT_UNIVERSITY_ID
   """, new { Id = id });
    }

    public bool IsCurrent(string id)
    {
        if (string.IsNullOrEmpty(id))
            return false;
        using var connection = factory.CreateConnection();
        return connection.ExecuteScalar<int>("""
    SELECT COUNT(*) FROM SYS_B_UNIVERSITY u
    LEFT JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL m ON u.UNIVERSITY_ID=m.STAT_UNIVERSITY_ID
    WHERE u.UNIVERSITY_ID COLLATE Latin1_General_100_BIN2=@Id AND DATALENGTH(CONVERT(nvarchar(max),u.UNIVERSITY_ID))=DATALENGTH(@Id)
      AND u.ACTIVE='Y' AND (u.IS_OLD IS NULL OR u.IS_OLD <> 'Y')
      AND UPPER(TRIM(NCHAR(9)+NCHAR(10)+NCHAR(11)+NCHAR(12)+NCHAR(13)+NCHAR(32)+NCHAR(133)+NCHAR(160)+NCHAR(5760)+NCHAR(8192)+NCHAR(8193)+NCHAR(8194)+NCHAR(8195)+NCHAR(8196)+NCHAR(8197)+NCHAR(8198)+NCHAR(8199)+NCHAR(8200)+NCHAR(8201)+NCHAR(8202)+NCHAR(8232)+NCHAR(8233)+NCHAR(8239)+NCHAR(8287)+NCHAR(12288) FROM m.UNIVERSITY_STATE COLLATE Latin1_General_100_BIN2)) COLLATE Latin1_General_100_BIN2='CURRENT'
    """, new { Id = id }) > 0;
    }
}
