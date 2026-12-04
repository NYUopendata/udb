using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewRunStateStore : IReviewRunStateStore
{
    private readonly SqlReviewRunLease lease;
    public SqlReviewRunStateStore(IReviewRunLease lease)=>this.lease=lease as SqlReviewRunLease
        ??throw new ArgumentException("ExpertiseReview.SqlLeaseRequired");
    public Task<ReviewRunState> GetAsync(CancellationToken ct=default)
        =>lease.UseSessionAsync((c,t)=>ReadAsync(c,null,t),ct);
    public Task<ReviewRunState> BeginAsync(CancellationToken ct=default)=>ChangeAsync(null,ct);
    public Task<ReviewRunState> FinishAsync(ReviewRunStatus status,CancellationToken ct=default)
    {
        if(status is not (ReviewRunStatus.Completed or ReviewRunStatus.Partial or ReviewRunStatus.Failed or ReviewRunStatus.Cancelled))
            throw new ArgumentException("ExpertiseReview.RunFinalStatusInvalid");
        return ChangeAsync(status,ct);
    }
    private Task<ReviewRunState> ChangeAsync(ReviewRunStatus? final,CancellationToken ct)
        =>lease.UseSessionAsync(async(c,t)=>
        {
            await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,t);
            var current=await ReadAsync(c,tx,t);
            if(final is null && current.Status is ReviewRunStatus.Completed or ReviewRunStatus.Running || final==current.Status)
                return current;
            if(final is not null && current.Status!=ReviewRunStatus.Running)
                throw new ReviewAttemptConflictException("RunNotRunning");
            if(final==ReviewRunStatus.Completed)
            {
                await using var proof=new SqlCommand("""
                    SELECT CASE WHEN TRY_CONVERT(int,JSON_VALUE(SCOPE_JSON,'$.expectedCount')) IS NOT NULL
                        AND TRY_CONVERT(int,JSON_VALUE(SCOPE_JSON,'$.expectedCount'))=(SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id)
                        AND NOT EXISTS(SELECT 1 FROM dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id AND (DECISION_STATUS<>'ok' OR REMARK_STATUS<>'ok'))
                        THEN 1 ELSE 0 END FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id;
                    """,c,tx);
                proof.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                if((int)(await proof.ExecuteScalarAsync(t))! !=1)throw new ReviewAttemptConflictException("RunCompletionUnproven");
            }
            await using(var update=new SqlCommand("""
                UPDATE dbo.QC_EXPERTISE_AI_RUN SET STATUS=@status,
                    STARTED_AT=COALESCE(STARTED_AT,SYSDATETIMEOFFSET()),
                    FINISHED_AT=CASE WHEN @status='Running' THEN NULL ELSE SYSDATETIMEOFFSET() END
                WHERE RUN_ID=@id;
                """,c,tx))
            {
                update.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                update.Parameters.Add("@status",SqlDbType.VarChar,24).Value=(final??ReviewRunStatus.Running).ToString();
                await update.ExecuteNonQueryAsync(t);
            }
            var result=await ReadAsync(c,tx,t);lease.EnsureEligible();
            try{await tx.CommitAsync(t);}catch(Exception ex){throw new ReviewRunStateCommitUnknownException(lease.RunId,ex);}
            return result;
        },ct);
    private async Task<ReviewRunState> ReadAsync(SqlConnection c,SqlTransaction? tx,CancellationToken ct)
    {
        await using var command=new SqlCommand("""
            SELECT STATUS,STARTED_AT,FINISHED_AT FROM dbo.QC_EXPERTISE_AI_RUN WITH(UPDLOCK,HOLDLOCK)
            WHERE RUN_ID=@id AND SCHEMA_VERSION=1;
            """,c,tx);
        command.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=lease.RunId;
        await using var reader=await command.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct)||!Enum.TryParse<ReviewRunStatus>(reader.GetString(0),out var status)||!Enum.IsDefined(status))
            throw new ReviewAttemptConflictException("RunStateInvalid");
        DateTimeOffset? start=reader.IsDBNull(1)?null:reader.GetFieldValue<DateTimeOffset>(1);
        DateTimeOffset? finish=reader.IsDBNull(2)?null:reader.GetFieldValue<DateTimeOffset>(2);
        if(status==ReviewRunStatus.Prepared?(start is not null||finish is not null):start is null || (status==ReviewRunStatus.Running?finish is not null:finish is null))
            throw new ReviewAttemptConflictException("RunStateInvalid");
        return new(status,start,finish);
    }
}
