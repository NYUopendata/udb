using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed partial class SqlReviewAttemptStore
{
    public async Task<StoredReviewAttempt> FinishAsync(ReviewAttemptKey key,ReviewAttemptCompletion completion,CancellationToken ct=default)
    {
        ValidateKey(key);completion=Normalize(completion);
        ReviewResponseReceipt? response=null;
        if(completion.ResponseArtifact is not null)
        {
            response=await artifacts.ReadJsonAsync<ReviewResponseReceipt>(completion.ResponseArtifact,ct);
            if(response.SchemaVersion!=1 || response.RunId!=lease.RunId || response.Attempt!=key || !Hash(response.RequestHash) || response.Body is null)
                throw Conflict("AttemptResponseMismatch");
        }
        return await lease.UseSessionAsync(async(c,t)=>
        {
            await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,t);
            await using(var q=new SqlCommand("""
                SELECT RUN_ID FROM dbo.QC_EXPERTISE_AI_RUN WITH(UPDLOCK,HOLDLOCK) WHERE RUN_ID=@run AND SCHEMA_VERSION=1;
                SELECT RESULT_ID FROM dbo.QC_EXPERTISE_AI_RESULT WITH(UPDLOCK,HOLDLOCK) WHERE RUN_ID=@run AND RESULT_ID=@result;
                """,c,tx))
            {
                q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                q.Parameters.Add("@result",SqlDbType.BigInt).Value=key.Job.ResultId;
                await using var reader=await q.ExecuteReaderAsync(t);
                if(!await reader.ReadAsync(t))throw Conflict("AttemptRunUnavailable");
                await reader.NextResultAsync(t);if(!await reader.ReadAsync(t))throw Conflict("AttemptResultUnavailable");
            }
            var old=await ReadCompletion(c,tx,key,t)??throw Conflict("AttemptNotFound");
            if(response is not null && response.RequestHash!=old.Start.RequestHash)throw Conflict("AttemptResponseMismatch");
            var merged=Merge(old.Completion,completion);
            ValidateCostSource(merged);
            if(old.Completion.Status!=ReviewAttemptStatus.Started && !Recoverable(old.Completion.Status))
            {
                if(merged!=old.Completion)throw Conflict("AttemptTerminalConflict");
                return old;
            }
            if(Recoverable(old.Completion.Status) && Recoverable(merged.Status) && merged.Status!=old.Completion.Status)
                throw Conflict("AttemptReconciliationRequired");
            if(merged==old.Completion)return old;
            await using(var q=new SqlCommand("""
                UPDATE dbo.QC_EXPERTISE_AI_ATTEMPT SET STATUS=@status,FINISHED_AT=COALESCE(FINISHED_AT,SYSDATETIMEOFFSET()),
                    ELAPSED_MS=@elapsed,HTTP_STATUS=@http,ERROR_CODE=@error,PROVIDER_REQUEST_ID=@provider,
                    USAGE_JSON=@usage,ESTIMATED_COST=@cost,CURRENCY=@currency,PRICE_VERSION=@price,
                    RESPONSE_ARTIFACT_PATH=@path,RESPONSE_ARTIFACT_SHA256=@hash
                WHERE ATTEMPT_ID=@id;
                """,c,tx))
            {
                q.Parameters.Add("@id",SqlDbType.BigInt).Value=old.Start.AttemptId;
                q.Parameters.Add("@status",SqlDbType.VarChar,24).Value=merged.Status.ToString();
                Add(q,"@elapsed",SqlDbType.BigInt,merged.ElapsedMs);Add(q,"@http",SqlDbType.Int,merged.HttpStatus);
                Add(q,"@error",SqlDbType.NVarChar,merged.ErrorCode,100);Add(q,"@provider",SqlDbType.NVarChar,merged.ProviderRequestId,200);
                Add(q,"@usage",SqlDbType.NVarChar,merged.UsageJson,-1);
                var cost=q.Parameters.Add("@cost",SqlDbType.Decimal);cost.Precision=20;cost.Scale=8;cost.Value=(object?)merged.EstimatedCost??DBNull.Value;
                Add(q,"@currency",SqlDbType.Char,merged.Currency,3);Add(q,"@price",SqlDbType.NVarChar,merged.PriceVersion,100);
                Add(q,"@path",SqlDbType.NVarChar,merged.ResponseArtifact?.Path,1024);Add(q,"@hash",SqlDbType.Char,merged.ResponseArtifact?.Sha256,64);
                if(await q.ExecuteNonQueryAsync(t)!=1)throw Conflict("AttemptConcurrentChange");
            }
            var updated=await ReadCompletion(c,tx,key,t)??throw Conflict("AttemptNotFound");
            t.ThrowIfCancellationRequested();lease.EnsureEligible();
            try{await tx.CommitAsync(t);}catch(Exception ex){throw new ReviewAttemptCommitUnknownException(lease.RunId,key,ex);}
            return updated;
        },ct);
    }
    public Task<StoredReviewAttempt?> GetAsync(ReviewAttemptKey key,CancellationToken ct=default)
    {
        ValidateKey(key);return lease.UseSessionAsync((c,t)=>ReadCompletion(c,null,key,t),ct);
    }
    private static bool Recoverable(ReviewAttemptStatus status)=>status is ReviewAttemptStatus.Unknown or ReviewAttemptStatus.ArtifactPending;
    private static void ValidateKey(ReviewAttemptKey key)
    {
        if(key is null || key.Job is null || key.Number<1 || key.Job.ResultId<1 || !Enum.IsDefined(key.Job.Stage)
            || key.Job.OptionCode is null || key.Job.OptionCode.Length>12
            || (key.Job.Stage==ReviewStage.Decision && key.Job.OptionCode!="")
            || (key.Job.Stage==ReviewStage.Remarks && string.IsNullOrWhiteSpace(key.Job.OptionCode)))throw Conflict("AttemptKeyInvalid");
    }
    private static ReviewAttemptCompletion Normalize(ReviewAttemptCompletion completion)
    {
        static bool Text(string? value,int max)=>value is null || (!string.IsNullOrWhiteSpace(value) && value.Length<=max && !value.Any(char.IsControl));
        if(!Enum.IsDefined(completion.Status) || completion.Status==ReviewAttemptStatus.Started || completion.ElapsedMs<0
            || completion.HttpStatus is <100 or >599 || !Text(completion.ErrorCode,100) || !Text(completion.ProviderRequestId,200)
            || !Text(completion.PriceVersion,100) || (completion.Currency is not null && (completion.Currency.Length!=3 || completion.Currency.Any(c=>c is <'A' or >'Z')))
            || completion.EstimatedCost is <0 or >999999999999.99999999m
            || (completion.EstimatedCost is decimal cost && decimal.Round(cost,8)!=cost)
            || (!Recoverable(completion.Status) && completion.ResponseArtifact is null))throw Conflict("AttemptCompletionInvalid");
        if(completion.UsageJson is null)return completion;
        try
        {
            using var doc=JsonDocument.Parse(completion.UsageJson);
            if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new JsonException();
            CheckDuplicateFields(doc.RootElement);
            return completion with{UsageJson=ReviewPreparation.CanonicalJson(doc.RootElement)};
        }
        catch(JsonException){throw Conflict("AttemptCompletionInvalid");}
    }
    private static void CheckDuplicateFields(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var names=new HashSet<string>(StringComparer.Ordinal);
            foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw new JsonException();CheckDuplicateFields(p.Value);}
        }
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())CheckDuplicateFields(item);
    }
    private static void ValidateCostSource(ReviewAttemptCompletion completion)
    {
        if(completion.EstimatedCost is not null && (completion.UsageJson is null || completion.Currency is null || completion.PriceVersion is null))
            throw Conflict("AttemptCompletionInvalid");
        if(completion.EstimatedCost is not null)
        {
            using var usage=JsonDocument.Parse(completion.UsageJson!);
            if(!usage.RootElement.EnumerateObject().Any())throw Conflict("AttemptCompletionInvalid");
        }
    }
    private static ReviewAttemptCompletion Merge(ReviewAttemptCompletion old,ReviewAttemptCompletion next)
    {
        static T Keep<T>(T oldValue,T newValue)
        {
            if(oldValue is not null && newValue is not null && !EqualityComparer<T>.Default.Equals(oldValue,newValue))throw Conflict("AttemptEvidenceConflict");
            return newValue is null?oldValue:newValue;
        }
        return next with{ElapsedMs=Keep(old.ElapsedMs,next.ElapsedMs),HttpStatus=Keep(old.HttpStatus,next.HttpStatus),
            ErrorCode=Keep(old.ErrorCode,next.ErrorCode),ProviderRequestId=Keep(old.ProviderRequestId,next.ProviderRequestId),
            UsageJson=Keep(old.UsageJson,next.UsageJson),EstimatedCost=Keep(old.EstimatedCost,next.EstimatedCost),
            Currency=Keep(old.Currency,next.Currency),PriceVersion=Keep(old.PriceVersion,next.PriceVersion),ResponseArtifact=Keep(old.ResponseArtifact,next.ResponseArtifact)};
    }
    private async Task<StoredReviewAttempt?> ReadCompletion(SqlConnection c,SqlTransaction? tx,ReviewAttemptKey key,CancellationToken ct)
    {
        await using var q=new SqlCommand("""
            SELECT a.ATTEMPT_ID,a.STATUS,a.REQUEST_HASH,a.REQUEST_ARTIFACT_PATH,a.REQUEST_ARTIFACT_SHA256,a.STARTED_AT,
                a.FINISHED_AT,a.ELAPSED_MS,a.HTTP_STATUS,a.ERROR_CODE,a.PROVIDER_REQUEST_ID,a.USAGE_JSON,a.ESTIMATED_COST,
                a.CURRENCY,a.PRICE_VERSION,a.RESPONSE_ARTIFACT_PATH,a.RESPONSE_ARTIFACT_SHA256
            FROM dbo.QC_EXPERTISE_AI_ATTEMPT a JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID
            WHERE r.RUN_ID=@run AND a.RESULT_ID=@result AND a.STAGE=@stage AND a.OPTION_CODE COLLATE Latin1_General_100_BIN2=@option AND a.ATTEMPT_NO=@number;
            """,c,tx);
        AddJob(q,key.Job);q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;q.Parameters.Add("@number",SqlDbType.Int).Value=key.Number;
        await using var reader=await q.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return null;
        string? Text(int n)=>reader.IsDBNull(n)?null:reader.GetString(n);
        if(!Enum.TryParse<ReviewAttemptStatus>(reader.GetString(1),out var status) || !Enum.IsDefined(status))throw Conflict("AttemptStoredStateInvalid");
        var start=new StoredReviewAttemptStart(reader.GetInt64(0),key,reader.GetString(1),reader.GetString(2),
            reader.IsDBNull(3)||reader.IsDBNull(4)?null:new(reader.GetString(3),reader.GetString(4)),reader.GetFieldValue<DateTimeOffset>(5));
        var completion=new ReviewAttemptCompletion(status,reader.IsDBNull(7)?null:reader.GetInt64(7),reader.IsDBNull(8)?null:reader.GetInt32(8),
            Text(9),Text(10),Text(11),reader.IsDBNull(12)?null:reader.GetDecimal(12),Text(13),Text(14),
            reader.IsDBNull(15)||reader.IsDBNull(16)?null:new(reader.GetString(15),reader.GetString(16)));
        return new(start,completion,reader.IsDBNull(6)?null:reader.GetFieldValue<DateTimeOffset>(6));
    }
    private static void Add(SqlCommand q,string name,SqlDbType type,object? value,int size=0)
    {
        var parameter=size==0?q.Parameters.Add(name,type):q.Parameters.Add(name,type,size);parameter.Value=value??DBNull.Value;
    }
}
