using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>批次公開及移除共用匯入交易鎖；只使用已知表與鍵欄位，收據與對照永久保留。</summary>
public sealed class SqlBatchLifecycleStore(string connectionString, Func<string, CancellationToken, Task>? afterTable = null) : IBatchLifecycleStore
{
    // Child tables precede parents. Identifiers never come from CLI or unvalidated ledger data.
    private static readonly (string Table, string Key, bool Publish)[] Targets = [
        ("SYS_RPT_TEACHER_QUERY","TEACHER_QUERY_KEY",true), ("QC_TEACHER_EXPERTISE","QC_TEACHER_KEY",false),
        ("SBR_IMPORT_ERROR","IMPORT_ERROR_KEY",false), ("SYS_B_DEP_TEA","DEP_TEA_KEY",true),
        ("SYS_B_COL_TEA","COL_TEA_KEY",true), ("SYS_B_UNI_TEA","UNI_TEA_KEY",true),
        ("SYS_B_COLLEGE_GROUP","COLLEGE_GROUP_KEY",true), ("SYS_B_DEP_DET","DEP_DET_KEY",true),
        ("SYS_B_TEACHER","TEACHER_KEY",true), ("SYS_B_DEPARTMENT","DEPARTMENT_KEY",true),
        ("SYS_B_COLLEGE","COLLEGE_KEY",true), ("SYS_B_UNIVERSITY_DETAIL","DETAIL_KEY",true),
        ("SYS_B_UNIVERSITY_AREA","UNIVERSITY_AREA_KEY",true), ("SYS_B_UNIT","UNIT_KEY",true),
        ("SYS_B_DEP_DET_WRONG","DET_WRONG_KEY",false), ("SYS_B_TEACHER_WRONG","TEACHER_WRONG_KEY",false),
        ("SYS_B_DEPARTMENT_WRONG","DEPARTMENT_KEY",false), ("SYS_B_COLLEGE_WRONG","COLLEGE_KEY",false),
        ("SYS_B_UNIVERSITY","UNIVERSITY_KEY",true)];

    internal static async Task EnsureNotRemovedAsync(SqlConnection c, SqlTransaction? t, string batch, CancellationToken ct)
    {
        await using var q = new SqlCommand("SELECT COUNT(*) FROM dbo.ULIST_BATCH_OPERATION WHERE BATCH_ID=@batch AND ACTION='remove'", c, t);
        q.Parameters.Add("@batch", SqlDbType.NVarChar,128).Value=batch;
        if (Convert.ToInt32(await q.ExecuteScalarAsync(ct), System.Globalization.CultureInfo.InvariantCulture)>0)
            throw new ImportConflictException("ImportBatchRemoved");
    }

    private static async Task<BatchLifecycleResult?> ReadReceiptAsync(SqlConnection c, SqlTransaction? t, BatchLifecycleRequest request, CancellationToken ct)
    {
        await using var q = new SqlCommand("SELECT BATCH_ID,ACTION,RECEIPT_JSON FROM dbo.ULIST_BATCH_OPERATION WHERE OPERATION_ID=@operation", c, t);
        q.Parameters.Add("@operation",SqlDbType.UniqueIdentifier).Value=request.OperationId;
        await using var r=await q.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        if(r.GetString(0)!=request.BatchId || r.GetString(1)!=request.Action) throw new ImportConflictException("BatchOperationConflict");
        var receipt=JsonSerializer.Deserialize<BatchLifecycleResult>(r.GetString(2))??throw new ImportCommitUnknownException();
        if(receipt.OperationId!=request.OperationId || receipt.BatchId!=request.BatchId || receipt.Action!=request.Action || !receipt.Committed)
            throw new ImportCommitUnknownException();
        return receipt with {Replayed=true};
    }

