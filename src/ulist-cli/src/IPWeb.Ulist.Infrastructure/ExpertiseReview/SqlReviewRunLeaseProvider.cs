using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewRunLeaseProvider(string connectionString, ReviewLeaseOptions? options=null, TimeProvider? clock=null)
    : IReviewRunLeaseProvider
{
    public async Task<IReviewRunLease> AcquireAsync(Guid runId, CancellationToken cancellationToken=default)
    {
        var policy=options??ReviewLeaseOptions.Default;policy.Validate();
        if(runId==Guid.Empty)throw new ArgumentException("ExpertiseReview.RunIdInvalid");
        cancellationToken.ThrowIfCancellationRequested();
        var cs=new SqlConnectionStringBuilder(connectionString)
        {
            Pooling=false,ConnectRetryCount=0,Enlist=false,MultipleActiveResultSets=false,
            ConnectTimeout=(int)Math.Ceiling(policy.ProbeTimeout.TotalSeconds)
        };
        var connection=new SqlConnection(cs.ConnectionString);
        SqlReviewRunLease? lease=null;
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(policy.ProbeTimeout);
        try
        {
            await connection.OpenAsync(timeout.Token);
            int session;
            await using(var command=new SqlCommand("""
                IF NOT EXISTS(SELECT 1 FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id AND SCHEMA_VERSION=1)
                    THROW 51093, 'ExpertiseReview.RunUnavailable', 1;
                IF EXISTS(SELECT 1 FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id AND JSON_VALUE(SCOPE_JSON,'$.origin')='LegacyPython')
                    THROW 51094, 'ExpertiseReview.LegacyRunNotExecutable', 1;
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Session',@LockTimeout=0;
                SELECT @result,@@SPID;
                """,connection){CommandTimeout=(int)Math.Ceiling(policy.ProbeTimeout.TotalSeconds)})
            {
                command.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=runId;
                command.Parameters.Add("@resource",SqlDbType.NVarChar,255).Value=Resource(runId);
                await using var reader=await command.ExecuteReaderAsync(timeout.Token);await reader.ReadAsync(timeout.Token);
                var result=reader.GetInt32(0);
                if(result==-1)throw new ReviewRunBusyException();
                if(result<0)throw new InvalidOperationException("ExpertiseReview.LeaseAcquireFailed");
                session=reader.GetInt16(1);
            }
            lease=new SqlReviewRunLease(connection,runId,session,policy,clock??TimeProvider.System);
            await lease.CheckAsync(timeout.Token);
            return lease;
        }
        catch(SqlException ex) when(ex.Number==51094)
        {
            await connection.DisposeAsync();throw new ArgumentException("ExpertiseReview.LegacyRunNotExecutable");
        }
        catch(SqlException ex) when(ex.Number==51093)
        {
            await connection.DisposeAsync();throw new ArgumentException("ExpertiseReview.RunUnavailable");
        }
        catch
        {
            if(lease is null)await connection.DisposeAsync();else await lease.DisposeAsync();
            throw;
        }
    }
    internal static string Resource(Guid runId)=>"ulist:ai:run:"+runId.ToString("N");
}

internal sealed class SqlReviewRunLease : IReviewRunLease
{
    private readonly SqlConnection connection;
    private readonly int session;
    private readonly Guid connectionId;
    private readonly ReviewLeaseOptions policy;
    private readonly TimeProvider clock;
    private readonly SemaphoreSlim gate=new(1,1);
    private readonly CancellationTokenSource stopped=new();
    private readonly Task heartbeat;
    private readonly TaskCompletionSource disposed=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private long verifiedAt;
    private int stoppedFlag;
    private int disposeStarted;
    public Guid RunId {get;}
    public Guid OwnerId {get;}=Guid.NewGuid();
    public CancellationToken LostToken {get;}
    public ReviewLeaseLossReason LossReason=>(ReviewLeaseLossReason)Volatile.Read(ref stoppedFlag);

    internal SqlReviewRunLease(SqlConnection connection,Guid runId,int session,ReviewLeaseOptions policy,TimeProvider clock)
    {
        this.connection=connection;this.session=session;this.policy=policy;this.clock=clock;
        connectionId=connection.ClientConnectionId;RunId=runId;verifiedAt=clock.GetTimestamp();
        LostToken=stopped.Token;heartbeat=HeartbeatAsync();
    }
    private bool Expired()=>clock.GetElapsedTime(Interlocked.Read(ref verifiedAt))>=policy.Validity;
    private void Stop(ReviewLeaseLossReason reason)
    {
        if(Interlocked.CompareExchange(ref stoppedFlag,(int)reason,0)!=0)return;
        try{stopped.Cancel();}catch(AggregateException){ /* Callbacks cannot restore ownership. */ }
    }
    public async Task CheckAsync(CancellationToken cancellationToken=default)
        => _=await UseSessionAsync((_,_)=>Task.FromResult(true),cancellationToken);

