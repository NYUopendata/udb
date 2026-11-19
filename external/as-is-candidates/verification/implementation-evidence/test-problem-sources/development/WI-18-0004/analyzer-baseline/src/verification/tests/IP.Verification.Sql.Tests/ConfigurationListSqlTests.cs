using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed class ConfigurationListSqlTests
{
    [Fact]
    public async Task Exact_names_and_parent_limit_sql_rows_and_preserve_unknown_metadata()
    {
        await using var f = await Fixture.Create(); await using var other = await Fixture.Create(); var before = await f.Snapshot();
        var rows = await f.Repo.ReadConfigsAsync(f.Parent, [f.Config("c1"), f.Config("c3"), f.Config("c1")], default);
        Assert.Equal(2, rows.Count); Assert.All(rows, x => Assert.Contains(x.Name, new[] { f.Config("c1"), f.Config("c3") }));
        Assert.Null(rows.Single(x => x.Name == f.Config("c3")).DisplayOrder);
        var stages = await f.Repo.ReadStagesAsync(f.Parent, [f.Stage("first")], default);
        Assert.Equal(f.Stage("first"), Assert.Single(stages).Name); Assert.Null(stages[0].CreateTime);
        Assert.Empty(await f.Repo.ReadConfigsAsync(f.Parent, [], default));
        Assert.Equal(before, await f.Snapshot()); Assert.Equal(0, await f.Audits());
        Assert.DoesNotContain(rows, x => x.Name.StartsWith(other.Parent, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("cross-period")]
    [InlineData("wrong-kind")]
    [InlineData("injection")]
    public async Task Repository_rejects_scope_mismatch_before_query(string variant)
    {
        await using var f = await Fixture.Create(); var name = variant switch
        {
            "cross-period" => "verificationPeriods/other/reportConfigs/c1",
            "wrong-kind" => f.Stage("first"), _ => f.Parent + "/reportConfigs/c1'; DROP TABLE x;--"
        };
        await Assert.ThrowsAsync<ArgumentException>(() => f.Repo.ReadConfigsAsync(f.Parent, [name], default));
        Assert.Equal(3, (await f.Repo.ReadConfigsAsync(f.Parent, [f.Config("c1"), f.Config("c2"), f.Config("c3")], default)).Count);
    }

    [Fact]
    public async Task Application_sql_and_encrypted_cursor_page_only_current_authorized_configs()
    {
        await using var f = await Fixture.Create(); var before = await f.Snapshot();
        var first = await f.Service.ListConfigsAsync(f.Actor, new(f.Parent, 1));
        Assert.Equal(ConfigurationListOutcome.Success, first.Outcome); Assert.Equal(f.Config("c2"), Assert.Single(first.Items).Name); Assert.NotEmpty(first.NextPageToken);
        var second = await f.Service.ListConfigsAsync(f.Actor, new(f.Parent, 2, first.NextPageToken));
        Assert.Equal(new[] { f.Config("c1"), f.Config("c3") }, second.Items.Select(x => x.Name)); Assert.Equal("", second.NextPageToken);
        var filtered = await f.Service.ListConfigsAsync(f.Actor, new(f.Parent, Filter: "section = \"second\" AND state = \"CLOSED\""));
        Assert.Equal(f.Config("c2"), Assert.Single(filtered.Items).Name);
        f.Names = [f.Config("c1")];
        Assert.Equal(ConfigurationListOutcome.InvalidRequest, (await f.Service.ListConfigsAsync(f.Actor, new(f.Parent, 1, first.NextPageToken))).Outcome);
        var current = await f.Service.ListConfigsAsync(f.Actor, new(f.Parent)); Assert.Equal(f.Config("c1"), Assert.Single(current.Items).Name);
        Assert.Equal(before, await f.Snapshot()); Assert.Equal(0, await f.Audits());
    }

    [Fact]
    public async Task Stages_can_page_with_same_codec_but_not_reuse_report_config_token()
    {
        await using var f = await Fixture.Create(); var configs = await f.Service.ListConfigsAsync(f.Actor, new(f.Parent, 1));
        var first = await f.Service.ListStagesAsync(f.Actor, new(f.Parent, 1)); Assert.Equal(f.Stage("first"), Assert.Single(first.Items).Name);
        var second = await f.Service.ListStagesAsync(f.Actor, new(f.Parent, 1, first.NextPageToken)); Assert.Equal(f.Stage("second"), Assert.Single(second.Items).Name);
        Assert.Equal("", second.NextPageToken);
        Assert.Equal(ConfigurationListOutcome.InvalidRequest, (await f.Service.ListStagesAsync(f.Actor, new(f.Parent, 1, configs.NextPageToken))).Outcome);
        f.Granted = false; Assert.Equal(ConfigurationListOutcome.Denied, (await f.Service.ListStagesAsync(f.Actor, new(f.Parent, 1, first.NextPageToken))).Outcome);
    }

    private sealed class Fixture : IAccessGrantSource, IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase db; public SqlConfigurationListRepository Repo { get; }
        public string Period { get; } = "fixture-list-" + Guid.NewGuid().ToString("N");
        public string Parent => "verificationPeriods/" + Period;
        public string Config(string id) => Parent + "/reportConfigs/" + id;
        public string Stage(string stage) => Parent + "/stages/" + stage;
        public VerificationActor Actor { get; } = new("fixture-issuer", Guid.NewGuid(), "fixture-user");
        public ConfigurationListService Service { get; } public bool Granted = true; public IReadOnlyList<string> Names;
        private Fixture(IsolatedSqlDatabase database)
        {
            db = database; Repo = new(db); Names = [Config("c1"), Config("c2"), Config("c3")];
            Service = new(new(this), Repo, new AesPageTokenCodec(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)), new(50, 200, TimeSpan.FromMinutes(5)), TimeProvider.System);
        }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES
                (@p,'first','2026-01-01','2026-02-01'),(@p,'second','2026-02-01','2026-03-01');
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage,State,ClosedAtUtc,DisplayOrder,CreatedAtUtc,CatalogRevision) VALUES
                (@p,'c1','r1','first','OPEN',NULL,1,'2025-12-31',N'v1'),
                (@p,'c2','r2','second','CLOSED','2026-02-02',-1,'2025-12-31',N'v1'),
                (@p,'c3','r3','first','OPEN',NULL,NULL,NULL,NULL);
                """); return f;
        }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            var grants = new List<ResourceGrant>();
            if (Granted)
            {
                grants.Add(new(BusinessRole.Workgroup, VerificationOperation.ListReportConfigs, Parent, true));
                grants.Add(new(BusinessRole.Workgroup, VerificationOperation.ListVerificationStages, Parent, true));
                grants.AddRange(Names.Select(x => new ResourceGrant(BusinessRole.Workgroup, VerificationOperation.ReadReportConfig, x, true)));
                foreach (var stage in new[] { "first", "second" }) grants.Add(new(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Stage(stage), true));
            }
            return Task.FromResult<AccessSnapshot?>(new(actor, true, [], grants));
        }
        public async Task<string> Snapshot()
        { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT * FROM verification.ReportConfig WHERE PeriodId=@p ORDER BY ConfigId FOR JSON PATH,INCLUDE_NULL_VALUES"; cmd.Parameters.AddWithValue("@p", Period); return (string)(await cmd.ExecuteScalarAsync())!; }
        public async Task<int> Audits()
        { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"; cmd.Parameters.AddWithValue("@p", Period); return (int)(await cmd.ExecuteScalarAsync())!; }
        private async Task Execute(string sql)
        { await using var c = await db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); await cmd.ExecuteNonQueryAsync(); }
        public async ValueTask DisposeAsync() => await Execute("DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;");
    }
}