    public async Task<BatchLifecycleResult> ExecuteAsync(BatchLifecycleRequest request, CancellationToken cancellationToken=default)
    {
        request.Validate();
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var attempted=false;
        SqlCommand Query(string sql)
        {
            var q=new SqlCommand(sql,c,t){CommandTimeout=120};
            q.Parameters.Add("@batch",SqlDbType.NVarChar,128).Value=request.BatchId;
            q.Parameters.Add("@approve",SqlDbType.Bit).Value=request.Action=="approve";
            return q;
        }
        async Task<int> Execute(string sql)
        {await using var q=Query(sql);return await q.ExecuteNonQueryAsync(cancellationToken);}
        try
        {
            await Execute("""
                SET XACT_ABORT ON;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=N'Ulist.Import.Commit.v1',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=30000;
                IF @result<0 THROW 51010,'BatchLifecycleLockUnavailable',1;
                """);
            if(request.Commit && await ReadReceiptAsync(c,t,request,cancellationToken) is {} old)
            {await t.RollbackAsync(cancellationToken);return old;}
            int year,semester;string section;
            await using(var q=Query("SELECT [YEAR],SEMESTER,SECTION FROM dbo.ULIST_IMPORT_BATCH WHERE BATCH_ID=@batch"))
            await using(var r=await q.ExecuteReaderAsync(cancellationToken))
            {
                if(!await r.ReadAsync(cancellationToken))throw new ImportConflictException("ImportBatchNotFound");
                year=r.GetInt32(0);semester=r.GetInt32(1);section=r.GetString(2);
            }
            // Repeated removal is a stable no-op, but approval after removal is forbidden.
            await using(var q=Query("SELECT COUNT(*) FROM dbo.ULIST_BATCH_OPERATION WHERE BATCH_ID=@batch AND ACTION='remove'"))
            if(Convert.ToInt32(await q.ExecuteScalarAsync(cancellationToken),System.Globalization.CultureInfo.InvariantCulture)>0)
            {
                if(request.Action=="approve")throw new ImportConflictException("ImportBatchRemoved");
                await t.RollbackAsync(cancellationToken);
                return new(request.OperationId,request.BatchId,request.Action,year,semester,section,false,false,"AlreadyRemoved",[]);
            }
            async Task<bool> ModuleInstalled(params string[] tables)
            {
                // Names are fixed by this class. Missing whole optional modules have no owned derivatives.
                await using var q=Query("SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') AND name IN ("+
                    string.Join(",",tables.Select(name=>"'"+name+"'"))+")");
                var count=Convert.ToInt32(await q.ExecuteScalarAsync(cancellationToken),System.Globalization.CultureInfo.InvariantCulture);
                if(count!=0 && count!=tables.Length)throw new ImportConflictException("IncompleteOptionalBatchLedger");
                return count!=0;
            }
            var materialInstalled=await ModuleInstalled("ULIST_MATERIAL_OPERATION","ULIST_MATERIAL_ROW_MAP","ULIST_MATERIAL_SELECTION");
            var expertiseInstalled=await ModuleInstalled("ULIST_EXPERTISE_OPERATION","ULIST_EXPERTISE_ROW_MAP");
            // No parameters here: sp_executesql would scope the temporary table to that invocation.
            await using(var create=new SqlCommand("""
                CREATE TABLE #Owned (TargetTable varchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
                  KeyColumn varchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
                  TargetKey nvarchar(12) COLLATE DATABASE_DEFAULT NOT NULL,
                  PRIMARY KEY(TargetTable,TargetKey));
                """,c,t))await create.ExecuteNonQueryAsync(cancellationToken);
            await Execute("INSERT #Owned SELECT TARGET_TABLE,KEY_COLUMN,TARGET_KEY FROM dbo.ULIST_IMPORT_ROW_MAP WHERE BATCH_ID=@batch;");
            if(materialInstalled)await Execute("""
                INSERT #Owned SELECT DISTINCT 'SYS_RPT_TEACHER_QUERY','TEACHER_QUERY_KEY',M.TEACHER_QUERY_KEY
                FROM dbo.ULIST_MATERIAL_ROW_MAP M JOIN dbo.ULIST_MATERIAL_OPERATION O ON O.OPERATION_ID=M.OPERATION_ID
                WHERE JSON_VALUE(O.REQUEST_JSON,'$.Scope.BatchId') COLLATE Latin1_General_100_BIN2=@batch
                  AND (@approve=0 OR EXISTS (SELECT 1 FROM dbo.ULIST_MATERIAL_SELECTION S WHERE S.OPERATION_ID=M.OPERATION_ID AND S.PROVIDER=M.PROVIDER));
                """);
            if(expertiseInstalled && request.Action=="remove")await Execute("""
                  INSERT #Owned SELECT DISTINCT 'QC_TEACHER_EXPERTISE','QC_TEACHER_KEY',M.QC_TEACHER_KEY
                  FROM dbo.ULIST_EXPERTISE_ROW_MAP M JOIN dbo.ULIST_EXPERTISE_OPERATION O ON O.OPERATION_ID=M.OPERATION_ID
                  WHERE JSON_VALUE(O.REQUEST_JSON,'$.Current.BatchId') COLLATE Latin1_General_100_BIN2=@batch;
                """);
            var pairs=new HashSet<(string,string)>();
            await using(var q=Query("SELECT DISTINCT TargetTable,KeyColumn FROM #Owned"))
            await using(var r=await q.ExecuteReaderAsync(cancellationToken))
                while(await r.ReadAsync(cancellationToken))pairs.Add((r.GetString(0),r.GetString(1)));
            if(pairs.Any(p=>!Targets.Any(x=>x.Table==p.Item1 && x.Key==p.Item2)))throw new ImportConflictException("InvalidBatchRowMap");
            await Execute("""
                IF EXISTS (SELECT 1 FROM #Owned D JOIN dbo.ULIST_IMPORT_ROW_MAP M ON M.TARGET_TABLE COLLATE Latin1_General_100_BIN2=D.TargetTable AND M.TARGET_KEY=D.TargetKey WHERE M.BATCH_ID<>@batch)
                  THROW 51050,'SharedBatchOwnership',1;
                """);
            if(materialInstalled)await Execute("""
                IF EXISTS (SELECT 1 FROM #Owned D JOIN dbo.ULIST_MATERIAL_ROW_MAP M ON D.TargetTable='SYS_RPT_TEACHER_QUERY' AND D.TargetKey=M.TEACHER_QUERY_KEY
                  JOIN dbo.ULIST_MATERIAL_OPERATION O ON O.OPERATION_ID=M.OPERATION_ID WHERE JSON_VALUE(O.REQUEST_JSON,'$.Scope.BatchId') COLLATE Latin1_General_100_BIN2<>@batch)
                  THROW 51050,'SharedBatchOwnership',1;
                """);
            if(expertiseInstalled)await Execute("""
                IF EXISTS (SELECT 1 FROM #Owned D JOIN dbo.ULIST_EXPERTISE_ROW_MAP M ON D.TargetTable='QC_TEACHER_EXPERTISE' AND D.TargetKey=M.QC_TEACHER_KEY
                  JOIN dbo.ULIST_EXPERTISE_OPERATION O ON O.OPERATION_ID=M.OPERATION_ID WHERE JSON_VALUE(O.REQUEST_JSON,'$.Current.BatchId') COLLATE Latin1_General_100_BIN2<>@batch)
                  THROW 51050,'SharedBatchOwnership',1;
                """);
            if(request.Action=="remove")await CheckExternalReferencesAsync(c,t,cancellationToken);
            var changes=new List<BatchTableChange>();
            foreach(var (table,key,publish) in Targets)
            {
                if(!pairs.Contains((table,key)) || (request.Action=="approve" && !publish))continue;
                // Legacy keys are not all unique by themselves. Refuse ambiguous or missing targets.
                await Execute($"""
                    IF EXISTS (SELECT M.TargetKey FROM #Owned M LEFT JOIN dbo.[{table}] D ON D.[{key}]=M.TargetKey
                      WHERE M.TargetTable='{table}' GROUP BY M.TargetKey HAVING COUNT(D.[{key}])<>1)
                      THROW 51051,'BatchTargetMissingOrAmbiguous',1;
                    """);
                int owned,affected;
                await using(var q=Query($"SELECT COUNT(*),COALESCE(SUM(CASE WHEN D.ACTIVE='N' THEN 1 ELSE 0 END),0) FROM dbo.[{table}] D JOIN #Owned M ON M.TargetTable='{table}' AND M.TargetKey=D.[{key}]"))
                await using(var r=await q.ExecuteReaderAsync(cancellationToken))
                {await r.ReadAsync(cancellationToken);owned=r.GetInt32(0);affected=request.Action=="remove"?owned:r.GetInt32(1);}
                if(request.Commit)
                {
                    var sql=request.Action=="remove"?$"DELETE D FROM dbo.[{table}] D":$"UPDATE D SET ACTIVE='Y',TRX_DATE=CONVERT(nvarchar(10),SYSDATETIME(),111)+' '+CONVERT(nvarchar(8),SYSDATETIME(),108),TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1 FROM dbo.[{table}] D";
                    var actual=await Execute(sql+$" JOIN #Owned M ON M.TargetTable='{table}' AND M.TargetKey=D.[{key}]"+(request.Action=="approve"?" WHERE D.ACTIVE='N'":""));
                    if(actual!=affected)throw new ImportConflictException("BatchAffectedCountChanged");
                    if(afterTable is not null)await afterTable(table,cancellationToken);
                }
                changes.Add(new(table,owned,affected));
            }
            var result=new BatchLifecycleResult(request.OperationId,request.BatchId,request.Action,year,semester,section,request.Commit,false,
                request.Commit?(request.Action=="remove"?"Removed":"Approved"):"Previewed",changes);
            if(!request.Commit){await t.RollbackAsync(cancellationToken);return result;}
            if(request.Action=="remove")
            {
                if(materialInstalled)await Execute("""
                DELETE S FROM dbo.ULIST_MATERIAL_SELECTION S JOIN dbo.ULIST_MATERIAL_OPERATION O ON O.OPERATION_ID=S.OPERATION_ID
                 WHERE JSON_VALUE(O.REQUEST_JSON,'$.Scope.BatchId') COLLATE Latin1_General_100_BIN2=@batch;
                """);
                await Execute("DELETE dbo.ULIST_IMPORT_SELECTION WHERE BATCH_ID=@batch;");
            }
            await using(var q=Query("""
                INSERT dbo.ULIST_BATCH_OPERATION(OPERATION_ID,BATCH_ID,ACTION,RECEIPT_JSON,COMMITTED_AT_UTC,DATABASE_LOGIN)
                VALUES(@id,@batch,@action,@receipt,SYSUTCDATETIME(),ORIGINAL_LOGIN());
                """))
            {
                q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=request.OperationId;
                q.Parameters.Add("@action",SqlDbType.VarChar,7).Value=request.Action;
                q.Parameters.Add("@receipt",SqlDbType.NVarChar,-1).Value=JsonSerializer.Serialize(result);
                await q.ExecuteNonQueryAsync(cancellationToken);
            }
            attempted=true;await t.CommitAsync(cancellationToken);return result;
        }
        catch
        {
            if(t.Connection is not null)try{await t.RollbackAsync(CancellationToken.None);}catch(Exception e)when(e is SqlException or InvalidOperationException){}
            if(attempted)
            {
                try
                {
                    await using var recovery=new SqlConnection(connectionString);await recovery.OpenAsync(CancellationToken.None);
                    if(await ReadReceiptAsync(recovery,null,request,CancellationToken.None) is {} saved)return saved;
                }
                catch{throw new ImportCommitUnknownException();}
                // No receipt on a successful reconnect proves this transaction did not commit.
            }
            throw;
        }
    }

