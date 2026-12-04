using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed partial class SqlReviewAttemptStore : IReviewAttemptStore
{
    private readonly SqlReviewRunLease lease;
    private readonly ReviewArtifactStore artifacts;
    public SqlReviewAttemptStore(IReviewRunLease lease,ReviewArtifactStore artifacts)
    {
        this.lease=lease as SqlReviewRunLease??throw new ArgumentException("ExpertiseReview.SqlLeaseRequired");
        this.artifacts=artifacts;
    }
    private static ReviewAttemptConflictException Conflict(string code)=>new(code);
    private static bool Hash(string? hash)=>hash is {Length:64} && hash.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static void Validate(ReviewRequestReceipt r)
    {
        if(r.SchemaVersion!=1 || r.RunId==Guid.Empty || r.OwnerId==Guid.Empty || r.Body is null || r.Body.Length==0
            || !Hash(r.InputHash) || r.Attempt is null || r.Attempt.Job is null || r.Attempt.Number<1
            || r.Attempt.Job.ResultId<1 || !Enum.IsDefined(r.Attempt.Job.Stage)
            || r.Attempt.Job.OptionCode is null || r.Attempt.Job.OptionCode.Length>12
            || (r.Attempt.Job.Stage==ReviewStage.Decision && r.Attempt.Job.OptionCode!="")
            || (r.Attempt.Job.Stage==ReviewStage.Remarks && string.IsNullOrWhiteSpace(r.Attempt.Job.OptionCode)))
            throw Conflict("AttemptReceiptInvalid");
        try{SqlReviewRunStore.ValidateActor(r.Actor);}catch(ArgumentException){throw Conflict("AttemptReceiptInvalid");}
    }
    public async Task<ReviewAttemptStart> StartAsync(ReviewArtifactRef request,byte[] expectedRowVersion,CancellationToken ct=default)
    {
        var receipt=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(request,ct);Validate(receipt);
        if(receipt.RunId!=lease.RunId)throw Conflict("AttemptRunMismatch");
        var key=receipt.Attempt;var requestHash=Convert.ToHexStringLower(SHA256.HashData(receipt.Body));
        // Read the previous receipt outside any SQL transaction. Recheck its identity under locks below.
        var previous=await lease.UseSessionAsync((c,t)=>ReadLast(c,null,key.Job,t),ct);
        ReviewRequestReceipt? previousReceipt=null;
        if(previous?.Status=="Started")
        {
            if(previous.RequestArtifact is null)throw Conflict("AttemptReconciliationRequired");
            previousReceipt=await artifacts.ReadJsonAsync<ReviewRequestReceipt>(previous.RequestArtifact,ct);Validate(previousReceipt);
            if(previousReceipt.RunId!=lease.RunId || previousReceipt.Attempt!=previous.Key || previousReceipt.InputHash!=receipt.InputHash
                || Convert.ToHexStringLower(SHA256.HashData(previousReceipt.Body))!=previous.RequestHash)
                throw Conflict("AttemptReceiptMismatch");
        }
        return await lease.UseSessionAsync(async(c,t)=>
        {
            await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,t);
            string settingsJson,rulesJson;
            await using(var q=new SqlCommand("SELECT SETTINGS_JSON,RULES_SNAPSHOT FROM dbo.QC_EXPERTISE_AI_RUN WITH(UPDLOCK,HOLDLOCK) WHERE RUN_ID=@run AND SCHEMA_VERSION=1",c,tx))
            {
                q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                await using var reader=await q.ExecuteReaderAsync(t);
                if(!await reader.ReadAsync(t))throw Conflict("AttemptRunUnavailable");
                settingsJson=reader.GetString(0);rulesJson=reader.GetString(1);
            }
            var settings=ReviewPreparation.ParseSettings(settingsJson);
            string input,decision,remark,codes,optionRemarks;byte[] version;
            await using(var q=new SqlCommand("""
                SELECT INPUT_HASH,DECISION_STATUS,REMARK_STATUS,FINAL_CODES_JSON,OPTION_REMARKS_JSON,ROW_VERSION
                FROM dbo.QC_EXPERTISE_AI_RESULT WITH(UPDLOCK,HOLDLOCK) WHERE RUN_ID=@run AND RESULT_ID=@result;
                """,c,tx))
            {
                q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                q.Parameters.Add("@result",SqlDbType.BigInt).Value=key.Job.ResultId;
                await using var reader=await q.ExecuteReaderAsync(t);
                if(!await reader.ReadAsync(t))throw Conflict("AttemptResultUnavailable");
                input=reader.GetString(0);decision=reader.GetString(1);remark=reader.GetString(2);
                codes=reader.GetString(3);optionRemarks=reader.GetString(4);version=(byte[])reader.GetValue(5);
            }
            if(input!=receipt.InputHash)throw Conflict("AttemptInputMismatch");
            var last=await ReadLast(c,tx,key.Job,t);
            var existing=await ReadNumber(c,tx,key,t);
            if(existing is not null)
            {
                if(existing.RequestHash!=requestHash || existing.RequestArtifact!=request)throw Conflict("AttemptRequestConflict");
                return new ReviewAttemptStart(ReviewAttemptStartDisposition.AlreadyRecorded,existing);
            }
            var completed=key.Job.Stage==ReviewStage.Decision?decision=="ok":remark=="ok";
            if(key.Job.Stage==ReviewStage.Remarks)
            {
                using var items=JsonDocument.Parse(optionRemarks);
                if(items.RootElement.ValueKind!=JsonValueKind.Array)throw Conflict("AttemptResultInvalid");
                completed|=items.RootElement.EnumerateArray().Any(x=>x.GetProperty("code").GetString()==key.Job.OptionCode && x.GetProperty("result").GetProperty("status").GetString()=="ok");
            }
            var succeeded=await Read(c,tx,key.Job,null,t,true);
            if(completed || succeeded is not null)return new ReviewAttemptStart(ReviewAttemptStartDisposition.JobComplete,succeeded??last);
            if(receipt.OwnerId!=lease.OwnerId)throw Conflict("AttemptOwnerMismatch");
            if(expectedRowVersion is not {Length:8} || !version.AsSpan().SequenceEqual(expectedRowVersion))throw Conflict("ResultVersionConflict");
            if(key.Number>settings.Execution.MaxAttempts)throw Conflict("AttemptLimitReached");
            if(key.Number!=(last?.Key.Number??0)+1)throw Conflict("AttemptSequenceInvalid");
            if(key.Job.Stage==ReviewStage.Remarks)
            {
                var selected=JsonSerializer.Deserialize<string[]>(codes)??throw Conflict("AttemptResultInvalid");
                using var rules=JsonDocument.Parse(rulesJson);
                if(decision!="ok" || !selected.Contains(key.Job.OptionCode,StringComparer.Ordinal)
                    || !rules.RootElement.GetProperty("standards").TryGetProperty(key.Job.OptionCode,out _)
                    || (settings.Remarks.Method=="single" && selected.Length!=1))throw Conflict("AttemptRemarkJobInvalid");
            }
            var unknown=false;
            if(last is not null)
            {
                if(last.Status=="ArtifactPending")throw Conflict("AttemptReconciliationRequired");
                if(last.Status is not ("Started" or "Unknown" or "RetryableFailure"))throw Conflict("AttemptTerminal");
                if(last.Status=="Started")
                {
                    if(last!=previous || previousReceipt is null)throw Conflict("AttemptConcurrentChange");
                    if(previousReceipt.OwnerId==lease.OwnerId)throw Conflict("AttemptInFlight");
                }
                unknown=last.Status is "Started" or "Unknown";
                if(unknown && (!receipt.AcknowledgePossibleDuplicateCost || string.IsNullOrWhiteSpace(receipt.UnknownRetryReason)))
                    throw Conflict("UnknownRetryConfirmationRequired");
            }
            if(!unknown && (receipt.AcknowledgePossibleDuplicateCost || receipt.UnknownRetryReason is not null))throw Conflict("UnexpectedRetryConfirmation");
            if(last?.Status=="Started")
            {
                await using var q=new SqlCommand("UPDATE dbo.QC_EXPERTISE_AI_ATTEMPT SET STATUS='Unknown',FINISHED_AT=SYSDATETIMEOFFSET(),ERROR_CODE=N'LostOwner' WHERE ATTEMPT_ID=@id",c,tx);
                q.Parameters.Add("@id",SqlDbType.BigInt).Value=last.AttemptId;await q.ExecuteNonQueryAsync(t);
            }
            StoredReviewAttemptStart inserted;
            await using(var q=new SqlCommand("""
                DECLARE @created TABLE(ATTEMPT_ID bigint,STARTED_AT datetimeoffset);
                INSERT dbo.QC_EXPERTISE_AI_ATTEMPT(RESULT_ID,STAGE,OPTION_CODE,ATTEMPT_NO,REQUEST_HASH,STATUS,STARTED_AT,REQUEST_ARTIFACT_PATH,REQUEST_ARTIFACT_SHA256)
                OUTPUT inserted.ATTEMPT_ID,inserted.STARTED_AT INTO @created
                VALUES(@result,@stage,@option,@number,@hash,'Started',SYSDATETIMEOFFSET(),@path,@artifactHash);
                SELECT ATTEMPT_ID,STARTED_AT FROM @created;
                """,c,tx))
            {
                AddJob(q,key.Job);q.Parameters.Add("@number",SqlDbType.Int).Value=key.Number;
                q.Parameters.Add("@hash",SqlDbType.Char,64).Value=requestHash;
                q.Parameters.Add("@path",SqlDbType.NVarChar,1024).Value=request.Path;
                q.Parameters.Add("@artifactHash",SqlDbType.Char,64).Value=request.Sha256;
                await using var reader=await q.ExecuteReaderAsync(t);await reader.ReadAsync(t);
                inserted=new(reader.GetInt64(0),key,"Started",requestHash,request,reader.GetFieldValue<DateTimeOffset>(1));
            }
            t.ThrowIfCancellationRequested();lease.EnsureEligible();
            try{await tx.CommitAsync(t);}catch(Exception ex){throw new ReviewAttemptCommitUnknownException(lease.RunId,key,ex);}
            return new ReviewAttemptStart(ReviewAttemptStartDisposition.Created,inserted);
        },ct);
    }
    private static Task<StoredReviewAttemptStart?> ReadLast(SqlConnection c,SqlTransaction? tx,ReviewJob job,CancellationToken ct)
        =>Read(c,tx,job,null,ct);
    private static Task<StoredReviewAttemptStart?> ReadNumber(SqlConnection c,SqlTransaction tx,ReviewAttemptKey key,CancellationToken ct)
        =>Read(c,tx,key.Job,key.Number,ct);
    private static async Task<StoredReviewAttemptStart?> Read(SqlConnection c,SqlTransaction? tx,ReviewJob job,int? number,CancellationToken ct,bool successfulOnly=false)
    {
        await using var q=new SqlCommand("""
            SELECT TOP(1) ATTEMPT_ID,ATTEMPT_NO,STATUS,REQUEST_HASH,REQUEST_ARTIFACT_PATH,REQUEST_ARTIFACT_SHA256,STARTED_AT
            FROM dbo.QC_EXPERTISE_AI_ATTEMPT
            WHERE RESULT_ID=@result AND STAGE=@stage AND OPTION_CODE=@option AND (@number IS NULL OR ATTEMPT_NO=@number)
            AND (@successOnly=0 OR STATUS='Succeeded')
            ORDER BY ATTEMPT_NO DESC;
            """,c,tx);
        q.Parameters.Add("@successOnly",SqlDbType.Bit).Value=successfulOnly;
        AddJob(q,job);q.Parameters.Add("@number",SqlDbType.Int).Value=(object?)number??DBNull.Value;
        await using var reader=await q.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return null;
        return new(reader.GetInt64(0),new(job,reader.GetInt32(1)),reader.GetString(2),reader.GetString(3),
            reader.IsDBNull(4)||reader.IsDBNull(5)?null:new(reader.GetString(4),reader.GetString(5)),reader.GetFieldValue<DateTimeOffset>(6));
    }
    private static void AddJob(SqlCommand q,ReviewJob job)
    {
        q.Parameters.Add("@result",SqlDbType.BigInt).Value=job.ResultId;
        q.Parameters.Add("@stage",SqlDbType.VarChar,16).Value=job.Stage.ToString();
        q.Parameters.Add("@option",SqlDbType.NVarChar,12).Value=job.OptionCode;
    }
}
