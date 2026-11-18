using System.Text;
using System.Text.Json;
using IP.Verification.Api.Controllers;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReportConfigUpdateSqlTests
{
    [Theory]
    [InlineData("first", false, false)]
    [InlineData("first", false, true)]
    [InlineData("first", true, false)]
    [InlineData("first", true, true)]
    [InlineData("second", false, false)]
    [InlineData("second", false, true)]
    [InlineData("second", true, false)]
    [InlineData("second", true, true)]
    public async Task Update_changes_only_order_time_version_with_actor_audit_and_consistent_reads(string stage, bool closed, bool known)
    {
        await using var f = await Fixture.Create(stage, closed, known); var old = await f.Current(); var untouched = await f.Untouched();
        // Display-only changes are independent of school operation eligibility.
        await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc='2020-01-01',CloseTimeUtc='2021-01-01' WHERE PeriodId=@p");
        var stages = await f.Json("SELECT * FROM verification.VerificationStage WHERE PeriodId=@p ORDER BY Stage FOR JSON PATH");
        var result = await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, -17, "r1", stage));
        Assert.Equal(ConfigUpdateStatus.Updated, result.Status); var updated = result.Resource!;
        Assert.NotNull(updated.UpdateTime); Assert.NotEqual(old.ETag, updated.ETag);
        Assert.Equal(old with { DisplayOrder = -17, ETag = updated.ETag, UpdateTime = updated.UpdateTime }, updated);
        Assert.Equal(untouched, await f.Untouched()); Assert.Equal(stages, await f.Json("SELECT * FROM verification.VerificationStage WHERE PeriodId=@p ORDER BY Stage FOR JSON PATH"));
        await f.AssertReads(updated);
        if (stage == "first") Assert.Equal(updated, (await new SqlReportCheckReadRepository(f.Database).ReadAsync(f.Parent + "/schoolVerifications/s01/reportChecks/c1", default))!.Config);
        using var audit = JsonDocument.Parse(await f.Json("SELECT ActorIssuer,ActorSubject,LegacyUserKey,Operation,BeforeVersion,AfterVersion,Reason,OccurredAtUtc FROM verification.AuditEvent WHERE ResourceName=@name FOR JSON PATH"));
        var entry = Assert.Single(audit.RootElement.EnumerateArray()); Assert.Equal(f.Actor.Issuer, entry.GetProperty("ActorIssuer").GetString());
        Assert.Equal(f.Actor.Subject, entry.GetProperty("ActorSubject").GetGuid()); Assert.Equal(f.Actor.LegacyUserKey, entry.GetProperty("LegacyUserKey").GetString());
        Assert.Equal("UpdateReportConfig", entry.GetProperty("Operation").GetString()); Assert.Equal(old.ETag[1..^1], entry.GetProperty("BeforeVersion").GetString());
        Assert.Equal(updated.ETag[1..^1], entry.GetProperty("AfterVersion").GetString());
        using var reason = JsonDocument.Parse(entry.GetProperty("Reason").GetString()!);
        Assert.Equal(old.DisplayOrder, reason.RootElement.GetProperty("oldDisplayOrder").ValueKind == JsonValueKind.Null ? (int?)null : reason.RootElement.GetProperty("oldDisplayOrder").GetInt32());
        Assert.Equal(-17, reason.RootElement.GetProperty("newDisplayOrder").GetInt32());
        Assert.Equal(updated.UpdateTime!.Value.UtcDateTime, entry.GetProperty("OccurredAtUtc").GetDateTime());
        Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName=@name"));
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(true, 5)]
    [InlineData(false, null)]
    public async Task Noop_preserves_entire_config_version_time_and_audit(bool known, int? order)
    {
        await using var f = await Fixture.Create(known: known);
        if (known) await f.Execute("UPDATE verification.ReportConfig SET UpdatedAtUtc='2022-01-01' WHERE PeriodId=@p AND ConfigId='c1'");
        var old = await f.Current(); var before = await f.All();
        var result = await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, order, "r1", "first"));
        Assert.Equal(ConfigUpdateStatus.Unchanged, result.Status); Assert.Equal(old, result.Resource); Assert.Equal(before, await f.All());
    }

    [Theory]
    [InlineData(null)]
    [InlineData(7)]
    [InlineData(8)]
    public async Task Stale_etag_is_rejected_even_for_noop_or_equal_value(int? order)
    {
        await using var f = await Fixture.Create(); var old = await f.Current(); await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 7, null, null)); var before = await f.All();
        Assert.Equal(ConfigUpdateStatus.VersionConflict, (await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, order, null, null))).Status); Assert.Equal(before, await f.All());
    }

    [Theory]
    [InlineData("r2", "first", null)]
    [InlineData("r1", "second", null)]
    [InlineData("r2", "first", 17)]
    [InlineData("r1", "second", 17)]
    public async Task Immutable_assertions_are_checked_under_lock_even_without_a_mutation(string report, string stage, int? order)
    {
        await using var f = await Fixture.Create(); var old = await f.Current(); var before = await f.All();
        Assert.Equal(ConfigUpdateStatus.ImmutableConflict, (await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, order, report, stage))).Status); Assert.Equal(before, await f.All());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_target_does_not_adopt_same_config_from_another_period(bool period)
    {
        await using var f = await Fixture.Create(); var before = await f.All(); var old = await f.Current();
        var name = period ? "verificationPeriods/missing/reportConfigs/c1" : f.Parent + "/reportConfigs/missing";
        Assert.Equal(ConfigUpdateStatus.NotFound, (await f.Repo.UpdateAsync(f.Actor, new(name, old.ETag, 1, null, null))).Status); Assert.Equal(before, await f.All());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Concurrent_same_version_writers_have_one_commit_and_one_conflict(bool sameValue)
    {
        await using var f = await Fixture.Create(); var old = await f.Current();
        var results = await Task.WhenAll(f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null)), f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, sameValue ? 9 : 10, null, null)));
        Assert.Single(results, x => x.Status == ConfigUpdateStatus.Updated); Assert.Single(results, x => x.Status == ConfigUpdateStatus.VersionConflict);
        Assert.Equal(1, await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName=@name"));
        Assert.Equal(results.Single(x => x.Status == ConfigUpdateStatus.Updated).Resource, await f.Current());
    }

    [Theory]
    [InlineData("update")]
    [InlineData("audit")]
    public async Task Mutation_or_audit_fault_rolls_back_version_time_and_audit_then_retry_succeeds(string fault)
    {
        await using var f = await Fixture.Create(); var old = await f.Current(); var before = await f.All();
        var ddl = fault == "update"
            ? "ALTER TABLE verification.ReportConfig ADD CONSTRAINT CK_Update_SyntheticFault CHECK(DisplayOrder<>9)"
            : "CREATE TRIGGER verification.wi07_update_fault ON verification.AuditEvent AFTER INSERT AS BEGIN THROW 51032,'Synthetic audit fault',1; END";
        await f.Execute(ddl);
        try { Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null)))).Errors.Cast<SqlError>(), x => x.Number == (fault == "update" ? 547 : 51032)); }
        finally { await f.Execute(fault == "update" ? "ALTER TABLE verification.ReportConfig DROP CONSTRAINT CK_Update_SyntheticFault" : "DROP TRIGGER verification.wi07_update_fault"); }
        Assert.Equal(before, await f.All()); Assert.Equal(ConfigUpdateStatus.Updated, (await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null))).Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Cancel_or_timeout_while_waiting_for_stage_has_no_write_and_can_recover(bool timeout)
    {
        await using var f = await Fixture.Create(); var old = await f.Current(); var before = await f.All();
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")) { CommandTimeout = timeout ? 1 : 30 };
        var db = new IsolatedSqlDatabase(settings.ConnectionString, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!); var repo = new SqlReportConfigUpdateRepository(db);
        await using var c = await f.Database.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var hold = c.CreateCommand())
        { hold.Transaction = t; hold.CommandText = "SELECT Stage FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND Stage='first'"; hold.Parameters.AddWithValue("@p", f.Period); await hold.ExecuteScalarAsync(); }
        using var cancellation = new CancellationTokenSource(); if (!timeout) cancellation.CancelAfter(TimeSpan.FromMilliseconds(300));
        try
        {
            if (timeout) await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null), cancellation.Token));
            else await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null), cancellation.Token));
        }
        finally { await t.RollbackAsync(); }
        Assert.Equal(before, await f.All()); Assert.Equal(ConfigUpdateStatus.Updated, (await repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null))).Status);
    }

    [Fact]
    public async Task Cancellation_after_observed_uncommitted_update_rolls_back_time_version_and_audit()
    {
        await using var f = await Fixture.Create(); var old = await f.Current(); var before = await f.All();
        await using var c = await f.Database.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var hold = c.CreateCommand())
        { hold.Transaction = t; hold.CommandText = "SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)"; await hold.ExecuteScalarAsync(); }
        using var cancellation = new CancellationTokenSource();
        var pending = f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null), cancellation.Token);
        try
        {
            // Isolated test observation only: prove UPDATE occurred before cancelling the blocked audit.
            var limit = DateTime.UtcNow.AddSeconds(10); var observed = false;
            while (DateTime.UtcNow < limit && !pending.IsCompleted)
            {
                if (Equals(9, await f.Scalar("SELECT DisplayOrder FROM verification.ReportConfig WITH(READUNCOMMITTED) WHERE PeriodId=@p AND ConfigId='c1'"))) { observed = true; break; }
                await Task.Delay(10);
            }
            Assert.True(observed, "Did not observe the uncommitted order change before audit.");
            cancellation.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        }
        finally
        {
            cancellation.Cancel(); await t.RollbackAsync();
            try { await pending; } catch (OperationCanceledException) { }
        }
        Assert.Equal(before, await f.All());
        Assert.Equal(ConfigUpdateStatus.Updated, (await f.Repo.UpdateAsync(f.Actor, new(f.Name, old.ETag, 9, null, null))).Status);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("etag")]
    [InlineData("report")]
    [InlineData("stage")]
    [InlineData("issuer")]
    [InlineData("subject")]
    [InlineData("user")]
    [InlineData("cancel")]
    public async Task Invalid_or_cancelled_request_is_rejected_before_opening_wrong_machine(string variant)
    {
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, "wrong-machine"); var repo = new SqlReportConfigUpdateRepository(db);
        var actor = new VerificationActor("issuer", Guid.NewGuid(), "user"); var request = new ReportConfigUpdateWrite("verificationPeriods/p1/reportConfigs/c1", "\"AAAAAAAAAAE=\"", 9, null, null);
        request = variant switch { "name" => request with { Name = "bad" }, "etag" => request with { ETag = "bad" }, "report" => request with { ExpectedReportId = "BAD" }, "stage" => request with { ExpectedSection = "third" }, _ => request };
        actor = variant switch { "issuer" => actor with { Issuer = " " }, "subject" => actor with { Subject = Guid.Empty }, "user" => actor with { LegacyUserKey = " " }, _ => actor };
        if (variant == "cancel") await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.UpdateAsync(actor, request, new CancellationToken(true)));
        else await Assert.ThrowsAnyAsync<ArgumentException>(() => repo.UpdateAsync(actor, request));
    }

    [Fact]
    public async Task Create_update_close_and_reads_share_true_times_while_replays_remain_historical()
    {
        await using var f = await Fixture.Create(); var create = new ReportConfigCreationWrite(f.Parent + "/reportConfigs/c3", "r3", "first", 1, Guid.NewGuid());
        var creator = new SqlReportConfigCreationRepository(f.Database, TimeSpan.FromMinutes(5));
        var original = (await creator.CreateAsync(f.Actor, create, "v1", default)).Resource!; Assert.NotNull(original.UpdateTime); Assert.Equal(original.CreateTime, original.UpdateTime); await f.AssertReads(original);
        var updated = (await f.Repo.UpdateAsync(f.Actor, new(original.Name, original.ETag, 19, null, null))).Resource!;
        Assert.True(updated.UpdateTime >= original.UpdateTime); await f.AssertReads(updated);
        Assert.Equal(original, (await creator.FindReplayAsync(f.Actor, create, default))!.Resource);
        Assert.Equal(updated, (await creator.CreateAsync(f.Actor, create with { RequestId = null }, "v2", default)).Resource);
        var close = new CloseReportConfig(updated.Name, updated.ETag, "close", Guid.NewGuid());
        var closed = (await f.Read.CloseAsync(f.Actor, close)).Response!.Config;
        Assert.Equal(closed.ClosedAt, closed.UpdateTime); Assert.Equal(original.CreateTime, closed.CreateTime); await f.AssertReads(closed);
        var afterClose = (await f.Repo.UpdateAsync(f.Actor, new(closed.Name, closed.ETag, 29, null, null))).Resource!;
        Assert.Equal(closed.ClosedAt, afterClose.ClosedAt); Assert.True(afterClose.UpdateTime >= closed.UpdateTime); await f.AssertReads(afterClose);
        Assert.Equal(closed, (await f.Read.CloseAsync(f.Actor, close)).Response!.Config);
        Assert.Equal(original, (await creator.FindReplayAsync(f.Actor, create, default))!.Resource);
        // Older receipts did not serialize the new nullable field. Deserialization must stay compatible.
        await f.Execute("UPDATE verification.IdempotencyRecord SET ResponseJson=JSON_MODIFY(ResponseJson,'$.UpdateTime',NULL) WHERE Operation='CreateReportConfig' AND ResourceName=@parent");
        Assert.Equal(original with { UpdateTime = null }, (await creator.FindReplayAsync(f.Actor, create, default))!.Resource);
        await f.Execute("UPDATE verification.IdempotencyRecord SET ResponseJson=JSON_MODIFY(ResponseJson,'$.Config.UpdateTime',NULL) WHERE Operation='CloseReportConfig' AND ResourceName=@parent+'/reportConfigs/c3'");
        Assert.Equal(closed with { UpdateTime = null }, (await f.Read.CloseAsync(f.Actor, close)).Response!.Config);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public IsolatedSqlDatabase Database { get; }
        public string Period { get; } = "fixture-update-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string Name => Parent + "/reportConfigs/c1";
        public VerificationActor Actor { get; } = new("issuer", Guid.NewGuid(), "real-user");
        public SqlReportConfigUpdateRepository Repo { get; }
        public SqlReportConfigRepository Read { get; }
        private Fixture(IsolatedSqlDatabase db) { Database = db; Repo = new(db); Read = new(db, TimeSpan.FromMinutes(5)); }
        public static async Task<Fixture> Create(string stage = "first", bool closed = false, bool known = true)
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE")!);
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
                (@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),(@p,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),(@p+'-other','first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'c2','r2','first'),(@p+'-other','c1','r1','first');
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,DisplayOrder,CreatedAtUtc,CatalogRevision)
                VALUES(@p,'c1','r1',@stage,CASE WHEN @closed=1 THEN 'CLOSED' ELSE 'OPEN' END,CASE WHEN @closed=1 THEN CONVERT(datetime2,'2021-01-01') END,CASE WHEN @known=1 THEN 5 END,CASE WHEN @known=1 THEN CONVERT(datetime2,'2020-01-01') END,CASE WHEN @known=1 THEN N'old-catalog' END);
                INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@p,'s01');
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s01','c1','r1',N'd1');
                INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
                VALUES(@p,'s01','c1',1,N'd1',N'保留',N'fixture','11111111-1111-1111-1111-111111111111',N'user');
                UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId=@p;
                INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',1,1,SYSUTCDATETIME(),N'v1');
                INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',1,'c1');
                INSERT verification.SchoolSignatureEvidence VALUES(@p,'s01','11111111-1111-1111-1111-111111111111',1,1,N'synthetic-file',SYSUTCDATETIME(),N'v1');
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId=@p;
                """, new("@stage", stage), new("@closed", closed), new("@known", known));
            return f;
        }
        public async Task<ReportConfigSnapshot> Current() => (await Read.ReadAsync(Name))!;
        public async Task AssertReads(ReportConfigSnapshot expected)
        {
            Assert.Equal(expected, await Read.ReadAsync(expected.Name));
            Assert.Equal(expected, Assert.Single(await new SqlConfigurationListRepository(Database).ReadConfigsAsync(Parent, [expected.Name], default)));
            Assert.Equal(expected.UpdateTime ?? expected.ClosedAt ?? expected.CreateTime, ReportConfigResource.From(expected).UpdateTime);
        }
        public async Task<string> Untouched()
        {
            var result = new StringBuilder(await Json("SELECT * FROM verification.ReportConfig WHERE (PeriodId=@p AND ConfigId<>'c1') OR PeriodId=@p+'-other' ORDER BY PeriodId,ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES"));
            foreach (var table in new[] { "SchoolVerification", "ReportCheck", "CheckResponseHistory", "SchoolApplicabilityRevision", "SchoolApplicabilityMember", "SchoolSignatureEvidence", "PeriodSchoolRoster", "PeriodSchoolRosterRevision", "PeriodSchoolRosterMember" })
                result.AppendLine(await Json($"SELECT * FROM verification.[{table}] WHERE PeriodId=@p ORDER BY 1,2 FOR JSON PATH,INCLUDE_NULL_VALUES"));
            return result.ToString();
        }
        public async Task<string> All() => await Untouched() + await Json("SELECT * FROM verification.ReportConfig WHERE PeriodId=@p ORDER BY ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES") + await Json("SELECT * FROM verification.AuditEvent WHERE ResourceName LIKE @parent+'/%' ORDER BY AuditId FOR JSON PATH,INCLUDE_NULL_VALUES");
        private SqlCommand Command(SqlConnection c, string sql, SqlParameter[] parameters)
        {
            var cmd = c.CreateCommand(); cmd.CommandText = sql;
            if (sql.Contains("@p", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@p", Period);
            if (sql.Contains("@parent", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@parent", Parent);
            if (sql.Contains("@name", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddRange(parameters); return cmd;
        }
        public async Task Execute(string sql, params SqlParameter[] parameters) { await using var c = await Database.OpenAsync(); using var cmd = Command(c, sql, parameters); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql) { await using var c = await Database.OpenAsync(); using var cmd = Command(c, sql, []); return await cmd.ExecuteScalarAsync(); }
        public async Task<string> Json(string sql)
        { await using var c = await Database.OpenAsync(); using var cmd = Command(c, sql, []); await using var r = await cmd.ExecuteReaderAsync(); var text = new StringBuilder(); while (await r.ReadAsync()) text.Append(r.GetString(0)); return text.ToString(); }
        public async ValueTask DisposeAsync() => await Execute("""
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p; DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p; DELETE verification.ReportCheck WHERE PeriodId=@p; DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId IN (@p,@p+'-other'); DELETE verification.VerificationStage WHERE PeriodId IN (@p,@p+'-other');
            DELETE verification.AuditEvent WHERE ResourceName LIKE @parent+'/%'; DELETE verification.IdempotencyRecord WHERE ResourceName=@parent OR ResourceName LIKE @parent+'/%';
            COMMIT;
            """);
    }
}