    internal void EnsureEligible()
    {
        if(Volatile.Read(ref stoppedFlag)!=0)throw new ReviewRunLeaseLostException(LossReason);
        if(Expired())throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.Expired);
    }
    internal async Task<T> UseSessionAsync<T>(Func<SqlConnection,CancellationToken,Task<T>> operation,CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if(Volatile.Read(ref stoppedFlag)!=0)throw new ReviewRunLeaseLostException(LossReason);
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken,stopped.Token);
        timeout.CancelAfter(policy.ProbeTimeout);
        var entered=false;
        try
        {
            if(Expired())throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.Expired);
            await gate.WaitAsync(timeout.Token);entered=true;
            if(Volatile.Read(ref stoppedFlag)!=0)throw new ReviewRunLeaseLostException(LossReason);
            if(Expired())throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.Expired);
            if(connection.State!=ConnectionState.Open || connection.ClientConnectionId!=connectionId)
                throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.ConnectionChanged);
            await using(var command=new SqlCommand("""
                SELECT @@SPID,APPLOCK_MODE(N'public',@resource,N'Session'),
                    CASE WHEN EXISTS(SELECT 1 FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id AND SCHEMA_VERSION=1 AND ISNULL(JSON_VALUE(SCOPE_JSON,'$.origin'),'')<>'LegacyPython') THEN 1 ELSE 0 END;
                """,connection){CommandTimeout=(int)Math.Ceiling(policy.ProbeTimeout.TotalSeconds)})
            {
                command.Parameters.Add("@resource",SqlDbType.NVarChar,255).Value=SqlReviewRunLeaseProvider.Resource(RunId);
                command.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=RunId;
                await using var reader=await command.ExecuteReaderAsync(timeout.Token);await reader.ReadAsync(timeout.Token);
                if(reader.GetInt16(0)!=session || reader.GetString(1)!="Exclusive" || reader.GetInt32(2)!=1)
                    throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.OwnershipChanged);
            }
            if(Volatile.Read(ref stoppedFlag)!=0)throw new ReviewRunLeaseLostException(LossReason);
            if(Expired())throw new ReviewRunLeaseLostException(ReviewLeaseLossReason.Expired);
            Interlocked.Exchange(ref verifiedAt,clock.GetTimestamp());
            var result=await operation(connection,timeout.Token);
            EnsureEligible();
            return result;
        }
        catch(Exception ex) when(ex is ReviewAttemptCommitUnknownException or ReviewResultCommitUnknownException or ReviewRunStateCommitUnknownException)
        {
            Stop(ReviewLeaseLossReason.ProbeFailed);
            if(entered)await connection.CloseAsync();else await CloseAsync();
            throw;
        }
        catch(Exception ex) when(ex is SqlException or InvalidOperationException or OperationCanceledException or ReviewRunLeaseLostException)
        {
            Stop(ex is ReviewRunLeaseLostException lost ? lost.Reason : ReviewLeaseLossReason.ProbeFailed);
            if(entered)await connection.CloseAsync();else await CloseAsync();
            throw new ReviewRunLeaseLostException(LossReason);
        }
        finally {if(entered)gate.Release();}
    }
    private async Task HeartbeatAsync()
    {
        try
        {
            while(!stopped.IsCancellationRequested)
            {
                await Task.Delay(policy.HeartbeatInterval,clock,stopped.Token);
                await CheckAsync(stopped.Token);
            }
        }
        catch(OperationCanceledException) when(stopped.IsCancellationRequested) { }
        catch(ReviewRunLeaseLostException) { }
        catch {Stop(ReviewLeaseLossReason.ProbeFailed);await CloseAsync();}
    }
    private async Task CloseAsync()
    {
        await gate.WaitAsync();
        try {await connection.CloseAsync();}finally {gate.Release();}
    }
    public ValueTask DisposeAsync()
    {
        if(Interlocked.Exchange(ref disposeStarted,1)==0)_=DisposeCoreAsync();
        return new ValueTask(disposed.Task);
    }
    private async Task DisposeCoreAsync()
    {
        try
        {
            Stop(ReviewLeaseLossReason.Disposed);await heartbeat;
            await gate.WaitAsync();
            try {await connection.DisposeAsync();}finally {gate.Release();}
            disposed.TrySetResult();
        }
        catch(Exception ex){disposed.TrySetException(ex);}
    }
}
