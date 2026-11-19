using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReportConfigCreationTests
{
    [Theory]
    [InlineData("first")]
    [InlineData("second")]
    public async Task Application_creates_config_with_real_sql_audit_metadata_and_no_school_completion(string stage)
    {
        await using var f = await Fixture.Create();
        var request = new CreateReportConfig(f.Parent, "c1", "reports/r1", stage, -7, Guid.NewGuid());
        var result = await f.Service.CreateAsync(f.Actor, request);
        Assert.Equal(ConfigCreationOutcome.Success, result.Outcome); var config = result.Resource!;
        Assert.Equal(stage, config.Stage); Assert.Equal(-7, config.DisplayOrder); Assert.NotNull(config.CreateTime);
        Assert.Equal("OPEN", config.State); Assert.Null(config.ClosedAt);
        Assert.Equal(config, await f.Read.ReadAsync(config.Name));
        Assert.Equal(1, await f.Count("ReportConfig")); Assert.Equal(0, await f.Count("ReportCheck"));
        Assert.Equal(0, await f.Count("SchoolVerification"));
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
        Assert.Equal("catalog-v1", await f.Scalar("SELECT CatalogRevision FROM verification.ReportConfig WHERE PeriodId=@p"));
        Assert.Equal(f.Actor.Subject, await f.Scalar("SELECT ActorSubject FROM verification.AuditEvent WHERE ResourceName=@p+'/reportConfigs/c1'", parent: true));
        f.CatalogUnavailable = true;
        var replay = await f.Service.CreateAsync(f.Actor, request);
        Assert.Equal(config, replay.Resource); Assert.Equal(1, f.CatalogCalls); Assert.Equal(1, await f.Audits());
        var changed = await f.Service.CreateAsync(f.Actor, request with { DisplayOrder = 6 });
        Assert.Equal(ConfigCreationOutcome.RequestIdReused, changed.Outcome); Assert.Equal(1, f.CatalogCalls);
    }

    [Fact]
    public async Task Duplicate_concurrent_create_has_one_config_audit_and_receipt()
    {
        await using var f = await Fixture.Create(); var request = f.Write();
        var results = await Task.WhenAll(f.Repo.CreateAsync(f.Actor, request, "catalog-v1", default), f.Repo.CreateAsync(f.Actor, request, "catalog-v1", default));
        Assert.Equal(1, results.Count(x => x.Status == ConfigCreateStatus.Committed)); Assert.Equal(1, results.Count(x => x.Status == ConfigCreateStatus.Replayed));
        Assert.Equal(results[0].Resource, results[1].Resource); Assert.Equal(1, await f.Count("ReportConfig"));
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Duplicate_id_or_report_is_conflict_and_other_stage_can_use_same_report(bool sameId)
    {
        await using var f = await Fixture.Create(); var first = f.Write();
        Assert.Equal(ConfigCreateStatus.Committed, (await f.Repo.CreateAsync(f.Actor, first, "v1", default)).Status);
        var conflict = sameId ? first with { ReportId = "r2", RequestId = Guid.NewGuid() }
            : first with { Name = f.Parent + "/reportConfigs/c2", RequestId = Guid.NewGuid() };
        Assert.Equal(ConfigCreateStatus.AlreadyExists, (await f.Repo.CreateAsync(f.Actor, conflict, "v1", default)).Status);
        var second = first with { Name = f.Parent + "/reportConfigs/c2", Section = "second", RequestId = Guid.NewGuid() };
        Assert.Equal(ConfigCreateStatus.Committed, (await f.Repo.CreateAsync(f.Actor, second, "v1", default)).Status);
        Assert.Equal(2, await f.Count("ReportConfig")); Assert.Equal(2, await f.Audits());
    }

    [Theory]
    [InlineData("missing", ConfigCreateStatus.StageMissing)]
    [InlineData("expired", ConfigCreateStatus.PeriodClosed)]
    [InlineData("unbound-check", ConfigCreateStatus.UnboundChecks)]
    public async Task Missing_policy_expired_window_or_unbound_checks_do_not_create(string variant, ConfigCreateStatus expected)
    {
        await using var f = await Fixture.Create();
        if (variant == "missing") await f.Execute("DELETE verification.VerificationStage WHERE PeriodId=@p AND Stage='first'");
        if (variant == "expired") await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        if (variant == "unbound-check") await f.Execute("INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@p,'s1'); INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1','r1','r1','d1');");
        Assert.Equal(expected, (await f.Repo.CreateAsync(f.Actor, f.Write(), "v1", default)).Status);
        Assert.Equal(0, await f.Count("ReportConfig")); Assert.Equal(0, await f.Audits()); Assert.Equal(0, await f.Receipts());
    }

    [Fact]
    public async Task Period_before_open_can_be_configured_without_opening_school_work()
    {
        await using var f = await Fixture.Create();
        await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p");
        Assert.Equal(ConfigCreateStatus.Committed, (await f.Repo.CreateAsync(f.Actor, f.Write(), "v1", default)).Status);
        Assert.Equal(0, await f.Count("ReportCheck"));
    }

    [Fact]
    public async Task Last_step_sql_fault_rolls_back_config_audit_and_receipt_then_original_request_retries()
    {
        await using var f = await Fixture.Create(); var request = f.Write();
        await f.Execute("CREATE TRIGGER verification.wi07_create_fault ON verification.IdempotencyRecord AFTER INSERT AS BEGIN THROW 51011,'Synthetic create receipt fault',1; END");
        try { var error = await Assert.ThrowsAsync<SqlException>(() => f.Repo.CreateAsync(f.Actor, request, "v1", default)); Assert.Equal(51011, error.Number); }
        finally { await f.Execute("DROP TRIGGER verification.wi07_create_fault"); }
        Assert.Equal(0, await f.Count("ReportConfig")); Assert.Equal(0, await f.Audits()); Assert.Equal(0, await f.Receipts());
        Assert.Equal(ConfigCreateStatus.Committed, (await f.Repo.CreateAsync(f.Actor, request, "v1", default)).Status);
        Assert.Equal(1, await f.Audits()); Assert.Equal(1, await f.Receipts());
    }

    [Fact]
    public async Task Expired_receipt_does_not_override_unique_setting_or_repeat_creation()
    {
        await using var f = await Fixture.Create(); var request = f.Write();
        await f.Repo.CreateAsync(f.Actor, request, "v1", default);
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE ResourceName=@p", parent: true);
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor, request, default));
        Assert.Equal(ConfigCreateStatus.AlreadyExists, (await f.Repo.CreateAsync(f.Actor, request, "v2", default)).Status);
        Assert.Equal(1, await f.Count("ReportConfig")); Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Same_request_id_changed_target_is_reuse_and_other_actor_does_not_receive_receipt()
    {
        await using var f = await Fixture.Create(); var request = f.Write();
        await f.Repo.CreateAsync(f.Actor, request, "v1", default);
        Assert.Equal(ConfigCreateStatus.RequestIdReused, (await f.Repo.FindReplayAsync(f.Actor,
            request with { Name = f.Parent + "/reportConfigs/c2" }, default))!.Status);
        Assert.Null(await f.Repo.FindReplayAsync(f.Actor with { Subject = Guid.NewGuid() }, request, default));
        Assert.Equal(1, await f.Audits());
    }

    [Fact]
    public async Task Creation_receipt_remains_original_after_close_while_get_returns_current_metadata()
    {
        await using var f = await Fixture.Create(); var request = f.Write();
        var created = await f.Repo.CreateAsync(f.Actor, request, "v1", default);
        var closed = await f.Read.CloseAsync(f.Actor, new(request.Name, created.Resource!.ETag, "close", Guid.NewGuid()));
        Assert.Equal(ConfigCloseStatus.Committed, closed.Status);
        var current = await f.Read.ReadAsync(request.Name);
        Assert.Equal(created.Resource.CreateTime, current!.CreateTime); Assert.Equal(created.Resource.DisplayOrder, current.DisplayOrder);
        Assert.Equal("CLOSED", current.State);
        var replay = await f.Repo.FindReplayAsync(f.Actor, request, default);
        Assert.Equal(created.Resource, replay!.Resource); Assert.Equal("OPEN", replay.Resource!.State);
    }

    private sealed class Fixture : IConfigurationCatalog, IAccessGrantSource, IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase database;
        public string Period { get; } = "fixture-create-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "fixture-user");
        public SqlReportConfigCreationRepository Repo { get; }
        public SqlReportConfigRepository Read { get; }
        public ReportConfigCreationService Service { get; }
        public bool CatalogUnavailable; public int CatalogCalls;
        private Fixture(IsolatedSqlDatabase db)
        { database = db; Repo = new(db, TimeSpan.FromMinutes(5)); Read = new(db, TimeSpan.FromMinutes(5)); Service = new(new(this), this, Repo); }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),(@p,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()))");
            return f;
        }
        public ReportConfigCreationWrite Write() => new(Parent + "/reportConfigs/c1", "r1", "first", 10, Guid.NewGuid());
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [], [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateReportConfig, Parent, true)]));
        public Task<ConfigurationCatalogEntry?> FindAsync(string periodName, string reportName, CancellationToken cancellationToken)
        {
            CatalogCalls++; if (CatalogUnavailable) throw new CatalogUnavailableException();
            return Task.FromResult<ConfigurationCatalogEntry?>(new(periodName, reportName, "catalog-v1", true, true, ["first", "second"]));
        }
        public async Task Execute(string sql, bool parent = false)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql;
            if (sql.Contains("@p", StringComparison.Ordinal)) cmd.Parameters.AddWithValue("@p", parent ? Parent : Period);
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<object?> Scalar(string sql, bool parent = false)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@p", parent ? Parent : Period); return await cmd.ExecuteScalarAsync();
        }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE @p+'/%'", parent: true))!;
        public async Task<int> Receipts() => (int)(await Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName=@p", parent: true))!;
        public async ValueTask DisposeAsync() => await Execute("""
            SET XACT_ABORT ON; BEGIN TRANSACTION;
            DELETE verification.ReportCheck WHERE PeriodId=@p;
            DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p;
            DELETE verification.VerificationStage WHERE PeriodId=@p;
            DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            DELETE verification.IdempotencyRecord WHERE ResourceName='verificationPeriods/'+@p OR ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            COMMIT;
            """);
    }
}
