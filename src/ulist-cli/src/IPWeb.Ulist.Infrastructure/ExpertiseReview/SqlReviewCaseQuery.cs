using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewCaseQuery(string connectionString) : IReviewCaseQuery
{
    public async Task<PreparedReview> PrepareAsync(ReviewScope scope, ReviewSettings settings, ReviewRules rules,
        CancellationToken cancellationToken = default)
    {
        ReviewPreparation.ValidateInputs(scope,settings,rules);
        var batches=scope.BatchIds.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var prepared=await ReadAsync(c,t,scope with {BatchIds=batches},settings,rules,cancellationToken);
        await t.CommitAsync(cancellationToken);return prepared;
    }

    internal static async Task<PreparedReview> ReadAsync(SqlConnection c,SqlTransaction t,ReviewScope scope,
        ReviewSettings settings,ReviewRules rules,CancellationToken ct)
    {
        await using var query=new SqlCommand(Sql,c,t){CommandTimeout=120};
        query.Parameters.Add("@batches",SqlDbType.NVarChar,-1).Value=ReviewPreparation.CanonicalJson(scope.BatchIds);
        query.Parameters.Add("@year",SqlDbType.Int).Value=scope.Year;
        await using var reader=await query.ExecuteReaderAsync(ct);
        var batchCount=0;
        while(await reader.ReadAsync(ct))
        {
            if(reader.IsDBNull(1) || reader.GetInt32(1)!=scope.Year || reader.GetString(2)!=scope.Section)
                throw Invalid("BatchScopeMismatch");
            batchCount++;
        }
        if(batchCount!=scope.BatchIds.Count)throw Invalid("BatchScopeMismatch");
        await reader.NextResultAsync(ct);
        var providers=scope.BatchIds.ToDictionary(x=>x,_=>new HashSet<string>(StringComparer.Ordinal),StringComparer.Ordinal);
        while(await reader.ReadAsync(ct))
        {
            var provider=reader.GetString(1);
            if(provider is not ("HEDB" or "TVEDB"))throw Invalid("BatchSourceUnproven");
            providers[reader.GetString(0)].Add(provider);
        }
        if(providers.Values.Any(p=>p.Count==0 || scope.Source!="all" && !p.Contains(scope.Source)))
            throw Invalid("BatchSourceUnproven");
        await reader.NextResultAsync(ct);
        if(!await reader.ReadAsync(ct))throw Invalid("PeriodAmbiguous");
        var period=reader.GetString(0);var semester=reader.GetInt32(2);
        if(reader.GetInt32(1)!=scope.Year || reader.GetInt32(3)!=1 || await reader.ReadAsync(ct))
            throw Invalid("PeriodAmbiguous");
        if(scope.ResolvedPeriodKey is not null && (scope.ResolvedPeriodKey!=period || scope.ResolvedSemester!=semester))
            throw Invalid("PeriodAmbiguous");
        await reader.NextResultAsync(ct);
        var rows=new List<ReviewCase>();var seen=new HashSet<int>();
        string? Text(int i)=>reader.IsDBNull(i)?null:reader.GetString(i);
        while(await reader.ReadAsync(ct))
        {
            var qc=reader.GetInt32(0);var dataSource=Text(7);var batch=Text(10);var provider=Text(11);
            var sourceRow=Text(12);var keyColumn=Text(13);var knownBatch=Text(8);var knownSourceRow=Text(9);
            if(!seen.Add(qc))throw Invalid("CaseSourceAmbiguous");
            if(dataSource is not ("SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG") || batch is null
                || !scope.BatchIds.Contains(batch,StringComparer.Ordinal) || provider is not ("HEDB" or "TVEDB")
                || string.IsNullOrWhiteSpace(sourceRow) || knownBatch is not null && knownBatch!=batch
                || knownSourceRow is not null && knownSourceRow!=sourceRow
                || keyColumn!=(dataSource=="SYS_B_TEACHER"?"TEACHER_KEY":"TEACHER_WRONG_KEY"))
                throw Invalid("CaseSourceAmbiguous");
            if(Text(1)!=period || Text(14)!=period || Text(18)!=period
                || dataSource=="SYS_B_TEACHER" && Text(17)!=scope.Section
                || Text(4) is null || Text(15) is null || Text(19) is null || Text(20) is null
                || provider=="HEDB" && Text(20) is not ("Reg" or "Rel" or "Air")
                || provider=="TVEDB" && Text(20)!="Tech")throw Invalid("CaseSourceInvalid");
            if(scope.Source!="all" && provider!=scope.Source)continue;
            rows.Add(new(qc,batch,provider,dataSource,scope.Year,scope.Section,period,Text(2)!,Text(3)!,
                Text(16),Text(21),Text(19),Text(4)!,Text(15)!,Text(5)!,Text(6)!,sourceRow,Text(22),Text(23)));
        }
        return ReviewPreparation.Prepare(scope with {ResolvedPeriodKey=period,ResolvedSemester=semester},rows,settings,rules);
    }
    private static ArgumentException Invalid(string code)=>new("ExpertiseReview."+code);

    private const string Sql="""
        DECLARE @requested TABLE (BATCH_ID nvarchar(128) COLLATE Latin1_General_100_BIN2 PRIMARY KEY);
        INSERT @requested SELECT value FROM OPENJSON(@batches);
        SELECT r.BATCH_ID,b.[YEAR],b.SECTION FROM @requested r
        LEFT JOIN dbo.ULIST_IMPORT_BATCH b ON b.BATCH_ID=r.BATCH_ID;
        SELECT DISTINCT m.BATCH_ID,m.PROVIDER COLLATE Latin1_General_100_BIN2 FROM dbo.ULIST_IMPORT_ROW_MAP m
        JOIN @requested r ON r.BATCH_ID=m.BATCH_ID;
        SELECT p.PERIOD_KEY,p.[YEAR],p.SEMESTER,
          (SELECT COUNT(*) FROM dbo.SYS_B_PERIOD other WHERE other.PERIOD_KEY=p.PERIOD_KEY)
        FROM dbo.SYS_B_PERIOD p
        WHERE p.[YEAR]=@year;
        WITH Candidates AS (
          SELECT q.* FROM dbo.QC_TEACHER_EXPERTISE q
          WHERE q.ACTIVE='Y' AND q.CHECK_STATUS='N' AND
            (EXISTS (SELECT 1 FROM @requested r WHERE r.BATCH_ID=q.IMPORT_BATCH_ID)
             OR q.IMPORT_BATCH_ID IS NULL AND EXISTS
               (SELECT 1 FROM dbo.ULIST_IMPORT_ROW_MAP m JOIN @requested r ON r.BATCH_ID=m.BATCH_ID
                WHERE m.TARGET_KEY=q.TEACHER_KEY AND (m.TARGET_TABLE=q.DATA_SOURCE
                  OR (q.DATA_SOURCE IS NULL OR q.DATA_SOURCE NOT IN ('SYS_B_TEACHER','SYS_B_TEACHER_WRONG'))
                     AND m.TARGET_TABLE IN ('SYS_B_TEACHER','SYS_B_TEACHER_WRONG'))))
        )
        SELECT q.RPT_SEQ,q.PERIOD_KEY,q.UNIVERSITY_KEY,q.TEACHER_KEY,q.HIS_EXPERTISE,q.ACTIVE,q.CHECK_STATUS,
          q.DATA_SOURCE,q.IMPORT_BATCH_ID,q.SOURCE_ROW_ID,m.BATCH_ID,m.PROVIDER,m.SOURCE_ROW_ID,m.KEY_COLUMN,
          CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.RPT_MST_KEY ELSE w.RPT_MST_KEY END,
          CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.EXPERTISE ELSE w.EXPERTISE END,
          CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.TEACHER_NAME ELSE w.TEACHER_NAME END,n.IMPORT_TYPE,
          u.RPT_MST_KEY,u.UNIVERSITY_NAME,u.UNIVERSITY_TYPE,
          CASE WHEN q.DATA_SOURCE='SYS_B_TEACHER' THEN n.CUSTOMIEZ_TEACHER_ID ELSE w.CUSTOMIEZ_TEACHER_ID END,q.UNIT_NAME,CAST(u.UNIVERSITY_ID AS nvarchar(30))
        FROM Candidates q
        LEFT JOIN dbo.ULIST_IMPORT_ROW_MAP m ON m.TARGET_KEY=q.TEACHER_KEY AND m.TARGET_TABLE=q.DATA_SOURCE
          AND (q.IMPORT_BATCH_ID IS NULL OR m.BATCH_ID=q.IMPORT_BATCH_ID)
        LEFT JOIN dbo.SYS_B_TEACHER n ON q.DATA_SOURCE='SYS_B_TEACHER' AND n.TEACHER_KEY=q.TEACHER_KEY
        LEFT JOIN dbo.SYS_B_TEACHER_WRONG w ON q.DATA_SOURCE='SYS_B_TEACHER_WRONG' AND w.TEACHER_WRONG_KEY=q.TEACHER_KEY
        LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=q.UNIVERSITY_KEY
        ORDER BY q.RPT_SEQ;
        """;
}
