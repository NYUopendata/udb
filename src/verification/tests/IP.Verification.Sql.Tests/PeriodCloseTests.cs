using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class PeriodCloseTests
{
    private static readonly VerificationActor Admin = new("https://identity.example.invalid", Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "admin-fixture");
    private static readonly VerificationActor SchoolActor = new("https://identity.example.invalid", Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "school-fixture");

    [Fact]
    public async Task Close_preserves_completed_and_pending_school_records_and_only_blocks_its_first_stage_report()
    {
        await using var f = await Fixture.Create();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Respond()).Status);
        var before = await f.Checks();
        var request = await f.CloseRequest();
        var result = await f.Configs.CloseAsync(Admin, request);
        Assert.Equal(ConfigCloseStatus.Committed, result.Status);
        Assert.Equal("CLOSED", result.Response!.Config.State);
        Assert.NotEqual(request.ETag, result.Response.Config.ETag);
        Assert.Equal(Admin, result.Response.Actor); Assert.Equal("提前結束，保留未完成", result.Response.Reason);
        Assert.Equal(before, await f.Checks());
        Assert.Equal(ResponseWriteStatus.ReportClosed, (await f.Respond()).Status);
        Assert.Equal(ResponseWriteStatus.ReportClosed, (await f.Respond(f.Check.Replace("/s01/", "/s02/"))).Status);
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Respond(f.Check.Replace("/r1", "/r2"))).Status);
        Assert.Equal("OPEN", (await f.Configs.ReadAsync(f.Second))!.State);
        await f.AssertCloseAudit(request, result.Response);
        Assert.Equal(1, await f.Count("CheckResponseHistory", "SchoolId='s01' AND CheckId='r1'"));
        Assert.Equal(0, await f.Count("CheckResponseHistory", "SchoolId='s02'"));
    }

    [Fact]
    public async Task Closing_second_does_not_close_first_or_create_school_completion()
    {
        await using var f = await Fixture.Create(); var before = await f.Checks();
        Assert.Equal(ConfigCloseStatus.Committed, (await f.Configs.CloseAsync(Admin, await f.CloseRequest(f.Second))).Status);
        Assert.Equal(before, await f.Checks());
        Assert.Equal("OPEN", (await f.Configs.ReadAsync(f.First))!.State);
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Respond()).Status);
    }

    [Fact]
    public async Task Closed_report_does_not_erase_a_previous_response_receipt()
    {
        await using var f = await Fixture.Create(); var request = await f.ResponseRequest();
        var original = await f.Responses.PersistResponseAsync(SchoolActor, request);
        Assert.Equal(ResponseWriteStatus.Committed, original.Status);
        Assert.Equal(ConfigCloseStatus.Committed, (await f.Configs.CloseAsync(Admin, await f.CloseRequest())).Status);
        var replay = await f.Responses.PersistResponseAsync(SchoolActor, request);
        Assert.Equal(ResponseWriteStatus.Replayed, replay.Status); Assert.Equal(original.Response, replay.Response);
        Assert.Equal(ResponseWriteStatus.ReportClosed, (await f.Respond()).Status);
        Assert.Equal(1, await f.Count("CheckResponseHistory"));
    }

    [Theory]
    [InlineData("future", ResponseWriteStatus.PeriodNotOpen)]
    [InlineData("past", ResponseWriteStatus.PeriodClosed)]
    [InlineData("no-config", ResponseWriteStatus.ConfigurationMissing)]
    [InlineData("no-stage", ResponseWriteStatus.ConfigurationMissing)]
    public async Task Non_open_or_missing_policy_rejects_response_without_any_business_write(string scenario, ResponseWriteStatus expected)
    {
        await using var f = await Fixture.Create();
        if (scenario == "future") await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,1,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@period AND Stage='first'");
        if (scenario == "past") await f.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@period AND Stage='first'");
        if (scenario is "no-config" or "no-stage") await f.Execute("DELETE verification.ReportConfig WHERE PeriodId=@period AND Stage='first'");
        if (scenario == "no-stage") await f.Execute("DELETE verification.VerificationStage WHERE PeriodId=@period AND Stage='first'");
        var before = await f.Checks();
        Assert.Equal(expected, (await f.Respond()).Status);
        Assert.Equal(before, await f.Checks());
        Assert.Equal(0, await f.Count("CheckResponseHistory"));
        Assert.Equal(0, await f.CountEvents("AuditEvent")); Assert.Equal(0, await f.CountEvents("IdempotencyRecord"));
    }

    [Fact]
    public async Task Close_replay_reuse_other_actor_and_stale_versions_are_distinct()
    {
        await using var f = await Fixture.Create(); var request = await f.CloseRequest();
        var original = await f.Configs.CloseAsync(Admin, request);
        Assert.Equal(ConfigCloseStatus.Committed, original.Status);
        var replay = await f.Configs.CloseAsync(Admin, request);
        Assert.Equal(ConfigCloseStatus.Replayed, replay.Status); Assert.Equal(original.Response, replay.Response);
        Assert.Equal(ConfigCloseStatus.RequestIdReused, (await f.Configs.CloseAsync(Admin, request with { Reason = "changed" })).Status);
        Assert.Equal(ConfigCloseStatus.VersionConflict, (await f.Configs.CloseAsync(SchoolActor, request)).Status);
        Assert.Equal(ConfigCloseStatus.VersionConflict, (await f.Configs.CloseAsync(Admin, request with { RequestId = Guid.NewGuid() })).Status);
        Assert.Equal(ConfigCloseStatus.AlreadyClosed, (await f.Configs.CloseAsync(Admin, await f.CloseRequest())).Status);
        Assert.Equal(1, await f.CountEvents("AuditEvent")); Assert.Equal(1, await f.CountEvents("IdempotencyRecord"));
    }

    [Theory]
    [InlineData("AuditEvent")]
    [InlineData("IdempotencyRecord")]
    public async Task Close_failure_rolls_back_config_audit_receipt_and_allows_same_request_retry(string table)
    {
        await using var f = await Fixture.Create(); var request = await f.CloseRequest(); var before = await f.Configs.ReadAsync(f.First);
        Assert.Contains(table, new[] { "AuditEvent", "IdempotencyRecord" });
        await f.Execute($"CREATE TRIGGER verification.wi07_close_fault ON verification.[{table}] AFTER INSERT AS BEGIN THROW 51007,'Synthetic close failure',1; END");
        try
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => f.Configs.CloseAsync(Admin, request));
            Assert.Contains(error.Errors.Cast<SqlError>(), e => e.Number == 51007);
        }
        finally { await f.Execute("DROP TRIGGER verification.wi07_close_fault"); }
        Assert.Equal(before, await f.Configs.ReadAsync(f.First));
        Assert.Equal(0, await f.CountEvents("AuditEvent")); Assert.Equal(0, await f.CountEvents("IdempotencyRecord"));
        Assert.Equal(ConfigCloseStatus.Committed, (await f.Configs.CloseAsync(Admin, request)).Status);
        Assert.Equal(1, await f.CountEvents("AuditEvent")); Assert.Equal(1, await f.CountEvents("IdempotencyRecord"));
    }

    [Fact]
    public async Task Concurrent_identical_close_commits_once()
    {
        await using var f = await Fixture.Create(); var request = await f.CloseRequest();
        var results = await Task.WhenAll(f.Configs.CloseAsync(Admin, request), f.Configs.CloseAsync(Admin, request));
        Assert.Single(results, x => x.Status == ConfigCloseStatus.Committed);
        Assert.Single(results, x => x.Status == ConfigCloseStatus.Replayed);
        Assert.Equal(results[0].Response, results[1].Response);
        Assert.Equal(1, await f.CountEvents("AuditEvent"));
    }

    [Fact]
    public async Task Concurrent_close_and_response_serialize_without_post_close_success()
    {
        for (var i = 0; i < 8; i++)
        {
            await using var f = await Fixture.Create(); var response = await f.ResponseRequest(); var close = await f.CloseRequest();
            var writing = f.Responses.PersistResponseAsync(SchoolActor, response);
            var closing = f.Configs.CloseAsync(Admin, close);
            await Task.WhenAll(writing, closing);
            var written = await writing; var closed = await closing;
            Assert.Equal(ConfigCloseStatus.Committed, closed.Status);
            Assert.Contains(written.Status, new[] { ResponseWriteStatus.Committed, ResponseWriteStatus.ReportClosed });
            if (written.Status == ResponseWriteStatus.Committed)
                Assert.True(written.Response!.UpdateTime <= closed.Response!.Config.ClosedAt);
            Assert.Equal(ResponseWriteStatus.ReportClosed, (await f.Respond()).Status);
            Assert.Equal(written.Status == ResponseWriteStatus.Committed ? 1 : 0, await f.Count("CheckResponseHistory"));
        }
    }

    [Theory]
    [InlineData("reason")]
    [InlineData("etag")]
    [InlineData("request")]
    [InlineData("name")]
    public async Task Invalid_close_request_has_no_writes(string invalid)
    {
        await using var f = await Fixture.Create(); var request = await f.CloseRequest();
        request = invalid switch
        {
            "reason" => request with { Reason = " " }, "etag" => request with { ETag = "invalid" },
            "request" => request with { RequestId = Guid.Empty }, _ => request with { Name = f.Check }
        };
        await Assert.ThrowsAsync<ArgumentException>(() => f.Configs.CloseAsync(Admin, request));
        Assert.Equal("OPEN", (await f.Configs.ReadAsync(f.First))!.State);
        Assert.Equal(0, await f.CountEvents("AuditEvent")); Assert.Equal(0, await f.CountEvents("IdempotencyRecord"));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase database;
        public string Period { get; } = "fixture-" + Guid.NewGuid().ToString("N");
        public string First => $"verificationPeriods/{Period}/reportConfigs/c1";
        public string Second => $"verificationPeriods/{Period}/reportConfigs/csecond";
        public string Check => $"verificationPeriods/{Period}/schoolVerifications/s01/reportChecks/r1";
        public SqlReportConfigRepository Configs { get; }
        public SqlReportRepository Responses { get; }
        private Fixture(IsolatedSqlDatabase db) { database = db; Configs = new(db, TimeSpan.FromMinutes(5)); Responses = new(db, TimeSpan.FromMinutes(5)); }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                    VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME())),
                          (@period,'second',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage)
                    VALUES(@period,'c1','report1','first'),(@period,'c2','report2','first'),(@period,'csecond','report1','second');
                INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s01'),(@period,'s02');
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision)
                    VALUES(@period,'s01','r1','report1',N'd1'),(@period,'s01','r2','report2',N'd1'),(@period,'s02','r1','report1',N'd1');
                """);
            return f;
        }
        public async Task<CloseReportConfig> CloseRequest(string? name = null)
        { name ??= First; var c = await Configs.ReadAsync(name); Assert.NotNull(c); return new(name, c.ETag, "提前結束，保留未完成", Guid.NewGuid()); }
        public async Task<ResponseWrite> ResponseRequest(string? name = null)
        { name ??= Check; var c = await Responses.ReadAsync(name); Assert.NotNull(c); return new(name, c.ETag, c.DataRevision, "", Guid.NewGuid()); }
        public async Task<ResponseWriteResult> Respond(string? name = null) => await Responses.PersistResponseAsync(SchoolActor, await ResponseRequest(name));
        public async Task Execute(string sql)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql;
            if (sql.Contains("@period", StringComparison.Ordinal)) cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = Period;
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<string> Checks()
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT c.SchoolId,c.CheckId,c.State,c.ResponseRevision,c.CurrentResponseRevision,c.Version,s.RequirementRevision,s.Version AS SchoolVersion FROM verification.ReportCheck c JOIN verification.SchoolVerification s ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId WHERE c.PeriodId=@period ORDER BY c.SchoolId,c.CheckId FOR JSON PATH,INCLUDE_NULL_VALUES";
            cmd.Parameters.AddWithValue("@period", Period); await using var reader = await cmd.ExecuteReaderAsync();
            var text = new System.Text.StringBuilder(); while (await reader.ReadAsync()) text.Append(reader.GetString(0)); return text.ToString();
        }
        public async Task<int> Count(string table, string predicate = "1=1")
        {
            Assert.Equal("CheckResponseHistory", table);
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM verification.[{table}] WHERE PeriodId=@period AND ({predicate})";
            cmd.Parameters.AddWithValue("@period", Period); return (int)(await cmd.ExecuteScalarAsync())!;
        }
        public async Task<int> CountEvents(string table)
        {
            Assert.Contains(table, new[] { "AuditEvent", "IdempotencyRecord" });
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM verification.[{table}] WHERE ResourceName LIKE @prefix";
            cmd.Parameters.AddWithValue("@prefix", $"verificationPeriods/{Period}/%"); return (int)(await cmd.ExecuteScalarAsync())!;
        }
        public async Task AssertCloseAudit(CloseReportConfig request, ClosedReportConfig response)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT ActorIssuer,ActorSubject,LegacyUserKey,BeforeVersion,AfterVersion,Reason,OccurredAtUtc FROM verification.AuditEvent WHERE ResourceName=@name AND Operation='CloseReportConfig' AND RequestId=@request";
            cmd.Parameters.AddWithValue("@name", request.Name); cmd.Parameters.AddWithValue("@request", request.RequestId!.Value);
            await using var r = await cmd.ExecuteReaderAsync(); Assert.True(await r.ReadAsync());
            Assert.Equal(Admin.Issuer, r.GetString(0)); Assert.Equal(Admin.Subject, r.GetGuid(1)); Assert.Equal(Admin.LegacyUserKey, r.GetString(2));
            Assert.Equal(Convert.FromBase64String(request.ETag[1..^1]), (byte[])r[3]);
            Assert.Equal(Convert.FromBase64String(response.Config.ETag[1..^1]), (byte[])r[4]);
            Assert.Equal(request.Reason, r.GetString(5)); Assert.Equal(response.Config.ClosedAt!.Value.UtcDateTime.Ticks, r.GetDateTime(6).Ticks);
            Assert.False(await r.ReadAsync());
        }
        public async ValueTask DisposeAsync()
        {
            await Execute("""
                SET XACT_ABORT ON; BEGIN TRANSACTION;
                UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@period;
                DELETE verification.CheckResponseHistory WHERE PeriodId=@period;
                DELETE verification.ReportCheck WHERE PeriodId=@period;
                DELETE verification.SchoolVerification WHERE PeriodId=@period;
                DELETE verification.ReportConfig WHERE PeriodId=@period;
                DELETE verification.VerificationStage WHERE PeriodId=@period;
                DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@period+'/%';
                DELETE verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/'+@period+'/%';
                COMMIT;
                """);
        }
    }
}
