using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Single signature attachment deletion on the legacy tables (ruling: delete content, keep only the file summary
// and the deletion record; the current signature becomes invalid at once). One transaction deactivates the
// SYS_B_FILE member (ACTIVE=N, serial +1) and appends the SYS_B_FILE_LOG tombstone with the pending storage key;
// the group is then incomplete. Content is removed only after commit; a failed clean-up stays pending and is retried.
public sealed class LegacyConsolidatedSignatureAttachmentDeletionRepository : ISignatureAttachmentDeletionRepository
{
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly ResourceAuthorizer authorizer;
    private readonly ISignatureFileContentDeleter files;
    private readonly TimeSpan cleanupTimeout;
    private readonly LegacyResourceIdentifier ids = new();

    public LegacyConsolidatedSignatureAttachmentDeletionRepository(LegacyConsolidatedSqlDatabase database, ResourceAuthorizer authorizer,
        ISignatureFileContentDeleter files, TimeSpan cleanupTimeout)
    {
        if (cleanupTimeout <= TimeSpan.Zero || cleanupTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(cleanupTimeout));
        this.database = database; this.authorizer = authorizer; this.files = files; this.cleanupTimeout = cleanupTimeout;
    }

    // Internal maintenance entry point. Only journaled deletion intents are eligible; no caller-supplied path is accepted.
    public async Task<int> ReconcilePendingAsync(int maximum, CancellationToken cancellationToken = default)
    {
        if (maximum is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(maximum));
        cancellationToken.ThrowIfCancellationRequested();
        var pending = new List<SignatureAttachmentDeletionReceipt>();
        await using (var c = await database.OpenAsync(cancellationToken))
        using (var query = new SqlCommand("""
            SELECT TOP (@maximum) DELETION_KEY,SIGNATURE_SUBMISSION_KEY,CONTENT_STORAGE_KEY,FILE_SIZE,CONTENT_SHA256,
                DELETE_ACTOR_ISSUER,DELETE_ACTOR_SUBJECT,TRX_USER_KEY,DELETE_REQUESTED_AT_UTC,DATA_KEY
            FROM dbo.SYS_B_FILE_LOG
            WHERE DELETION_KEY IS NOT NULL AND CONTENT_DELETED_AT_UTC IS NULL ORDER BY DELETE_REQUESTED_AT_UTC,DELETION_KEY
            """, c))
        {
            query.Parameters.Add("@maximum", SqlDbType.Int).Value = maximum;
            await using var rows = await query.ExecuteReaderAsync(cancellationToken);
            while (await rows.ReadAsync(cancellationToken))
            {
                var attachment = AttachmentOf(rows.GetString(2));
                if (attachment is null) continue; // Not a key this repository wrote; never guessed.
                pending.Add(new(rows.GetGuid(0), "", rows.GetGuid(1), attachment.Value, rows.GetInt32(3),
                    Convert.ToHexString((byte[])rows[4]), new(rows.GetString(5), rows.GetGuid(6), rows.GetString(7)),
                    Utc(rows.GetDateTime(8)), null));
            }
        }
        var completed = 0;
        foreach (var receipt in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await CompleteContentDeletionAsync(receipt, SignatureAttachmentDeletionStatus.CleanupPending, cancellationToken);
            if (result.Receipt?.ContentDeletedAt is not null) completed++;
        }
        return completed;
    }

    public async Task<SignatureAttachmentDeletionResult> DeleteAsync(VerificationActor actor,
        SignatureAttachmentDeletionRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request is null || request.SubmissionId == Guid.Empty || request.AttachmentId == Guid.Empty
            || request.RequestId == Guid.Empty || !VerificationTarget.TryParse(request.SchoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification || actor is null
            || string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 || actor.Subject == Guid.Empty
            || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12
            || !ids.TryDecode(target.Period, out var period) || !ids.TryDecode(target.School!, out var school))
            return new(SignatureAttachmentDeletionStatus.InvalidRequest);
        var denied = await Access(actor, target, cancellationToken);
        if (denied is not null) return new(denied.Value);
        try
        {
            var result = await RecordAsync(actor, request, target, period, school, cancellationToken);
            if (result.Receipt is null) return result;
            return await CompleteContentDeletionAsync(result.Receipt, result.Status, cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { return new(SignatureAttachmentDeletionStatus.DataUnavailable); }
    }

    private sealed record Member(string FileKey, bool Active, Guid Attachment);

    private async Task<SignatureAttachmentDeletionResult> RecordAsync(VerificationActor actor, SignatureAttachmentDeletionRequest request,
        VerificationTarget target, string period, string school, CancellationToken ct)
    {
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        // The exclusive school-period row orders this against submissions and other deletions of the school.
        string signatureKey; long requirement; Guid? current;
        using (var root = new SqlCommand("""
            SELECT AUDIT_SIGNATURE_KEY,REQUIREMENT_REVISION,CURRENT_SUBMISSION_KEY
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WITH(XLOCK,HOLDLOCK)
            WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
                AND REQUIREMENT_REVISION IS NOT NULL AND ACTIVE=N'Y'
            """, c, t))
        {
            root.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            root.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school;
            await using var rows = await root.ExecuteReaderAsync(ct);
            if (!await rows.ReadAsync(ct)) return new(SignatureAttachmentDeletionStatus.NotFound);
            signatureKey = rows.GetString(0); requirement = rows.GetInt64(1); current = rows.IsDBNull(2) ? null : rows.GetGuid(2);
            if (await rows.ReadAsync(ct)) throw new InvalidOperationException("Ambiguous school-period signature row.");
        }
        var key = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { actor.Issuer, actor.Subject.ToString("D"),
            target.Name, request.RequestId.ToString("D") }));
        var replay = await Find(c, t, target, "DELETE_REQUEST_KEY_SHA256=@key", key, null, ct);
        if (replay is not null)
            return replay.Actor.Issuer == actor.Issuer && replay.Actor.Subject == actor.Subject
                && replay.SubmissionId == request.SubmissionId && replay.AttachmentId == request.AttachmentId
                ? new(SignatureAttachmentDeletionStatus.Replayed, replay)
                : new(SignatureAttachmentDeletionStatus.RequestIdReused);
        var prior = await Find(c, t, target, "SIGNATURE_SUBMISSION_KEY=@submission AND FILE_PATH=@storage", null, request, ct);
        if (prior is not null) return new(SignatureAttachmentDeletionStatus.AlreadyDeleted, prior);
        StageSnapshot? stage = null;
        using (var window = new SqlCommand("SELECT OPEN_AT_UTC,CLOSE_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW WHERE PERIOD_KEY=@period AND SECTION=N'First'", c, t))
        {
            window.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            await using var rows = await window.ExecuteReaderAsync(ct);
            if (await rows.ReadAsync(ct)) stage = new("", Utc(rows.GetDateTime(0)), Utc(rows.GetDateTime(1)), "", null);
        }
        if (stage is null) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        var now = await Now(c, t, ct);
        if (now < stage.OpenTime) return new(SignatureAttachmentDeletionStatus.PeriodNotOpen);
        if (now >= stage.CloseTime) return new(SignatureAttachmentDeletionStatus.PeriodClosed);
        // Only the school's current group at its current requirement revision can lose a file.
        if (current != request.SubmissionId) return new(SignatureAttachmentDeletionStatus.NotCurrent);
        using (var signed = new SqlCommand("""
            SELECT REQUIREMENT_REVISION FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG
            WHERE SIGNATURE_SUBMISSION_KEY=@submission AND PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
            """, c, t))
        {
            signed.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = request.SubmissionId;
            signed.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            signed.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school;
            if (await signed.ExecuteScalarAsync(ct) is not long revision) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
            if (revision != requirement) return new(SignatureAttachmentDeletionStatus.NotCurrent);
        }
        var members = new List<Member>();
        using (var group = new SqlCommand("""
            SELECT FILE_KEY,ACTIVE,FILE_PATH FROM dbo.SYS_B_FILE WITH(UPDLOCK,HOLDLOCK)
            WHERE SIGNATURE_SUBMISSION_KEY=@submission AND DATA_KEY=@data ORDER BY FILE_KEY
            """, c, t))
        {
            group.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = request.SubmissionId;
            group.Parameters.Add("@data", SqlDbType.VarChar, 12).Value = signatureKey;
            await using var rows = await group.ExecuteReaderAsync(ct);
            while (await rows.ReadAsync(ct))
            {
                var attachment = AttachmentOf(rows.GetString(2));
                if (attachment is null) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
                members.Add(new(rows.GetString(0), rows.GetString(1) == "Y", attachment.Value));
            }
        }
        if (members.Count == 0) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        var targetFile = members.SingleOrDefault(x => x.Attachment == request.AttachmentId);
        if (targetFile is null) return new(SignatureAttachmentDeletionStatus.NotFound);
        var attachments = new List<SignatureAttachmentState>();
        foreach (var member in members) attachments.Add(new(member.Attachment, !member.Active));
        var intact = members.All(x => x.Active);
        VerificationWork work;
        try
        {
            work = new(target.Period, stage.OpenTime, stage.CloseTime,
                [new(target.Name, requirement, true, [], SubmittedRequirementRevision: intact ? requirement : null,
                    SignatureGroup: new SignatureGroupState(request.SubmissionId, requirement, attachments))]);
        }
        catch (ArgumentException) { return new(SignatureAttachmentDeletionStatus.DataUnavailable); }
        var decision = work.DeleteSignatureAttachment(target.Name, request.SubmissionId, request.AttachmentId, now);
        if (decision != SignatureDeletionDecision.Deleted) return new(DeletionStatus(decision));
        var userSerial = await new LegacyAuditUserReader().ReadAsync(c, t, actor.LegacyUserKey, ct);
        var deletion = Guid.NewGuid();
        using (var deactivate = new SqlCommand("""
            UPDATE dbo.SYS_B_FILE SET ACTIVE='N',FILE_SERIAL_KEY=FILE_SERIAL_KEY+1,
                TRX_DATE=CONVERT(varchar(19),DATEADD(hour,8,@now),120),TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
            WHERE FILE_KEY=@file AND SIGNATURE_SUBMISSION_KEY=@submission AND ACTIVE='Y' AND FILE_SERIAL_KEY<2147483647;
            IF @@ROWCOUNT<>1 THROW 51071,'Signature file changed during deletion',1;
            INSERT dbo.SYS_B_FILE_LOG(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,FILE_SIZE,ACTIVE,TRX_MODE,
                TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256,
                CONTENT_STORAGE_KEY,DELETE_REQUESTED_AT_UTC,DELETE_ACTOR_ISSUER,DELETE_ACTOR_SUBJECT,DELETION_KEY,
                DELETE_REQUEST_ID,DELETE_REQUEST_KEY_SHA256,DELETE_REQUIREMENT_REVISION)
            SELECT FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,FILE_SIZE,ACTIVE,'Delete',TRX_DATE,TRX_USER_KEY,
                TRX_USER_SERIAL_KEY,'','',SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256,FILE_PATH,@now,@issuer,@subject,@deletion,
                @request,@key,@revision
            FROM dbo.SYS_B_FILE WHERE FILE_KEY=@file AND SIGNATURE_SUBMISSION_KEY=@submission;
            IF @@ROWCOUNT<>1 THROW 51072,'Signature deletion record was not written',1;
            """, c, t))
        {
            deactivate.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            deactivate.Parameters.Add("@user", SqlDbType.VarChar, 12).Value = actor.LegacyUserKey;
            deactivate.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
            deactivate.Parameters.Add("@file", SqlDbType.VarChar, 12).Value = targetFile.FileKey;
            deactivate.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = request.SubmissionId;
            deactivate.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
            deactivate.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            deactivate.Parameters.Add("@deletion", SqlDbType.UniqueIdentifier).Value = deletion;
            deactivate.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request.RequestId;
            deactivate.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
            deactivate.Parameters.Add("@revision", SqlDbType.BigInt).Value = requirement;
            await deactivate.ExecuteNonQueryAsync(ct);
        }
        // Old-system rule: HAVE_FILE becomes N (serial +1) only when the current group has no active file left.
        if (members.Count(x => x.Active) == 1)
        {
            using var flag = new SqlCommand("""
                UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET HAVE_FILE=N'N',AUDIT_SIGNATURE_SERIAL_KEY=AUDIT_SIGNATURE_SERIAL_KEY+1,
                    TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
                WHERE AUDIT_SIGNATURE_KEY=@key AND CURRENT_SUBMISSION_KEY=@submission AND AUDIT_SIGNATURE_SERIAL_KEY<2147483647;
                IF @@ROWCOUNT<>1 THROW 51073,'School changed during signature deletion',1;
                """, c, t);
            flag.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            flag.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            flag.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
            flag.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = signatureKey;
            flag.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = request.SubmissionId;
            await flag.ExecuteNonQueryAsync(ct);
        }
        var receipt = await Find(c, t, target, "DELETION_KEY=@deletion", null, null, ct, deletion)
            ?? throw new InvalidOperationException("Signature deletion record is missing.");
        var late = await Access(actor, target, ct);
        if (late is not null) return new(late.Value);
        now = await Now(c, t, ct);
        if (now < stage.OpenTime) return new(SignatureAttachmentDeletionStatus.PeriodNotOpen);
        if (now >= stage.CloseTime) return new(SignatureAttachmentDeletionStatus.PeriodClosed);
        await t.CommitAsync(ct);
        return new(SignatureAttachmentDeletionStatus.CleanupPending, receipt);
    }

    private SignatureAttachmentDeletionStatus DeletionStatus(SignatureDeletionDecision decision) => decision switch
    {
        SignatureDeletionDecision.NotOpen => SignatureAttachmentDeletionStatus.PeriodNotOpen,
        SignatureDeletionDecision.Closed => SignatureAttachmentDeletionStatus.PeriodClosed,
        SignatureDeletionDecision.NotCurrent => SignatureAttachmentDeletionStatus.NotCurrent,
        SignatureDeletionDecision.NotFound => SignatureAttachmentDeletionStatus.NotFound,
        SignatureDeletionDecision.AlreadyDeleted => SignatureAttachmentDeletionStatus.AlreadyDeleted,
        _ => throw new InvalidOperationException("Unexpected signature deletion decision.")
    };

    private async Task<SignatureAttachmentDeletionResult> CompleteContentDeletionAsync(
        SignatureAttachmentDeletionReceipt receipt, SignatureAttachmentDeletionStatus status, CancellationToken caller)
    {
        // The invalidation is already committed. Finish bounded clean-up even if the HTTP caller disconnects.
        _ = caller;
        if (receipt.ContentDeletedAt is not null)
            return new(status == SignatureAttachmentDeletionStatus.CleanupPending ? SignatureAttachmentDeletionStatus.Deleted : status, receipt);
        using var budget = new CancellationTokenSource(cleanupTimeout);
        try
        {
            await files.DeleteAsync(new(receipt.AttachmentId, receipt.FileSizeBytes, receipt.FileSha256), budget.Token);
            await using var c = await database.OpenAsync(budget.Token);
            using var mark = new SqlCommand("""
                UPDATE dbo.SYS_B_FILE_LOG SET CONTENT_DELETED_AT_UTC=SYSUTCDATETIME(),CONTENT_STORAGE_KEY=NULL
                WHERE DELETION_KEY=@deletion AND CONTENT_DELETED_AT_UTC IS NULL;
                SELECT CONTENT_DELETED_AT_UTC FROM dbo.SYS_B_FILE_LOG WHERE DELETION_KEY=@deletion;
                """, c);
            mark.Parameters.Add("@deletion", SqlDbType.UniqueIdentifier).Value = receipt.DeletionId;
            if (await mark.ExecuteScalarAsync(budget.Token) is not DateTime date) return new(SignatureAttachmentDeletionStatus.CleanupPending, receipt);
            var done = receipt with { ContentDeletedAt = Utc(date) };
            return new(status == SignatureAttachmentDeletionStatus.CleanupPending ? SignatureAttachmentDeletionStatus.Deleted : status, done);
        }
        catch (Exception e) when (e is IOException or OperationCanceledException or SqlException or VerificationPersistenceUnavailableException)
        { return new(SignatureAttachmentDeletionStatus.CleanupPending, receipt); }
    }

    // CONTENT_STORAGE_KEY is cleared once content is gone, so the attachment key is read from FILE_PATH, which the
    // tombstone copies from the deactivated member and never changes. Predicates are fixed internal fragments.
    private async Task<SignatureAttachmentDeletionReceipt?> Find(SqlConnection c, SqlTransaction t, VerificationTarget school,
        string predicate, byte[]? key, SignatureAttachmentDeletionRequest? request, CancellationToken ct, Guid? deletion = null)
    {
        using var query = new SqlCommand($"""
            SELECT DELETION_KEY,SIGNATURE_SUBMISSION_KEY,FILE_PATH,FILE_SIZE,CONTENT_SHA256,DELETE_ACTOR_ISSUER,
                DELETE_ACTOR_SUBJECT,TRX_USER_KEY,DELETE_REQUESTED_AT_UTC,CONTENT_DELETED_AT_UTC
            FROM dbo.SYS_B_FILE_LOG WITH(UPDLOCK,HOLDLOCK)
            WHERE DELETION_KEY IS NOT NULL AND {predicate}
            """, c, t);
        if (key is not null) query.Parameters.Add("@key", SqlDbType.Binary, 32).Value = key;
        if (request is not null)
        {
            query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = request.SubmissionId;
            query.Parameters.Add("@storage", SqlDbType.VarChar, 150).Value = request.AttachmentId.ToString("N") + ".blob";
        }
        if (deletion is { } id) query.Parameters.Add("@deletion", SqlDbType.UniqueIdentifier).Value = id;
        await using var rows = await query.ExecuteReaderAsync(ct);
        if (!await rows.ReadAsync(ct)) return null;
        var attachment = AttachmentOf(rows.GetString(2)) ?? throw new InvalidOperationException("Signature deletion record is invalid.");
        var receipt = new SignatureAttachmentDeletionReceipt(rows.GetGuid(0), school.Name, rows.GetGuid(1), attachment,
            rows.GetInt32(3), Convert.ToHexString((byte[])rows[4]), new(rows.GetString(5), rows.GetGuid(6), rows.GetString(7)),
            Utc(rows.GetDateTime(8)), rows.IsDBNull(9) ? null : Utc(rows.GetDateTime(9)));
        if (await rows.ReadAsync(ct)) throw new InvalidOperationException("Ambiguous signature deletion record.");
        return receipt;
    }

    // Storage keys written by the legacy submission path are "{attachment id N}.blob".
    private Guid? AttachmentOf(string storageKey)
        => storageKey.Length == 37 && storageKey.EndsWith(".blob", StringComparison.Ordinal)
            && Guid.TryParseExact(storageKey[..32], "N", out var id) ? id : null;

    private async Task<SignatureAttachmentDeletionStatus?> Access(VerificationActor actor, VerificationTarget school, CancellationToken ct)
    {
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.DeleteSignatureAttachment, school, ct);
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? SignatureAttachmentDeletionStatus.AccessUnavailable : SignatureAttachmentDeletionStatus.Denied;
    }

    private DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));

    private async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return Utc((DateTime)(await command.ExecuteScalarAsync(ct))!);
    }
}
