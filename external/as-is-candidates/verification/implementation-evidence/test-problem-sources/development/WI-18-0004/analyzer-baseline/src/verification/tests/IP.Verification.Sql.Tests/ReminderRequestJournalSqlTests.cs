using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReminderRequestJournalSqlTests
{
    private static readonly VerificationActor Worker = new("issuer", Guid.Parse("2a0b6e86-46c8-4e21-bca2-4ac8f9c6d922"), "worker");

    [Fact]
    public async Task Skip_request_is_atomic_audited_and_replayed_without_an_attempt()
    {
        await using var fixture = await Fixture.Create();
        var journal = new SqlReminderRequestJournal(fixture.Database);
        var service = fixture.Service(journal);
        var request = new CreateReminderRequest(fixture.SchoolName, Guid.NewGuid());
        var first = await service.CreateAsync(Worker, request);
        var replay = await service.CreateAsync(Worker, request);

        Assert.Equal(ReminderCreateOutcome.Skipped, first.Outcome);
        Assert.Equal(ReminderCreateOutcome.Skipped, replay.Outcome);
        Assert.True(replay.Replayed);
        Assert.Equal(first.Resource!.ReminderId, replay.Resource!.ReminderId);
        Assert.Equal(1, await fixture.Count("ReminderRequest"));
        Assert.Equal(0, await fixture.Count("ReminderAttempt"));
        Assert.Equal(1, await fixture.AuditCount());
        Assert.Null(await journal.FindReplayAsync(Worker with { Subject = Guid.NewGuid() }, request, CancellationToken.None));
    }

    [Fact]
    public async Task Stale_progress_snapshot_cannot_create_a_skip_record()
    {
        await using var fixture = await Fixture.Create();
        var journal = new SqlReminderRequestJournal(fixture.Database);
        var snapshot = await fixture.Progress.ReadAsync(fixture.SchoolName, CancellationToken.None);
        Assert.NotNull(snapshot);
        await fixture.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@period AND SchoolId='s01'");

        var result = await journal.RecordSkippedAsync(Worker,
            new CreateReminderRequest(fixture.SchoolName, Guid.NewGuid()), snapshot!, CancellationToken.None);
        Assert.Equal(ReminderJournalStatus.VersionConflict, result.Status);
        Assert.Equal(0, await fixture.Count("ReminderRequest"));
        Assert.Equal(0, await fixture.AuditCount());
    }

    private sealed class Grants(string school) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [],
                [new(BusinessRole.Workgroup, VerificationOperation.CreateReminder, school, true)]));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public string Period { get; } = "reminder-" + Guid.NewGuid().ToString("N");
        public string SchoolName => $"verificationPeriods/{Period}/schoolVerifications/s01";
        public IsolatedSqlDatabase Database { get; } = new(
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        public SqlSchoolProgressReadRepository Progress { get; }
        private Fixture() => Progress = new(Database, new UnconfiguredSignatureEvidenceVerifier());
        public static async Task<Fixture> Create()
        {
            var fixture = new Fixture(); await new SchemaMigrator(fixture.Database).ApplyAsync();
            await fixture.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc)
                    VALUES(@period,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision)
                    VALUES(@period,'s01',1);
                INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision)
                    VALUES(@period,'s01',1,0,SYSUTCDATETIME(),N'synthetic-empty');
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1
                    WHERE PeriodId=@period AND SchoolId='s01';
                """);
            return fixture;
        }
        public ReminderCreateService Service(SqlReminderRequestJournal journal)
            => new(new(new Grants(SchoolName)), Progress, journal,
                new(TimeSpan.FromMinutes(5)), TimeProvider.System);
        public async Task Execute(string sql)
        {
            await using var connection = await Database.OpenAsync();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@period", Period);
            await command.ExecuteNonQueryAsync();
        }
        public async Task<int> Count(string table)
        {
            await using var connection = await Database.OpenAsync();
            using var command = new SqlCommand(table == "ReminderRequest"
                ? "SELECT COUNT(*) FROM verification.ReminderRequest WHERE PeriodId=@period"
                : "SELECT COUNT(*) FROM verification.ReminderAttempt a JOIN verification.ReminderRequest r ON r.ReminderId=a.ReminderId WHERE r.PeriodId=@period", connection);
            command.Parameters.AddWithValue("@period", Period);
            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        public async Task<int> AuditCount()
        {
            await using var connection = await Database.OpenAsync();
            using var command = new SqlCommand("SELECT COUNT(*) FROM verification.AuditEvent WHERE Operation='CreateReminder' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%'", connection);
            command.Parameters.AddWithValue("@period", Period);
            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        public async ValueTask DisposeAsync() => await Execute("""
            DELETE verification.AuditEvent WHERE Operation='CreateReminder' AND ResourceName LIKE 'verificationPeriods/'+@period+'/%';
            DELETE a FROM verification.ReminderAttempt a JOIN verification.ReminderRequest r ON r.ReminderId=a.ReminderId WHERE r.PeriodId=@period;
            DELETE verification.ReminderRequest WHERE PeriodId=@period;
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@period AND SchoolId='s01';
            DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@period;
            DELETE verification.SchoolVerification WHERE PeriodId=@period;
            DELETE verification.VerificationStage WHERE PeriodId=@period;
            """);
    }
}
