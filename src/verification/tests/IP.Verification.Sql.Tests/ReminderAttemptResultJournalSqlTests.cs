using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReminderAttemptResultJournalSqlTests
{
    [Fact]
    public async Task Unknown_provider_result_preserves_receipt_without_claiming_acceptance()
    {
        await using var fixture = new Fixture();
        await fixture.InitializeAsync();
        var journal = new SqlReminderAttemptResultJournal(fixture.Database);
        var messageId = new string('m', 300);
        var unknown = Unknown(messageId);

        var result = await journal.RecordAsync(fixture.ReminderId, fixture.AttemptId, unknown, DateTimeOffset.UtcNow);
        var stored = await fixture.ReadAsync();

        Assert.Equal(ReminderAttemptRecordStatus.Recorded, result);
        Assert.Equal("UNKNOWN", stored.State);
        Assert.Null(stored.AcceptedAt);
        Assert.Equal(messageId, stored.ProviderReceiptId);
        Assert.Equal("trace-unknown", stored.ProviderTraceId);
    }

    [Fact]
    public async Task Unknown_terminal_result_cannot_be_overwritten_by_later_acceptance()
    {
        await using var fixture = new Fixture();
        await fixture.InitializeAsync();
        var journal = new SqlReminderAttemptResultJournal(fixture.Database);
        var original = await journal.RecordAsync(fixture.ReminderId, fixture.AttemptId, Unknown("original"), DateTimeOffset.UtcNow);

        var result = await journal.RecordAsync(fixture.ReminderId, fixture.AttemptId, Accepted(), DateTimeOffset.UtcNow);
        var stored = await fixture.ReadAsync();

        Assert.Equal(ReminderAttemptRecordStatus.Recorded, original);
        Assert.Equal(ReminderAttemptRecordStatus.AlreadyTerminal, result);
        Assert.Equal("UNKNOWN", stored.State);
        Assert.Equal("original", stored.ProviderReceiptId);
        Assert.Null(stored.AcceptedAt);
    }

    [Fact]
    public async Task Accepted_provider_result_preserves_complete_receipt()
    {
        await using var fixture = new Fixture();
        await fixture.InitializeAsync();
        var journal = new SqlReminderAttemptResultJournal(fixture.Database);

        var result = await journal.RecordAsync(fixture.ReminderId, fixture.AttemptId, Accepted(), DateTimeOffset.UtcNow);
        var stored = await fixture.ReadAsync();

        Assert.Equal(ReminderAttemptRecordStatus.Recorded, result);
        Assert.Equal("ACCEPTED", stored.State);
        Assert.NotNull(stored.AcceptedAt);
        Assert.Equal("<mail-accepted@example.invalid>", stored.ProviderReceiptId);
        Assert.Equal(Guid.Parse("11111111-1111-4111-8111-111111111111"), stored.ProviderRequestId);
        Assert.Null(stored.ErrorCode);
    }

    [Fact]
    public async Task Unrelated_attempt_does_not_change_dispatching_attempt()
    {
        await using var fixture = new Fixture();
        await fixture.InitializeAsync();
        var journal = new SqlReminderAttemptResultJournal(fixture.Database);

        var result = await journal.RecordAsync(fixture.ReminderId, Guid.NewGuid(), Accepted(), DateTimeOffset.UtcNow);
        var stored = await fixture.ReadAsync();

        Assert.Equal(ReminderAttemptRecordStatus.NotFound, result);
        Assert.Equal("DISPATCHING", stored.State);
        Assert.Null(stored.AcceptedAt);
        Assert.Null(stored.ProviderReceiptId);
    }

    private NotificationV2SubmissionResult Unknown(string messageId)
        => NotificationV2SubmissionResult.FromResponse(502, $$"""
            {"type":"about:blank","title":"Interrupted","status":502,"code":"smtp_unknown",
             "traceId":"trace-unknown","submissionState":"unknown","messageId":"{{messageId}}"}
            """);

    private NotificationV2SubmissionResult Accepted()
        => NotificationV2SubmissionResult.FromResponse(200, """
            {"requestId":"11111111-1111-4111-8111-111111111111",
             "messageId":"<mail-accepted@example.invalid>","status":"submitted",
             "type":"OpenDataVerificationReminder","templateRevision":"1.0.0",
             "submittedAt":"2026-11-19T08:00:00Z"}
            """);

    private sealed class Fixture : IAsyncDisposable
    {
        public string Period { get; } = "reminder-result-" + Guid.NewGuid().ToString("N");
        public Guid ReminderId { get; } = Guid.NewGuid();
        public Guid AttemptId { get; } = Guid.NewGuid();
        public IsolatedSqlDatabase Database { get; } = new(
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

        public async Task InitializeAsync()
        {
            await new SchemaMigrator(Database).ApplyAsync();
            await ExecuteAsync("""
                INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@period,'s01');
                INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                    ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,RecipientSnapshotJson,
                    ContentSnapshotJson,IntentState,CreatedAtUtc)
                VALUES(@reminder,@period,'s01',NEWID(),N'issuer',NEWID(),N'etag',1,
                    'OUTSTANDING_CHECKS',1,N'{"to":["sink@example.invalid"]}',N'{"reason":"checks"}',
                    'QUEUED',DATEADD(minute,-2,SYSUTCDATETIME()));
                INSERT verification.ReminderAttempt(AttemptId,ReminderId,AttemptOrdinal,State,StartedAtUtc)
                VALUES(@attempt,@reminder,1,'DISPATCHING',DATEADD(minute,-1,SYSUTCDATETIME()));
                """);
        }

        public async Task<ReminderAttemptFact> ReadAsync()
        {
            var fact = await new SqlReminderStatusRepository(Database).ReadAsync(
                $"verificationPeriods/{Period}/schoolVerifications/s01", ReminderId, CancellationToken.None);
            return fact!.Attempts.Single();
        }

        private async Task ExecuteAsync(string sql)
        {
            await using var connection = await Database.OpenAsync();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@period", Period);
            command.Parameters.AddWithValue("@reminder", ReminderId);
            command.Parameters.AddWithValue("@attempt", AttemptId);
            await command.ExecuteNonQueryAsync();
        }

        public async ValueTask DisposeAsync() => await ExecuteAsync("""
            DELETE verification.ReminderAttempt WHERE AttemptId=@attempt;
            DELETE verification.ReminderRequest WHERE ReminderId=@reminder;
            DELETE verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01';
            """);
    }
}
