using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure;

public sealed class SqlExpertiseStore(string connectionString,Func<CancellationToken,Task>? afterQcWrite=null) : IExpertiseStore
{
    public async Task<StoredExpertise?> FindAsync(string operationId,ExpertiseRequest request,CancellationToken cancellationToken=default)
    {
        Validate(operationId,request);await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        return await ReadAsync(c,null,operationId,request,cancellationToken);
    }
    private static void Validate(string id,ExpertiseRequest r)
    {
        SqlExpertiseQueryService.Validate(r);
        if(id.Length!=64 || id.Any(c=>c is not (>= '0' and <= '9') and not (>= 'a' and <= 'f')))throw new ArgumentException("InvalidExpertiseOperationId");
    }
    private static async Task<StoredExpertise?> ReadAsync(SqlConnection c,SqlTransaction? t,string id,ExpertiseRequest request,CancellationToken ct)
    {
        await SqlBatchLifecycleStore.EnsureNotRemovedAsync(c,t,request.Current.BatchId,ct);
        await using var q=new SqlCommand("SELECT RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256 FROM dbo.ULIST_EXPERTISE_OPERATION WHERE OPERATION_ID=@id",c,t);
        q.Parameters.Add("@id",SqlDbType.Char,64).Value=id;await using var r=await q.ExecuteReaderAsync(ct);
        if(!await r.ReadAsync(ct))return null;
        ExpertiseReceipt receipt;
        try{receipt=JsonSerializer.Deserialize<ExpertiseReceipt>(r.GetString(0))??throw new ImportCommitUnknownException();}
        catch(JsonException){throw new ImportCommitUnknownException();}
        if(receipt.OperationId!=id)throw new ImportCommitUnknownException();
        if(receipt.Request!=request)throw new ImportConflictException("ExpertiseOperationScopeMismatch");
        return new(receipt,(byte[])r.GetValue(1),r.GetString(2),true);
    }
    public async Task<StoredExpertise> CommitAsync(ExpertisePlan plan,
        Func<ExpertiseReceipt,IReadOnlyList<ImportRowMap>,CancellationToken,Task<byte[]>> buildReport,CancellationToken cancellationToken=default)
    {
        var request=plan.Snapshot.Request;Validate(plan.OperationId,request);
        var storage=new ImportStorageContract();
        if(plan.Candidates.Any(c=>c.Table!="QC_TEACHER_EXPERTISE" || c.KeyColumn!="QC_TEACHER_KEY" || storage.Validate(c).Count!=0))throw new ArgumentException("InvalidQcCandidate");
        await using var connection=new SqlConnection(connectionString);await connection.OpenAsync(cancellationToken);
        await using var transaction=(SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        var attempted=false;
        try
        {
            await using(var gate=new SqlCommand("""
                SET XACT_ABORT ON;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=N'Ulist.Import.Commit.v1',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=30000;
                IF @result<0 THROW 51010,'ExpertiseLockUnavailable',1;
                """,connection,transaction))await gate.ExecuteNonQueryAsync(cancellationToken);
            var existing=await ReadAsync(connection,transaction,plan.OperationId,request,cancellationToken);
            if(existing is not null){await transaction.RollbackAsync(cancellationToken);return existing;}
            var fresh=await SqlExpertiseQueryService.ReadAsync(connection,transaction,request,cancellationToken);
            if(fresh.CurrentHash!=plan.Snapshot.CurrentHash || fresh.BaselineHash!=plan.Snapshot.BaselineHash || SqlExpertiseQueryService.RulesHash!=plan.RulesHash)
                throw new ImportConflictException("ExpertiseSnapshotChanged");
            var keys=await new SqlReportKeyAllocator().ReserveAsync(connection,transaction,plan.Candidates.Count,cancellationToken);
            var current=plan.Snapshot.Current.ToDictionary(r=>r.Id);var results=plan.Results.ToDictionary(r=>r.PairId);
            var mappings=plan.Candidates.Select((c,i)=>new ImportRowMap(c.SourceRowId,current[results[c.Key.Token].CurrentId].Provider,c.Table,c.KeyColumn,keys[i],c.Key.Token)).ToArray();
            var receipt=new ExpertiseReceipt(plan.OperationId,request,plan.Snapshot.CurrentHash,plan.Snapshot.BaselineHash,plan.RulesHash,DateTimeOffset.UtcNow.ToString("O"),
                plan.Snapshot.Current.Select(r=>r.SourceRowId).Distinct().Count(),plan.Results.Count,plan.Candidates.Count,plan.Issues.Count,
                plan.Results.GroupBy(r=>r.Status).ToDictionary(g=>g.Key,g=>g.Count()));
            var archive=await buildReport(receipt,mappings,cancellationToken);var hash=Convert.ToHexStringLower(SHA256.HashData(archive));
            await using(var insert=new SqlCommand("""
                INSERT dbo.ULIST_EXPERTISE_OPERATION(OPERATION_ID,REQUEST_JSON,CURRENT_HASH,BASELINE_HASH,RULES_HASH,RECEIPT_JSON,REPORT_ARCHIVE,ARCHIVE_SHA256,COMMITTED_AT_UTC)
                VALUES(@id,@request,@current,@baseline,@rules,@receipt,@archive,@hash,@time)
                """,connection,transaction){CommandTimeout=120})
            {
                insert.Parameters.Add("@id",SqlDbType.Char,64).Value=plan.OperationId;
                insert.Parameters.Add("@request",SqlDbType.NVarChar,-1).Value=JsonSerializer.Serialize(request);
                insert.Parameters.Add("@current",SqlDbType.Char,64).Value=receipt.CurrentHash;
                insert.Parameters.Add("@baseline",SqlDbType.Char,64).Value=receipt.BaselineHash;
                insert.Parameters.Add("@rules",SqlDbType.Char,64).Value=receipt.RulesHash;
                insert.Parameters.Add("@receipt",SqlDbType.NVarChar,-1).Value=JsonSerializer.Serialize(receipt);
                insert.Parameters.Add("@archive",SqlDbType.VarBinary,-1).Value=archive;
                insert.Parameters.Add("@hash",SqlDbType.Char,64).Value=hash;
                insert.Parameters.Add("@time",SqlDbType.DateTimeOffset).Value=DateTimeOffset.Parse(receipt.CommittedAtUtc,System.Globalization.CultureInfo.InvariantCulture);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }
            using(var data=new DataTable("QC_TEACHER_EXPERTISE"))
            {
                if(plan.Candidates.Count>0)
                {
                    foreach(var (column,value) in plan.Candidates[0].Values)data.Columns.Add(column,value is int?typeof(int):typeof(string));
                    for(var i=0;i<plan.Candidates.Count;i++)
                    {
                        var row=data.NewRow();foreach(var (column,value) in plan.Candidates[i].Values)row[column]=value is CandidateKey?keys[i]:value??DBNull.Value;
                        data.Rows.Add(row);
                    }
                    await BulkAsync(connection,transaction,data,cancellationToken);
                }
            }
            if(afterQcWrite is not null)await afterQcWrite(cancellationToken);
            using(var data=new DataTable("ULIST_EXPERTISE_ROW_MAP"))
            {
                foreach(var name in new[]{"OPERATION_ID","PAIR_ID","SOURCE_ROW_ID","CURRENT_PROJECTION","BASELINE_PROJECTION","QC_TEACHER_KEY"})data.Columns.Add(name,typeof(string));
                foreach(var map in mappings)
                {var result=results[map.Token];data.Rows.Add(plan.OperationId,map.Token,map.SourceRowId,result.CurrentId,(object?)result.BaselineId??DBNull.Value,map.TargetKey);}
                await BulkAsync(connection,transaction,data,cancellationToken);
            }
            attempted=true;await transaction.CommitAsync(cancellationToken);return new(receipt,archive,hash,false);
        }
        catch
        {
            if(transaction.Connection is not null)try{await transaction.RollbackAsync(CancellationToken.None);}catch(Exception e)when(e is SqlException or InvalidOperationException){}
            if(attempted)
            {
                try{var recovered=await FindAsync(plan.OperationId,request,CancellationToken.None);if(recovered is not null)return recovered;}
                catch{throw new ImportCommitUnknownException();}
            }
            throw;
        }
    }
    private static async Task BulkAsync(SqlConnection c,SqlTransaction t,DataTable data,CancellationToken ct)
    {
        using var bulk=new SqlBulkCopy(c,SqlBulkCopyOptions.KeepNulls|SqlBulkCopyOptions.CheckConstraints,t){DestinationTableName="dbo.["+data.TableName+"]",BulkCopyTimeout=120,BatchSize=10000};
        foreach(DataColumn column in data.Columns)bulk.ColumnMappings.Add(column.ColumnName,column.ColumnName);
        await bulk.WriteToServerAsync(data,ct);
    }
}
