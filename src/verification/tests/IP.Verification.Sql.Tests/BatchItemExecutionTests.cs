using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private static SqlBatchItemExecutor Executor(BatchFixture f) => new(f.F.Db, TimeSpan.FromMinutes(5));
    private static BatchItemExecutionRequest Attempt(BatchOperationSnapshot s, int index = 0, BatchItemFailure? rejection = null)
        => new(s.Journal.Name, index, s.Journal.Revision, rejection);

    [Fact]
    public async Task BatchItem_two_real_commits_finish_operation_and_preserve_original_receipts_after_withdrawal()
    {
        await using var f = await BatchFixture.Create(); var request = await f.Request(); var saved = await f.Admit(request); var executor = Executor(f);
        var first = await executor.ExecuteAsync(f.F.Actor, Attempt(saved)); Assert.Equal(BatchItemExecutionStatus.Applied, first.Status);
        Assert.Equal(BatchOperationState.Running, first.Operation!.State); Assert.Equal(2, first.Operation.Journal.Revision);
        var receipt = first.Operation.Journal.Items[0].Success!; Assert.Equal(f.F.Actor, receipt.Actor);
        Assert.Equal(1, await f.F.Count("CheckResponseHistory")); Assert.Equal(1, await f.F.Audits()); Assert.Equal(1, await f.F.Receipts());
        var second = await executor.ExecuteAsync(f.F.Actor, Attempt(first.Operation, 1)); Assert.Equal(BatchItemExecutionStatus.Applied, second.Status);
        Assert.Equal(BatchOperationState.Completed, second.Operation!.State); Assert.NotNull(second.Operation.CompleteTime);
        Assert.Equal(3, second.Operation.Journal.Revision); Assert.All(second.Operation.Journal.Items, x => Assert.Equal(BatchItemState.Succeeded, x.State));
        Assert.Equal(2, await f.F.Count("CheckResponseHistory")); Assert.Equal(2, await f.F.Audits());
        await f.F.Repo.ExecuteAsync(f.F.Actor, await f.F.Write(PreUploadCheckOperation.Withdraw));
        await f.F.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'; UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p");
        var before = await f.F.Facts(); var journal = await f.Facts();
        var replay = await executor.ExecuteAsync(f.F.Actor, Attempt(saved));
        Assert.Equal(BatchItemExecutionStatus.AlreadyTerminal, replay.Status); Assert.Equal(receipt, replay.Operation!.Journal.Items[0].Success);
        Assert.Equal(BatchAdmissionStatus.Replayed, (await f.Repo.AdmitAsync(f.F.Actor, request)).Status);
        Assert.Equal("PENDING", (await f.F.Read())!.Check.State); Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
    }

    [Fact]
    public async Task BatchItem_nine_success_one_version_conflict_keeps_original_index_and_new_request_repairs_only_failure()
    {
        await using var f = await BatchFixture.Create();
        for (var i = 3; i <= 10; i++) await f.F.Execute($"INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r{i}','r{i}','first'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1','c{i}','r{i}',N'資料:1'); INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,'c{i}');");
        await f.F.Execute("UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=10 WHERE PeriodId=@p");
        var writes = new List<PreUploadCheckWrite>(); for (var i = 1; i <= 10; i++) writes.Add(await f.F.Write(check: "c" + i));
        var request = new BatchRespondRequest(f.Parent, Guid.NewGuid(), writes); var saved = await f.Admit(request);
        await f.F.Execute("UPDATE verification.ReportCheck SET DataRevision=DataRevision WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c4'");
        var executor = Executor(f);
        for (var i = 0; i < 10; i++) { var result = await executor.ExecuteAsync(f.F.Actor, Attempt(saved, i)); Assert.Equal(BatchItemExecutionStatus.Applied, result.Status); saved = result.Operation!; }
        Assert.Equal(BatchOperationState.Completed, saved.State); Assert.Equal(9, saved.Journal.Items.Count(x => x.State == BatchItemState.Succeeded));
        Assert.Equal(BatchItemFailure.VersionConflict, saved.Journal.Items[3].Failure); Assert.Equal(9, await f.F.Count("CheckResponseHistory"));
        Assert.Equal(9, await f.F.Audits()); Assert.Equal(9, await f.F.Receipts());
        var before = await f.F.Facts(); var again = await f.Repo.AdmitAsync(f.F.Actor, request); Assert.Equal(BatchAdmissionStatus.Replayed, again.Status);
        Assert.Equal(BatchItemExecutionStatus.AlreadyTerminal, (await executor.ExecuteAsync(f.F.Actor, Attempt(saved, 3))).Status); Assert.Equal(before, await f.F.Facts());
        var repair = await f.Admit(new(f.Parent, Guid.NewGuid(), [await f.F.Write(check: "c4")]));
        Assert.Equal(BatchOperationState.Completed, (await executor.ExecuteAsync(f.F.Actor, Attempt(repair))).Operation!.State);
        Assert.Equal(10, await f.F.Count("CheckResponseHistory")); Assert.Equal(10, await f.F.Audits());
        Assert.Equal(BatchItemFailure.VersionConflict, (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items[3].Failure);
    }

    [Theory]
    [InlineData("etag")] [InlineData("data")] [InlineData("comment")] [InlineData("item-id")]
    public async Task BatchItem_individual_invalid_input_is_durable_failure_without_domain_effects(string variant)
    {
        await using var f = await BatchFixture.Create(); var request = await f.Request(); var w = request.Requests[0];
        w = variant switch { "etag" => w with { Command = w.Command with { ETag = "bad" } }, "data" => w with { Command = w.Command with { DataRevision = " " } },
            "comment" => w with { Command = w.Command with { Comment = new string('字',201) } }, _ => w with { RequestId = Guid.Empty } };
        var saved = await f.Admit(request with { Requests = [w] }); var before = await f.F.Facts();
        var result = await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved)); Assert.Equal(BatchItemExecutionStatus.Applied, result.Status);
        Assert.Equal(BatchOperationState.Completed, result.Operation!.State); Assert.Equal(BatchItemFailure.InvalidRequest, result.Operation.Journal.Items[0].Failure);
        Assert.Equal(before, await f.F.Facts());
    }

    [Theory]
    [InlineData("ended", BatchItemFailure.PeriodClosed)] [InlineData("not-open", BatchItemFailure.PeriodNotOpen)]
    [InlineData("closed", BatchItemFailure.ReportClosed)] [InlineData("submitted", BatchItemFailure.PostUploadPolicyRequired)]
    [InlineData("unknown", BatchItemFailure.DataUnavailable)] [InlineData("data", BatchItemFailure.DataRevisionConflict)]
    [InlineData("missing", BatchItemFailure.NotFound)]
    public async Task BatchItem_rechecks_current_business_preconditions_without_mutating_domain(string variant, BatchItemFailure expected)
    {
        await using var f = await BatchFixture.Create(); var request = await f.Request();
        if (variant == "data") request = request with { Requests = [request.Requests[0] with { Command = request.Requests[0].Command with { DataRevision = "wrong" } }] };
        if (variant == "missing") request = request with { Requests = [request.Requests[0] with { Command = request.Requests[0].Command with { Name = f.Parent + "/reportChecks/missing" } }] };
        var saved = await f.Admit(request);
        if (variant is "ended" or "not-open") await f.F.Execute(variant == "ended" ? "UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p" : "UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p");
        if (variant == "closed") await f.F.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p");
        if (variant == "submitted") await f.F.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p");
        if (variant == "unknown") await f.F.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=NULL WHERE PeriodId=@p");
        var before = await f.F.Facts(); var result = await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved));
        Assert.Equal(BatchItemExecutionStatus.Applied, result.Status); Assert.Equal(expected, result.Operation!.Journal.Items[0].Failure); Assert.Equal(before, await f.F.Facts());
    }

    [Theory]
    [InlineData(BatchItemFailure.Denied)] [InlineData(BatchItemFailure.AccessUnavailable)]
    public async Task BatchItem_trusted_current_access_rejection_is_persisted_without_command(BatchItemFailure rejection)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var before = await f.F.Facts();
        var result = await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved, rejection: rejection));
        Assert.Equal(BatchItemExecutionStatus.Applied, result.Status); Assert.Equal(rejection, result.Operation!.Journal.Items[0].Failure); Assert.Equal(before, await f.F.Facts());
    }

    [Theory]
    [InlineData("identity", BatchItemExecutionStatus.IdentityMismatch)] [InlineData("version", BatchItemExecutionStatus.VersionConflict)]
    [InlineData("running", BatchItemExecutionStatus.OutcomeUnknown)] [InlineData("stopped", BatchItemExecutionStatus.OperationStopped)]
    [InlineData("corrupt", BatchItemExecutionStatus.JournalCorrupt)] [InlineData("overflow", BatchItemExecutionStatus.JournalCorrupt)]
    public async Task BatchItem_execution_fences_do_not_change_any_facts(string variant, BatchItemExecutionStatus expected)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var actor = f.F.Actor; var attempt = Attempt(saved);
        if (variant == "identity") actor = actor with { Subject = Guid.NewGuid() };
        if (variant == "version") attempt = attempt with { ExpectedRevision = 2 };
        if (variant == "running") await f.F.Execute("UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=NEWID() WHERE PeriodId=@p AND ItemIndex=0");
        if (variant == "stopped") await f.F.Execute("UPDATE verification.BatchRespondOperation SET State='FAILED',CompletedAtUtc=SYSUTCDATETIME(),ErrorJson=N'{\"kind\":1}' WHERE PeriodId=@p");
        if (variant == "corrupt") await f.F.Execute("DELETE verification.BatchRespondItem WHERE PeriodId=@p AND ItemIndex=1");
        if (variant == "overflow") { await f.F.Execute("UPDATE verification.BatchRespondOperation SET Revision=9223372036854775807 WHERE PeriodId=@p"); attempt = attempt with { ExpectedRevision = long.MaxValue }; }
        var before = await f.F.Facts(); var journal = await f.Facts();
        Assert.Equal(expected, (await Executor(f).ExecuteAsync(actor, attempt)).Status); Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
    }

    [Fact]
    public async Task BatchItem_concurrent_same_index_commits_once_and_different_index_requires_fresh_revision()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var executor = Executor(f);
        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => executor.ExecuteAsync(f.F.Actor, Attempt(saved))));
        Assert.Single(results, x => x.Status == BatchItemExecutionStatus.Applied); Assert.Equal(5, results.Count(x => x.Status == BatchItemExecutionStatus.AlreadyTerminal));
        Assert.Equal(1, await f.F.Count("CheckResponseHistory")); Assert.Equal(1, await f.F.Audits());
        Assert.Equal(BatchItemExecutionStatus.VersionConflict, (await executor.ExecuteAsync(f.F.Actor, Attempt(saved, 1))).Status);
        var latest = (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;
        Assert.Equal(BatchOperationState.Completed, (await executor.ExecuteAsync(f.F.Actor, Attempt(latest, 1))).Operation!.State);
    }

    [Fact]
    public async Task BatchItem_shares_single_receipt_without_reapplying_withdrawn_check()
    {
        await using var f = await BatchFixture.Create(); var request = await f.Request(); var receipt = (await f.F.Repo.ExecuteAsync(f.F.Actor, request.Requests[0])).Receipt;
        await f.F.Repo.ExecuteAsync(f.F.Actor, await f.F.Write(PreUploadCheckOperation.Withdraw));
        var saved = await f.Admit(request); var before = await f.F.Facts();
        var actor = f.F.Actor with { LegacyUserKey = "new-mapping" };
        var result = await Executor(f).ExecuteAsync(actor, Attempt(saved)); Assert.Equal(BatchItemExecutionStatus.Applied, result.Status);
        Assert.Equal(receipt, result.Operation!.Journal.Items[0].Success); Assert.Equal(before, await f.F.Facts());
        Assert.Equal("PENDING", (await f.F.Read())!.Check.State);
    }

    [Theory]
    [InlineData("AuditEvent")] [InlineData("IdempotencyRecord")] [InlineData("BatchRespondItem")] [InlineData("BatchRespondOperation")]
    public async Task BatchItem_late_sql_failure_rolls_back_every_effect_and_fresh_fenced_call_can_recover(string table)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var before = await f.F.Facts(); var journal = await f.Facts();
        var operation = table is "BatchRespondItem" or "BatchRespondOperation" ? "UPDATE" : "INSERT";
        var condition = table == "BatchRespondItem" ? "IF EXISTS(SELECT 1 FROM inserted WHERE State='SUCCEEDED') " : "";
        await f.F.Execute($"CREATE TRIGGER verification.wi09_item_fault ON verification.[{table}] AFTER {operation} AS BEGIN {condition}THROW 51051,'Synthetic item fault',1; END");
        try { Assert.Equal(51051, (await Assert.ThrowsAsync<SqlException>(() => Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved)))).Number); }
        finally { await f.F.Execute("DROP TRIGGER verification.wi09_item_fault"); }
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
        var reread = (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!; Assert.Equal(BatchItemState.Pending, reread.Journal.Items[0].State);
        Assert.Equal(BatchItemExecutionStatus.Applied, (await Executor(f).ExecuteAsync(f.F.Actor, Attempt(reread))).Status);
        Assert.Equal(1, await f.F.Count("CheckResponseHistory")); Assert.Equal(1, await f.F.Audits());
    }

    [Fact]
    public async Task BatchItem_journal_write_crossing_deadline_rolls_back_domain_but_records_period_closed()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request());
        await f.F.Execute("CREATE TRIGGER verification.wi09_item_delay ON verification.BatchRespondItem AFTER UPDATE AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE State='SUCCEEDED') WAITFOR DELAY '00:00:02'; END");
        await f.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,1,SYSUTCDATETIME()) WHERE PeriodId=@p"); var before = await f.F.Facts();
        try { var result = await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved)); Assert.Equal(BatchItemExecutionStatus.Applied, result.Status); Assert.Equal(BatchItemFailure.PeriodClosed, result.Operation!.Journal.Items[0].Failure); }
        finally { await f.F.Execute("DROP TRIGGER verification.wi09_item_delay"); }
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(0, await f.F.Audits()); Assert.Equal(0, await f.F.Receipts());
    }

    [Fact]
    public async Task BatchItem_cancelled_lock_wait_leaves_pending_and_releases_transaction()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var before = await f.F.Facts(); var journal = await f.Facts();
        await using var c = await f.F.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HistorySchoolLock(f.F, c, t);
        using var stop = new CancellationTokenSource(); var pending = Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved), stop.Token);
        try { await Task.Delay(200); Assert.False(pending.IsCompleted); stop.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending); }
        finally { stop.Cancel(); await t.RollbackAsync(); }
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
        Assert.Equal(BatchItemExecutionStatus.Applied, (await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved))).Status);
    }

    [Fact]
    public async Task BatchItem_missing_operation_and_out_of_range_index_have_no_effects()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var before = await f.F.Facts(); var journal = await f.Facts();
        Assert.Equal(BatchItemExecutionStatus.NotFound, (await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved) with { Name = f.Parent + "/operations/missing" })).Status);
        Assert.Equal(BatchItemExecutionStatus.InvalidRequest, (await Executor(f).ExecuteAsync(f.F.Actor, Attempt(saved, 2))).Status);
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
    }
}
