using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

public sealed class SqlMaterialStore(string connectionString, Func<CancellationToken,Task>? afterProjectionWrite=null) : IMaterialStore
{
    internal static void ValidateId(string id)
    {
        if(id.Length!=64 || id.Any(c=>c is not (>= '0' and <= '9') and not (>= 'a' and <= 'f')))throw new ArgumentException("InvalidMaterialOperationId");
    }
    public async Task<StoredMaterial?> FindAsync(string operationId,MaterialRequest request,CancellationToken cancellationToken=default)
    {
        ValidateId(operationId);SqlMaterialQueryService.Validate(request);
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        return await ReadAsync(c,null,operationId,request,cancellationToken);
    }
    private static async Task<StoredMaterial?> ReadAsync(SqlConnection c,SqlTransaction? t,string id,MaterialRequest request,CancellationToken ct)
    {
        await SqlBatchLifecycleStore.EnsureNotRemovedAsync(c,t,request.Scope.BatchId,ct);
        await using var q=new SqlCommand("SELECT RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256 FROM dbo.ULIST_MATERIAL_OPERATION WHERE OPERATION_ID=@id",c,t);
        q.Parameters.Add("@id",SqlDbType.Char,64).Value=id;await using var r=await q.ExecuteReaderAsync(ct);
        if(!await r.ReadAsync(ct))return null;
        MaterialReceipt receipt;
        try{receipt=JsonSerializer.Deserialize<MaterialReceipt>(r.GetString(0))??throw new ImportCommitUnknownException();}
        catch(JsonException){throw new ImportCommitUnknownException();}
        if(receipt.OperationId!=id)throw new ImportCommitUnknownException();
        if(receipt.Request!=request)throw new ImportConflictException("MaterialOperationScopeMismatch");
        return new(receipt,(byte[])r.GetValue(1),r.GetString(2),true);
    }
    public async Task<StoredMaterial> CommitAsync(MaterialPlan plan,string? replaceOperation,
        Func<MaterialReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> buildReport,CancellationToken cancellationToken=default)
    {
        ValidateId(plan.OperationId);SqlMaterialQueryService.Validate(plan.Snapshot.Request);
        if(replaceOperation is not null)ValidateId(replaceOperation);
        var storage=new ImportStorageContract();
        if(plan.Candidates.Any(c=>c.Table!="SYS_RPT_TEACHER_QUERY" || c.KeyColumn!="TEACHER_QUERY_KEY" || storage.Validate(c).Count!=0))throw new ArgumentException("InvalidMaterialCandidate");
        var rows=plan.Snapshot.Rows.ToDictionary(r=>r.Id,StringComparer.Ordinal);
        if(plan.Snapshot.Providers.Any(provider=>!plan.Candidates.Any(c=>rows[c.Key.Token].Provider==provider)))throw new ArgumentException("EmptyMaterialProvider");
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var attempted=false;var request=plan.Snapshot.Request;
        try
        {
            await using(var gate=new SqlCommand("""
                SET XACT_ABORT ON;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=N'Ulist.Import.Commit.v1',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=30000;
                IF @result<0 THROW 51010,'MaterialLockUnavailable',1;
                """,c,t))await gate.ExecuteNonQueryAsync(cancellationToken);
            var existing=await ReadAsync(c,t,plan.OperationId,request,cancellationToken);
            if(existing is not null){await t.RollbackAsync(cancellationToken);return existing;}
            var fresh=await SqlMaterialQueryService.ReadAsync(c,t,request,cancellationToken);
            if(fresh.ContentHash!=plan.Snapshot.ContentHash || SqlMaterialQueryService.RulesHash!=plan.RulesHash)throw new ImportConflictException("MaterialSnapshotChanged");
            var previous=new List<string>();
            foreach(var provider in fresh.Providers)
            {
                await using var q=new SqlCommand("SELECT OPERATION_ID FROM dbo.ULIST_MATERIAL_SELECTION WHERE [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section AND PROVIDER=@provider",c,t);
                Scope(q,request,provider);var value=await q.ExecuteScalarAsync(cancellationToken);
                if(value is string old){previous.Add(old);if(old!=replaceOperation)throw new ImportConflictException("MaterialReplacementRequired");}
            }
            if(replaceOperation is not null && previous.Count==0)throw new ImportConflictException("MaterialReplacementNotFound");
            var keys=await new SqlReportKeyAllocator().ReserveAsync(c,t,plan.Candidates.Count,cancellationToken);
            var mappings=plan.Candidates.Select((x,i)=>new ImportRowMap(x.SourceRowId,rows[x.Key.Token].Provider,x.Table,x.KeyColumn,keys[i],x.Key.Token)).ToArray();
            var receipt=new MaterialReceipt(plan.OperationId,request,plan.Snapshot.ContentHash,plan.RulesHash,DateTimeOffset.UtcNow.ToString("O"),
                rows.Values.Select(r=>r.SourceRowId).Distinct().Count(),plan.Results.Count,plan.Candidates.Count,plan.Issues.Count,
                plan.Results.GroupBy(r=>r.Status).ToDictionary(g=>g.Key,g=>g.Count()));
            var archive=await buildReport(receipt,mappings,cancellationToken);var hash=Convert.ToHexStringLower(SHA256.HashData(archive));
            await using(var q=new SqlCommand("""
                INSERT dbo.ULIST_MATERIAL_OPERATION(OPERATION_ID,REQUEST_JSON,CONTENT_HASH,RULES_HASH,RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256,COMMITTED_AT_UTC)
                VALUES(@id,@request,@content,@rules,@receipt,@archive,@hash,@time)
                """,c,t){CommandTimeout=120})
            {
                q.Parameters.Add("@id",SqlDbType.Char,64).Value=plan.OperationId;q.Parameters.Add("@request",SqlDbType.NVarChar,-1).Value=JsonSerializer.Serialize(request);
                q.Parameters.Add("@content",SqlDbType.Char,64).Value=receipt.ContentHash;q.Parameters.Add("@rules",SqlDbType.Char,64).Value=receipt.RulesHash;
                q.Parameters.Add("@receipt",SqlDbType.NVarChar,-1).Value=JsonSerializer.Serialize(receipt);q.Parameters.Add("@archive",SqlDbType.VarBinary,-1).Value=archive;
                q.Parameters.Add("@hash",SqlDbType.Char,64).Value=hash;q.Parameters.Add("@time",SqlDbType.DateTimeOffset).Value=DateTimeOffset.Parse(receipt.CommittedAtUtc,System.Globalization.CultureInfo.InvariantCulture);
                await q.ExecuteNonQueryAsync(cancellationToken);
            }
            using(var data=new DataTable("SYS_RPT_TEACHER_QUERY"))
            {
                foreach(var (column,value) in plan.Candidates[0].Values)data.Columns.Add(column,value is int?typeof(int):typeof(string));
                for(var i=0;i<plan.Candidates.Count;i++)
                {
                    var row=data.NewRow();foreach(var (column,value) in plan.Candidates[i].Values)row[column]=value is CandidateKey?keys[i]:value??DBNull.Value;
                    data.Rows.Add(row);
                }
                await BulkAsync(c,t,data,cancellationToken);
            }
            if(afterProjectionWrite is not null)await afterProjectionWrite(cancellationToken);
            using(var data=new DataTable("ULIST_MATERIAL_ROW_MAP"))
            {
                foreach(var column in new[]{"OPERATION_ID","PROJECTION_ID","SOURCE_ROW_ID","PROVIDER","TEACHER_QUERY_KEY"})data.Columns.Add(column,typeof(string));
                foreach(var map in mappings)data.Rows.Add(plan.OperationId,map.Token,map.SourceRowId,map.Provider,map.TargetKey);
                await BulkAsync(c,t,data,cancellationToken);
            }
            foreach(var provider in fresh.Providers)
            {
                await using var q=new SqlCommand("""
                    DELETE dbo.ULIST_MATERIAL_SELECTION WHERE [YEAR]=@year AND SEMESTER=@semester AND SECTION=@section AND PROVIDER=@provider;
                    INSERT dbo.ULIST_MATERIAL_SELECTION([YEAR],SEMESTER,SECTION,PROVIDER,OPERATION_ID) VALUES(@year,@semester,@section,@provider,@id);
                    """,c,t);
                Scope(q,request,provider);q.Parameters.Add("@id",SqlDbType.Char,64).Value=plan.OperationId;await q.ExecuteNonQueryAsync(cancellationToken);
            }
            attempted=true;await t.CommitAsync(cancellationToken);return new(receipt,archive,hash,false);
        }
        catch
        {
            if(t.Connection is not null)try{await t.RollbackAsync(CancellationToken.None);}catch(Exception e)when(e is SqlException or InvalidOperationException){}
            if(attempted)
            {
                try{var recovered=await FindAsync(plan.OperationId,request,CancellationToken.None);if(recovered is not null)return recovered;}
                catch{throw new ImportCommitUnknownException();}
            }
            throw;
        }
    }
    private static void Scope(SqlCommand q,MaterialRequest request,string provider)
    {
        q.Parameters.Add("@year",SqlDbType.Int).Value=request.Scope.Year;q.Parameters.Add("@semester",SqlDbType.Int).Value=request.Scope.Semester;
        q.Parameters.Add("@section",SqlDbType.VarChar,6).Value=request.Scope.Section;q.Parameters.Add("@provider",SqlDbType.VarChar,8).Value=provider;
    }
    private static async Task BulkAsync(SqlConnection c,SqlTransaction t,DataTable data,CancellationToken ct)
    {
        using var bulk=new SqlBulkCopy(c,SqlBulkCopyOptions.KeepNulls|SqlBulkCopyOptions.CheckConstraints,t){DestinationTableName="dbo.["+data.TableName+"]",BulkCopyTimeout=120,BatchSize=10000};
        foreach(DataColumn column in data.Columns)bulk.ColumnMappings.Add(column.ColumnName,column.ColumnName);
        await bulk.WriteToServerAsync(data,ct);
    }
}
