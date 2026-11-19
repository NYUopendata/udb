using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReportRepositoryTests
{
    private static readonly VerificationActor Actor = new("https://identity.example.invalid", Guid.Parse("11111111-1111-1111-1111-111111111111"), "legacy-actor-a");

    [Fact]
    public async Task Two_responses_preserve_history_and_atomically_advance_check_school_and_audit()
    {
        await using var f = await Fixture.Create();
        var first = await f.Request();
        var one = await f.Repository.PersistResponseAsync(Actor, first with { Comment = "待說明：學生數'; DROP TABLE ignored;--" });
        Assert.Equal(ResponseWriteStatus.Committed, one.Status);
        Assert.Equal(1, one.Response!.ResponseRevision); Assert.Equal(2, one.Response.RequirementRevision);
        Assert.NotEqual(first.ETag, one.Response.ETag);
        var second = await f.Request();
        var two = await f.Repository.PersistResponseAsync(Actor, second with { Comment = "第二次回報" });
        Assert.Equal(ResponseWriteStatus.Committed, two.Status);
        Assert.Equal(2, two.Response!.ResponseRevision); Assert.Equal(3, two.Response.RequirementRevision);
        Assert.Equal(Actor, two.Response.Actor);
        await f.AssertCounts(2, 2, 2, 3);
        var current = await f.Repository.ReadAsync(f.Name);
        Assert.Equal("COMPLETED", current!.State); Assert.Equal(2, current.CurrentResponseRevision);
        Assert.Equal(two.Response.ETag, current.ETag);
        Assert.Equal(["待說明：學生數'; DROP TABLE ignored;--", "第二次回報"], await f.Comments());
        await f.AssertAuditAndHistory(first, one.Response, Actor);
        await f.AssertAuditAndHistory(second, two.Response, Actor);
        await f.AssertOtherResourcesUntouched();
    }

    [Fact]
    public async Task Retry_returns_original_receipt_even_after_a_later_success()
    {
        await using var f = await Fixture.Create(); var first = await f.Request();
        var one = await f.Repository.PersistResponseAsync(Actor, first);
        Assert.Equal(ResponseWriteStatus.Committed, one.Status);
        var duplicate = await f.Repository.PersistResponseAsync(Actor, first);
        Assert.Equal(ResponseWriteStatus.Replayed, duplicate.Status); Assert.Equal(one.Response, duplicate.Response);
        var two = await f.Repository.PersistResponseAsync(Actor, (await f.Request()) with { Comment = "later" });
        Assert.Equal(ResponseWriteStatus.Committed, two.Status);
        var old = await f.Repository.PersistResponseAsync(Actor, first);
        Assert.Equal(ResponseWriteStatus.Replayed, old.Status); Assert.Equal(one.Response, old.Response);
        await f.AssertCounts(2, 2, 2, 3);
    }

    [Fact]
    public async Task Request_id_reuse_with_changed_payload_is_rejected_before_stale_etag()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        Assert.Equal(ResponseWriteStatus.RequestIdReused, (await f.Repository.PersistResponseAsync(Actor, request with { Comment = "different" })).Status);
        await f.AssertCounts(1, 1, 1, 2);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Other_subject_or_issuer_cannot_reuse_success_receipt(bool otherIssuer)
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        var other = otherIssuer ? Actor with { Issuer = "https://another.example.invalid" }
            : Actor with { Subject = Guid.Parse("22222222-2222-2222-2222-222222222222"), LegacyUserKey = "legacy-actor-b" };
        Assert.Equal(ResponseWriteStatus.VersionConflict, (await f.Repository.PersistResponseAsync(other, request)).Status);
        var fresh = await f.Request();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(other, fresh with { RequestId = request.RequestId })).Status);
        await f.AssertCounts(2, 2, 2, 3);
    }

    [Fact]
    public async Task Same_request_id_for_another_target_is_independent()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        var other = await f.Request(f.OtherReport);
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, other with { RequestId = request.RequestId })).Status);
        await f.AssertCounts(2, 2, 2, 3);
    }

    [Fact]
    public async Task Same_old_etag_concurrent_writers_have_only_one_success()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        var results = await Task.WhenAll(f.Repository.PersistResponseAsync(Actor, request),
            f.Repository.PersistResponseAsync(Actor, request with { RequestId = Guid.NewGuid(), Comment = "contender" }));
        Assert.Single(results, r => r.Status == ResponseWriteStatus.Committed);
        Assert.Single(results, r => r.Status == ResponseWriteStatus.VersionConflict);
        await f.AssertCounts(1, 1, 1, 2);
    }

    [Fact]
    public async Task Concurrent_identical_requests_commit_once()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        var results = await Task.WhenAll(f.Repository.PersistResponseAsync(Actor, request), f.Repository.PersistResponseAsync(Actor, request));
        Assert.Single(results, r => r.Status == ResponseWriteStatus.Committed);
        Assert.Single(results, r => r.Status == ResponseWriteStatus.Replayed);
        Assert.Equal(results[0].Response, results[1].Response);
        await f.AssertCounts(1, 1, 1, 2);
    }

    [Fact]
    public async Task Concurrent_reads_observe_one_check_and_school_version_snapshot()
    {
        await using var f = await Fixture.Create();
        var writer = Task.Run(async () =>
        {
            for (var i = 0; i < 12; i++)
                Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, await f.Request())).Status);
        });
        var readers = Enumerable.Range(0, 3).Select(_ => Task.Run(async () =>
        {
            for (var i = 0; i < 20; i++)
            {
                var snapshot = await f.Repository.ReadAsync(f.Name);
                Assert.Equal(snapshot!.ResponseRevision + 1, snapshot.RequirementRevision);
            }
        }));
        await Task.WhenAll(readers.Append(writer));
        await f.AssertCounts(12, 12, 12, 13);
    }

    [Theory]
    [InlineData(false, "AuditEvent")]
    [InlineData(true, "AuditEvent")]
    [InlineData(false, "IdempotencyRecord")]
    [InlineData(true, "IdempotencyRecord")]
    public async Task Late_write_failure_rolls_back_every_write_and_retry_commits_once(bool afterSuccess, string table)
    {
        await using var f = await Fixture.Create();
        if (afterSuccess) Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, await f.Request())).Status);
        var request = await f.Request(); var before = await f.Repository.ReadAsync(f.Name);
        Assert.Contains(table, new[] { "AuditEvent", "IdempotencyRecord" });
        await f.Execute($"CREATE TRIGGER verification.wi06_audit_fault ON verification.[{table}] AFTER INSERT AS BEGIN THROW 51001, 'Synthetic persistence failure', 1; END");
        try
        {
            var failure = await Assert.ThrowsAsync<SqlException>(() => f.Repository.PersistResponseAsync(Actor, request));
            Assert.Contains(failure.Errors.Cast<SqlError>(), e => e.Number == 51001);
        }
        finally { await f.Execute("DROP TRIGGER verification.wi06_audit_fault"); }
        Assert.Equal(before, await f.Repository.ReadAsync(f.Name));
        var count = afterSuccess ? 1 : 0;
        await f.AssertCounts(count, count, count, count + 1);
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        await f.AssertCounts(count + 1, count + 1, count + 1, count + 2);
    }

    [Fact]
    public async Task Changed_data_revision_is_not_hidden_by_a_current_etag()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        Assert.Equal(ResponseWriteStatus.DataRevisionConflict,
            (await f.Repository.PersistResponseAsync(Actor, request with { DataRevision = "another-data-version" })).Status);
        await f.AssertCounts(0, 0, 0, 1);
    }

    [Fact]
    public async Task Without_request_id_stale_retries_do_not_create_a_second_response()
    {
        await using var f = await Fixture.Create(); var request = (await f.Request()) with { RequestId = null };
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        Assert.Equal(ResponseWriteStatus.VersionConflict, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        await f.AssertCounts(1, 1, 0, 2);
    }

    [Fact]
    public async Task Expired_receipt_does_not_bypass_current_version_checks()
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        Assert.Equal(ResponseWriteStatus.Committed, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(hour,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(hour,-1,SYSUTCDATETIME()) WHERE ResourceName=@name");
        Assert.Equal(ResponseWriteStatus.VersionConflict, (await f.Repository.PersistResponseAsync(Actor, request)).Status);
        await f.AssertCounts(1, 1, 1, 2);
    }

    [Theory]
    [InlineData("etag")]
    [InlineData("etag-null")]
    [InlineData("request-id")]
    [InlineData("name")]
    public async Task Malformed_persistence_request_does_not_write(string invalid)
    {
        await using var f = await Fixture.Create(); var request = await f.Request();
        request = invalid switch
        {
            "etag" => request with { ETag = "secret-sentinel" },
            "etag-null" => request with { ETag = null! },
            "request-id" => request with { RequestId = Guid.Empty },
            _ => request with { Name = "verificationPeriods/p1" }
        };
        var error = await Assert.ThrowsAsync<ArgumentException>(() => f.Repository.PersistResponseAsync(Actor, request));
        Assert.DoesNotContain("secret-sentinel", error.Message);
        await f.AssertCounts(0, 0, 0, 1);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IsolatedSqlDatabase database;
        public SqlReportRepository Repository { get; }
        public string Period { get; } = "fixture-" + Guid.NewGuid().ToString("N");
        public string Name => $"verificationPeriods/{Period}/schoolVerifications/s01/reportChecks/r1";
        public string OtherReport => $"verificationPeriods/{Period}/schoolVerifications/s01/reportChecks/r2";
        private Fixture(IsolatedSqlDatabase database)
        { this.database = database; Repository = new(database, TimeSpan.FromMinutes(5)); }
        public static async Task<Fixture> Create()
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
                Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await new SchemaMigrator(db).ApplyAsync();
            var fixture = new Fixture(db);
            await fixture.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                    VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage)
                    VALUES(@period,'c1','report1','first'),(@period,'c2','report2','first');
                INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s01'),(@period,'s02');
                INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision)
                    VALUES(@period,'s01','r1','report1',N'd1'),(@period,'s01','r2','report2',N'd1'),(@period,'s02','r1','report1',N'd1');
                """);
            return fixture;
        }
        public async Task<ResponseWrite> Request(string? name = null)
        {
            name ??= Name; var snapshot = await Repository.ReadAsync(name); Assert.NotNull(snapshot);
            return new(name, snapshot.ETag, snapshot.DataRevision, "", Guid.NewGuid());
        }
        public async Task Execute(string sql)
        {
            await using var c = await database.OpenAsync(); using var command = c.CreateCommand();
            command.CommandText = sql;
            if (sql.Contains("@period", StringComparison.Ordinal)) command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = Period;
            if (sql.Contains("@name", StringComparison.Ordinal)) command.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = Name;
            await command.ExecuteNonQueryAsync();
        }
        public async Task AssertCounts(int histories, int audits, int receipts, long revision)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = """
                SELECT (SELECT COUNT(*) FROM verification.CheckResponseHistory WHERE PeriodId=@period),
                (SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE @prefix),
                (SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE ResourceName LIKE @prefix),
                (SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01');
                """;
            cmd.Parameters.AddWithValue("@period", Period); cmd.Parameters.AddWithValue("@prefix", $"verificationPeriods/{Period}/%");
            await using var reader = await cmd.ExecuteReaderAsync(); Assert.True(await reader.ReadAsync());
            Assert.Equal(histories, reader.GetInt32(0)); Assert.Equal(audits, reader.GetInt32(1));
            Assert.Equal(receipts, reader.GetInt32(2)); Assert.Equal(revision, reader.GetInt64(3));
        }
        public async Task<string[]> Comments()
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Comment FROM verification.CheckResponseHistory WHERE PeriodId=@period AND SchoolId='s01' AND CheckId='r1' ORDER BY ResponseRevision";
            cmd.Parameters.AddWithValue("@period", Period); await using var reader = await cmd.ExecuteReaderAsync();
            var values = new List<string>(); while (await reader.ReadAsync()) values.Add(reader.GetString(0)); return values.ToArray();
        }
        public async Task AssertAuditAndHistory(ResponseWrite request, PersistedResponse response, VerificationActor actor)
        {
            await using var c = await database.OpenAsync(); using var cmd = c.CreateCommand();
            cmd.CommandText = """
                SELECT a.ActorIssuer,a.ActorSubject,a.LegacyUserKey,a.Operation,a.BeforeVersion,a.AfterVersion,a.OccurredAtUtc,
                    h.ActorIssuer,h.ActorSubject,h.LegacyUserKey,h.DataRevision,h.Comment,h.RecordedAtUtc
                FROM verification.AuditEvent a CROSS JOIN verification.CheckResponseHistory h
                WHERE a.ResourceName=@name AND a.RequestId=@request AND h.PeriodId=@period AND h.SchoolId='s01' AND h.CheckId='r1' AND h.ResponseRevision=@revision
                """;
            cmd.Parameters.AddWithValue("@period", Period); cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@request", request.RequestId!.Value); cmd.Parameters.AddWithValue("@revision", response.ResponseRevision);
            await using var reader = await cmd.ExecuteReaderAsync(); Assert.True(await reader.ReadAsync());
            Assert.Equal(actor.Issuer, reader.GetString(0)); Assert.Equal(actor.Subject, reader.GetGuid(1));
            Assert.Equal(actor.LegacyUserKey, reader.GetString(2)); Assert.Equal("RespondReportCheck", reader.GetString(3));
            Assert.Equal(Convert.FromBase64String(request.ETag[1..^1]), (byte[])reader[4]);
            Assert.Equal(Convert.FromBase64String(response.ETag[1..^1]), (byte[])reader[5]);
            Assert.Equal(response.UpdateTime.UtcDateTime.Ticks, reader.GetDateTime(6).Ticks);
            Assert.Equal(actor.Issuer, reader.GetString(7)); Assert.Equal(actor.Subject, reader.GetGuid(8));
            Assert.Equal(actor.LegacyUserKey, reader.GetString(9)); Assert.Equal(response.DataRevision, reader.GetString(10));
            Assert.Equal(response.Comment, reader.GetString(11)); Assert.Equal(response.UpdateTime.UtcDateTime.Ticks, reader.GetDateTime(12).Ticks);
            Assert.False(await reader.ReadAsync());
        }
        public async Task AssertOtherResourcesUntouched()
        {
            var other = await Repository.ReadAsync(OtherReport);
            Assert.Equal("PENDING", other!.State); Assert.Equal(0, other.ResponseRevision);
            var school = await Repository.ReadAsync(Name.Replace("/s01/", "/s02/"));
            Assert.Equal("PENDING", school!.State); Assert.Equal(0, school.ResponseRevision); Assert.Equal(1, school.RequirementRevision);
        }
        public async ValueTask DisposeAsync()
        {
            // Only this fixture's synthetic rows. Never a database reset or unscoped delete.
            await using var c = await database.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
            using var cmd = c.CreateCommand(); cmd.Transaction = t;
            cmd.CommandText = """
                UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL WHERE PeriodId=@period;
                DELETE verification.CheckResponseHistory WHERE PeriodId=@period;
                DELETE verification.ReportCheck WHERE PeriodId=@period;
                DELETE verification.SchoolVerification WHERE PeriodId=@period;
                DELETE verification.ReportConfig WHERE PeriodId=@period;
                DELETE verification.VerificationStage WHERE PeriodId=@period;
                DELETE verification.AuditEvent WHERE ResourceName LIKE @prefix;
                DELETE verification.IdempotencyRecord WHERE ResourceName LIKE @prefix;
                """;
            cmd.Parameters.AddWithValue("@period", Period); cmd.Parameters.AddWithValue("@prefix", $"verificationPeriods/{Period}/%");
            await cmd.ExecuteNonQueryAsync(); await t.CommitAsync();
        }
    }
}
