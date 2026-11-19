using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReminderJournalMigrationTests
{
    private static IsolatedSqlDatabase Database() => new(
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
        Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    [Fact]
    public async Task Queued_intent_and_unknown_attempt_are_durable_without_a_delivery_claim()
    {
        var db = Database(); await new SchemaMigrator(db).ApplyAsync();
        await using var c = await db.OpenAsync();
        Assert.Equal(18, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
        var period = "reminder-" + Guid.NewGuid().ToString("N"); var reminder = Guid.NewGuid(); var attempt = Guid.NewGuid();
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        try
        {
            await Execute(c, t, "INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@p,'s1')", period, reminder, attempt);
            await Execute(c, t, """
                INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                    ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,RecipientSnapshotJson,ContentSnapshotJson,IntentState,CreatedAtUtc)
                VALUES(@r,@p,'s1',NEWID(),N'issuer','2A0B6E86-46C8-4E21-BCA2-4AC8F9C6D922',
                    N'etag-1',1,'OUTSTANDING_CHECKS',1,N'{"to":["sink@example.invalid"]}',N'{"reason":"checks"}','QUEUED',SYSUTCDATETIME())
                """, period, reminder, attempt);
            await Execute(c, t, """
                INSERT verification.ReminderAttempt(AttemptId,ReminderId,AttemptOrdinal,State,StartedAtUtc,FinishedAtUtc,ErrorCode)
                VALUES(@a,@r,1,'UNKNOWN',SYSUTCDATETIME(),SYSUTCDATETIME(),'CONNECTION_LOST')
                """, period, reminder, attempt);
            Assert.Equal("UNKNOWN:CONNECTION_LOST:NULL", await Text(c, t,
                "SELECT CONCAT(State,':',ErrorCode,':',COALESCE(CONVERT(varchar(30),AcceptedAtUtc,126),'NULL')) FROM verification.ReminderAttempt WHERE AttemptId=@a",
                period, reminder, attempt));
            await Assert.ThrowsAsync<SqlException>(() => Execute(c, t, """
                INSERT verification.ReminderAttempt(AttemptId,ReminderId,AttemptOrdinal,State,StartedAtUtc,FinishedAtUtc,AcceptedAtUtc,ErrorCode)
                VALUES(NEWID(),@r,2,'UNKNOWN',SYSUTCDATETIME(),SYSUTCDATETIME(),SYSUTCDATETIME(),'CONNECTION_LOST')
                """, period, reminder, attempt));
        }
        finally { await t.RollbackAsync(); }
    }

    [Fact]
    public async Task Nonempty_reminder_blocks_empty_schema_rollback()
    {
        var db = Database(); var migrator = new SchemaMigrator(db); await migrator.ApplyAsync();
        await using var c = await db.OpenAsync(); var period = "reminder-" + Guid.NewGuid().ToString("N"); var reminder = Guid.NewGuid();
        try
        {
            await Execute(c, null, "INSERT verification.SchoolVerification(PeriodId,SchoolId) VALUES(@p,'s1')", period, reminder);
            await Execute(c, null, """
                INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                    ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,IntentState,CreatedAtUtc)
                VALUES(@r,@p,'s1',NEWID(),N'issuer','2A0B6E86-46C8-4E21-BCA2-4AC8F9C6D922',
                    N'etag-1',1,'SKIPPED',0,'SKIPPED',SYSUTCDATETIME())
                """, period, reminder);
            await Assert.ThrowsAsync<InvalidOperationException>(() => migrator.RevertEmptyAsync());
            Assert.Equal(18, await Scalar(c, "SELECT MAX(Version) FROM verification.SchemaMigration"));
        }
        finally
        {
            await Execute(c, null, "DELETE verification.ReminderRequest WHERE ReminderId=@r", period, reminder);
            await Execute(c, null, "DELETE verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'", period, reminder);
        }
    }

    private static async Task<int> Scalar(SqlConnection c, string sql)
    { using var cmd = new SqlCommand(sql, c); return Convert.ToInt32(await cmd.ExecuteScalarAsync()); }

    private static async Task<string> Text(SqlConnection c, SqlTransaction? t, string sql, string period, Guid reminder, Guid attempt)
    { using var cmd = Command(c, t, sql, period, reminder, attempt); return (string)(await cmd.ExecuteScalarAsync())!; }

    private static async Task Execute(SqlConnection c, SqlTransaction? t, string sql, string period, Guid reminder, Guid? attempt = null)
    { using var cmd = Command(c, t, sql, period, reminder, attempt); await cmd.ExecuteNonQueryAsync(); }

    private static SqlCommand Command(SqlConnection c, SqlTransaction? t, string sql, string period, Guid reminder, Guid? attempt)
    {
        var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.AddWithValue("@p", period); cmd.Parameters.AddWithValue("@r", reminder);
        if (attempt is not null) cmd.Parameters.AddWithValue("@a", attempt.Value);
        return cmd;
    }
}
