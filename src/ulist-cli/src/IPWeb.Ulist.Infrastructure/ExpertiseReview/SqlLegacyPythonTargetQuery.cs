using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonTargetObservation(string QcKey,int QcRptSeq,LegacyPythonTarget? Target,string? Error,string EvidenceHash);
public sealed record LegacyPythonTargetSnapshot(IReadOnlyList<LegacyPythonTargetObservation> Rows,string EvidenceHash);
public sealed class SqlLegacyPythonTargetQuery(string connectionString)
{
    public async Task<LegacyPythonTargetSnapshot> ReadAsync(IEnumerable<string> qcKeys,CancellationToken ct=default)
    {
        ArgumentNullException.ThrowIfNull(qcKeys);
        var keys=qcKeys.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        if(keys.Any(x=>string.IsNullOrEmpty(x)))throw new ArgumentException("ExpertiseReview.LegacyQcKeyInvalid");
        ct.ThrowIfCancellationRequested();
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(ct);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        var result=await ReadAsync(c,t,keys,ct);await t.CommitAsync(ct);return result;
    }
    internal static async Task<LegacyPythonTargetSnapshot> ReadAsync(SqlConnection c,SqlTransaction t,IReadOnlyList<string> keys,CancellationToken ct)
    {
        await using var q=new SqlCommand(Sql,c,t){CommandTimeout=120};
        q.Parameters.Add("@keys",SqlDbType.NVarChar,-1).Value=ReviewPreparation.CanonicalJson(keys);
        var raw=new List<object?[]>();
        await using(var reader=await q.ExecuteReaderAsync(ct))
            while(await reader.ReadAsync(ct))
            {
                var row=new object?[reader.FieldCount];
                for(var i=0;i<row.Length;i++)row[i]=reader.IsDBNull(i)?null:reader.GetValue(i);
                raw.Add(row);
            }
        var observations=new List<LegacyPythonTargetObservation>();
        foreach(var group in raw.GroupBy(row=>(int)row[0]!).OrderBy(g=>g.Key))
        {
            var rows=group.ToArray();var first=rows[0];var key=(string)first[1]!;
            var hash=Digest(rows.Select(ReviewPreparation.CanonicalJson).Order(StringComparer.Ordinal).ToArray());
            LegacyPythonTarget? target=null;string? error=null;
            if(rows.Length!=1)error="TargetSourceAmbiguous";
            else
            {
                string? S(int i)=>first[i] as string;
                var source=S(5);var batch=S(12);var sourceRow=S(13);var mapBatch=S(14);var mapRow=S(15);
                var provider=S(11);var period=S(6);
                if(first[3] is not int year||year<=0||!Token(S(2))||!Token(S(4))||!Token(period)
                    ||source is not ("SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")||S(7) is null||S(8) is null
                    ||S(19)!=S(2)||S(20)!=S(22)||S(21)!=period
                    ||S(9) is not ("Y" or "N")||S(10) is not ("Y" or "N")||S(17)!=period||S(18)!=period
                    ||provider is not (null or "HEDB" or "TVEDB")
                    ||batch is not null&&!Token(batch)||sourceRow is not null&&!Token(sourceRow)
                    ||mapBatch is not null&&(!Token(mapBatch)||!Token(mapRow)||provider is null
                        ||S(23)!=S(2)||S(24)!=source
                        ||S(16)!=(source=="SYS_B_TEACHER"?"TEACHER_KEY":"TEACHER_WRONG_KEY")
                        ||batch is not null&&batch!=mapBatch||sourceRow is not null&&sourceRow!=mapRow))
                    error="TargetSourceIncomplete";
                else target=new(group.Key,key,S(2)!,year,S(4)!,source!,period!,S(7)!,S(8)!,S(9)!,S(10)!,
                    provider,batch??mapBatch,sourceRow??mapRow);
            }
            observations.Add(new(key,group.Key,target,error,hash));
        }
        return new(observations.AsReadOnly(),Digest(new{Version=1,Keys=keys,Rows=observations}));
    }
    private static bool Token(string? value)=>!string.IsNullOrWhiteSpace(value)&&value==value.Trim()&&!value.Any(char.IsControl);
    private static string Digest(object value)=>ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(value));
    // Start from every matching QC, including inactive/checked rows. Joins must not hide missing or duplicate source rows.
    private const string Sql="""
        SELECT q.RPT_SEQ,CAST(q.QC_TEACHER_KEY AS nvarchar(50)),CAST(q.TEACHER_KEY AS nvarchar(50)),p.[YEAR],
          CAST(u.UNIVERSITY_ID AS nvarchar(30)),q.DATA_SOURCE,CAST(q.PERIOD_KEY AS nvarchar(50)),
          CAST(q.HIS_EXPERTISE AS nvarchar(max)),
          CAST(CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.EXPERTISE ELSE w.EXPERTISE END AS nvarchar(max)),
          q.ACTIVE,q.CHECK_STATUS,m.PROVIDER,q.IMPORT_BATCH_ID,q.SOURCE_ROW_ID,m.BATCH_ID,m.SOURCE_ROW_ID,m.KEY_COLUMN,
          CAST(CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.RPT_MST_KEY ELSE w.RPT_MST_KEY END AS nvarchar(50)),
          CAST(u.RPT_MST_KEY AS nvarchar(50)),
          CAST(CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.TEACHER_KEY ELSE w.TEACHER_WRONG_KEY END AS nvarchar(50)),
          CAST(u.UNIVERSITY_KEY AS nvarchar(50)),CAST(p.PERIOD_KEY AS nvarchar(50)),CAST(q.UNIVERSITY_KEY AS nvarchar(50)),
          m.TARGET_KEY,m.TARGET_TABLE
        FROM dbo.QC_TEACHER_EXPERTISE q
        LEFT JOIN dbo.SYS_B_PERIOD p ON p.PERIOD_KEY=q.PERIOD_KEY
        LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=q.UNIVERSITY_KEY
        LEFT JOIN dbo.SYS_B_TEACHER n ON q.DATA_SOURCE='SYS_B_TEACHER' AND n.TEACHER_KEY=q.TEACHER_KEY
        LEFT JOIN dbo.SYS_B_TEACHER_WRONG w ON q.DATA_SOURCE='SYS_B_TEACHER_WRONG' AND w.TEACHER_WRONG_KEY=q.TEACHER_KEY
        LEFT JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_TABLE=q.DATA_SOURCE AND m.TARGET_KEY=q.TEACHER_KEY
          AND (q.IMPORT_BATCH_ID IS NULL OR q.IMPORT_BATCH_ID=m.BATCH_ID)
        WHERE EXISTS (SELECT 1 FROM OPENJSON(@keys) r
          WHERE r.value COLLATE Latin1_General_100_BIN2=CAST(q.QC_TEACHER_KEY AS nvarchar(50)) COLLATE Latin1_General_100_BIN2
            AND DATALENGTH(r.value)=DATALENGTH(CAST(q.QC_TEACHER_KEY AS nvarchar(50))));
        """;
}
