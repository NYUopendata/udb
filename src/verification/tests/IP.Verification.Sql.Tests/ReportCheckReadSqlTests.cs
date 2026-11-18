using System.Data;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class ReportCheckReadSqlTests
{
    [Fact]
    public async Task Real_snapshot_contains_complete_applicability_and_exact_current_history_without_signature_lookup()
    {
        await using var f = await Fixture.Create(10); var before = await f.Facts();
        var raw = Assert.IsType<ReportCheckReadSnapshot>(await f.Repo.ReadAsync(f.Name, default));
        Assert.Equal(f.Name, raw.Check.Name); Assert.Equal(11, raw.Check.RequirementRevision);
        Assert.Equal(Fixture.Data, raw.Check.DataRevision); Assert.Equal(1, raw.Check.ResponseRevision);
        Assert.Equal(1, raw.Applicability!.Revision); Assert.Equal(10, raw.Applicability.ExpectedCount);
        Assert.Equal(10, raw.Applicability.ActualCount); Assert.True(raw.Applicability.ContainsCheck);
        Assert.Equal(f.School, raw.Applicability.SchoolName); Assert.Equal("set-v1", raw.Applicability.SourceRevision);
        Assert.Equal(f.Parent + "/reportConfigs/cfg1", raw.Config!.Name); Assert.Equal("first", raw.Config.Stage);
        Assert.Equal(f.Parent + "/stages/first", raw.FirstStage!.Name);
        Assert.Equal(f.Name, raw.CurrentResponse!.CheckName); Assert.Equal(1, raw.CurrentResponse.ResponseRevision);
        Assert.Equal(Fixture.Data, raw.CurrentResponse.DataRevision);
        Assert.Equal(TimeSpan.Zero, raw.SnapshotTime.Offset); Assert.True(raw.CurrentResponse.CreateTime <= raw.SnapshotTime);
        Assert.True(raw.Applicability.EstablishedAt <= raw.SnapshotTime);
        var old = await new SqlReportRepository(f.Db, TimeSpan.FromMinutes(1)).ReadAsync(f.Name);
        Assert.Equal(old, raw.Check); // Preserve conditional-write row ETag, not an invented aggregate ETag.
        var result = await f.Get(); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(CheckProgressState.Completed, result.Resource!.State); Assert.Equal(f.Name + "/responses/1", result.Resource.CurrentResponse);
        Assert.Equal(2, f.AccessCalls); Assert.Equal(before, await f.Facts());
        Assert.DoesNotContain("private-comment", JsonSerializer.Serialize(raw)); Assert.DoesNotContain("private-actor", JsonSerializer.Serialize(raw));
        Assert.Equal(0, await f.Count("SchoolSignatureEvidence")); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Initial_and_withdrawn_pending_keep_distinct_counters_without_current_history(bool withdrawn)
    {
        await using var f = await Fixture.Create(); var name = f.Name.Replace("/c1", "/c2");
        if (withdrawn)
        {
            name = f.Name;
            await f.Execute("UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'");
        }
        var raw = await f.Repo.ReadAsync(name, default); Assert.Null(raw!.CurrentResponse);
        Assert.Equal(withdrawn ? 1 : 0, raw.Check.ResponseRevision);
        var result = await f.Get(name); Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(CheckProgressState.Pending, result.Resource!.State); Assert.Null(result.Resource.CurrentResponse);
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Audits());
    }

    [Fact]
    public async Task Data_change_only_marks_target_school_report_for_recheck()
    {
        await using var f = await Fixture.Create(); var otherName = f.Name.Replace("s01", "s02");
        var old = (await f.Get()).Resource!; var other = (await f.Get(otherName)).Resource!;
        await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'版:008' WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'");
        var before = await f.Facts(); var changed = (await f.Get()).Resource!;
        Assert.Equal(CheckProgressState.RecheckRequired, changed.State); Assert.Null(changed.CurrentResponse); Assert.NotEqual(old.ETag, changed.ETag);
        Assert.Equal(other, (await f.Get(otherName)).Resource); Assert.Equal(CheckProgressState.Pending, (await f.Get(f.Name.Replace("/c1", "/c2"))).Resource!.State);
        Assert.Equal(before, await f.Facts()); Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData("unknown-applicability")]
    [InlineData("partial-members")]
    [InlineData("too-many-expected")]
    [InlineData("blank-source")]
    [InlineData("future-source")]
    [InlineData("missing-config")]
    [InlineData("missing-first-stage")]
    [InlineData("blank-data")]
    [InlineData("blank-history-data")]
    [InlineData("future-history")]
    [InlineData("future-close")]
    public async Task Missing_or_inconsistent_real_evidence_is_not_current_completion(string variant)
    {
        await using var f = await Fixture.Create();
        await f.Execute(variant switch
        {
            "unknown-applicability" => "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s01'",
            "partial-members" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c2'",
            "too-many-expected" => "UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=3 WHERE PeriodId=@p AND SchoolId='s01'",
            "blank-source" => "UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s01'",
            "future-source" => "UPDATE verification.SchoolApplicabilityRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND SchoolId='s01'",
            "missing-config" => "DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='cfg1'",
            "missing-first-stage" => "DELETE verification.ReportConfig WHERE PeriodId=@p AND Stage='first'; DELETE verification.VerificationStage WHERE PeriodId=@p AND Stage='first'",
            "blank-data" => "UPDATE verification.ReportCheck SET DataRevision=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1'",
            "blank-history-data" => "UPDATE verification.CheckResponseHistory SET DataRevision=NCHAR(9) WHERE PeriodId=@p AND SchoolId='s01'",
            "future-history" => "UPDATE verification.CheckResponseHistory SET RecordedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND SchoolId='s01'",
            _ => "UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND ConfigId='cfg1'"
        });
        var before = await f.Facts(); var result = await f.Get();
        Assert.Equal(ReportCheckReadOutcome.DataUnavailable, result.Outcome); Assert.Null(result.Resource);
        Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task Removed_check_uses_current_manifest_and_keeps_both_old_members_and_response_history(int remaining)
    {
        await using var f = await Fixture.Create();
        await f.Execute("""
            INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,@remaining,SYSUTCDATETIME(),N'set-v2');
            IF @remaining=1 INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',2,'c2');
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01';
            """, ("@remaining", remaining));
        var before = await f.Facts(); var raw = await f.Repo.ReadAsync(f.Name, default);
        Assert.False(raw!.Applicability!.ContainsCheck); Assert.Equal(2, raw.Applicability.Revision);
        Assert.Equal(remaining, raw.Applicability.ActualCount); Assert.Equal(remaining, raw.Applicability.ExpectedCount);
        Assert.NotNull(raw.CurrentResponse); Assert.Equal(ReportCheckReadOutcome.NotFound, (await f.Get()).Outcome);
        Assert.Equal(before, await f.Facts()); Assert.Equal(2, await f.Count("CheckResponseHistory"));
        Assert.Equal(4 + remaining, await f.Count("SchoolApplicabilityMember")); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData("absent-period")]
    [InlineData("absent-school")]
    [InlineData("absent-check")]
    public async Task Known_physical_absence_is_null_only_inside_exact_period_school_and_check(string variant)
    {
        await using var f = await Fixture.Create();
        var name = variant switch { "absent-period" => f.Name.Replace(f.Period, "absent"), "absent-school" => f.Name.Replace("s01", "s99"), _ => f.Name.Replace("/c1", "/c99") };
        Assert.Null(await f.Repo.ReadAsync(name, default)); Assert.Equal(ReportCheckReadOutcome.NotFound, (await f.Get(name)).Outcome);
        Assert.Equal(0, await f.Audits());
    }

    [Fact]
    public async Task Same_school_and_report_in_other_period_and_second_stage_do_not_override_first()
    {
        await using var f = await Fixture.Create(); await using var other = await Fixture.Create();
        await other.Execute("UPDATE verification.ReportCheck SET DataRevision=N'other-period' WHERE PeriodId=@p");
        var raw = await f.Repo.ReadAsync(f.Name, default);
        Assert.Equal(f.Parent + "/reportConfigs/cfg1", raw!.Config!.Name); Assert.Equal("OPEN", raw.Config.State);
        Assert.Equal(Fixture.Data, raw.Check.DataRevision); Assert.Equal(CheckProgressState.Completed, (await f.Get()).Resource!.State);
        Assert.Equal(CheckProgressState.RecheckRequired, (await other.Get()).Resource!.State);
    }

    [Theory]
    [InlineData(false, "before-open")]
    [InlineData(true, "before-open")]
    [InlineData(false, "expired")]
    [InlineData(true, "expired")]
    [InlineData(false, "closed")]
    [InlineData(true, "closed")]
    public async Task Before_open_expiry_and_close_preserve_actual_check_state(bool completed, string variant)
    {
        await using var f = await Fixture.Create();
        await f.Execute(variant switch
        {
            "before-open" => "UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(hour,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'",
            "expired" => "UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'",
            _ => "UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND Stage='first'"
        });
        var before = await f.Facts(); var result = await f.Get(completed ? f.Name : f.Name.Replace("/c1", "/c2"));
        Assert.Equal(ReportCheckReadOutcome.Success, result.Outcome);
        Assert.Equal(completed ? CheckProgressState.Completed : CheckProgressState.Pending, result.Resource!.State);
        Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData("")]
    [InlineData("verificationPeriods/p1")]
    [InlineData("verificationPeriods/p1/schoolVerifications/s01")]
    [InlineData("verificationPeriods/p1/stages/second/internalChecks/c1")]
    public async Task Invalid_resource_rejected_before_machine_guard_or_sql_access(string name)
        => await Assert.ThrowsAsync<ArgumentException>(() => new SqlReportCheckReadRepository(Database(wrongMachine: true)).ReadAsync(name, default));

    [Fact]
    public async Task Precancelled_request_never_opens_database()
    {
        using var cancel = new CancellationTokenSource(); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SqlReportCheckReadRepository(Database(wrongMachine: true))
            .ReadAsync("verificationPeriods/p1/schoolVerifications/s01/reportChecks/c1", cancel.Token));
    }
    [Fact]
    public async Task Wrong_server_guard_failure_is_not_translated_as_known_absence()
    {
        await using var f = await Fixture.Create();
        await Assert.ThrowsAsync<InvalidOperationException>(() => new SqlReportCheckReadRepository(Database(wrongMachine: true)).ReadAsync(f.Name, default));
    }
    [Fact]
    public async Task Two_actual_timeouts_release_single_connection_pool_and_same_reader_recovers()
    {
        await using var f = await Fixture.Create(); var before = await f.Facts();
        var repo = new SqlReportCheckReadRepository(Database(timeout: true));
        await using (var c = await f.Db.OpenAsync())
        await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await Hold(c, t, f.Period, stage: true);
            try { for (var i = 0; i < 2; i++) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.ReadAsync(f.Name, default)); }
            finally { await t.RollbackAsync(); }
        }
        Assert.NotNull(await repo.ReadAsync(f.Name, default)); Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Cancellation_during_blocked_root_remains_cancellation_and_releases_reader_locks()
    {
        await using var f = await Fixture.Create(); var before = await f.Facts();
        var repo = new SqlReportCheckReadRepository(Database(singlePool: true));
        await using (var c = await f.Db.OpenAsync())
        await using (var t = (SqlTransaction)await c.BeginTransactionAsync())
        {
            await Hold(c, t, f.Period, stage: false); using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
            try { await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.ReadAsync(f.Name, cancel.Token)); }
            finally { await t.RollbackAsync(); }
        }
        Assert.NotNull(await repo.ReadAsync(f.Name, default)); Assert.Equal(before, await f.Facts()); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Atomic_writer_commit_or_rollback_yields_one_complete_revision(bool commit)
    {
        await using var f = await Fixture.Create();
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        await Hold(c, t, f.Period, stage: false);
        using var cmd = new SqlCommand("""
            INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,1,SYSUTCDATETIME(),N'set-v2');
            INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',2,'c1');
            UPDATE verification.SchoolVerification SET RequirementRevision=12,CurrentApplicabilityRevision=2 WHERE PeriodId=@p AND SchoolId='s01';
            UPDATE verification.ReportCheck SET DataRevision=N'new-data' WHERE PeriodId=@p AND SchoolId='s01' AND CheckId='c1';
            """, c, t);
        cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteNonQueryAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var read = f.Repo.ReadAsync(f.Name, timeout.Token);
        try
        {
            // Real uncommitted root/check/membership changes must not escape as dirty facts.
            Assert.NotSame(read, await Task.WhenAny(read, Task.Delay(100, timeout.Token)));
        }
        finally { if (commit) await t.CommitAsync(); else await t.RollbackAsync(); }
        var raw = (await read)!;
        Assert.Equal(commit ? 12 : 11, raw.Check.RequirementRevision);
        Assert.Equal(commit ? 2 : 1, raw.Applicability!.Revision);
        Assert.Equal(commit ? 1 : 2, raw.Applicability.ActualCount); Assert.Equal(raw.Applicability.ActualCount, raw.Applicability.ExpectedCount);
        Assert.Equal(commit ? "new-data" : Fixture.Data, raw.Check.DataRevision);
        Assert.Equal(Fixture.Data, raw.CurrentResponse!.DataRevision);
        Assert.Equal(commit ? CheckProgressState.RecheckRequired : CheckProgressState.Completed, (await f.Get()).Resource!.State);
        Assert.Equal(0, await f.Audits());
    }

    private static IsolatedSqlDatabase Database(bool timeout = false, bool singlePool = false, bool wrongMachine = false)
    {
        var s = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "");
        if (timeout || singlePool) { s.CommandTimeout = timeout ? 1 : 10; s.MaxPoolSize = 1; s.ConnectTimeout = 3; s.ApplicationName = "verification-check-read-fault-" + Guid.NewGuid().ToString("N"); }
        return new(s.ConnectionString, wrongMachine ? "wrong-machine" : Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
    }
    private static async Task Hold(SqlConnection c, SqlTransaction t, string period, bool stage)
    {
        using var cmd = new SqlCommand(stage
            ? "SELECT Stage FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND Stage='first'"
            : "SELECT RequirementRevision FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND SchoolId='s01'", c, t);
        cmd.Parameters.AddWithValue("@p", period); Assert.NotNull(await cmd.ExecuteScalarAsync());
    }

    private sealed class Fixture : IAsyncDisposable, IAccessGrantSource
    {
        public const string Data = "版:007 ' \"";
        public string Period { get; } = "fixture-check-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string School => Parent + "/schoolVerifications/s01";
        public string Name => School + "/reportChecks/c1";
        public IsolatedSqlDatabase Db { get; } = Database(); public SqlReportCheckReadRepository Repo { get; }
        public int AccessCalls; private string? allowedName;
        private Fixture() => Repo = new(Db);
        public static async Task<Fixture> Create(int total = 2)
        {
            var f = new Fixture(); await new SchemaMigrator(f.Db).ApplyAsync();
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
                  (@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),
                  (@p,'second',DATEADD(day,-2,SYSUTCDATETIME()),DATEADD(day,-1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc) VALUES(@p,'second','r1','second','CLOSED',SYSUTCDATETIME());
                INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@p,'s01',11),(@p,'s02',11);
                INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',1,@total,SYSUTCDATETIME(),N'set-v1'),(@p,'s02',1,@total,SYSUTCDATETIME(),N'set-v1');
                DECLARE @i int=1; WHILE @i<=@total BEGIN
                  DECLARE @check varchar(63)=CONCAT('c',@i), @report varchar(63)=CONCAT('r',@i), @config varchar(63)=CONCAT('cfg',@i);
                  INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,@config,@report,'first');
                  INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s01',@check,@report,@data),(@p,'s02',@check,@report,@data);
                  INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',1,@check),(@p,'s02',1,@check);
                  IF @i=1 BEGIN
                    INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
                    VALUES(@p,'s01',@check,1,@data,N'private-comment',N'fixture','11111111-1111-1111-1111-111111111111',N'private-actor'),
                          (@p,'s02',@check,1,@data,N'private-comment',N'fixture','11111111-1111-1111-1111-111111111111',N'private-actor');
                    UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId=@p AND CheckId=@check;
                  END; SET @i=@i+1;
                END;
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1 WHERE PeriodId=@p;
                """, ("@total", total), ("@data", Data)); return f;
        }
        public Task<ReportCheckReadResult> Get(string? name = null)
        {
            allowedName = name ?? Name;
            return new ReportCheckReadService(new(this), Repo, new(TimeSpan.FromMinutes(1)), TimeProvider.System)
                .GetAsync(new("fixture", Guid.Parse("11111111-1111-1111-1111-111111111111"), "fixture"), allowedName);
        }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); AccessCalls++;
            return Task.FromResult<AccessSnapshot?>(new(actor, true, [allowedName!.Split('/')[3]], [new(BusinessRole.School, VerificationOperation.ReadReportCheck, allowedName, true)]));
        }
        public async Task Execute(string sql, params (string Name, object Value)[] values)
        { await using var c = await Db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); foreach (var x in values) cmd.Parameters.AddWithValue(x.Name, x.Value); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql)
        { await using var c = await Db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); return await cmd.ExecuteScalarAsync(); }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        public async Task<string> Facts()
        {
            var rows = new List<string>();
            foreach (var table in new[] { "SchoolVerification", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "ReportConfig", "VerificationStage" })
                rows.Add((string)(await Scalar("SELECT * FROM verification.[" + table + "] WHERE PeriodId=@p FOR JSON PATH,INCLUDE_NULL_VALUES"))!);
            return string.Join("\n", rows);
        }
        public async ValueTask DisposeAsync() => await Execute("""
            DELETE verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p; DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p; DELETE verification.ReportCheck WHERE PeriodId=@p; DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;
            """);
    }
}
