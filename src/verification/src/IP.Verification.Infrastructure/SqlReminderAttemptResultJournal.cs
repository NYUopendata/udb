using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Reminders;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReminderAttemptResultJournal(IsolatedSqlDatabase database) : IReminderAttemptResultJournal
{
    public async Task<ReminderAttemptRecordStatus> RecordAsync(Guid reminderId, Guid attemptId,
        NotificationV2SubmissionResult result, DateTimeOffset observedAt,
        CancellationToken cancellationToken = default)
    {
        Validate(reminderId, attemptId, result, observedAt);
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);
            string state, intent;
            DateTime started;
            using (var read = new SqlCommand("""
                SELECT a.State,a.StartedAtUtc,r.IntentState
                FROM verification.ReminderRequest r WITH(UPDLOCK,HOLDLOCK)
                JOIN verification.ReminderAttempt a WITH(UPDLOCK,HOLDLOCK)
                    ON a.ReminderId=r.ReminderId
                WHERE r.ReminderId=@reminder AND a.AttemptId=@attempt
                """, connection, transaction))
            {
                BindIds(read, reminderId, attemptId);
                await using var row = await read.ExecuteReaderAsync(cancellationToken);
                if (!await row.ReadAsync(cancellationToken)) return ReminderAttemptRecordStatus.NotFound;
                state = row.GetString(0); started = row.GetDateTime(1); intent = row.GetString(2);
                if (await row.ReadAsync(cancellationToken))
                    throw new InvalidOperationException("Duplicate reminder attempt binding.");
            }
            if (state is "ACCEPTED" or "FAILED" or "UNKNOWN")
                return ReminderAttemptRecordStatus.AlreadyTerminal;
            if (state != "DISPATCHING" || intent != "QUEUED" || observedAt.UtcDateTime < started)
                return ReminderAttemptRecordStatus.InvalidState;

            using (var update = new SqlCommand("""
                UPDATE verification.ReminderAttempt SET
                    State=@state,FinishedAtUtc=@finished,
                    AcceptedAtUtc=CASE WHEN @state='ACCEPTED' THEN @finished ELSE NULL END,
                    ErrorCode=@error,ProviderReceiptId=@message,
                    ProviderRequestId=@providerRequest,ProviderTraceId=@trace
                WHERE ReminderId=@reminder AND AttemptId=@attempt AND State='DISPATCHING'
                """, connection, transaction))
            {
                BindIds(update, reminderId, attemptId);
                Put(update, "@state", SqlDbType.VarChar, result.State.ToString().ToUpperInvariant(), 16);
                Put(update, "@finished", SqlDbType.DateTime2, observedAt.UtcDateTime);
                Put(update, "@error", SqlDbType.VarChar, result.ErrorCode, 128);
                Put(update, "@message", SqlDbType.NVarChar, result.MessageId, 320);
                Put(update, "@providerRequest", SqlDbType.UniqueIdentifier, result.ProviderRequestId);
                Put(update, "@trace", SqlDbType.NVarChar, result.TraceId, 200);
                if (await update.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new InvalidOperationException("Reminder attempt changed during locked update.");
            }
            await transaction.CommitAsync(cancellationToken);
            return ReminderAttemptRecordStatus.Recorded;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private static void Validate(Guid reminderId, Guid attemptId,
        NotificationV2SubmissionResult result, DateTimeOffset observedAt)
    {
        if (reminderId == Guid.Empty || attemptId == Guid.Empty || result is null || observedAt == default
            || result.State is not (ReminderDeliveryState.Accepted or ReminderDeliveryState.Failed or ReminderDeliveryState.Unknown)
            || result.ErrorCode is { Length: > 128 } || result.MessageId is { Length: > 320 }
            || result.TraceId is { Length: > 200 } || result.ProviderRequestId == Guid.Empty)
            throw new ArgumentException("Invalid reminder attempt result.");
        if (result.State == ReminderDeliveryState.Accepted
            ? result.ErrorCode is not null || result.ProviderRequestId is null
                || string.IsNullOrWhiteSpace(result.MessageId) || result.SubmittedAt is null
            : string.IsNullOrWhiteSpace(result.ErrorCode) || result.SubmittedAt is not null)
            throw new ArgumentException("Inconsistent reminder attempt result.");
    }

    private static void BindIds(SqlCommand command, Guid reminderId, Guid attemptId)
    {
        command.Parameters.Add("@reminder", SqlDbType.UniqueIdentifier).Value = reminderId;
        command.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attemptId;
    }

    private static void Put(SqlCommand command, string name, SqlDbType type, object? value, int size = 0)
    {
        var parameter = size == 0 ? command.Parameters.Add(name, type) : command.Parameters.Add(name, type, size);
        parameter.Value = value ?? DBNull.Value;
    }
}
