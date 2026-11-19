using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class StageRepositoryTests
{
    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Application_creates_and_reads_stage_with_actual_actor_revision_and_no_school_changes(string stage)
    {
        await using var f = await Fixture.Create(); var write = f.Write(stage);
        var result = await f.Service.CreateAsync(f.Actor, new(f.Parent, stage, write.OpenTime, write.CloseTime, write.RequestId));
        Assert.Equal(StageOutcome.Success, result.Outcome); var resource = result.Resource!;
        Assert.Equal(write.Name, resource.Name); Assert.Equal(write.OpenTime, resource.OpenTime); Assert.Equal(TimeSpan.Zero, resource.OpenTime.Offset);
        Assert.Equal(write.CloseTime, resource.CloseTime); Assert.NotNull(resource.CreateTime);
        Assert.Equal(resource, (await f.Service.GetAsync(f.Actor, write.Name)).Resource);
        Assert.Equal("period-v1", await f.Scalar("SELECT CatalogRevision FROM verification.VerificationStage WHERE PeriodId=@p"));
        Assert.Equal(f.Actor.Subject, await f.Scalar("SELECT ActorSubject FROM verification.AuditEvent WHERE ResourceName=@p+'/stages/'+@stage", true, stage));
        Assert.Equal(f.Actor.LegacyUserKey, await f.Scalar("SELECT LegacyUserKey FROM verification.AuditEvent WHERE ResourceName=@p+'/stages/'+@stage", true, stage));
        Assert.Equal(1, await f.Count("VerificationStage")); Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
        Assert.Equal(0, await f.Count("SchoolVerification")); Assert.Equal(0, await f.Count("ReportCheck")); Assert.Equal(0, await f.Count("ReportConfig"));
        var config = new SqlReportConfigCreationRepository(f.Database, TimeSpan.FromMinutes(5));
        Assert.Equal(ConfigCreateStatus.Committed, (await config.CreateAsync(f.Actor,
            new(f.Parent + "/reportConfigs/c1", "r1", stage, 0, write.RequestId), "report-v1", default)).Status);
    }

    [Fact]
    public async Task Concurrent_same_request_commits_once_and_replays_original_resource()
    {
        await using var f = await Fixture.Create(); var write = f.Write();
        var results = await Task.WhenAll(f.Repo.CreateAsync(f.Actor, write, "v1"), f.Repo.CreateAsync(f.Actor, write, "v1"));
        Assert.Single(results, r => r.Status == StageCreateStatus.Committed); Assert.Single(results, r => r.Status == StageCreateStatus.Replayed);
        Assert.Equal(results[0].Resource, results[1].Resource); Assert.Equal(1, await f.Count("VerificationStage"));
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Fact]
    public async Task Concurrent_different_requests_cannot_overwrite_the_same_fixed_stage()
    {
        await using var f = await Fixture.Create(); var first = f.Write(); var other = first with { CloseTime = first.CloseTime.AddDays(3), RequestId = Guid.NewGuid() };
        var results = await Task.WhenAll(f.Repo.CreateAsync(f.Actor, first, "v1"), f.Repo.CreateAsync(f.Actor, other, "v2"));
        var committed = Assert.Single(results, r => r.Status == StageCreateStatus.Committed);
        var duplicate = Assert.Single(results, r => r.Status == StageCreateStatus.AlreadyExists);
        Assert.Equal(committed.Resource, duplicate.Resource); Assert.Equal(committed.Resource, await f.Repo.ReadAsync(first.Name));
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Fact]
    public async Task Same_parent_request_id_cannot_create_another_stage_even_concurrently()
    {
        await using var f = await Fixture.Create(); var first = f.Write(); var second = first with { Name = f.Name("second") };
        var results = await Task.WhenAll(f.Repo.CreateAsync(f.Actor, first, "v1"), f.Repo.CreateAsync(f.Actor, second, "v1"));
        Assert.Single(results, r => r.Status == StageCreateStatus.Committed); Assert.Single(results, r => r.Status == StageCreateStatus.RequestIdReused);
        Assert.Equal(1, await f.Count("VerificationStage")); Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Two_stages_and_another_period_keep_separate_policies_and_receipts()
    {
        await using var f = await Fixture.Create(); await using var g = await Fixture.Create(); var first = f.Write();
        var second = first with { Name = f.Name("second"), RequestId = Guid.NewGuid(), OpenTime = first.CloseTime, CloseTime = first.CloseTime.AddDays(10) };
        var otherPeriod = first with { Name = g.Name("first") };
        foreach (var pair in new[] { (f.Repo, first), (f.Repo, second), (g.Repo, otherPeriod) })
            Assert.Equal(StageCreateStatus.Committed, (await pair.Item1.CreateAsync(f.Actor, pair.Item2, "v1")).Status);
        Assert.Equal(2, await f.Count("VerificationStage")); Assert.Equal(1, await g.Count("VerificationStage"));
        Assert.Equal(second.OpenTime, (await f.Repo.ReadAsync(second.Name))!.OpenTime);
    }

    [Fact]
    public async Task Equivalent_offsets_replay_but_changed_policy_is_request_id_reuse()
    {
        await using var f = await Fixture.Create(); var write = f.Write(); var created = await f.Repo.CreateAsync(f.Actor, write, "v1");
        var same = write with { OpenTime = write.OpenTime.ToOffset(TimeSpan.FromHours(-5)), CloseTime = write.CloseTime.ToOffset(TimeSpan.FromHours(8)) };
        Assert.Equal(created.Resource, (await f.Repo.FindReplayAsync(f.Actor, same))!.Resource);
        Assert.Equal(StageCreateStatus.RequestIdReused, (await f.Repo.CreateAsync(f.Actor, write with { CloseTime = write.CloseTime.AddTicks(1) }, "v2")).Status);
        Assert.Equal(1, await f.Audits()); Assert.Equal(created.Resource, await f.Repo.ReadAsync(write.Name));
    }

    [Fact]
    public async Task Historical_receipt_works_during_catalog_outage_but_current_revocation_denies()
    {
        await using var f = await Fixture.Create(); var write = f.Write(); var request = new CreateVerificationStage(f.Parent, "first", write.OpenTime, write.CloseTime, write.RequestId);
        var created = await f.Service.CreateAsync(f.Actor, request); f.CatalogUnavailable = true;
        Assert.Equal(created.Resource, (await f.Service.CreateAsync(f.Actor, request)).Resource); Assert.Equal(1, f.CatalogCalls);
        f.Granted = false; Assert.Equal(StageOutcome.Denied, (await f.Service.CreateAsync(f.Actor, request)).Outcome);
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Theory]
    [InlineData("AuditEvent", false, 51020)]
    [InlineData("IdempotencyRecord", true, 51021)]
    public async Task Sql_failure_rolls_back_stage_and_audit_then_original_request_retries(string table, bool receipt, int code)
    {
        await using var f = await Fixture.Create(); var write = f.Write() with { RequestId = receipt ? Guid.NewGuid() : null };
        // Table/code are fixed theory literals, never client input. Fault trigger always removed.
        await f.Execute($"CREATE TRIGGER verification.wi07_stage_fault ON verification.{table} AFTER INSERT AS BEGIN THROW {code},'Synthetic stage fault',1; END");
        try { Assert.Equal(code, (await Assert.ThrowsAsync<SqlException>(() => f.Repo.CreateAsync(f.Actor, write, "v1"))).Number); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_stage_fault"); }
        Assert.Equal(0, await f.Count("VerificationStage")); Assert.Equal(0, await f.Audits()); Assert.Equal(0, await f.Receipts());
        Assert.Equal(StageCreateStatus.Committed, (await f.Repo.CreateAsync(f.Actor, write, "v1")).Status);
        Assert.Equal(1, await f.Audits()); Assert.Equal(receipt ? 1 : 0, await f.Receipts());
    }

    [Fact]
    public async Task Expired_receipt_and_omitted_request_id_never_recreate_or_reopen_existing_stage()
    {
        await using var f = await Fixture.Create(); var now = DateTimeOffset.UtcNow;
        var write = f.Write() with { OpenTime = now.AddDays(-2), CloseTime = now.AddDays(-1) };
        var original = await f.Repo.CreateAsync(f.Actor, write, "v1");
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE ResourceName='verificationPeriods/'+@p");
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor, write));
        foreach (var request in new[] { write, write with { RequestId = null, CloseTime = write.CloseTime.AddDays(3) } })
        {
            Assert.Equal(StageCreateStatus.AlreadyExists, (await f.Repo.CreateAsync(f.Actor, request, "v2")).Status);
            Assert.Equal(original.Resource, await f.Repo.ReadAsync(write.Name));
        }
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Fact]
    public async Task Other_subject_or_issuer_never_receives_original_receipt()
    {
        await using var f = await Fixture.Create(); var write = f.Write(); await f.Repo.CreateAsync(f.Actor, write, "v1");
        foreach (var actor in new[] { f.Actor with { Subject = Guid.NewGuid() }, f.Actor with { Issuer = "another-issuer" } })
        {
            Assert.Null(await f.Repo.FindReplayAsync(actor, write));
            Assert.Equal(StageCreateStatus.AlreadyExists, (await f.Repo.CreateAsync(actor, write, "v1")).Status);
        }
        Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Authorized_missing_stage_has_no_default_dates()
    {
        await using var f = await Fixture.Create(); Assert.Equal(StageOutcome.NotFound, (await f.Service.GetAsync(f.Actor, f.Name("first"))).Outcome);
        Assert.Equal(0, f.CatalogCalls); Assert.Equal(0, await f.Audits());
    }

    [Theory]
    [InlineData("window")]
    [InlineData("stage")]
    [InlineData("identity")]
    [InlineData("revision")]
    public async Task Invalid_repository_input_never_writes(string field)
    {
        await using var f = await Fixture.Create(); var write = f.Write(); var actor = f.Actor;
        if (field == "window") write = write with { CloseTime = write.OpenTime };
        if (field == "stage") write = write with { Name = f.Parent + "/stages/third" };
        if (field == "identity") actor = actor with { Subject = Guid.Empty };
        await Assert.ThrowsAsync<ArgumentException>(() => f.Repo.CreateAsync(actor, write, field == "revision" ? " " : "v1"));
        Assert.Equal(0, await f.Count("VerificationStage")); Assert.Equal(0, await f.Audits());
    }

    private sealed class Fixture : IPeriodCatalog, IAccessGrantSource, IAsyncDisposable
    {
        public IsolatedSqlDatabase Database { get; }
        public string Period { get; } = "fixture-stage-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string Name(string stage) => Parent + "/stages/" + stage;
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "fixture-user");
        public SqlStageRepository Repo { get; }
        public StageConfigurationService Service { get; }
        public bool CatalogUnavailable; public int CatalogCalls; public bool Granted = true;
        private Fixture(IsolatedSqlDatabase db) { Database = db; Repo = new(db, TimeSpan.FromMinutes(5)); Service = new(new(this), this, Repo); }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); return new(db);
        }
        public StageCreationWrite Write(string stage = "first")
        { var now = DateTimeOffset.UtcNow; return new(Name(stage), now.AddDays(-1), now.AddDays(1), Guid.NewGuid()); }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [], Granted ? [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateVerificationStage, Parent, true),
                new(BusinessRole.SystemAdministrator, VerificationOperation.ReadVerificationStage, Name("first"), true), new(BusinessRole.SystemAdministrator, VerificationOperation.ReadVerificationStage, Name("second"), true)] : []));
        public Task<PeriodCatalogEntry?> FindAsync(string periodName, CancellationToken cancellationToken)
        { CatalogCalls++; if (CatalogUnavailable) throw new CatalogUnavailableException(); return Task.FromResult<PeriodCatalogEntry?>(new(periodName, "period-v1", true)); }
        public async Task Execute(string sql)
        { await using var c = await Database.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; if (sql.Contains("@p", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@p", Period); await cmd.ExecuteNonQueryAsync(); }
        public async Task<object?> Scalar(string sql, bool parent = false, string stage = "first")
        { await using var c = await Database.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", parent ? Parent : Period); cmd.Parameters.AddWithValue("@stage", stage); return await cmd.ExecuteScalarAsync(); }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE @p+'/%'", true))!;
        public async Task<int> Receipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName=@p", true))!;
        public async ValueTask DisposeAsync() => await Execute("""
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            DELETE verification.ReportConfig WHERE PeriodId=@p;
            DELETE verification.VerificationStage WHERE PeriodId=@p;
            DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            DELETE verification.IdempotencyRecord WHERE ResourceName='verificationPeriods/'+@p OR ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            COMMIT;
            """);
    }
}
