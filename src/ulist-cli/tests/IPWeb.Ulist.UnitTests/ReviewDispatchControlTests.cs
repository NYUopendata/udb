using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewDispatchControlTests
{
    [Fact]
    public void StopIsStickyAndNeverInvokesNewSend()
    {
        using var control=new ReviewDispatchControl();control.Stop();control.Stop();var calls=0;
        Assert.True(control.IsStopped);Assert.Throws<ReviewDispatchStoppedException>(control.ThrowIfStopped);
        Assert.False(control.TrySend(()=>{calls++;return Task.FromResult(new ReviewHttpExchange([],new(ReviewHttpOutcome.Received,0,200)));},out var pending));
        Assert.Null(pending);Assert.Equal(0,calls);
    }
    [Fact]
    public async Task StopDoesNotCancelAnAlreadyAdmittedCall()
    {
        using var control=new ReviewDispatchControl();var reply=new TaskCompletionSource<ReviewHttpExchange>(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.True(control.TrySend(()=>reply.Task,out var pending));control.Stop();Assert.False(pending!.IsCompleted);
        var expected=new ReviewHttpExchange([123,125],new(ReviewHttpOutcome.Received,12,200));reply.SetResult(expected);
        Assert.Same(expected,await pending);Assert.True(control.IsStopped);
    }
    [Fact]
    public async Task StopInterruptsRetryWaitWithoutWaitingForDeadline()
    {
        using var control=new ReviewDispatchControl();var wait=control.WaitUntilAsync(DateTimeOffset.UtcNow.AddHours(1));
        Assert.False(wait.IsCompleted);control.Stop();
        await Assert.ThrowsAsync<ReviewDispatchStoppedException>(()=>wait.WaitAsync(TimeSpan.FromSeconds(2)));
    }
    [Fact]
    public async Task UserCancellationRemainsCancellationAndPastDeadlineNeedsNoDelay()
    {
        using var control=new ReviewDispatchControl();await control.WaitUntilAsync(DateTimeOffset.UtcNow.AddSeconds(-1));
        using var ct=new CancellationTokenSource();ct.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>control.WaitUntilAsync(DateTimeOffset.UtcNow.AddHours(1),ct.Token));
        Assert.False(control.IsStopped);
    }
}
