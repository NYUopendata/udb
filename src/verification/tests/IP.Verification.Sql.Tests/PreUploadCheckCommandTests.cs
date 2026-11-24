using System.Data;
using System.Text;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" 資料待修正\r\n𠮷 ' ; -- ")]
    public async Task Respond_withdraw_respond_appends_history_invalidates_summary_and_preserves_other_targets(string comment)
    {
        await using var f = await Fixture.Create(); var other = await f.OtherFacts(); var first = await f.Write();
        first = first with { Command = first.Command with { Comment = comment } };
        var done = await f.Repo.ExecuteAsync(f.Actor, first); Assert.Equal(PreUploadCheckWriteStatus.Committed, done.Status);
        Assert.Equal(2, done.Receipt!.RequirementRevision); Assert.Equal(CheckProgressState.Completed, done.Receipt.Resource.State);
        Assert.Equal(comment, await f.Scalar("SELECT Comment FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c1'"));
        Assert.Equal(f.Actor.Subject, await f.Scalar("SELECT ActorSubject FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c1'"));
        Assert.Equal(done.Receipt.UpdateTime.UtcDateTime, await f.Scalar("SELECT RecordedAtUtc FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c1'"));
        var withdraw = await f.Write(PreUploadCheckOperation.Withdraw); var undone = await f.Repo.ExecuteAsync(f.Actor, withdraw);
        Assert.Equal(PreUploadCheckWriteStatus.Committed, undone.Status); Assert.Equal(CheckProgressState.Pending, undone.Receipt!.Resource.State);
        Assert.Null(undone.Receipt.Resource.CurrentResponse); Assert.Equal(1, undone.Receipt.Resource.ResponseRevision); Assert.Equal(3, undone.Receipt.RequirementRevision);
        Assert.Equal(1, await f.Count("CheckResponseHistory")); Assert.Equal(comment, await f.Scalar("SELECT Comment FROM verification.CheckResponseHistory WHERE PeriodId=@p AND CheckId='c1'"));
        var beforeReplay = await f.Facts(); Assert.Equal(undone.Receipt, (await f.Repo.ExecuteAsync(f.Actor, withdraw)).Receipt); Assert.Equal(beforeReplay, await f.Facts());
        var again = await f.Repo.ExecuteAsync(f.Actor, await f.Write()); Assert.Equal(2, again.Receipt!.Resource.ResponseRevision); Assert.Equal(4, again.Receipt.RequirementRevision);
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(3, await f.Audits()); Assert.Equal(3, await f.Receipts());
        Assert.Equal(other, await f.OtherFacts()); Assert.Equal(false, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
        var read = await new SqlReportCheckReadRepository(f.Db).ReadAsync(f.Name, default);
        Assert.Equal(again.Receipt.Resource.ETag, read!.Check.ETag); Assert.Equal(again.Receipt.RequirementRevision, read.Check.RequirementRevision);
        Assert.Equal("WithdrawReportCheck", await f.Scalar("SELECT Operation FROM verification.AuditEvent WHERE ResourceName=@name AND AfterVersion=@withdrawVersion", new SqlParameter("@withdrawVersion", Convert.FromBase64String(undone.Receipt.Resource.ETag[1..^1]))));
        Assert.Contains("beforeResponseRevision", (string)(await f.Scalar("SELECT Reason FROM verification.AuditEvent WHERE ResourceName=@name AND Operation='WithdrawReportCheck'"))!);
    }

    [Theory]
    [InlineData("unknown", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("submitted", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("contradictory", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("removed", PreUploadCheckWriteStatus.NotFound)]
    [InlineData("partial", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("no-membership", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("no-stage", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("no-config", PreUploadCheckWriteStatus.DataUnavailable)]
    [InlineData("not-open", PreUploadCheckWriteStatus.PeriodNotOpen)]
    [InlineData("ended", PreUploadCheckWriteStatus.PeriodClosed)]
    [InlineData("closed", PreUploadCheckWriteStatus.ReportClosed)]
    [InlineData("etag", PreUploadCheckWriteStatus.VersionConflict)]
    [InlineData("data", PreUploadCheckWriteStatus.DataRevisionConflict)]
    [InlineData("withdraw-pending", PreUploadCheckWriteStatus.CheckNotCompleted)]
    [InlineData("missing-check", PreUploadCheckWriteStatus.NotFound)]
    [InlineData("missing-school", PreUploadCheckWriteStatus.NotFound)]
    public async Task Every_failed_precondition_preserves_all_facts(string scenario, PreUploadCheckWriteStatus expected)
    {
        await using var f = await Fixture.Create(); var write = await f.Write();
        switch (scenario)
        {
            case "unknown": await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=NULL WHERE PeriodId=@p"); break;
            case "submitted": await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p"); break;
            case "contradictory": await f.Execute("INSERT verification.SchoolSignatureEvidence VALUES(@p,'s1',NEWID(),1,1,N'old-file',SYSUTCDATETIME(),N'old-source')"); break;
            case "removed": await f.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c1'; UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=1 WHERE PeriodId=@p"); break;
            case "partial": await f.Execute("DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c2'"); break;
            case "no-membership": await f.Execute("UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p"); break;
            case "no-stage": await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p"); break;
            case "no-config": await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='r1'"); break;
            case "not-open": await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p"); break;
            case "ended": await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p"); break;
            case "closed": await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND ConfigId='r1'"); break;
            case "etag": await f.Execute("UPDATE verification.ReportCheck SET DataRevision=DataRevision WHERE PeriodId=@p AND CheckId='c1'"); break;
            case "data": write = write with { Command = write.Command with { DataRevision = "different" } }; break;
            case "withdraw-pending": write = await f.Write(PreUploadCheckOperation.Withdraw); break;
            case "missing-check": write = write with { Command = write.Command with { Name = f.Name.Replace("c1", "missing") } }; break;
            case "missing-school": write = write with { Command = write.Command with { Name = f.Name.Replace("s1", "missing") } }; break;
        }
        var before = await f.Facts(); var result = await f.Repo.ExecuteAsync(f.Actor, write);
        Assert.Equal(expected, result.Status); Assert.Null(result.Receipt); Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task Historical_receipt_replays_after_withdraw_close_deadline_and_later_signature_without_overwriting_current_facts()
    {
        await using var f = await Fixture.Create(); var first = await f.Write(); var done = await f.Repo.ExecuteAsync(f.Actor, first);
        var withdrawn = await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw));
        await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p; UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p; UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p");
        var before = await f.Facts(); var replay = await f.Repo.ExecuteAsync(f.Actor, first);
        Assert.Equal(PreUploadCheckWriteStatus.Replayed, replay.Status); Assert.Equal(done.Receipt, replay.Receipt); Assert.Equal(before, await f.Facts());
        Assert.Equal(withdrawn.Receipt!.Resource.ETag, (await f.Read())!.Check.ETag);
        Assert.Equal(PreUploadCheckWriteStatus.RequestIdReused, (await f.Repo.ExecuteAsync(f.Actor, first with { Command = first.Command with { Comment = "changed" } })).Status);
        Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Concurrent_same_check_has_one_commit_and_never_two_histories(bool sameRequest)
    {
        await using var f = await Fixture.Create(); var write = await f.Write();
        var results = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => f.Repo.ExecuteAsync(f.Actor, sameRequest ? write : write with { RequestId = Guid.NewGuid() })));
        Assert.Single(results, x => x.Status == PreUploadCheckWriteStatus.Committed);
        Assert.Equal(3, results.Count(x => x.Status == (sameRequest ? PreUploadCheckWriteStatus.Replayed : PreUploadCheckWriteStatus.VersionConflict)));
        Assert.Equal(1, await f.Count("CheckResponseHistory")); Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }
    [Fact]
    public async Task Concurrent_different_checks_keep_both_results_and_increment_shared_requirement_twice()
    {
        await using var f = await Fixture.Create(); var one = await f.Write(); var two = await f.Write(check: "c2");
        var results = await Task.WhenAll(f.Repo.ExecuteAsync(f.Actor, one), f.Repo.ExecuteAsync(f.Actor, two));
        Assert.All(results, x => Assert.Equal(PreUploadCheckWriteStatus.Committed, x.Status));
        Assert.Equal(new long[] { 2, 3 }, results.Select(x => x.Receipt!.RequirementRevision).Order().ToArray());
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(2, await f.Audits());
    }
    [Theory]
    [InlineData(PreUploadCheckOperation.Respond, "AuditEvent")]
    [InlineData(PreUploadCheckOperation.Respond, "IdempotencyRecord")]
    [InlineData(PreUploadCheckOperation.Withdraw, "AuditEvent")]
    [InlineData(PreUploadCheckOperation.Withdraw, "IdempotencyRecord")]
    public async Task Late_failure_rolls_back_history_pointer_requirement_audit_and_receipt_then_same_request_recovers(PreUploadCheckOperation op, string table)
    {
        await using var f = await Fixture.Create(); if (op == PreUploadCheckOperation.Withdraw) await f.Repo.ExecuteAsync(f.Actor, await f.Write());
        var write = await f.Write(op); var before = await f.Facts();
        await f.Execute($"CREATE TRIGGER verification.wi08_check_fault ON verification.[{table}] AFTER INSERT AS BEGIN THROW 51031,'Synthetic command fault',1; END");
        try { Assert.Equal(51031, (await Assert.ThrowsAsync<SqlException>(() => f.Repo.ExecuteAsync(f.Actor, write))).Number); }
        finally { await f.Execute("DROP TRIGGER verification.wi08_check_fault"); }
        Assert.Equal(before, await f.Facts()); Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, write)).Status);
    }
    [Fact]
    public async Task Audit_delay_crossing_deadline_rolls_back_pending_mutation()
    {
        await using var f = await Fixture.Create(); var write = await f.Write();
        await f.Execute("CREATE TRIGGER verification.wi08_check_delay ON verification.AuditEvent AFTER INSERT AS BEGIN WAITFOR DELAY '00:00:02'; END");
        await f.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        var before = await f.Facts();
        try { Assert.Equal(PreUploadCheckWriteStatus.PeriodClosed, (await f.Repo.ExecuteAsync(f.Actor, write)).Status); }
        finally { await f.Execute("DROP TRIGGER verification.wi08_check_delay"); }
        Assert.Equal(before, await f.Facts());
    }
    [Fact]
    public async Task Cancellation_while_waiting_for_school_lock_releases_transaction_and_allows_retry()
    {
        await using var f = await Fixture.Create(); var write = await f.Write(); var before = await f.Facts();
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var cmd = new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p", c, t))
        { cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteScalarAsync(); }
        using var stop = new CancellationTokenSource(); var pending = f.Repo.ExecuteAsync(f.Actor, write, stop.Token);
        await Task.Delay(200); Assert.False(pending.IsCompleted); stop.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        await t.RollbackAsync(); Assert.Equal(before, await f.Facts()); Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, write)).Status);
    }
    [Fact]
    public async Task No_request_id_uses_etag_without_receipt_and_expired_receipt_does_not_reapply_old_request()
    {
        await using var f = await Fixture.Create(); var write = (await f.Write()) with { RequestId = null };
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, write)).Status);
        Assert.Equal(PreUploadCheckWriteStatus.VersionConflict, (await f.Repo.ExecuteAsync(f.Actor, write)).Status); Assert.Equal(0, await f.Receipts());
        write = await f.Write(PreUploadCheckOperation.Withdraw); await f.Repo.ExecuteAsync(f.Actor, write);
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE ResourceName=@name");
        var before = await f.Facts(); Assert.Equal(PreUploadCheckWriteStatus.VersionConflict, (await f.Repo.ExecuteAsync(f.Actor, write)).Status); Assert.Equal(before, await f.Facts());
    }
    [Theory]
    [InlineData("format")]
    [InlineData("scope")]
    public async Task Incompatible_or_corrupt_receipt_is_not_overwritten_or_executed_again(string kind)
    {
        await using var f = await Fixture.Create(); var write = await f.Write(); await f.Repo.ExecuteAsync(f.Actor, write);
        await f.Execute(kind == "format" ? "UPDATE verification.IdempotencyRecord SET ResponseJson=N'{}' WHERE ResourceName=@name" : "UPDATE verification.IdempotencyRecord SET ActorIssuer=N'other' WHERE ResourceName=@name");
        var before = await f.Facts(); await Assert.ThrowsAsync<InvalidOperationException>(() => f.Repo.ExecuteAsync(f.Actor, write)); Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task Same_request_id_is_separated_by_operation_subject_issuer_and_target()
    {
        await using var f = await Fixture.Create(); var request = await f.Write();
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, request)).Status);
        var withdraw = (await f.Write(PreUploadCheckOperation.Withdraw)) with { RequestId = request.RequestId };
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, withdraw)).Status);
        var actor = f.Actor with { Subject = Guid.NewGuid() };
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(actor, (await f.Write()) with { RequestId = request.RequestId })).Status);
        actor = f.Actor with { Issuer = "second-issuer" };
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(actor, (await f.Write()) with { RequestId = request.RequestId })).Status);
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, (await f.Write(check: "c2")) with { RequestId = request.RequestId })).Status);
        Assert.Equal(4, await f.Count("CheckResponseHistory")); Assert.Equal(5, await f.Receipts()); Assert.Equal(5, await f.Audits());
    }
    [Fact]
    public async Task Source_change_requires_new_response_and_old_completion_cannot_be_withdrawn()
    {
        await using var f = await Fixture.Create(); await f.Repo.ExecuteAsync(f.Actor, await f.Write());
        await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'changed' WHERE PeriodId=@p AND CheckId='c1'");
        var before = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.CheckNotCompleted, (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
        Assert.Equal(before, await f.Facts());
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, await f.Write())).Status);
        Assert.Equal(2, await f.Count("CheckResponseHistory"));
        Assert.Equal("資料:1", await f.Scalar("SELECT DataRevision FROM verification.CheckResponseHistory WHERE PeriodId=@p AND ResponseRevision=1"));
    }
    [Fact]
    public async Task Real_sql_timeouts_release_transaction_and_pool_and_recover_without_retrying_implicitly()
    {
        await using var f = await Fixture.Create(); var write = await f.Write(); var before = await f.Facts();
        var options = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!)
            { CommandTimeout = 1, MaxPoolSize = 1, ApplicationName = "pre-upload-command-timeout" };
        var repo = new SqlPreUploadCheckRepository(new(options.ConnectionString, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!), TimeSpan.FromMinutes(5));
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var cmd = new SqlCommand("SELECT Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p", c, t))
        { cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteScalarAsync(); }
        for (var i = 0; i < 2; i++) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.ExecuteAsync(f.Actor, write));
        await t.RollbackAsync(); Assert.Equal(before, await f.Facts());
        Assert.Equal(PreUploadCheckWriteStatus.Committed, (await repo.ExecuteAsync(f.Actor, write)).Status);
    }
    [Fact]
    public async Task Cancellation_after_observed_pending_updates_rolls_back_before_audit_commit()
    {
        await using var f = await Fixture.Create(); var write = await f.Write(); var before = await f.Facts();
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)", c, t)) await cmd.ExecuteScalarAsync();
        using var stop = new CancellationTokenSource(); var pending = f.Repo.ExecuteAsync(f.Actor, write, stop.Token);
        var deadline = DateTime.UtcNow.AddSeconds(5); var observed = false;
        try
        {
            while (DateTime.UtcNow < deadline && !pending.IsCompleted)
            {
                // Dirty read is test-only: observe the uncommitted update while audit insertion is blocked.
                if ((long)(await f.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WITH(READUNCOMMITTED) WHERE PeriodId=@p AND SchoolId='s1'"))! == 2) { observed = true; break; }
                await Task.Delay(20);
            }
            Assert.True(observed); stop.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        }
        finally { stop.Cancel(); await t.RollbackAsync(); }
        Assert.Equal(before, await f.Facts()); Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, write)).Status);
    }
    [Theory]
    [InlineData("actor")]
    [InlineData("target")]
    [InlineData("etag")]
    [InlineData("request-id")]
    [InlineData("withdraw-content")]
    [InlineData("respond-data")]
    public async Task Malformed_input_is_rejected_before_opening_guarded_database(string kind)
    {
        var actor = new VerificationActor("fixture", Guid.NewGuid(), "user");
        var request = new PreUploadCheckWrite(new(PreUploadCheckOperation.Respond,
            "verificationPeriods/p1/schoolVerifications/s1/reportChecks/c1", "\"AAAAAAAAAAE=\"", "d1", ""), Guid.NewGuid());
        switch (kind)
        {
            case "actor": actor = actor with { Subject = Guid.Empty }; break;
            case "target": request = request with { Command = request.Command with { Name = "wrong" } }; break;
            case "etag": request = request with { Command = request.Command with { ETag = "wrong" } }; break;
            case "request-id": request = request with { RequestId = Guid.Empty }; break;
            case "withdraw-content": request = request with { Command = request.Command with { Operation = PreUploadCheckOperation.Withdraw } }; break;
            case "respond-data": request = request with { Command = request.Command with { DataRevision = " " } }; break;
        }
        var repo = new SqlPreUploadCheckRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, "intentionally-wrong-machine"), TimeSpan.FromMinutes(5));
        await Assert.ThrowsAsync<ArgumentException>(() => repo.ExecuteAsync(actor, request));
    }

    [Fact]
    public async Task Receipt_expiring_while_waiting_for_its_lock_cannot_replay_using_pre_wait_time()
    {
        await using var f = await Fixture.Create(); var write = await f.Write(); await f.Repo.ExecuteAsync(f.Actor, write);
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var cmd = new SqlCommand("UPDATE verification.IdempotencyRecord SET ExpiresAtUtc=DATEADD(second,1,SYSUTCDATETIME()) WHERE ResourceName=@name", c, t))
        { cmd.Parameters.AddWithValue("@name", f.Name); await cmd.ExecuteNonQueryAsync(); }
        var pending = f.Repo.ExecuteAsync(f.Actor, write); await Task.Delay(200); Assert.False(pending.IsCompleted);
        await Task.Delay(1300); await t.CommitAsync();
        Assert.Equal(PreUploadCheckWriteStatus.VersionConflict, (await pending).Status);
        Assert.Equal(1, await f.Count("CheckResponseHistory")); Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
        Assert.Equal(1, await f.Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName=@name AND ExpiresAtUtc<SYSUTCDATETIME()"));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public IsolatedSqlDatabase Db { get; } = new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        public string Period { get; } = "fixture-command-" + Guid.NewGuid().ToString("N");
        public string Name => $"verificationPeriods/{Period}/schoolVerifications/s1/reportChecks/c1";
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "actual-school-user");
        public SqlPreUploadCheckRepository Repo => new(Db, TimeSpan.FromMinutes(5));
        public static async Task<Fixture> Create()
        {
            var f = new Fixture(); await new SchemaMigrator(f.Db).ApplyAsync();
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r1','r1','first'),(@p,'r2','r2','first');
                INSERT verification.SchoolVerification(PeriodId,SchoolId,HasSubmittedSignature) VALUES(@p,'s1',0),(@p,'s2',0);
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1','c1','r1',N'資料:1'),(@p,'s1','c2','r2',N'資料:1'),(@p,'s2','c1','r1',N'其他校');
                INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s1',1,2,SYSUTCDATETIME(),N'complete-v1');
                INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,'c1'),(@p,'s1',1,'c2');
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1 WHERE PeriodId=@p AND SchoolId='s1';
                """); return f;
        }
        public Task<ReportCheckReadSnapshot?> Read(string check = "c1") => new SqlReportCheckReadRepository(Db).ReadAsync(Name.Replace("/c1", "/" + check), default);
        public async Task<PreUploadCheckWrite> Write(PreUploadCheckOperation op = PreUploadCheckOperation.Respond, string check = "c1")
        {
            var s = (await Read(check))!.Check;
            return new(new(op, s.Name, s.ETag, op == PreUploadCheckOperation.Respond ? s.DataRevision : null, op == PreUploadCheckOperation.Respond ? "" : null), Guid.NewGuid());
        }
        public async Task Execute(string sql) { await using var c = await Db.OpenAsync(); using var cmd = Cmd(c, sql); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql, params SqlParameter[] extra) { await using var c = await Db.OpenAsync(); using var cmd = Cmd(c, sql); cmd.Parameters.AddRange(extra); return await cmd.ExecuteScalarAsync(); }
        private SqlCommand Cmd(SqlConnection c, string sql)
        { var cmd = new SqlCommand(sql, c); if (sql.Contains("@p", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@p", Period); if (sql.Contains("@name", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@name", Name); return cmd; }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        public async Task<int> Receipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        public async Task<string> Facts()
        {
            var sb = new StringBuilder(); await using var c = await Db.OpenAsync();
            foreach (var table in new[] { "SchoolVerification", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "AuditEvent", "IdempotencyRecord" })
            {
                var where = table is "AuditEvent" or "IdempotencyRecord" ? "ResourceName LIKE 'verificationPeriods/'+@p+'/%'" : "PeriodId=@p";
                using var cmd = Cmd(c, $"SELECT * FROM verification.[{table}] WHERE {where} ORDER BY 1,2 FOR JSON PATH,INCLUDE_NULL_VALUES");
                await using var r = await cmd.ExecuteReaderAsync(); while (await r.ReadAsync()) sb.Append(r.GetString(0)); sb.AppendLine();
            }
            return sb.ToString();
        }
        public async Task<string> OtherFacts() => (string)(await Scalar("SELECT * FROM verification.ReportCheck WHERE PeriodId=@p AND (SchoolId<>'s1' OR CheckId<>'c1') ORDER BY SchoolId,CheckId FOR JSON PATH,INCLUDE_NULL_VALUES"))!;
        public async ValueTask DisposeAsync() => await Execute("""
            DELETE verification.SchoolApplicabilityChange WHERE PeriodId=@p;
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.UnlockGrant WHERE PeriodId=@p;
            DELETE verification.SignatureAttachmentDeletion WHERE PeriodId=@p;
            DELETE verification.SignatureSubmission WHERE PeriodId=@p; DELETE verification.SignatureUploadAttempt WHERE PeriodId=@p;
            DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p; DELETE verification.ReportCheck WHERE PeriodId=@p; DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;
            DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            DELETE verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            """);
    }
}
