using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReminderRequestJournal(IsolatedSqlDatabase database) : IReminderRequestJournal
{
    public async Task<ReminderRequestReceipt?> FindReplayAsync(VerificationActor actor, CreateReminderRequest request,
        CancellationToken cancellationToken)
    {
        var school = Validate(actor, request);
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            using var command = Lookup(connection, null, actor, request, school, false);
            return await ReadAsync(command, request, cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<ReminderJournalResult> RecordSkippedAsync(VerificationActor actor, CreateReminderRequest request,
        SchoolProgressReadSnapshot snapshot, CancellationToken cancellationToken)
    {
        var school = Validate(actor, request);
        if (snapshot is null || snapshot.Facts is null || snapshot.Facts.Name != request.SchoolName
            || snapshot.FirstStage is null || snapshot.FirstStage.Name != $"verificationPeriods/{school.Period}/stages/first"
            || string.IsNullOrWhiteSpace(snapshot.ETag) || snapshot.ETag.Length > 256
            || SchoolProgress.Evaluate(snapshot.Facts).State is not
                (SchoolProgressState.Completed or SchoolProgressState.NoChecksRequired))
            return new(ReminderJournalStatus.DataUnavailable);
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Match the existing stage -> configs -> school lock order before touching the reminder journal.
            var current = await SqlSchoolProgressReadRepository.ReadWithinTransactionAsync(connection, transaction, school, cancellationToken);
            if (current is null) return new(ReminderJournalStatus.NotFound);
            if (current.ETag != snapshot.ETag || current.Facts.RequirementRevision != snapshot.Facts.RequirementRevision)
                return new(ReminderJournalStatus.VersionConflict);
            using (var lookup = Lookup(connection, transaction, actor, request, school, true))
            {
                var existing = await ReadAsync(lookup, request, cancellationToken);
                if (existing is not null)
                {
                    if (existing.ProgressETag != snapshot.ETag || existing.RequirementRevision != snapshot.Facts.RequirementRevision
                        || existing.Reason != "SKIPPED") return new(ReminderJournalStatus.RequestIdReused);
                    await transaction.CommitAsync(cancellationToken);
                    return new(ReminderJournalStatus.Replayed, existing);
                }
            }

            var reminderId = Guid.NewGuid(); DateTime created; byte[] version;
            using (var insert = new SqlCommand("""
                INSERT verification.ReminderRequest(ReminderId,PeriodId,SchoolId,RequestId,ActorIssuer,ActorSubject,
                    ProgressETag,RequirementRevision,Reason,OutstandingCheckCount,IntentState,CreatedAtUtc)
                OUTPUT inserted.CreatedAtUtc,inserted.Version
                VALUES(@id,@period,@school,@request,@issuer,@subject,@etag,@revision,'SKIPPED',0,'SKIPPED',SYSUTCDATETIME())
                """, connection, transaction))
            {
                Put(insert,"@id",SqlDbType.UniqueIdentifier,reminderId);
                Put(insert,"@period",SqlDbType.VarChar,school.Period,63); Put(insert,"@school",SqlDbType.VarChar,school.School!,63);
                Put(insert,"@request",SqlDbType.UniqueIdentifier,request.RequestId);
                Put(insert,"@issuer",SqlDbType.NVarChar,actor.Issuer,128); Put(insert,"@subject",SqlDbType.UniqueIdentifier,actor.Subject);
                Put(insert,"@etag",SqlDbType.NVarChar,snapshot.ETag,256);
                Put(insert,"@revision",SqlDbType.BigInt,snapshot.Facts.RequirementRevision);
                await using var reader = await insert.ExecuteReaderAsync(cancellationToken);
                if (!await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("Reminder insert returned no receipt.");
                created = reader.GetDateTime(0); version = (byte[])reader[1];
            }
            using (var audit = new SqlCommand("""
                INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                    AfterVersion,Reason,RequestId,OccurredAtUtc)
                VALUES(@audit,@issuer,@subject,@legacy,'CreateReminder',@resource,@version,N'SKIPPED',@request,@created)
                """, connection, transaction))
            {
                Put(audit,"@audit",SqlDbType.UniqueIdentifier,Guid.NewGuid());
                Put(audit,"@issuer",SqlDbType.NVarChar,actor.Issuer,-1); Put(audit,"@subject",SqlDbType.UniqueIdentifier,actor.Subject);
                Put(audit,"@legacy",SqlDbType.NVarChar,actor.LegacyUserKey,-1);
                Put(audit,"@resource",SqlDbType.VarChar,request.SchoolName+"/reminders/"+reminderId.ToString("N"),256);
                Put(audit,"@version",SqlDbType.Binary,version,8); Put(audit,"@request",SqlDbType.UniqueIdentifier,request.RequestId);
                Put(audit,"@created",SqlDbType.DateTime2,created);
                await audit.ExecuteNonQueryAsync(cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
            return new(ReminderJournalStatus.Committed, new(reminderId, request.SchoolName, request.RequestId,
                snapshot.ETag, snapshot.Facts.RequirementRevision, "SKIPPED", Utc(created)));
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    private static SqlCommand Lookup(SqlConnection connection, SqlTransaction? transaction, VerificationActor actor,
        CreateReminderRequest request, VerificationResourceName school, bool lockRow)
    {
        var table = lockRow ? "verification.ReminderRequest WITH(UPDLOCK,HOLDLOCK)" : "verification.ReminderRequest";
        var command = new SqlCommand($"""
            SELECT ReminderId,ProgressETag,RequirementRevision,Reason,CreatedAtUtc,IntentState
            FROM {table} WHERE ActorIssuer=@issuer AND ActorSubject=@subject
                AND PeriodId=@period AND SchoolId=@school AND RequestId=@request
            """, connection, transaction);
        Put(command,"@issuer",SqlDbType.NVarChar,actor.Issuer,128); Put(command,"@subject",SqlDbType.UniqueIdentifier,actor.Subject);
        Put(command,"@period",SqlDbType.VarChar,school.Period,63); Put(command,"@school",SqlDbType.VarChar,school.School!,63);
        Put(command,"@request",SqlDbType.UniqueIdentifier,request.RequestId);
        return command;
    }

    private static async Task<ReminderRequestReceipt?> ReadAsync(SqlCommand command, CreateReminderRequest request,
        CancellationToken cancellationToken)
    {
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        var reason = reader.GetString(3); var state = reader.GetString(5);
        if (!((state == "SKIPPED" && reason == "SKIPPED")
            || (state == "QUEUED" && reason is ("OUTSTANDING_CHECKS" or "AWAITING_SIGNATURE"))))
            throw new InvalidOperationException("Invalid reminder request state.");
        var result = new ReminderRequestReceipt(reader.GetGuid(0), request.SchoolName, request.RequestId,
            reader.GetString(1), reader.GetInt64(2), reason, Utc(reader.GetDateTime(4)));
        if (await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("Duplicate reminder request binding.");
        return result;
    }

    private static VerificationResourceName Validate(VerificationActor actor, CreateReminderRequest request)
    {
        if (actor is null || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer)
            || actor.Issuer.Length > 128 || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || request is null || request.RequestId == Guid.Empty
            || !VerificationResourceName.TryParse(request.SchoolName, out var school)
            || school!.School is null || school.Check is not null)
            throw new ArgumentException("Invalid reminder request scope.");
        var id = request.RequestId.ToString("D");
        if (id[14] != '4' || !"89ab".Contains(id[19])) throw new ArgumentException("requestId must be UUIDv4.");
        return school;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static bool Unavailable(SqlException error)
        => error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);
    private static void Put(SqlCommand command,string name,SqlDbType type,object value,int size=0)
    { var p=size==0?command.Parameters.Add(name,type):command.Parameters.Add(name,type,size);p.Value=value; }
}