    private static async Task CheckExternalReferencesAsync(SqlConnection c,SqlTransaction t,CancellationToken ct)
    {
        using var stream=typeof(ImportStorageContract).Assembly.GetManifestResourceStream("ImportStorageSchema.json")!;
        using var schema=JsonDocument.Parse(stream);
        var sql=new System.Text.StringBuilder();
        // Known Ulist logical references have no database FK. Check even inactive/manual children.
        foreach(var child in Targets.Append((Table: "QCT_EXPERTISE_ERROR",Key: "EXPERTISE_ERROR_KEY",Publish: false)))
        {
            var columns=child.Table=="QCT_EXPERTISE_ERROR"?new[]{"TEACHER_KEY"}:
                schema.RootElement.GetProperty("tables").GetProperty(child.Table).GetProperty("columns").EnumerateArray().Select(x=>x.GetProperty("name").GetString()!).ToArray();
            foreach(var parent in Targets.Where(x=>x.Table!=child.Table))
            {
                var reference=parent.Table=="SYS_B_TEACHER_WRONG"?"TEACHER_KEY":parent.Key;
                if(reference==child.Key || !columns.Contains(reference))continue;
                sql.Append($"""
                    IF EXISTS (SELECT 1 FROM dbo.[{child.Table}] C JOIN #Owned P ON P.TargetTable='{parent.Table}' AND C.[{reference}]=P.TargetKey
                      WHERE NOT EXISTS (SELECT 1 FROM #Owned O WHERE O.TargetTable='{child.Table}' AND O.TargetKey=C.[{child.Key}]))
                      THROW 51052,'BatchHasExternalReferences',1;
                    """);
            }
        }
        await using var q=new SqlCommand(sql.ToString(),c,t){CommandTimeout=120};await q.ExecuteNonQueryAsync(ct);
    }
}
