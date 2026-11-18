using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Summary_sql_reads_all_ten_current_responses_and_exact_comments_without_mutation()
    {
        await using var f = await Fixture.Create(); await SummaryTen(f);
        for (var i = 1; i <= 10; i++) await SummaryRespond(f, "c" + i, " 備註\r\n😀 ' ; -- " + i);
        var before = await f.Facts(); var service = SummaryService(f); var name = SummaryParent(f) + "/summary";
        var result = await service.GetAsync(f.Actor, name);
        Assert.Equal(VerificationSummaryOutcome.Success, result.Outcome); Assert.NotNull(result.Resource);
        Assert.Equal(10, result.Resource.Entries.Count);
        Assert.All(result.Resource.Entries, x => Assert.Equal("資料:1", x.DataRevision));
        Assert.Contains(result.Resource.Entries, x => x.ReportCheck.EndsWith("/c10", StringComparison.Ordinal) && x.Comment == " 備註\r\n😀 ' ; -- 10");
        Assert.Equal(result.Resource.ETag, (await service.GetAsync(f.Actor, name)).Resource!.ETag);
        Assert.Equal(VerificationSummaryOutcome.Success, (await service.ReadForDownloadAsync(f.Actor, name, result.Resource.ETag)).Outcome);
        var snapshot = await new SqlVerificationSummaryReadRepository(f.Db).ReadAsync(SummaryParent(f), default);
        Assert.NotNull(snapshot); Assert.Equal(10, snapshot.ExpectedCount);
        Assert.All(snapshot.Checks!, x => { Assert.Equal(snapshot.SnapshotTime, x.Read.SnapshotTime); Assert.Equal(snapshot.RequirementRevision, x.Read.Check.RequirementRevision); Assert.Equal(f.Actor, x.Response!.Actor); });
        Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task Summary_sql_nine_of_ten_blocks_even_when_personal_three_are_complete()
    {
        await using var f = await Fixture.Create(); await SummaryTen(f);
        for (var i = 1; i <= 9; i++) await SummaryRespond(f, "c" + i);
        var result = await SummaryService(f).GetAsync(f.Actor, SummaryParent(f) + "/summary");
        Assert.Equal(VerificationSummaryOutcome.ChecksIncomplete, result.Outcome); Assert.Null(result.Resource);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Summary_sql_withdraw_or_data_change_invalidates_and_recompletion_issues_new_version(bool dataChange)
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f);
        var service = SummaryService(f); var name = SummaryParent(f) + "/summary"; var original = await service.GetAsync(f.Actor, name);
        Assert.Equal(VerificationSummaryOutcome.Success, original.Outcome); var etag = original.Resource!.ETag;
        if (dataChange) await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'新資料' WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c1'");
        else Assert.Equal(PreUploadCheckWriteStatus.Committed, (await f.Repo.ExecuteAsync(f.Actor, await f.Write(PreUploadCheckOperation.Withdraw))).Status);
        Assert.Equal(VerificationSummaryOutcome.ChecksIncomplete, (await service.ReadForDownloadAsync(f.Actor, name, etag)).Outcome);
        await SummaryRespond(f, "c1", "重新確認");
        Assert.Equal(VerificationSummaryOutcome.SummaryOutdated, (await service.ReadForDownloadAsync(f.Actor, name, etag)).Outcome);
        var current = await service.GetAsync(f.Actor, name); Assert.Equal(VerificationSummaryOutcome.Success, current.Outcome);
        Assert.NotEqual(etag, current.Resource!.ETag); Assert.Equal(3, await f.Count("CheckResponseHistory"));
    }

    [Theory]
    [InlineData("unknown", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("partial", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("extra-member", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("missing-config", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("missing-stage", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("future-established", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("empty-source", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("missing-author", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("future-response", VerificationSummaryOutcome.DataUnavailable)]
    [InlineData("zero", VerificationSummaryOutcome.SignatureNotApplicable)]
    [InlineData("removed", VerificationSummaryOutcome.Success)]
    [InlineData("deadline", VerificationSummaryOutcome.Success)]
    [InlineData("closed", VerificationSummaryOutcome.Success)]
    public async Task Summary_sql_distinguishes_incomplete_evidence_from_known_empty_and_read_only_closed_state(string fault, VerificationSummaryOutcome expected)
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f);
        await f.Execute(fault switch
        {
            "unknown" => "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s1'",
            "partial" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c2'",
            "extra-member" => "UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=1 WHERE PeriodId=@p",
            "missing-config" => "DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='r2'",
            "missing-stage" => "DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p",
            "future-established" => "UPDATE verification.SchoolApplicabilityRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            "empty-source" => "UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=NCHAR(9) WHERE PeriodId=@p",
            "missing-author" => "UPDATE verification.CheckResponseHistory SET ActorIssuer=NCHAR(9) WHERE PeriodId=@p AND CheckId='c2'",
            "future-response" => "UPDATE verification.CheckResponseHistory SET RecordedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND CheckId='c2'",
            "zero" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=0 WHERE PeriodId=@p",
            "removed" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c2'; UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=1 WHERE PeriodId=@p",
            "deadline" => "UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            "closed" => "UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p",
            _ => throw new ArgumentException(fault)
        });
        var before = await f.Facts(); var result = await SummaryService(f).GetAsync(f.Actor, SummaryParent(f) + "/summary");
        Assert.Equal(expected, result.Outcome); if (expected != VerificationSummaryOutcome.Success) Assert.Null(result.Resource);
        if (fault == "removed") Assert.Single(result.Resource!.Entries);
        Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task Summary_sql_waits_for_atomic_school_update_and_observes_commit_or_rollback(bool rollback)
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f);
        var service = SummaryService(f); var name = SummaryParent(f) + "/summary";
        var original = await service.GetAsync(f.Actor, name); Assert.Equal(VerificationSummaryOutcome.Success, original.Outcome);
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        await HistorySchoolLock(f, c, t);
        using (var cmd = new SqlCommand("""
            UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@p AND SchoolId='s1';
            UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=N'new-source' WHERE PeriodId=@p AND SchoolId='s1';
            UPDATE verification.ReportCheck SET DataRevision=N'new-data' WHERE PeriodId=@p AND SchoolId='s1';
            UPDATE verification.CheckResponseHistory SET DataRevision=N'new-data',Comment=N'new-comment' WHERE PeriodId=@p AND SchoolId='s1';
            """, c, t)) { cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteNonQueryAsync(); }
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var pending = service.GetAsync(f.Actor, name, stop.Token);
        try { await Task.Delay(200); Assert.False(pending.IsCompleted); }
        finally { if (rollback) await t.RollbackAsync(); else await t.CommitAsync(); }
        var result = await pending; Assert.Equal(VerificationSummaryOutcome.Success, result.Outcome);
        Assert.Equal(rollback ? original.Resource!.SignatureRequirementRevision : original.Resource!.SignatureRequirementRevision + 1, result.Resource!.SignatureRequirementRevision);
        Assert.All(result.Resource.Entries, x => { Assert.Equal(rollback ? "資料:1" : "new-data", x.DataRevision); Assert.Equal(rollback ? "" : "new-comment", x.Comment); });
        Assert.Equal(rollback, original.Resource.ETag == result.Resource.ETag);
    }

    [Fact]
    public async Task Summary_sql_reauthorizes_after_wait_and_releases_cancelled_transaction()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f); var access = new SummaryAccess(f); var service = SummaryService(f, access);
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HistorySchoolLock(f, c, t);
        var pending = service.GetAsync(f.Actor, SummaryParent(f) + "/summary");
        try { await Task.Delay(200); Assert.False(pending.IsCompleted); access.Active = false; }
        finally { await t.RollbackAsync(); }
        Assert.Equal(VerificationSummaryOutcome.Denied, (await pending).Outcome); Assert.Equal(2, access.Calls);
        await using var t2 = (SqlTransaction)await c.BeginTransactionAsync(); await HistorySchoolLock(f, c, t2);
        using var stop = new CancellationTokenSource(); var repo = new SqlVerificationSummaryReadRepository(f.Db);
        var cancelled = repo.ReadAsync(SummaryParent(f), stop.Token);
        try { await Task.Delay(200); Assert.False(cancelled.IsCompleted); stop.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled); }
        finally { stop.Cancel(); await t2.RollbackAsync(); }
        Assert.NotNull(await repo.ReadAsync(SummaryParent(f), default));
    }

    [Fact]
    public async Task Summary_sql_timeout_releases_single_connection_pool_and_retry_reads_fresh_snapshot()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f); var before = await f.Facts();
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!) { CommandTimeout = 1, MaxPoolSize = 1, ApplicationName = "summary-timeout" };
        var repo = new SqlVerificationSummaryReadRepository(new(settings.ConnectionString, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!));
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HistorySchoolLock(f, c, t);
        try { for (var i = 0; i < 2; i++) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.ReadAsync(SummaryParent(f), default)); }
        finally { await t.RollbackAsync(); }
        Assert.Equal(2, (await repo.ReadAsync(SummaryParent(f), default))!.Checks!.Count); Assert.Equal(before, await f.Facts());
    }

    [Fact]
    public async Task Summary_sql_known_absence_differs_from_existing_school_with_unknown_assignment()
    {
        await using var f = await Fixture.Create(); var repo = new SqlVerificationSummaryReadRepository(f.Db);
        Assert.Null(await repo.ReadAsync(SummaryParent(f).Replace("/s1", "/absent", StringComparison.Ordinal), default));
        var unknown = await repo.ReadAsync(SummaryParent(f).Replace("/s1", "/s2", StringComparison.Ordinal), default);
        Assert.NotNull(unknown); Assert.True(unknown.ApplicabilityRevision <= 0);
    }

    [Theory]
    [InlineData("bad")] [InlineData("verificationPeriods/p1")] [InlineData("verificationPeriods/p1/schoolVerifications/s1/reportChecks/c1")]
    public async Task Summary_sql_rejects_non_school_names_before_database_guard(string name)
    {
        var repo = new SqlVerificationSummaryReadRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, "wrong-machine"));
        await Assert.ThrowsAsync<ArgumentException>(() => repo.ReadAsync(name, default));
    }

    [Fact]
    public async Task Summary_sql_does_not_hide_guard_failure_and_honors_pre_cancelled_token()
    {
        var repo = new SqlVerificationSummaryReadRepository(new(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, "wrong-machine"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => repo.ReadAsync("verificationPeriods/p1/schoolVerifications/s1", default));
        using var stop = new CancellationTokenSource(); stop.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.ReadAsync("bad", stop.Token));
    }

    [Fact]
    public async Task Summary_sql_keeps_school_version_locked_until_last_history_read_finishes()
    {
        await using var f = await Fixture.Create(); await SummaryComplete(f);
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var hold = new SqlCommand("SELECT Comment FROM verification.CheckResponseHistory WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='c2'", c, t))
        { hold.Parameters.AddWithValue("@p", f.Period); await hold.ExecuteScalarAsync(); }
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var pending = new SqlVerificationSummaryReadRepository(f.Db).ReadAsync(SummaryParent(f), stop.Token);
        try
        {
            await Task.Delay(250); Assert.False(pending.IsCompleted);
            // A separate root writer cannot pass while the reader waits for the final history rows.
            // NOWAIT turns absence of the required retained lock into an immediate assertion failure.
            await using var probe = await f.Db.OpenAsync();
            using var attempt = new SqlCommand("SELECT RequirementRevision FROM verification.SchoolVerification WITH(XLOCK,NOWAIT) WHERE PeriodId=@p AND SchoolId='s1'", probe);
            attempt.Parameters.AddWithValue("@p", f.Period);
            var error = await Assert.ThrowsAsync<SqlException>(() => attempt.ExecuteScalarAsync()); Assert.Equal(1222, error.Number);
        }
        finally { await t.RollbackAsync(); }
        var snapshot = await pending; Assert.NotNull(snapshot); Assert.Equal(2, snapshot.Checks!.Count);
        Assert.All(snapshot.Checks, row => Assert.NotNull(row.Response));
    }

    private static string SummaryParent(Fixture f) => $"verificationPeriods/{f.Period}/schoolVerifications/s1";
    private static VerificationSummaryReadService SummaryService(Fixture f, SummaryAccess? access = null)
        => new(new(access ?? new SummaryAccess(f)), new SqlVerificationSummaryReadRepository(f.Db), new(TimeSpan.FromMinutes(1)), TimeProvider.System);
    private static async Task SummaryRespond(Fixture f, string check, string comment = "")
    {
        var request = await f.Write(check: check);
        var result = await f.Repo.ExecuteAsync(f.Actor, request with { Command = request.Command with { Comment = comment } });
        Assert.Equal(PreUploadCheckWriteStatus.Committed, result.Status);
    }
    private static async Task SummaryComplete(Fixture f) { await SummaryRespond(f, "c1"); await SummaryRespond(f, "c2"); }
    private static async Task SummaryTen(Fixture f)
    {
        await f.Execute("""
            DECLARE @i int=3;
            WHILE @i<=10 BEGIN
              DECLARE @c varchar(63)='c'+CONVERT(varchar(2),@i), @r varchar(63)='r'+CONVERT(varchar(2),@i);
              INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,@r,@r,'first');
              INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1',@c,@r,N'資料:1');
              INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,@c);
              SET @i=@i+1;
            END;
            UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=10 WHERE PeriodId=@p AND SchoolId='s1';
            """);
    }
    private sealed class SummaryAccess(Fixture f) : IAccessGrantSource
    {
        public bool Active = true; public int Calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult<AccessSnapshot?>(new(actor, actor == f.Actor, ["s1"], [
                new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, SummaryParent(f), Active),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name, true),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name.Replace("/c1", "/c2", StringComparison.Ordinal), true),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name.Replace("/c1", "/c3", StringComparison.Ordinal), true)]));
        }
    }
}
