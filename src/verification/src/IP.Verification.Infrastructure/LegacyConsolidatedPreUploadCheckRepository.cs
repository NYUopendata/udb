using System.Data;
using System.Globalization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// School check Respond/Withdraw on the legacy tables. RESULT keeps the legacy business row (SEQ_RPT key,
// serial +1 on every modification, ACTIVE=N on withdrawal); RESULT_LOG is the immutable history, audit and
// replay record; FORM_UNIVERSITY carries the school check state and ROW_VERSION; SIGNATURE carries the
// school requirement revision. All of them commit or roll back together.
public sealed class LegacyConsolidatedPreUploadCheckRepository : IPreUploadCheckRepository
{
    private const int CommentCapacity = 200; // RESULT.COMMENT / RESULT_LOG.COMMENT nvarchar(200), UTF-16 units.
    private const string ResultSequence = "SEQ_RPT";
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly long retentionMilliseconds;

    public LegacyConsolidatedPreUploadCheckRepository(LegacyConsolidatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention.TotalMilliseconds < 1) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database;
        retentionMilliseconds = checked((long)idempotencyRetention.TotalMilliseconds);
    }

    public async Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var before = Validate(actor, request);
        if (request.Command.Comment is { Length: > CommentCapacity }) return new(PreUploadCheckWriteStatus.InvalidRequest);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var result = await ExecuteTransaction(c, t, actor, request, before, cancellationToken);
            if (result.Status == PreUploadCheckWriteStatus.Committed) await t.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private async Task<PreUploadCheckWriteResult> ExecuteTransaction(SqlConnection c, SqlTransaction t,
        VerificationActor actor, PreUploadCheckWrite request, byte[] before, CancellationToken ct)
    {
        var command = request.Command;
        // The school check row lock is taken first, so an identical concurrent request waits and then replays.
        var state = await new LegacyCheckSnapshotReader(c, t).ReadAsync(command.Name, true, ct);
        if (request.RequestId is { } requestId && state is not null)
        {
            var replay = await Replay(c, t, actor, command, requestId, state, ct);
            if (replay is not null) return replay;
        }
        if (state is null) return new(PreUploadCheckWriteStatus.NotFound);
        if (state.Requirement is null || state.HasEverSubmitted is null) return new(PreUploadCheckWriteStatus.DataUnavailable);
        var school = $"verificationPeriods/{ResourceOf(command.Name).Period}/schoolVerifications/{ResourceOf(command.Name).School}";
        // Unlock grants and source-change rechecks are not on the legacy path yet.
        var decision = new CheckWorkRestoration().Execute(command, state.Snapshot,
            new SchoolSubmissionHistory(school, state.Requirement.Value, state.HasEverSubmitted.Value));
        if (decision.Outcome != PreUploadCheckOutcome.Ready) return new(Map(decision.Outcome));
        var change = decision.Transition!;
        // Editing a signed school immediately invalidates its current signature (ruled business behavior).
        // A managed submission records the requirement revision it signed, so raising the school revision
        // below invalidates it while its history stays intact. The new system starts at a period boundary, so
        // old-system signatures (HAVE_FILE only, no revision) belong to historical periods; in the current period
        // they are a data anomaly and, like dangling pointers, fail closed.
        if (change.InvalidateSignature && !await ManagedSubmission(c, t, state, ct))
            return new(PreUploadCheckWriteStatus.DataUnavailable);
        var respond = command.Operation == PreUploadCheckOperation.Respond;
        var userSerial = await new LegacyAuditUserReader().ReadAsync(c, t, actor.LegacyUserKey, ct);
        var now = await Now(c, t, ct);
        string resultKey;
        string mode;
        if (respond && state.ResultKey is null)
        {
            resultKey = await new LegacySequenceAllocator().AllocateAsync(c, t, ResultSequence, ct);
            mode = "Add";
            using var insert = new SqlCommand("""
                INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,
                    ERROR_ID,COMMENT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,UNIVERSITY_KEY)
                VALUES(@result,1,@form,N'已檢核',@comment,N'Y',CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),
                    @user,@userSerial,@school)
                """, c, t);
            insert.Parameters.Add("@result", SqlDbType.NVarChar, 12).Value = resultKey;
            insert.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = state.Form;
            insert.Parameters.Add("@comment", SqlDbType.NVarChar, CommentCapacity).Value = change.NewResponseComment!;
            insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            insert.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            insert.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
            insert.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = state.School;
            await insert.ExecuteNonQueryAsync(ct);
        }
        else
        {
            if (state.ResultKey is null) throw new InvalidOperationException("Completed check has no current legacy result.");
            resultKey = state.ResultKey;
            mode = respond ? "Update" : "Delete";
            using var update = new SqlCommand("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_RESULT
                SET AUDIT_RESULT_SERIAL_KEY=AUDIT_RESULT_SERIAL_KEY+1,
                    COMMENT=CASE WHEN @respond=1 THEN @comment ELSE COMMENT END,
                    ACTIVE=CASE WHEN @respond=1 THEN N'Y' ELSE N'N' END,
                    TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),
                    TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
                WHERE AUDIT_RESULT_KEY=@result AND QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@school
                    AND ACTIVE=N'Y' AND AUDIT_RESULT_SERIAL_KEY<2147483647;
                IF @@ROWCOUNT<>1 THROW 51060,'Legacy result changed during command',1;
                """, c, t);
            update.Parameters.Add("@respond", SqlDbType.Bit).Value = respond;
            update.Parameters.Add("@comment", SqlDbType.NVarChar, CommentCapacity).Value = (object?)change.NewResponseComment ?? DBNull.Value;
            update.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            update.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            update.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
            update.Parameters.Add("@result", SqlDbType.NVarChar, 12).Value = resultKey;
            update.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = state.Form;
            update.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = state.School;
            await update.ExecuteNonQueryAsync(ct);
        }
        byte[] after;
        using (var check = new SqlCommand("""
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY
            SET CHECK_STATUS=@status,RESPONSE_REVISION=@revision,CURRENT_RESULT_KEY=@current,UPDATED_AT_UTC=@now
            OUTPUT INSERTED.ROW_VERSION
            WHERE QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@school AND ROW_VERSION=@before
                AND APPLICABILITY_GENERATION=@generation;
            """, c, t))
        {
            check.Parameters.Add("@status", SqlDbType.VarChar, 12).Value = change.State;
            check.Parameters.Add("@revision", SqlDbType.BigInt).Value = change.ResponseRevision;
            check.Parameters.Add("@current", SqlDbType.NVarChar, 12).Value = respond ? resultKey : DBNull.Value;
            check.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            check.Parameters.Add("@form", SqlDbType.NVarChar, 12).Value = state.Form;
            check.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = state.School;
            check.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            check.Parameters.Add("@generation", SqlDbType.BigInt).Value = state.Generation;
            after = await check.ExecuteScalarAsync(ct) as byte[]
                ?? throw new InvalidOperationException("School check changed while locked.");
        }
        // REQUIREMENT_REVISION is an enhancement column; the legacy-visible signature row is not modified.
        using (var requirement = new SqlCommand("""
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET REQUIREMENT_REVISION=@next
            WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First' AND ACTIVE=N'Y'
                AND REQUIREMENT_REVISION=@old;
            IF @@ROWCOUNT<>1 THROW 51061,'School requirement changed during command',1;
            """, c, t))
        {
            requirement.Parameters.Add("@next", SqlDbType.BigInt).Value = change.RequirementRevision;
            requirement.Parameters.Add("@old", SqlDbType.BigInt).Value = state.Requirement.Value;
            requirement.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = state.Period;
            requirement.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = state.School;
            await requirement.ExecuteNonQueryAsync(ct);
        }
        using (var history = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG(AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,
                ERROR_ID,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,
                UNIVERSITY_KEY,RESPONSE_REVISION,APPLICABILITY_GENERATION,DATA_REVISION,EVENT_TYPE,ACTOR_ISSUER,
                ACTOR_SUBJECT,RECORDED_AT_UTC,REQUEST_ID,BEFORE_VERSION,AFTER_VERSION,REQUIREMENT_REVISION)
            SELECT AUDIT_RESULT_KEY,AUDIT_RESULT_SERIAL_KEY,QA_OPENDATA_STAT_KEY,ERROR_ID,COMMENT,ACTIVE,@mode,
                TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'','',UNIVERSITY_KEY,@revision,@generation,@data,@event,
                @issuer,@subject,@now,@request,@before,@after,@requirement
            FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT WHERE AUDIT_RESULT_KEY=@result AND QA_OPENDATA_STAT_KEY=@form;
            IF @@ROWCOUNT<>1 THROW 51062,'Legacy result history was not recorded',1;
            """, c, t))
        {
            history.Parameters.Add("@mode", SqlDbType.VarChar, 10).Value = mode;
            history.Parameters.Add("@revision", SqlDbType.BigInt).Value = change.ResponseRevision;
            history.Parameters.Add("@generation", SqlDbType.BigInt).Value = state.Generation;
            history.Parameters.Add("@data", SqlDbType.NVarChar, 128).Value = change.DataRevision;
            history.Parameters.Add("@event", SqlDbType.VarChar, 12).Value = respond ? "RESPONDED" : "WITHDRAWN";
            history.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
            history.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            history.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            history.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = (object?)request.RequestId ?? DBNull.Value;
            history.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            history.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
            history.Parameters.Add("@requirement", SqlDbType.BigInt).Value = change.RequirementRevision;
            history.Parameters.Add("@result", SqlDbType.NVarChar, 12).Value = resultKey;
            history.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = state.Form;
            await history.ExecuteNonQueryAsync(ct);
        }
        // Delayed history writes must not commit school work after the locked period's deadline.
        var stage = state.Snapshot.FirstStage!;
        var commitTime = await Now(c, t, ct);
        if (commitTime < stage.OpenTime) return new(PreUploadCheckWriteStatus.PeriodNotOpen);
        if (commitTime >= stage.CloseTime) return new(PreUploadCheckWriteStatus.PeriodClosed);
        return new(PreUploadCheckWriteStatus.Committed, Receipt(command, state.Snapshot.Config!.Name, change.DataRevision,
            change.ResponseRevision, after, change.RequirementRevision, actor, now));
    }

    private async Task<bool> ManagedSubmission(SqlConnection c, SqlTransaction t, LegacyCheckState state, CancellationToken ct)
    {
        if (state.CurrentSubmission is not { } submission) return false;
        using var command = new SqlCommand("""
            SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG
            WHERE SIGNATURE_SUBMISSION_KEY=@submission AND PERIOD_KEY=@period AND UNIVERSITY_KEY=@school
                AND SECTION=N'First' AND REQUIREMENT_REVISION<=@requirement
            """, c, t);
        command.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submission;
        command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = state.Period;
        command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = state.School;
        command.Parameters.Add("@requirement", SqlDbType.BigInt).Value = state.Requirement!.Value;
        return (int)(await command.ExecuteScalarAsync(ct))! == 1;
    }

    // Receipts are rebuilt from the RESULT_LOG row of the original mutation inside the retention window.
    private async Task<PreUploadCheckWriteResult?> Replay(SqlConnection c, SqlTransaction t, VerificationActor actor,
        PreUploadCheckCommand command, Guid requestId, LegacyCheckState state, CancellationToken ct)
    {
        using var lookup = new SqlCommand("""
            SELECT TOP(2) ACTOR_ISSUER,BEFORE_VERSION,AFTER_VERSION,DATA_REVISION,COMMENT,RESPONSE_REVISION,
                REQUIREMENT_REVISION,TRX_USER_KEY,RECORDED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
            WHERE QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@school AND REQUEST_ID=@request AND ACTOR_SUBJECT=@subject
                AND EVENT_TYPE=@event AND RECORDED_AT_UTC<=SYSUTCDATETIME()
                AND DATEDIFF_BIG(millisecond,RECORDED_AT_UTC,SYSUTCDATETIME())<@retention
            ORDER BY RECORDED_AT_UTC DESC
            """, c, t);
        lookup.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = state.Form;
        lookup.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = state.School;
        lookup.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = requestId;
        lookup.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        lookup.Parameters.Add("@event", SqlDbType.VarChar, 12).Value =
            command.Operation == PreUploadCheckOperation.Respond ? "RESPONDED" : "WITHDRAWN";
        lookup.Parameters.Add("@retention", SqlDbType.BigInt).Value = retentionMilliseconds;
        await using var r = await lookup.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        if (r.IsDBNull(1) || r.IsDBNull(2) || r.IsDBNull(6))
            throw new InvalidOperationException("Command receipt content integrity failure.");
        var issuer = r.GetString(0); var priorVersion = (byte[])r[1]; var after = (byte[])r[2];
        var data = r.GetString(3); var comment = r.IsDBNull(4) ? null : r.GetString(4);
        var revision = r.GetInt64(5); var requirement = r.GetInt64(6); var legacyUser = r.GetString(7);
        var at = new DateTimeOffset(DateTime.SpecifyKind(r.GetDateTime(8), DateTimeKind.Utc));
        if (await r.ReadAsync(ct)) throw new InvalidOperationException("Command receipt is ambiguous.");
        // Another issuer with the same subject never receives this receipt.
        if (issuer != actor.Issuer) return null;
        var samePayload = Convert.ToBase64String(priorVersion) == command.ETag[1..^1]
            && (command.Operation == PreUploadCheckOperation.Withdraw
                || data == command.DataRevision && (comment ?? "") == command.Comment);
        if (!samePayload) return new(PreUploadCheckWriteStatus.RequestIdReused);
        return new(PreUploadCheckWriteStatus.Replayed, Receipt(command,
            $"verificationPeriods/{ResourceOf(command.Name).Period}/reportConfigs/{ResourceOf(command.Name).Check}",
            data, revision, after, requirement, actor with { LegacyUserKey = legacyUser }, at));
    }

    private PersistedCheckMutation Receipt(PreUploadCheckCommand command, string config, string data, long revision,
        byte[] after, long requirement, VerificationActor actor, DateTimeOffset at)
    {
        var respond = command.Operation == PreUploadCheckOperation.Respond;
        var view = new ReportCheckView(command.Name, config, data, revision,
            respond ? CheckProgressState.Completed : CheckProgressState.Pending,
            respond ? command.Name + "/responses/" + revision.ToString(CultureInfo.InvariantCulture) : null,
            "\"" + Convert.ToBase64String(after) + "\"");
        return new(1, command.Operation, view, requirement, actor, at);
    }

    private VerificationResourceName ResourceOf(string name)
        => VerificationResourceName.TryParse(name, out var resource) ? resource! : throw new ArgumentException("Invalid check name.");

    private byte[] Validate(VerificationActor actor, PreUploadCheckWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        var command = request.Command;
        if (command is null || !Enum.IsDefined(command.Operation) || !VerificationResourceName.TryParse(command.Name, out var resource)
            || resource!.Check is null || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer)
            || actor.Issuer.Length > 512 || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)
            || (command.Operation == PreUploadCheckOperation.Respond
                ? string.IsNullOrWhiteSpace(command.DataRevision) || command.DataRevision.Length > 128 || command.Comment is null
                : command.DataRevision is not null || command.Comment is not null)
            || command.ETag is not { Length: 14 } || command.ETag[0] != '"' || command.ETag[^1] != '"')
            throw new ArgumentException("Invalid check command identity or input.");
        var bytes = new byte[8];
        if (!Convert.TryFromBase64String(command.ETag[1..^1], bytes, out var count) || count != 8
            || Convert.ToBase64String(bytes) != command.ETag[1..^1])
            throw new ArgumentException("A canonical check version is required.");
        return bytes;
    }

    private PreUploadCheckWriteStatus Map(PreUploadCheckOutcome outcome) => outcome switch
    {
        PreUploadCheckOutcome.NotFound => PreUploadCheckWriteStatus.NotFound,
        PreUploadCheckOutcome.DataUnavailable => PreUploadCheckWriteStatus.DataUnavailable,
        PreUploadCheckOutcome.VersionConflict => PreUploadCheckWriteStatus.VersionConflict,
        PreUploadCheckOutcome.DataRevisionConflict => PreUploadCheckWriteStatus.DataRevisionConflict,
        PreUploadCheckOutcome.PeriodNotOpen => PreUploadCheckWriteStatus.PeriodNotOpen,
        PreUploadCheckOutcome.PeriodClosed => PreUploadCheckWriteStatus.PeriodClosed,
        PreUploadCheckOutcome.ReportClosed => PreUploadCheckWriteStatus.ReportClosed,
        PreUploadCheckOutcome.PostUploadPolicyRequired => PreUploadCheckWriteStatus.PostUploadPolicyRequired,
        PreUploadCheckOutcome.CheckNotCompleted => PreUploadCheckWriteStatus.CheckNotCompleted,
        _ => throw new InvalidOperationException("Invalid transaction policy outcome.")
    };

    private async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return new(DateTime.SpecifyKind((DateTime)(await command.ExecuteScalarAsync(ct))!, DateTimeKind.Utc));
    }
}
