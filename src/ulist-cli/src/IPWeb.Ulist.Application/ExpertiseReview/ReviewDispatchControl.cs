namespace IPWeb.Ulist.Application.ExpertiseReview;

public sealed class ReviewDispatchStoppedException() : Exception("ExpertiseReview.DispatchStopped");
public sealed class ReviewDispatchControl : IDisposable
{
    private readonly object sync=new();
    private readonly CancellationTokenSource stopped=new();
    private bool closed;
    public bool IsStopped {get{lock(sync)return closed;}}
    public void Stop()
    {
        lock(sync){if(closed)return;closed=true;}
        stopped.Cancel();
    }
    public void ThrowIfStopped(){if(IsStopped)throw new ReviewDispatchStoppedException();}
    public bool TrySend(Func<Task<ReviewHttpExchange>> send,out Task<ReviewHttpExchange>? pending)
    {
        lock(sync)
        {
            if(closed){pending=null;return false;}
            pending=send();return true;
        }
    }
    public async Task WaitUntilAsync(DateTimeOffset deadline,CancellationToken ct=default)
    {
        ct.ThrowIfCancellationRequested();ThrowIfStopped();
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(ct,stopped.Token);
        try
        {
            while(deadline>DateTimeOffset.UtcNow)
            {
                var remaining=deadline-DateTimeOffset.UtcNow;if(remaining<=TimeSpan.Zero)break;
                await Task.Delay(remaining>TimeSpan.FromDays(1)?TimeSpan.FromDays(1):remaining,linked.Token);
            }
            ct.ThrowIfCancellationRequested();ThrowIfStopped();
        }
        catch(OperationCanceledException) when(!ct.IsCancellationRequested&&IsStopped)
        {throw new ReviewDispatchStoppedException();}
    }
    public void Dispose()=>stopped.Dispose();
}
