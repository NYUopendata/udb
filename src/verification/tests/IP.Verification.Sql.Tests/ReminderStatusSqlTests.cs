using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReminderStatusSqlTests
{
    [Fact]
    public async Task Scoped_snapshot_keeps_unknown_attempt_and_excludes_other_school()
    {
        var database = new IsolatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        await new SchemaMigrator(database).ApplyAsync();
        var period = "remstatus-" + Guid.NewGuid().ToString("N");
        var id = Guid.NewGuid();
        try
        {
            await Execute(database, period, id, """
                INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision)
                    VALUES(@period,'s01',1);
                INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                    ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,RecipientSnapshotJson,
                    ContentSnapshotJson,IntentState,CreatedAtUtc)
                    VALUES(@id,@period,'s01',NEWID(),N'issuer',NEWID(),N'etag',1,
                    'OUTSTANDING_CHECKS',1,N'{}',N'{}','QUEUED',DATEADD(minute,-2,SYSUTCDATETIME()));
                INSERT verification.ReminderAttempt(AttemptId,ReminderId,AttemptOrdinal,State,StartedAtUtc,
                    FinishedAtUtc,ErrorCode,ProviderReceiptId,ProviderRequestId,ProviderTraceId)
                    VALUES(NEWID(),@id,1,'UNKNOWN',DATEADD(minute,-1,SYSUTCDATETIME()),SYSUTCDATETIME(),
                        'TIMEOUT',REPLICATE(N'm',300),'11111111-1111-4111-8111-111111111111',N'trace-unknown');
                """);
            var read = new SqlReminderStatusRepository(database);
            var school = $"verificationPeriods/{period}/schoolVerifications/s01";
            var fact = await read.ReadAsync(school, id, CancellationToken.None);
            Assert.NotNull(fact);
            Assert.Equal("QUEUED", fact.IntentState);
            Assert.Equal("UNKNOWN", Assert.Single(fact.Attempts).State);
            Assert.Equal("TIMEOUT", fact.Attempts[0].ErrorCode);
            Assert.Equal(300, fact.Attempts[0].ProviderReceiptId!.Length);
            Assert.Equal(Guid.Parse("11111111-1111-4111-8111-111111111111"), fact.Attempts[0].ProviderRequestId);
            Assert.Equal("trace-unknown", fact.Attempts[0].ProviderTraceId);
            Assert.Null(await read.ReadAsync($"verificationPeriods/{period}/schoolVerifications/s02", id, CancellationToken.None));
        }
        finally
        {
            await Execute(database, period, id, """
                DELETE verification.ReminderAttempt WHERE ReminderId=@id;
                DELETE verification.ReminderRequest WHERE ReminderId=@id;
                DELETE verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01';
                """);
        }
    }

    private static async Task Execute(IsolatedSqlDatabase database, string period, Guid id, string sql)
    {
        await using var connection = await database.OpenAsync();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@period", period);
        command.Parameters.AddWithValue("@id", id);
        await command.ExecuteNonQueryAsync();
    }
}
