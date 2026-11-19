using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReminderStatusRepository(IsolatedSqlDatabase database) : IReminderStatusRepository
{
    public async Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid reminderId, CancellationToken cancellationToken)
    {
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null
            || school.Check is not null || reminderId == Guid.Empty)
            throw new ArgumentException("A canonical reminder scope is required.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var result = await ReadWithinTransactionAsync(connection, transaction, school, reminderId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    internal static async Task<ReminderStatusFact?> ReadWithinTransactionAsync(SqlConnection connection,
        SqlTransaction transaction, VerificationResourceName school, Guid reminderId, CancellationToken cancellationToken)
    {
        Guid requestId; string etag, reason, intent; long revision; int outstanding;
        DateTimeOffset created; string? recipient, content;
        using (var query = new SqlCommand("""
            SELECT RequestId,ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,
                IntentState,CreatedAtUtc,RecipientSnapshotJson,ContentSnapshotJson
            FROM verification.ReminderRequest WITH(HOLDLOCK)
            WHERE ReminderId=@id AND PeriodId=@period AND SchoolId=@school
            """, connection, transaction))
        {
            Scope(query, school, reminderId);
            await using var row = await query.ExecuteReaderAsync(cancellationToken);
            if (!await row.ReadAsync(cancellationToken)) return null;
            requestId = row.GetGuid(0); etag = row.GetString(1); revision = row.GetInt64(2);
            reason = row.GetString(3); outstanding = row.GetInt32(4); intent = row.GetString(5);
            created = Utc(row.GetDateTime(6));
            recipient = row.IsDBNull(7) ? null : row.GetString(7);
            content = row.IsDBNull(8) ? null : row.GetString(8);
            if (await row.ReadAsync(cancellationToken)) throw new InvalidOperationException("Duplicate reminder ID.");
        }
        var attempts = new List<ReminderAttemptFact>();
        using (var query = new SqlCommand("""
            SELECT AttemptId,AttemptOrdinal,State,StartedAtUtc,FinishedAtUtc,AcceptedAtUtc,
                ErrorCode,ProviderReceiptId,ProviderRequestId,ProviderTraceId
            FROM verification.ReminderAttempt WITH(HOLDLOCK)
            WHERE ReminderId=@id ORDER BY AttemptOrdinal
            """, connection, transaction))
        {
            query.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = reminderId;
            await using var rows = await query.ExecuteReaderAsync(cancellationToken);
            while (await rows.ReadAsync(cancellationToken))
                attempts.Add(new(rows.GetGuid(0), rows.GetInt32(1), rows.GetString(2), Utc(rows.GetDateTime(3)),
                    rows.IsDBNull(4) ? null : Utc(rows.GetDateTime(4)),
                    rows.IsDBNull(5) ? null : Utc(rows.GetDateTime(5)),
                    rows.IsDBNull(6) ? null : rows.GetString(6),
                    rows.IsDBNull(7) ? null : rows.GetString(7),
                    rows.IsDBNull(8) ? null : rows.GetGuid(8),
                    rows.IsDBNull(9) ? null : rows.GetString(9)));
        }
        return new(reminderId, school.Name, requestId, etag, revision, reason, outstanding,
            intent, created, recipient, content, attempts.AsReadOnly());
    }

    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static void Scope(SqlCommand command, VerificationResourceName school, Guid id)
    {
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        command.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
    }
}
