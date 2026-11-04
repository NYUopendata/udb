using System.Data;
using System.Diagnostics;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.ReviewDatabaseTests;

public sealed class ReviewRunLeaseDatabaseTests
{
    private static readonly ReviewLeaseOptions Fast=new(TimeSpan.FromMilliseconds(100),TimeSpan.FromSeconds(1),TimeSpan.FromSeconds(5));
    private static async Task<(string Cs,string Control,string App,Guid Run)> Setup()
    {
        var control=await ReviewRunDatabaseTests.ConnectionAsync();
        var run=await new SqlReviewRunStore(control).SaveAsync(ReviewRunDatabaseTests.Snapshot(0),"test");
        var app="ulist-ai-lease-test-"+Guid.NewGuid().ToString("N");
        return (new SqlConnectionStringBuilder(control){ApplicationName=app,Pooling=true,ConnectRetryCount=2}.ConnectionString,control,app,run.RunId);
    }
    private static async Task<object?> Query(string cs,string sql,string app)
    {
        await using var c=new SqlConnection(cs);await c.OpenAsync();await using var q=new SqlCommand(sql,c);
        q.Parameters.Add("@app",SqlDbType.NVarChar,128).Value=app;return await q.ExecuteScalarAsync();
    }
    private static Task<object?> Session(string control,string app)
        => Query(control,"SELECT session_id FROM sys.dm_exec_sessions WHERE program_name=@app",app);
    private static async Task WaitUntil(Func<Task<bool>> predicate)
    {
        var watch=Stopwatch.StartNew();
        while(watch.Elapsed<TimeSpan.FromSeconds(5)) {if(await predicate())return;await Task.Delay(20);}
        throw new TimeoutException("LeaseConditionNotObserved");
    }
    [Fact]
    public async Task SameRunHasOneOwnerAndDisposeReleasesDedicatedConnection()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs,Fast);
        var first=await provider.AcquireAsync(f.Run);
        try
        {
            Assert.Equal(f.Run,first.RunId);await first.CheckAsync();Assert.False(first.LostToken.IsCancellationRequested);
            await Assert.ThrowsAsync<ReviewRunBusyException>(()=>provider.AcquireAsync(f.Run));
        }
        finally {await first.DisposeAsync();}
        Assert.True(first.LostToken.IsCancellationRequested);Assert.Equal(ReviewLeaseLossReason.Disposed,first.LossReason);
        await first.DisposeAsync();
        await WaitUntil(async()=>await Session(f.Control,f.App) is null);
        await using var next=await provider.AcquireAsync(f.Run);await next.CheckAsync();
    }
    [Fact]
    public async Task DifferentRunsCanBeOwnedWithoutSqlTransactions()
    {
        var f=await Setup();var another=await new SqlReviewRunStore(f.Control).SaveAsync(ReviewRunDatabaseTests.Snapshot(0),"test");
        var provider=new SqlReviewRunLeaseProvider(f.Cs,Fast);
        await using var first=await provider.AcquireAsync(f.Run);await using var second=await provider.AcquireAsync(another.RunId);
        await first.CheckAsync();await second.CheckAsync();
        Assert.Equal(0,(int)(await Query(f.Control,"SELECT COUNT(*) FROM sys.dm_tran_session_transactions t JOIN sys.dm_exec_sessions s ON s.session_id=t.session_id WHERE s.program_name=@app",f.App))!);
    }
    [Fact]
    public async Task HeartbeatChecksServerWhileCallerDoesNoWork()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs,Fast).AcquireAsync(f.Run);
        var initial=(DateTime)(await Query(f.Control,"SELECT last_request_end_time FROM sys.dm_exec_sessions WHERE program_name=@app",f.App))!;
        await WaitUntil(async()=>(DateTime)(await Query(f.Control,"SELECT last_request_end_time FROM sys.dm_exec_sessions WHERE program_name=@app",f.App))!>initial);
        Assert.False(lease.LostToken.IsCancellationRequested);
    }
    [Fact]
    public async Task KilledSqlSessionCancelsEligibilityAndOldOwnerCannotRevive()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs,Fast);
        await using var first=await provider.AcquireAsync(f.Run);
        var id=Convert.ToInt32(await Session(f.Control,f.App),System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(id>0);
        await using(var control=new SqlConnection(f.Control))
        {
            await control.OpenAsync();await using var kill=new SqlCommand("KILL "+id.ToString(System.Globalization.CultureInfo.InvariantCulture),control);
            await kill.ExecuteNonQueryAsync();
        }
        await WaitUntil(()=>Task.FromResult(first.LostToken.IsCancellationRequested));
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>first.CheckAsync());
        await using var next=await provider.AcquireAsync(f.Run);await next.CheckAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>first.CheckAsync());
        Assert.False(next.LostToken.IsCancellationRequested);
    }
    [Fact]
    public async Task LostTokenStopsFurtherDispatchChecks()
    {
        var f=await Setup();var lease=await new SqlReviewRunLeaseProvider(f.Cs,Fast).AcquireAsync(f.Run);var dispatched=0;
        async Task Dispatch(){await lease.CheckAsync();lease.LostToken.ThrowIfCancellationRequested();dispatched++;}
        await Dispatch();await lease.DisposeAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(Dispatch);Assert.Equal(1,dispatched);
    }
    [Fact]
    public async Task ExpiredMonotonicEligibilityCannotBeRenewed()
    {
        var f=await Setup();var clock=new ManualClock();var options=new ReviewLeaseOptions(TimeSpan.FromSeconds(10),TimeSpan.FromSeconds(1),TimeSpan.FromSeconds(15));
        var provider=new SqlReviewRunLeaseProvider(f.Cs,options,clock);
        await using var first=await provider.AcquireAsync(f.Run);clock.Advance(TimeSpan.FromSeconds(16));
        Assert.Equal(ReviewLeaseLossReason.Expired,(await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>first.CheckAsync())).Reason);Assert.True(first.LostToken.IsCancellationRequested);
        await using var next=await provider.AcquireAsync(f.Run);await next.CheckAsync();
        await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>first.CheckAsync());
    }
    [Fact]
    public async Task CancelledAcquireDoesNotLeaveSessionOrTakeOwnership()
    {
        var f=await Setup();using var cancel=new CancellationTokenSource();cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>new SqlReviewRunLeaseProvider(f.Cs,Fast).AcquireAsync(f.Run,cancel.Token));
        Assert.Null(await Session(f.Control,f.App));
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs,Fast).AcquireAsync(f.Run);await lease.CheckAsync();
    }
    [Fact]
    public async Task MissingOrUnsupportedRunCannotAcquireSessionLock()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs,Fast);
        await Assert.ThrowsAsync<ArgumentException>(()=>provider.AcquireAsync(Guid.NewGuid()));
        await using(var c=new SqlConnection(f.Control))
        {
            await c.OpenAsync();await using var q=new SqlCommand("UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCHEMA_VERSION=2 WHERE RUN_ID=@id",c);
            q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=f.Run;await q.ExecuteNonQueryAsync();
        }
        await Assert.ThrowsAsync<ArgumentException>(()=>provider.AcquireAsync(f.Run));
        Assert.Null(await Session(f.Control,f.App));
    }

    [Fact]
    public async Task ProbeTimeoutPermanentlyStopsOwnershipAndClosesSession()
    {
        var f=await Setup();var options=new ReviewLeaseOptions(TimeSpan.FromSeconds(10),TimeSpan.FromMilliseconds(250),TimeSpan.FromSeconds(15));
        var provider=new SqlReviewRunLeaseProvider(f.Cs,options);await using var lease=await provider.AcquireAsync(f.Run);
        await using var control=new SqlConnection(f.Control);await control.OpenAsync();
        await using var transaction=(SqlTransaction)await control.BeginTransactionAsync();
        await using(var gate=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN WITH(TABLOCKX,HOLDLOCK)",control,transaction))await gate.ExecuteScalarAsync();
        Assert.Equal(ReviewLeaseLossReason.ProbeFailed,(await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>lease.CheckAsync())).Reason);Assert.True(lease.LostToken.IsCancellationRequested);
        await transaction.RollbackAsync();
        await WaitUntil(async()=>await Session(f.Control,f.App) is null);
        await using var next=await provider.AcquireAsync(f.Run);await next.CheckAsync();
    }
    [Fact]
    public async Task DisposeAndConcurrentChecksDoNotReuseClosedConnection()
    {
        var f=await Setup();var provider=new SqlReviewRunLeaseProvider(f.Cs,Fast);var lease=await provider.AcquireAsync(f.Run);
        async Task Check(){try{await lease.CheckAsync();}catch(ReviewRunLeaseLostException){}}
        var checks=Enumerable.Range(0,16).Select(_=>Check()).ToArray();
        await Task.WhenAll(lease.DisposeAsync().AsTask(),lease.DisposeAsync().AsTask(),Task.WhenAll(checks));
        Assert.True(lease.LostToken.IsCancellationRequested);
        await using var next=await provider.AcquireAsync(f.Run);await next.CheckAsync();
    }
    [Fact]
    public async Task RunVersionChangingWhileLockedInvalidatesOwner()
    {
        var f=await Setup();await using var lease=await new SqlReviewRunLeaseProvider(f.Cs,Fast).AcquireAsync(f.Run);
        await using var control=new SqlConnection(f.Control);await control.OpenAsync();
        await using var change=new SqlCommand("UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCHEMA_VERSION=2 WHERE RUN_ID=@id",control);
        change.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=f.Run;await change.ExecuteNonQueryAsync();
        Assert.Equal(ReviewLeaseLossReason.OwnershipChanged,(await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>lease.CheckAsync())).Reason);Assert.True(lease.LostToken.IsCancellationRequested);
    }
    [Fact]
    public async Task LateSuccessfulProbeCannotReviveExpiredEligibility()
    {
        var f=await Setup();var clock=new ManualClock();var options=new ReviewLeaseOptions(TimeSpan.FromSeconds(10),TimeSpan.FromSeconds(2),TimeSpan.FromSeconds(15));
        await using var lease=await new SqlReviewRunLeaseProvider(f.Cs,options,clock).AcquireAsync(f.Run);
        await using var control=new SqlConnection(f.Control);await control.OpenAsync();
        await using var transaction=(SqlTransaction)await control.BeginTransactionAsync();
        await using(var gate=new SqlCommand("SELECT COUNT(*) FROM dbo.QC_EXPERTISE_AI_RUN WITH(TABLOCKX,HOLDLOCK)",control,transaction))await gate.ExecuteScalarAsync();
        var pending=lease.CheckAsync();
        try
        {
            await WaitUntil(async()=>(int)(await Query(f.Control,"SELECT COUNT(*) FROM sys.dm_exec_requests r JOIN sys.dm_exec_sessions s ON s.session_id=r.session_id WHERE s.program_name=@app AND r.blocking_session_id<>0",f.App))!>0);
            clock.Advance(TimeSpan.FromSeconds(16));
        }
        finally {await transaction.RollbackAsync();}
        Assert.Equal(ReviewLeaseLossReason.Expired,(await Assert.ThrowsAsync<ReviewRunLeaseLostException>(()=>pending)).Reason);Assert.True(lease.LostToken.IsCancellationRequested);
    }
    private sealed class ManualClock : TimeProvider
    {
        private long timestamp;
        public override long TimestampFrequency=>1000;
        public override long GetTimestamp()=>Interlocked.Read(ref timestamp);
        public void Advance(TimeSpan duration)=>Interlocked.Add(ref timestamp,(long)duration.TotalMilliseconds);
    }
}
