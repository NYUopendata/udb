using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class ReminderListSqlTests
{
    [Fact]
    public async Task Same_time_rows_page_by_canonical_id_and_exclude_newer_insert()
    {
        var database = new IsolatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        await new SchemaMigrator(database).ApplyAsync();
        var period = "remlist-" + Guid.NewGuid().ToString("N");
        var school = $"verificationPeriods/{period}/schoolVerifications/s01";
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        var sharedTime = DateTime.UtcNow.AddDays(-1);
        try
        {
            await Execute(database, period, "INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@period,'s01',1)");
            await Insert(database, period, ids[0], sharedTime);
            await Insert(database, period, ids[1], sharedTime);
            await Insert(database, period, ids[2], sharedTime);
            var repository = new SqlReminderListRepository(database);
            var first = await repository.ReadAsync(school, new(2), CancellationToken.None);
            var firstRows = first.Snapshot!.Reminders;
            var after = new ReminderPosition(firstRows[^1].CreatedAt, firstRows[^1].ReminderId);
            var newId = Guid.NewGuid();
            await Insert(database, period, newId, DateTime.UtcNow);
            var second = await repository.ReadAsync(school, new(2, first.Snapshot!.Upper, after), CancellationToken.None);
            Assert.Equal(ReminderListReadStatus.Found, first.Status);
            Assert.Equal(2, firstRows.Count);
            Assert.True(first.Snapshot.HasMore);
            Assert.Equal(ReminderListReadStatus.Found, second.Status);
            Assert.Single(second.Snapshot!.Reminders);
            Assert.False(second.Snapshot.HasMore);
            Assert.Equal(ids.OrderByDescending(x => x.ToString("N"), StringComparer.Ordinal),
                firstRows.Select(x => x.ReminderId).Concat(second.Snapshot.Reminders.Select(x => x.ReminderId)));
        }
        finally
        {
            await Execute(database, period, """
                DELETE verification.ReminderRequest WHERE PeriodId=@period;
                DELETE verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01';
                """);
        }
    }

    [Fact]
    public async Task Missing_school_returns_not_found_when_another_school_exists()
    {
        var database = new IsolatedSqlDatabase(
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
        await new SchemaMigrator(database).ApplyAsync();
        var period = "remlist-" + Guid.NewGuid().ToString("N");
        try
        {
            await Execute(database, period, "INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@period,'s01',1)");
            var repository = new SqlReminderListRepository(database);

            var result = await repository.ReadAsync($"verificationPeriods/{period}/schoolVerifications/s02", new(2), CancellationToken.None);

            Assert.Equal(ReminderListReadStatus.NotFound, result.Status);
        }
        finally
        {
            await Execute(database, period, "DELETE verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s01'");
        }
    }

    private static async Task Insert(IsolatedSqlDatabase database, string period, Guid id, DateTime created)
    {
        const string sql = """
            INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,IntentState,CreatedAtUtc)
            VALUES(@id,@period,'s01',NEWID(),N'issuer',NEWID(),N'etag',1,'SKIPPED',0,'SKIPPED',@created)
            """;
        await using var connection = await database.OpenAsync();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@period", period);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@created", created);
        await command.ExecuteNonQueryAsync();
    }
    private static async Task Execute(IsolatedSqlDatabase database, string period, string sql)
    {
        await using var connection = await database.OpenAsync();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@period", period);
        await command.ExecuteNonQueryAsync();
    }
}
