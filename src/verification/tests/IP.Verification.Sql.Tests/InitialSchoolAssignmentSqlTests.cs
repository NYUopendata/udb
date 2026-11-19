using System.Data;
using System.Diagnostics;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Theory]
    [InlineData(3, 2)]
    [InlineData(150, 10)]
    public async Task Application_atomically_initializes_complete_roster_pending_checks_and_audit_without_fake_signature(int schools, int reports)
    {
        await using var f = await Fixture.Create(schools, reports);
        var result = await f.Service.InitializeAsync(f.Actor, f.Request);
        Assert.Equal(InitialSchoolAssignmentOutcome.Success, result.Outcome); var resource = result.Resource!;
        Assert.Equal(schools, resource.SchoolCount); Assert.Equal((schools - 1) * reports, resource.ReportCheckCount);
        Assert.Equal(1, resource.RosterRevision); Assert.Equal("source-v1", resource.SourceRevision);
        Assert.Equal(schools, await f.Count("SchoolVerification")); Assert.Equal((schools - 1) * reports, await f.Count("ReportCheck"));
        Assert.Equal(schools, await f.Count("SchoolApplicabilityRevision")); Assert.Equal((schools - 1) * reports, await f.Count("SchoolApplicabilityMember"));
        Assert.Equal(schools, await f.Count("PeriodSchoolRosterMember")); Assert.Equal(1, await f.Count("PeriodSchoolRosterRevision"));
        Assert.Equal(0, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
        Assert.Equal(0, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND (State<>'PENDING' OR ResponseRevision<>0 OR CurrentResponseRevision IS NOT NULL)"))!);
        Assert.Equal(0, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.SchoolVerification WHERE PeriodId=@p AND (RequirementRevision<>1 OR CurrentApplicabilityRevision<>1 OR CurrentSignatureEvidenceId IS NOT NULL)"))!);
        Assert.Equal("d:s001/007 ' \" 版", await f.Scalar("SELECT DataRevision FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r1'"));
        Assert.Equal("001", await f.Scalar("SELECT StatisticalCode FROM verification.PeriodSchoolRosterMember WHERE PeriodId=@p AND SchoolId='s001'"));
        Assert.Equal(f.Actor.Subject, await f.Scalar("SELECT ActorSubject FROM verification.AuditEvent WHERE ResourceName=@parent"));
        Assert.Equal(f.Actor.LegacyUserKey, await f.Scalar("SELECT LegacyUserKey FROM verification.AuditEvent WHERE ResourceName=@parent"));
        Assert.Equal(resource.ETag, "\"" + Convert.ToBase64String((byte[])(await f.Scalar("SELECT Version FROM verification.PeriodSchoolRoster WHERE PeriodId=@p"))!) + "\"");
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
        var reader = new SqlSchoolProgressReadRepository(f.Db, new UnconfiguredSignatureEvidenceVerifier());
        var known = await reader.ReadAsync(f.SchoolName(schools), default);
        Assert.Equal(SchoolProgressState.NoChecksRequired, SchoolProgress.Evaluate(known!.Facts).State);
        var pending = await reader.ReadAsync(f.SchoolName(1), default);
        Assert.Equal(reports, pending!.Facts.Reports!.Count); Assert.All(pending.Facts.Reports, r => Assert.Equal(CheckProgressState.Pending, r.State));
        Assert.Equal(SchoolProgressState.NotStarted, SchoolProgress.Evaluate(pending.Facts).State);
        Assert.Equal(new SignatureProgressFact(f.SchoolName(1), 1, null), pending.Facts.Signature);
    }

    [Fact]
    public async Task Explicit_zero_school_roster_is_committed_and_replayed_without_invented_schools()
    {
        await using var f = await Fixture.Create(0); var write = f.Write();
        var first = await f.Repo.CreateAsync(f.Actor, write, default);
        Assert.Equal(InitialSchoolAssignmentStatus.Committed, first.Status); Assert.Equal(0, first.Resource!.SchoolCount);
        Assert.Equal(0, await f.Count("SchoolVerification")); Assert.Equal(1, await f.Count("PeriodSchoolRosterRevision"));
        Assert.Equal(first.Resource, (await f.Repo.FindReplayAsync(f.Actor, f.Request, default))!.Resource);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Concurrent_requests_produce_one_initialization_and_no_duplicate_history(bool sameRequest)
    {
        await using var f = await Fixture.Create(); var write = f.Write();
        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(i => f.Repo.CreateAsync(f.Actor,
            sameRequest ? write : write with { Request = f.Request with { RequestId = Guid.NewGuid() } }, default)));
        Assert.Single(results, x => x.Status == InitialSchoolAssignmentStatus.Committed);
        Assert.Equal(5, results.Count(x => x.Status == (sameRequest ? InitialSchoolAssignmentStatus.Replayed : InitialSchoolAssignmentStatus.AlreadyInitialized)));
        if (sameRequest) Assert.Single(results.Select(x => x.Resource).Distinct());
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts()); Assert.Equal(3, await f.Count("SchoolVerification"));
    }

    [Fact]
    public async Task No_request_id_still_protects_existing_state_and_other_period_is_independent()
    {
        await using var f = await Fixture.Create(); await using var other = await Fixture.Create();
        var write = f.Write() with { Request = f.Request with { RequestId = null } };
        var results = await Task.WhenAll(f.Repo.CreateAsync(f.Actor, write, default), other.Repo.CreateAsync(other.Actor, other.Write(), default));
        Assert.All(results, x => Assert.Equal(InitialSchoolAssignmentStatus.Committed, x.Status));
        Assert.Equal(InitialSchoolAssignmentStatus.AlreadyInitialized, (await f.Repo.CreateAsync(f.Actor, write, default)).Status);
        Assert.Equal(0, await f.Receipts()); Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Receipt_is_historical_scoped_and_survives_changed_source_and_removed_stage()
    {
        await using var f = await Fixture.Create(); var first = await f.Service.InitializeAsync(f.Actor, f.Request);
        f.SourceUnavailable = true;
        await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;");
        var replay = await f.Service.InitializeAsync(f.Actor, f.Request);
        Assert.Equal(first.Resource, replay.Resource); Assert.Equal(1, f.SourceCalls);
        Assert.Equal(first.Resource, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Resource);
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor with { Subject = Guid.NewGuid() }, f.Request, default));
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor with { Issuer = "other" }, f.Request, default));
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor, f.Request with { Parent = "verificationPeriods/other" }, default));
        f.Allowed = false;
        Assert.Equal(InitialSchoolAssignmentOutcome.Denied, (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome);
        Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Expired_receipt_never_allows_reinitialization()
    {
        await using var f = await Fixture.Create(); await f.Repo.CreateAsync(f.Actor, f.Write(), default);
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE ResourceName=@parent");
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor, f.Request, default));
        Assert.Equal(InitialSchoolAssignmentStatus.AlreadyInitialized, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(1, await f.Audits());
    }

    [Theory]
    [InlineData("school")]
    [InlineData("unknown-roster")]
    [InlineData("historical-audit")]
    public async Task Existing_partial_or_historical_facts_are_preserved(string kind)
    {
        await using var f = await Fixture.Create();
        await f.Execute(kind switch
        {
            "school" => "INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@p,'existing',7)",
            "unknown-roster" => "INSERT verification.PeriodSchoolRoster(PeriodId) VALUES(@p)",
            _ => "INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,AfterVersion,RequestId) VALUES(NEWID(),'old',NEWID(),'old','InitializeSchoolAssignments',@parent,0x0000000000000001,NEWID())"
        });
        var before = await f.Facts();
        Assert.Equal(InitialSchoolAssignmentStatus.AlreadyInitialized, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(before, await f.Facts());
    }

    [Theory]
    [InlineData("stage-missing", InitialSchoolAssignmentStatus.StageMissing)]
    [InlineData("stage-expired", InitialSchoolAssignmentStatus.PeriodEnded)]
    [InlineData("stage-version", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("config-missing", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("config-closed", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("config-version", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("config-report", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("second-config", InitialSchoolAssignmentStatus.ConfigurationChanged)]
    [InlineData("source-old", InitialSchoolAssignmentStatus.SourceExpired)]
    [InlineData("source-future", InitialSchoolAssignmentStatus.SourceExpired)]
    public async Task Transaction_preconditions_protect_deadline_and_first_stage_configuration(string kind, InitialSchoolAssignmentStatus status)
    {
        await using var f = await Fixture.Create(); var write = f.Write();
        if (kind == "stage-missing") await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@p AND Stage='first'; DELETE verification.VerificationStage WHERE PeriodId=@p AND Stage='first'");
        if (kind == "stage-expired")
        {
            await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
            await f.RefreshPlan(); write = f.Write();
        }
        if (kind == "stage-version") await f.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        if (kind == "config-missing") await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@p AND ConfigId='c1'");
        if (kind == "config-closed") await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND ConfigId='c1'");
        if (kind == "config-version") await f.Execute("UPDATE verification.ReportConfig SET ReportId=ReportId WHERE PeriodId=@p AND ConfigId='c1'");
        if (kind == "config-report") await f.Execute("UPDATE verification.ReportConfig SET ReportId='other' WHERE PeriodId=@p AND ConfigId='c1'");
        if (kind == "second-config") write = write with { Plan = write.Plan with { Schools = write.Plan.Schools.Select(s => s with { Reports = s.Reports.Select(r => r.ReportId == "r1" ? r with { ReportConfigName = f.Parent + "/reportConfigs/second" } : r).ToArray() }).ToArray() } };
        if (kind.StartsWith("source-", StringComparison.Ordinal)) write = write with { Plan = write.Plan with { ObservedAt = DateTimeOffset.UtcNow.AddHours(kind == "source-old" ? -1 : 1) } };
        Assert.Equal(status, (await f.Repo.CreateAsync(f.Actor, write, default)).Status); await f.AssertNoWrites();
    }

    [Fact]
    public async Task Initialization_before_open_does_not_open_period_or_touch_second_stage()
    {
        await using var f = await Fixture.Create(); var second = (byte[])(await f.Scalar("SELECT Version FROM verification.ReportConfig WHERE PeriodId=@p AND ConfigId='second'"))!;
        await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        await f.RefreshPlan(); Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(second, (byte[])(await f.Scalar("SELECT Version FROM verification.ReportConfig WHERE PeriodId=@p AND ConfigId='second'"))!);
        Assert.Equal(1, (int)(await f.Scalar("SELECT COUNT(*) FROM verification.VerificationStage WHERE PeriodId=@p AND Stage='first' AND OpenTimeUtc>SYSUTCDATETIME()"))!);
    }

    [Theory]
    [InlineData("SchoolVerification")]
    [InlineData("ReportCheck")]
    [InlineData("SchoolApplicabilityMember")]
    [InlineData("PeriodSchoolRosterMember")]
    [InlineData("AuditEvent")]
    [InlineData("IdempotencyRecord")]
    public async Task Failure_at_each_write_boundary_rolls_back_everything_and_same_request_recovers(string table)
    {
        await using var f = await Fixture.Create();
        await f.Execute($"CREATE TRIGGER verification.wi07_initial_fault ON verification.[{table}] AFTER INSERT AS BEGIN THROW 51022,'Synthetic initialization fault',1; END");
        try { var e = await Assert.ThrowsAsync<SqlException>(() => f.Repo.CreateAsync(f.Actor, f.Write(), default)); Assert.Equal(51022, e.Number); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_initial_fault"); }
        await f.AssertNoWrites();
        Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Waiting_for_stage_lock_rechecks_database_deadline_and_source_age(bool deadline)
    {
        await using var f = await Fixture.Create();
        if (deadline) { await f.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,2,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'"); await f.RefreshPlan(); }
        var write = f.Write() with { MaximumSourceAge = deadline ? TimeSpan.FromMinutes(5) : TimeSpan.FromSeconds(1) };
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HoldStage(c, t, f.Period);
        var pending = f.Repo.CreateAsync(f.Actor, write, default); await Task.Delay(200); Assert.False(pending.IsCompleted);
        await Task.Delay(deadline ? 2200 : 1100); await t.RollbackAsync();
        Assert.Equal(deadline ? InitialSchoolAssignmentStatus.PeriodEnded : InitialSchoolAssignmentStatus.SourceExpired, (await pending).Status);
        await f.AssertNoWrites();
    }

    [Fact]
    public async Task Source_expiring_during_insert_rolls_back_all_rows_before_commit()
    {
        await using var f = await Fixture.Create();
        await f.Execute("CREATE TRIGGER verification.wi07_initial_delay ON verification.IdempotencyRecord AFTER INSERT AS BEGIN WAITFOR DELAY '00:00:02'; END");
        await f.RefreshPlan(); var timer = Stopwatch.StartNew();
        try { Assert.Equal(InitialSchoolAssignmentStatus.SourceExpired, (await f.Repo.CreateAsync(f.Actor, f.Write() with { MaximumSourceAge = TimeSpan.FromSeconds(1) }, default)).Status); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_initial_delay"); }
        Assert.True(timer.Elapsed >= TimeSpan.FromSeconds(1.8)); await f.AssertNoWrites();
        await f.RefreshPlan(); Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), default)).Status);
    }

    [Fact]
    public async Task Cancellation_and_two_real_sql_timeouts_release_locks_and_pool_then_recover()
    {
        await using var f = await Fixture.Create();
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!) { CommandTimeout = 1, ConnectTimeout = 3, MaxPoolSize = 1, ApplicationName = "verification-initial-fault-test" };
        var repo = new SqlInitialSchoolAssignmentRepository(new(settings.ConnectionString, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!), TimeSpan.FromMinutes(5));
        for (var i = 0; i < 3; i++)
        {
            await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync(); await HoldStage(c, t, f.Period);
            using var token = new CancellationTokenSource(); var pending = repo.CreateAsync(f.Actor, f.Write(), token.Token);
            await Task.Delay(200); Assert.False(pending.IsCompleted);
            if (i == 0) { token.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending); }
            else await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => pending);
            await t.RollbackAsync(); await f.AssertNoWrites();
        }
        Assert.Equal(InitialSchoolAssignmentStatus.Committed, (await repo.CreateAsync(f.Actor, f.Write(), default)).Status);
    }

    [Theory]
    [InlineData("actor")]
    [InlineData("parent")]
    [InlineData("id")]
    [InlineData("plan")]
    [InlineData("age")]
    [InlineData("data")]
    public async Task Direct_repository_boundary_rejects_invalid_inputs_before_sql(string issue)
    {
        await using var f = await Fixture.Create(); var write = f.Write(); var actor = f.Actor;
        switch (issue)
        {
            case "actor": actor = actor with { Subject = Guid.Empty }; break;
            case "parent": write = write with { Request = f.Request with { Parent = f.SchoolName(1) } }; break;
            case "id": write = write with { Request = f.Request with { RequestId = Guid.Empty } }; break;
            case "plan": write = write with { Plan = write.Plan with { ExpectedSchoolCount = 100 } }; break;
            case "age": write = write with { MaximumSourceAge = TimeSpan.Zero }; break;
            case "data": write = write with { Plan = write.Plan with { Schools = [write.Plan.Schools[0] with { Reports = [write.Plan.Schools[0].Reports[0] with { DataRevision = "\t" }] }] } }; break;
        }
        await Assert.ThrowsAnyAsync<ArgumentException>(() => f.Repo.CreateAsync(actor, write, default)); await f.AssertNoWrites();
    }

    [Fact]
    public async Task Receipt_integrity_failure_is_not_replayed_or_overwritten()
    {
        await using var f = await Fixture.Create(); await f.Repo.CreateAsync(f.Actor, f.Write(), default);
        await f.Execute("UPDATE verification.IdempotencyRecord SET PayloadHash=0x0000000000000000000000000000000000000000000000000000000000000000 WHERE ResourceName=@parent");
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Repo.FindReplayAsync(f.Actor, f.Request, default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Repo.CreateAsync(f.Actor, f.Write(), default));
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    private static async Task HoldStage(SqlConnection c, SqlTransaction t, string period)
    {
        using var cmd = new SqlCommand("SELECT Version FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND Stage='first'", c, t);
        cmd.Parameters.AddWithValue("@p", period); await cmd.ExecuteScalarAsync();
    }
    private sealed class Fixture : IInitialSchoolAssignmentSource, IAccessGrantSource, IAsyncDisposable
    {
        public IsolatedSqlDatabase Db { get; }
        public string Period { get; } = "fixture-init-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string SchoolName(int n) => Parent + "/schoolVerifications/s" + n.ToString("000");
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "fixture-admin");
        public InitializeSchoolAssignments Request { get; }
        public InitialSchoolAssignmentPlan Plan { get; private set; } = null!;
        public SqlInitialSchoolAssignmentRepository Repo { get; }
        public InitialSchoolAssignmentService Service => new(new(this), this, Repo, new(TimeSpan.FromMinutes(5)), TimeProvider.System);
        public bool Allowed = true, SourceUnavailable; public int SourceCalls;
        private readonly int schoolCount;
        private Fixture(IsolatedSqlDatabase db, int schools) { Db = db; schoolCount = schools; Request = new(Parent, Guid.NewGuid()); Repo = new(db, TimeSpan.FromMinutes(5)); }
        public static async Task<Fixture> Create(int schools = 3, int reports = 2)
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db, schools);
            await f.Execute("INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),(@p,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())); INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'second','r1','second')");
            for (var i = 1; i <= reports; i++) await f.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,@c,@r,'first')", new("@c", "c" + i), new("@r", "r" + i));
            await f.RefreshPlan(); return f;
        }
        public async Task RefreshPlan()
        {
            var reports = new List<InitialReportAssignment>();
            await using var c = await Db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT ConfigId,ReportId,Version FROM verification.ReportConfig WHERE PeriodId=@p AND Stage='first' ORDER BY ConfigId"; cmd.Parameters.AddWithValue("@p", Period);
            await using (var r = await cmd.ExecuteReaderAsync()) while (await r.ReadAsync()) reports.Add(new(Parent + "/reportConfigs/" + r.GetString(0), "\"" + Convert.ToBase64String((byte[])r[2]) + "\"", r.GetString(1), "initial"));
            var stage = (byte[])(await Scalar("SELECT Version FROM verification.VerificationStage WHERE PeriodId=@p AND Stage='first'"))!;
            var now = new DateTimeOffset(DateTime.SpecifyKind((DateTime)(await Scalar("SELECT SYSUTCDATETIME()"))!, DateTimeKind.Utc));
            Plan = new(Parent, "source-v1", now.AddMilliseconds(-100), "\"" + Convert.ToBase64String(stage) + "\"", schoolCount,
                Enumerable.Range(1, schoolCount).Select(i => new InitialSchoolAssignment(SchoolName(i), "001", i == schoolCount ? 0 : reports.Count,
                    i == schoolCount ? [] : reports.Select(r => r with { DataRevision = "d:s" + i.ToString("000") + "/007 ' \" 版" }).ToArray())).ToArray());
        }
        public InitialSchoolAssignmentWrite Write() => new(Request, Plan, TimeSpan.FromMinutes(5));
        public Task<InitialSchoolAssignmentPlan?> ReadAsync(string parent, CancellationToken ct)
        { SourceCalls++; if (SourceUnavailable) throw new InitialSchoolAssignmentSourceUnavailableException(); return Task.FromResult<InitialSchoolAssignmentPlan?>(Plan); }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct) => Task.FromResult<AccessSnapshot?>(new(actor, true, [], Allowed ? [new(BusinessRole.SystemAdministrator, VerificationOperation.InitializeSchoolAssignments, Parent, true)] : []));
        public async Task Execute(string sql, params SqlParameter[] parameters)
        { await using var c = await Db.OpenAsync(); using var cmd = new SqlCommand(sql, c); Bind(cmd, parameters); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql)
        { await using var c = await Db.OpenAsync(); using var cmd = new SqlCommand(sql, c); Bind(cmd, []); return await cmd.ExecuteScalarAsync(); }
        private void Bind(SqlCommand c, SqlParameter[] p)
        {
            if (c.CommandText.Contains("@p", StringComparison.Ordinal)) c.Parameters.AddWithValue("@p", Period);
            if (c.CommandText.Contains("@parent", StringComparison.Ordinal)) c.Parameters.AddWithValue("@parent", Parent);
            c.Parameters.AddRange(p);
        }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName=@parent"))!;
        public async Task<int> Receipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName=@parent"))!;
        public async Task<string> Facts() => (string)(await Scalar("SELECT (SELECT * FROM verification.SchoolVerification WHERE PeriodId=@p FOR JSON PATH) Schools,(SELECT * FROM verification.PeriodSchoolRoster WHERE PeriodId=@p FOR JSON PATH) Roster,(SELECT * FROM verification.AuditEvent WHERE ResourceName=@parent FOR JSON PATH) Audit FOR JSON PATH"))!;
        public async Task AssertNoWrites()
        {
            foreach (var table in new[] { "SchoolVerification", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "PeriodSchoolRoster", "PeriodSchoolRosterRevision", "PeriodSchoolRosterMember" }) Assert.Equal(0, await Count(table));
            Assert.Equal(0, await Audits()); Assert.Equal(0, await Receipts());
        }
        public async ValueTask DisposeAsync() => await Execute("""
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            DELETE verification.SchoolApplicabilityChange WHERE PeriodId=@p;
            UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p;
            DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p;
            DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId=@p;
            DELETE verification.PeriodSchoolRoster WHERE PeriodId=@p;
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p;
            DELETE verification.ReportCheck WHERE PeriodId=@p;
            DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p;
            DELETE verification.VerificationStage WHERE PeriodId=@p;
            DELETE verification.AuditEvent WHERE ResourceName=@parent OR ResourceName LIKE @parent+'/%';
            DELETE verification.IdempotencyRecord WHERE ResourceName=@parent OR ResourceName LIKE @parent+'/%';
            COMMIT;
            """);
    }
}
