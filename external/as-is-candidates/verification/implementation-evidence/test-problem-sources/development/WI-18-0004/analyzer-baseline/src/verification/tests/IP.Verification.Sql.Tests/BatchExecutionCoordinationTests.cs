using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private sealed class ExecutionAccess(string parent) : IAccessGrantSource
    {
        public bool Active = true; public HashSet<string> Denied = [];
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            var grants = new List<ResourceGrant> { new(BusinessRole.School, VerificationOperation.BatchRespondReportChecks, parent, true) };
            for (var i=1;i<=10;i++) if(!Denied.Contains("c"+i)) grants.Add(new(BusinessRole.School,VerificationOperation.RespondReportCheck,parent+"/reportChecks/c"+i,true));
            return Task.FromResult<AccessSnapshot?>(new(actor,Active,["s1"],grants));
        }
    }
    private static BatchExecutionService ExecutionService(BatchFixture f,ExecutionAccess access,IBatchItemRunner? runner=null)
        =>new(new(access),f.Repo,runner??Executor(f),TimeProvider.System);
    private sealed class CallbackRunner(IBatchItemRunner inner,Func<int,Task> after) : IBatchItemRunner
    {
        public async Task<BatchItemExecutionResult> RunAsync(VerificationActor actor,BatchItemExecutionRequest request,CancellationToken cancellationToken=default)
        {var result=await inner.RunAsync(actor,request,cancellationToken);await after(request.Index);return result;}
    }

    [Fact]
    public async Task BatchCoordination_fourth_storage_fault_preserves_nine_successes_and_new_request_repairs_only_failure()
    {
        await using var f=await BatchFixture.Create();
        for(var i=3;i<=10;i++)await f.F.Execute($"INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r{i}','r{i}','first'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1','c{i}','r{i}',N'資料:1'); INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,'c{i}');");
        await f.F.Execute("UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=10 WHERE PeriodId=@p");
        var writes=new List<PreUploadCheckWrite>();for(var i=1;i<=10;i++)writes.Add(await f.F.Write(check:"c"+i));
        var request=new BatchRespondRequest(f.Parent,Guid.NewGuid(),writes);var saved=await f.Admit(request);var access=new ExecutionAccess(f.Parent);
        await f.F.Execute("CREATE TRIGGER verification.wi09_fourth_fault ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE ResourceName LIKE '%/reportChecks/c4') THROW 50000,'Synthetic storage rejection',1; END");
        BatchExecutionResult result;
        try{result=await ExecutionService(f,access).ExecuteAsync(f.F.Actor,saved.Journal.Name);}
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_fourth_fault");}
        Assert.Equal(BatchExecutionOutcome.Finished,result.Outcome);var view=result.Operation!;
        Assert.True(view.Done);Assert.Equal(9,view.SucceededCount);Assert.Equal(1,view.FailedCount);Assert.Equal(0,view.PendingCount);
        Assert.Equal(BatchItemFailure.StorageRolledBack,view.Items[3].Failure);Assert.Equal(Enumerable.Range(0,10).Where(i=>i!=3),view.SuccessfulResults.Select(x=>x.Index));
        Assert.Equal(9,await f.F.Count("CheckResponseHistory"));Assert.Equal(9,await f.F.Audits());Assert.Equal(9,await f.F.Receipts());
        Assert.Equal(10L,await f.F.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal("PENDING",(await f.F.Read("c4"))!.Check.State);
        var before=await f.F.Facts();var journal=await f.Facts();
        Assert.Equal(BatchAdmissionStatus.Replayed,(await f.Repo.AdmitAsync(f.F.Actor,request)).Status);
        Assert.Equal(BatchExecutionOutcome.Finished,(await ExecutionService(f,access).ExecuteAsync(f.F.Actor,saved.Journal.Name)).Outcome);
        Assert.Equal(before,await f.F.Facts());Assert.Equal(journal,await f.Facts());
        var repair=await f.Admit(new(f.Parent,Guid.NewGuid(),[await f.F.Write(check:"c4")]));
        Assert.Equal(1,(await ExecutionService(f,access).ExecuteAsync(f.F.Actor,repair.Journal.Name)).Operation!.SucceededCount);
        Assert.Equal(10,await f.F.Count("CheckResponseHistory"));Assert.Equal(10,await f.F.Audits());
        Assert.Equal(BatchItemFailure.StorageRolledBack,(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items[3].Failure);
    }

    [Theory]
    [InlineData("AuditEvent")] [InlineData("IdempotencyRecord")] [InlineData("BatchRespondItem")] [InlineData("BatchRespondOperation")]
    public async Task BatchCoordination_recognized_storage_fault_is_recorded_only_after_fenced_no_commit_proof(string table)
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var before=await f.F.Facts();
        var operation=table is "BatchRespondItem" or "BatchRespondOperation"?"UPDATE":"INSERT";
        var condition=table=="BatchRespondItem"?"IF EXISTS(SELECT 1 FROM inserted WHERE State='SUCCEEDED') ":table=="BatchRespondOperation"?"IF EXISTS(SELECT 1 FROM verification.BatchRespondItem WHERE State='SUCCEEDED') ":"";
        await f.F.Execute($"CREATE TRIGGER verification.wi09_reconcile_fault ON verification.[{table}] AFTER {operation} AS BEGIN {condition}THROW 50000,'Synthetic storage rejection',1; END");
        try
        {
            var result=await Executor(f).RunAsync(f.F.Actor,Attempt(saved));Assert.Equal(BatchItemExecutionStatus.Applied,result.Status);
            Assert.Equal(BatchItemFailure.StorageRolledBack,result.Operation!.Journal.Items[0].Failure);Assert.Equal(2,result.Operation.Journal.Revision);
        }
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_reconcile_fault");}
        Assert.Equal(before,await f.F.Facts());Assert.Equal(BatchItemState.Pending,(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items[1].State);
    }

    [Fact]
    public async Task BatchCoordination_real_command_timeout_releases_single_pool_connection_then_records_confirmed_failure()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var before=await f.F.Facts();
        var settings=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!){CommandTimeout=1,MaxPoolSize=1,ApplicationName="batch-reconcile-timeout"};
        var executor=new SqlBatchItemExecutor(new(settings.ConnectionString,Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!),TimeSpan.FromMinutes(5));
        await f.F.Execute("CREATE TRIGGER verification.wi09_reconcile_delay ON verification.AuditEvent AFTER INSERT AS BEGIN WAITFOR DELAY '00:00:03'; END");
        try
        {
            var result=await executor.RunAsync(f.F.Actor,Attempt(saved));Assert.Equal(BatchItemExecutionStatus.Applied,result.Status);
            Assert.Equal(BatchItemFailure.StorageRolledBack,result.Operation!.Journal.Items[0].Failure);
        }
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_reconcile_delay");}
        Assert.Equal(before,await f.F.Facts());
    }

    [Fact]
    public async Task BatchCoordination_failure_to_persist_reconciliation_never_recurses_or_claims_terminal_failure()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var before=await f.F.Facts();var journal=await f.Facts();
        await f.F.Execute("CREATE TRIGGER verification.wi09_reconcile_fault ON verification.AuditEvent AFTER INSERT AS BEGIN THROW 50000,'Synthetic storage rejection',1; END");
        await f.F.Execute("CREATE TRIGGER verification.wi09_reconcile_result_fault ON verification.BatchRespondItem AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE FailureCode='STORAGE_ROLLED_BACK') THROW 50000,'Synthetic result unavailable',1; END");
        try{Assert.Equal(50000,(await Assert.ThrowsAsync<SqlException>(()=>Executor(f).RunAsync(f.F.Actor,Attempt(saved)))).Number);}
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_reconcile_fault; DROP TRIGGER verification.wi09_reconcile_result_fault");}
        Assert.Equal(before,await f.F.Facts());Assert.Equal(journal,await f.Facts());
    }

    [Fact]
    public async Task BatchCoordination_unknown_sql_fault_is_not_reclassified_as_confirmed_storage_failure()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var before=await f.F.Facts();var journal=await f.Facts();
        await f.F.Execute("CREATE TRIGGER verification.wi09_reconcile_fault ON verification.AuditEvent AFTER INSERT AS BEGIN THROW 51058,'Unexpected integrity fault',1; END");
        try{Assert.Equal(51058,(await Assert.ThrowsAsync<SqlException>(()=>Executor(f).RunAsync(f.F.Actor,Attempt(saved)))).Number);}
        finally{await f.F.Execute("DROP TRIGGER verification.wi09_reconcile_fault");}
        Assert.Equal(before,await f.F.Facts());Assert.Equal(journal,await f.Facts());
    }

    [Fact]
    public async Task BatchCoordination_cancellation_after_domain_write_does_not_manufacture_storage_failure()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var before=await f.F.Facts();var journal=await f.Facts();
        await f.F.Execute("CREATE TRIGGER verification.wi09_reconcile_delay ON verification.AuditEvent AFTER INSERT AS BEGIN WAITFOR DELAY '00:00:05'; END");
        using var stop=new CancellationTokenSource();var pending=Executor(f).RunAsync(f.F.Actor,Attempt(saved),stop.Token);
        try
        {
            var deadline=DateTime.UtcNow.AddSeconds(3);var observed=false;
            while(DateTime.UtcNow<deadline&&!pending.IsCompleted)
            {
                if((int)(await f.F.Scalar("SELECT COUNT(*) FROM verification.CheckResponseHistory WITH(READUNCOMMITTED) WHERE PeriodId=@p"))!>0){observed=true;break;}
                await Task.Delay(20);
            }
            Assert.True(observed);stop.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);
        }
        finally{stop.Cancel();try{await pending;}catch(OperationCanceledException){}await f.F.Execute("DROP TRIGGER verification.wi09_reconcile_delay");}
        Assert.Equal(before,await f.F.Facts());Assert.Equal(journal,await f.Facts());
    }

    [Fact]
    public async Task BatchCoordination_preexisting_unknown_running_item_is_never_reset_by_runner()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());
        await f.F.Execute("UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=NEWID() WHERE PeriodId=@p AND ItemIndex=0");
        var before=await f.F.Facts();var journal=await f.Facts();
        Assert.Equal(BatchItemExecutionStatus.OutcomeUnknown,(await Executor(f).RunAsync(f.F.Actor,Attempt(saved))).Status);
        Assert.Equal(before,await f.F.Facts());Assert.Equal(journal,await f.Facts());
    }

    [Fact]
    public async Task BatchCoordination_lost_response_after_actual_commit_then_withdraw_and_new_service_never_redoes_success()
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var access=new ExecutionAccess(f.Parent);
        var lost=new CallbackRunner(Executor(f),_=>throw new VerificationPersistenceUnavailableException());
        Assert.Equal(BatchExecutionOutcome.OutcomeUnknown,(await ExecutionService(f,access,lost).ExecuteAsync(f.F.Actor,saved.Journal.Name)).Outcome);
        Assert.Equal(1,await f.F.Count("CheckResponseHistory"));await f.F.Repo.ExecuteAsync(f.F.Actor,await f.F.Write(PreUploadCheckOperation.Withdraw));
        var withdrawn=(await f.F.Read())!.Check;var result=await ExecutionService(f,access).ExecuteAsync(f.F.Actor,saved.Journal.Name);
        Assert.Equal(BatchExecutionOutcome.Finished,result.Outcome);Assert.Equal(2,result.Operation!.SucceededCount);
        var current=(await f.F.Read())!.Check;Assert.Equal("PENDING",current.State);Assert.Equal(withdrawn.ETag,current.ETag);
        Assert.Equal(2,await f.F.Count("CheckResponseHistory"));Assert.Equal(3,await f.F.Audits());
    }

    [Theory]
    [InlineData("item-grant")] [InlineData("parent-grant")] [InlineData("deadline")]
    public async Task BatchCoordination_current_permission_and_period_changes_after_first_commit_control_remaining_item(string change)
    {
        await using var f=await BatchFixture.Create();var saved=await f.Admit(await f.Request());var access=new ExecutionAccess(f.Parent);
        var runner=new CallbackRunner(Executor(f),async i=>
        {
            if(i!=0)return;
            if(change=="item-grant")access.Denied.Add("c2");
            else if(change=="parent-grant")access.Active=false;
            else await f.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        });
        var result=await ExecutionService(f,access,runner).ExecuteAsync(f.F.Actor,saved.Journal.Name);
        Assert.Equal(change=="parent-grant"?BatchExecutionOutcome.Denied:BatchExecutionOutcome.Finished,result.Outcome);
        var actual=(await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;
        Assert.Equal(BatchItemState.Succeeded,actual.Journal.Items[0].State);
        if(change=="parent-grant")Assert.Equal(BatchItemState.Pending,actual.Journal.Items[1].State);
        else Assert.Equal(change=="item-grant"?BatchItemFailure.Denied:BatchItemFailure.PeriodClosed,actual.Journal.Items[1].Failure);
        Assert.Equal(1,await f.F.Count("CheckResponseHistory"));Assert.Equal(1,await f.F.Audits());
    }
}
