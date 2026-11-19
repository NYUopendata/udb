using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;

namespace IP.Verification.Api.Tests;

public sealed class BatchExecutionServiceTests
{
    private const string Parent = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = Parent + "/operations/op1";
    private static readonly VerificationActor Actor = new("issuer-secret", Guid.NewGuid(), "user-secret");
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 0, 0, 0, TimeSpan.Zero);
    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private static BatchOperationSnapshot Snapshot(int count = 2)
    {
        var request = new BatchRespondRequest(Parent, Guid.NewGuid(), Enumerable.Range(1,count).Select(i => new PreUploadCheckWrite(
            new(PreUploadCheckOperation.Respond, Parent + "/reportChecks/c" + i, "\"AAAAAAAAAAE=\"", "data1", "comment-secret"), Guid.NewGuid())).ToArray());
        return new(new(1,Name,1,Actor,request,request.Requests.Select((w,i)=>new BatchItemJournal(i,w.Command.Name,BatchItemState.Pending)).ToArray()),
            BatchOperationState.Running,Now.AddMinutes(-1),null,Now.AddDays(1),null,null);
    }
    private static FakeAccessSource Source(BusinessRole role = BusinessRole.School) => new() { Grants = [
        new(role,VerificationOperation.BatchRespondReportChecks,Parent,true),
        new(role,VerificationOperation.RespondReportCheck,Parent+"/reportChecks/c1",true),
        new(role,VerificationOperation.RespondReportCheck,Parent+"/reportChecks/c2",true)] };
    private sealed class Journal : IBatchRespondRepository
    {
        public BatchOperationSnapshot Saved = Snapshot(); public int Reads; public Action? AfterRead;
        public BatchJournalReadStatus Status = BatchJournalReadStatus.Found; public Exception? Fault;
        public Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default)
        { Reads++; if(Fault is not null)throw Fault; AfterRead?.Invoke();return Task.FromResult(new BatchJournalReadResult(Status,Status==BatchJournalReadStatus.Found?Saved:null)); }
    }
    private sealed class Runner(Journal journal) : IBatchItemRunner
    {
        public List<BatchItemExecutionRequest> Requests = []; public Action<int>? After; public Exception? Fault;
        public BatchItemExecutionStatus Status = BatchItemExecutionStatus.Applied; public Func<BatchOperationSnapshot,BatchOperationSnapshot>? Mutation;
        public Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request, CancellationToken cancellationToken = default)
        {
            Requests.Add(request);if(Fault is not null)throw Fault;
            if(Status!=BatchItemExecutionStatus.Applied)return Task.FromResult(new BatchItemExecutionResult(Status));
            var s=journal.Saved;var items=s.Journal.Items.ToArray();var command=s.Journal.Request.Requests[request.Index].Command;
            items[request.Index]=request.Rejection is { } failure?new(request.Index,command.Name,BatchItemState.Failed,Failure:failure)
                :new(request.Index,command.Name,BatchItemState.Succeeded,Success:new(1,PreUploadCheckOperation.Respond,
                    new(command.Name,"verificationPeriods/p115/reportConfigs/r1",command.DataRevision!,1,CheckProgressState.Completed,command.Name+"/responses/1","\"AAAAAAAAAAI=\""),2,actor,Now));
            var done=items.All(x=>x.State is BatchItemState.Succeeded or BatchItemState.Failed);
            journal.Saved=s with{Journal=s.Journal with{Revision=s.Journal.Revision+1,Items=items},State=done?BatchOperationState.Completed:BatchOperationState.Running,CompleteTime=done?Now:null};
            After?.Invoke(request.Index);return Task.FromResult(new BatchItemExecutionResult(Status,Mutation?.Invoke(journal.Saved)??journal.Saved));
        }
    }
    private static BatchExecutionService Service(FakeAccessSource access,Journal journal,Runner runner)=>new(new(access),journal,runner,new Clock());

    [Fact]
    public async Task Executes_original_order_with_fresh_revisions_and_safe_finished_projection()
    {
        var j=new Journal();var runner=new Runner(j);var access=Source();
        var result=await Service(access,j,runner).ExecuteAsync(Actor,Name);
        Assert.Equal(BatchExecutionOutcome.Finished,result.Outcome);Assert.Equal(new[]{0,1},runner.Requests.Select(x=>x.Index));
        Assert.Equal(new long[]{1,2},runner.Requests.Select(x=>x.ExpectedRevision));Assert.All(runner.Requests,x=>Assert.Null(x.Rejection));
        Assert.Equal(2,result.Operation!.SucceededCount);Assert.True(result.Operation.Done);Assert.DoesNotContain("secret",JsonSerializer.Serialize(result));
        Assert.True(access.Calls>=6);
    }
    [Theory]
    [InlineData(BusinessRole.DataProvider)] [InlineData(BusinessRole.Workgroup)] [InlineData(BusinessRole.SystemAdministrator)]
    public async Task Non_school_cannot_execute_even_with_grants(BusinessRole role)
    {
        var j=new Journal();var r=new Runner(j);Assert.Equal(BatchExecutionOutcome.Denied,(await Service(Source(role),j,r).ExecuteAsync(Actor,Name)).Outcome);
        Assert.Equal(0,j.Reads);Assert.Empty(r.Requests);
    }
    [Theory]
    [InlineData("missing-parent")] [InlineData("different-school")] [InlineData("ambiguous-school")] [InlineData("inactive")]
    public async Task Exact_current_parent_grant_and_school_are_required_before_read(string variant)
    {
        var access=Source();if(variant=="missing-parent")access.Grants=access.Grants.Skip(1).ToArray();
        if(variant=="different-school")access.Schools=["s02"];if(variant=="ambiguous-school")access.Schools=["s01","s02"];if(variant=="inactive")access.Active=false;
        var j=new Journal();var r=new Runner(j);Assert.Equal(BatchExecutionOutcome.Denied,(await Service(access,j,r).ExecuteAsync(Actor,Name)).Outcome);Assert.Equal(0,j.Reads);Assert.Empty(r.Requests);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Read_rechecks_current_parent_even_for_absence(bool absent)
    {
        var access=Source();var j=new Journal{Status=absent?BatchJournalReadStatus.NotFound:BatchJournalReadStatus.Found,AfterRead=()=>access.Grants=[]};var r=new Runner(j);
        Assert.Equal(BatchExecutionOutcome.Denied,(await Service(access,j,r).ExecuteAsync(Actor,Name)).Outcome);Assert.Empty(r.Requests);Assert.Equal(2,access.Calls);
    }
    [Fact]
    public async Task Current_item_grant_revocation_records_only_that_item_denied()
    {
        var access=Source();var j=new Journal();var r=new Runner(j){After=i=>{if(i==0)access.Grants=access.Grants.Where(g=>!g.ResourceName.EndsWith("c2",StringComparison.Ordinal)).ToArray();}};
        var result=await Service(access,j,r).ExecuteAsync(Actor,Name);
        Assert.Equal(BatchExecutionOutcome.Finished,result.Outcome);Assert.Equal(1,result.Operation!.SucceededCount);Assert.Equal(1,result.Operation.FailedCount);
        Assert.Equal(BatchItemFailure.Denied,r.Requests[1].Rejection);Assert.Equal(BatchItemFailure.Denied,result.Operation.Items[1].Failure);
    }
    [Fact]
    public async Task Parent_revocation_after_commit_stops_later_writes_without_erasing_success()
    {
        var access=Source();var j=new Journal();var r=new Runner(j){After=_=>access.Grants=[]};
        Assert.Equal(BatchExecutionOutcome.Denied,(await Service(access,j,r).ExecuteAsync(Actor,Name)).Outcome);
        Assert.Single(r.Requests);Assert.Equal(BatchItemState.Succeeded,j.Saved.Journal.Items[0].State);Assert.Equal(BatchItemState.Pending,j.Saved.Journal.Items[1].State);
    }
    [Fact]
    public async Task Known_final_commit_is_not_relabelled_by_late_cancel_or_revoke()
    {
        using var stop=new CancellationTokenSource();var access=Source();var j=new Journal{Saved=Snapshot(1)};var r=new Runner(j){After=_=>{access.Grants=[];stop.Cancel();}};
        var result=await Service(access,j,r).ExecuteAsync(Actor,Name,stop.Token);Assert.Equal(BatchExecutionOutcome.Finished,result.Outcome);Assert.Equal(1,result.Operation!.SucceededCount);
    }
    [Fact]
    public async Task Different_subject_is_denied_then_same_subject_remapping_keeps_original_author()
    {
        var j=new Journal();var r=new Runner(j);var service=Service(Source(),j,r);
        var denied=await service.ExecuteAsync(Actor with{Subject=Guid.NewGuid()},Name);
        var requestsAfterDenial=r.Requests.Count;
        var allowed=await service.ExecuteAsync(Actor with{LegacyUserKey="new-mapping"},Name);
        Assert.Equal(BatchExecutionOutcome.Denied,denied.Outcome);Assert.Equal(0,requestsAfterDenial);
        Assert.Equal(BatchExecutionOutcome.Finished,allowed.Outcome);
        Assert.Equal(Actor,j.Saved.Journal.Actor);Assert.All(j.Saved.Journal.Items,x=>Assert.Equal("new-mapping",x.Success!.Actor.LegacyUserKey));
    }
    [Fact]
    public async Task Already_finished_operation_is_read_without_running_any_item()
    {
        var j=new Journal();var r=new Runner(j);var service=Service(Source(),j,r);var first=await service.ExecuteAsync(Actor,Name);r.Requests.Clear();
        var second=await service.ExecuteAsync(Actor,Name);Assert.Equal(BatchExecutionOutcome.Finished,second.Outcome);Assert.Empty(r.Requests);
        Assert.Equal(first.Operation!.Items,second.Operation!.Items);
    }
    [Fact]
    public async Task Unknown_running_item_is_not_retried_but_other_pending_item_can_finish()
    {
        var j=new Journal();j.Saved=j.Saved with{Journal=j.Saved.Journal with{Items=[j.Saved.Journal.Items[0] with{State=BatchItemState.Running,AttemptId=Guid.NewGuid()},j.Saved.Journal.Items[1]]}};
        var r=new Runner(j);var result=await Service(Source(),j,r).ExecuteAsync(Actor,Name);
        Assert.Equal(BatchExecutionOutcome.Pending,result.Outcome);Assert.Equal(1,Assert.Single(r.Requests).Index);
        Assert.Equal(1,result.Operation!.SucceededCount);Assert.Equal(1,result.Operation.PendingCount);Assert.False(result.Operation.Done);
    }
    [Theory]
    [InlineData(BatchItemExecutionStatus.VersionConflict,BatchExecutionOutcome.VersionConflict)]
    [InlineData(BatchItemExecutionStatus.OutcomeUnknown,BatchExecutionOutcome.OutcomeUnknown)]
    [InlineData(BatchItemExecutionStatus.JournalCorrupt,BatchExecutionOutcome.DataUnavailable)]
    [InlineData(BatchItemExecutionStatus.OperationStopped,BatchExecutionOutcome.OperationStopped)]
    public async Task Noncommitted_execution_outcomes_stop_without_retry_or_next_item(BatchItemExecutionStatus status,BatchExecutionOutcome expected)
    {
        var j=new Journal();var r=new Runner(j){Status=status};var result=await Service(Source(),j,r).ExecuteAsync(Actor,Name);
        Assert.Equal(expected,result.Outcome);Assert.Null(result.Operation);Assert.Single(r.Requests);
    }
    [Theory]
    [InlineData("name")] [InlineData("revision")] [InlineData("request")] [InlineData("pending")]
    public async Task Invalid_claimed_commit_throws_and_never_runs_next_item(string fault)
    {
        var j=new Journal();var r=new Runner(j){Mutation=s=>fault switch{
            "name"=>s with{Journal=s.Journal with{Name=Name.Replace("op1","op2")}},
            "revision"=>s with{Journal=s.Journal with{Revision=99}},
            "request"=>s with{Journal=s.Journal with{Request=s.Journal.Request with{RequestId=Guid.NewGuid()}}},
            _=>s with{Journal=s.Journal with{Items=[new(0,Parent+"/reportChecks/c1",BatchItemState.Pending),s.Journal.Items[1]]}}
        }};
        await Assert.ThrowsAsync<InvalidOperationException>(()=>Service(Source(),j,r).ExecuteAsync(Actor,Name));Assert.Single(r.Requests);
    }
    [Fact]
    public async Task Corrupt_input_journal_stops_before_any_execution()
    {
        var j=new Journal();j.Saved=j.Saved with{Journal=j.Saved.Journal with{Items=[]}};var r=new Runner(j);
        Assert.Equal(BatchExecutionOutcome.DataUnavailable,(await Service(Source(),j,r).ExecuteAsync(Actor,Name)).Outcome);Assert.Empty(r.Requests);
    }
    [Fact]
    public async Task Cancellation_after_journal_read_and_repeated_cancelled_call_never_execute()
    {
        using var stop=new CancellationTokenSource();var access=Source();var j=new Journal{AfterRead=stop.Cancel};var r=new Runner(j);var service=Service(access,j,r);
        var first=await Record.ExceptionAsync(()=>service.ExecuteAsync(Actor,Name,stop.Token));
        var callsAfterFirst=access.Calls;
        var second=await Record.ExceptionAsync(()=>service.ExecuteAsync(Actor,Name,stop.Token));
        Assert.IsAssignableFrom<OperationCanceledException>(first);
        Assert.IsAssignableFrom<OperationCanceledException>(second);
        Assert.Empty(r.Requests);Assert.Equal(callsAfterFirst,access.Calls);
    }
    [Fact]
    public async Task Already_cancelled_batch_stops_before_authorization_or_journal_read()
    {
        using var stop=new CancellationTokenSource();stop.Cancel();var access=Source();var j=new Journal();var r=new Runner(j);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>Service(access,j,r).ExecuteAsync(Actor,Name,stop.Token));
        Assert.Equal(0,access.Calls);Assert.Equal(0,j.Reads);Assert.Empty(r.Requests);
    }
    [Fact]
    public async Task Journal_outage_stops_before_any_item_attempt()
    {
        var j=new Journal{Fault=new VerificationPersistenceUnavailableException()};var r=new Runner(j);
        var result=await Service(Source(),j,r).ExecuteAsync(Actor,Name);
        Assert.Equal(BatchExecutionOutcome.PersistenceUnavailable,result.Outcome);Assert.Empty(r.Requests);
    }
    [Fact]
    public async Task Runner_outage_is_unknown_and_does_not_retry_the_item()
    {
        var j=new Journal();var r=new Runner(j){Fault=new VerificationPersistenceUnavailableException()};
        var result=await Service(Source(),j,r).ExecuteAsync(Actor,Name);
        Assert.Equal(BatchExecutionOutcome.OutcomeUnknown,result.Outcome);Assert.Single(r.Requests);
        Assert.Equal(BatchItemState.Pending,j.Saved.Journal.Items[0].State);
    }
    [Fact]
    public async Task Unexpected_runner_fault_propagates_without_retry()
    {
        var j=new Journal();var r=new Runner(j){Fault=new InvalidOperationException("unexpected")};
        await Assert.ThrowsAsync<InvalidOperationException>(()=>Service(Source(),j,r).ExecuteAsync(Actor,Name));
        Assert.Single(r.Requests);
    }
}
