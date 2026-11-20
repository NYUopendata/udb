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

public sealed class SqlSignatureAttachmentDeletionRepository : ISignatureAttachmentDeletionRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly ResourceAuthorizer authorizer;
    private readonly ISignatureFileContentDeleter files;
    private readonly TimeSpan cleanupTimeout;

    public SqlSignatureAttachmentDeletionRepository(IsolatedSqlDatabase database, ResourceAuthorizer authorizer,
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
            SELECT TOP (@maximum) PeriodId,SchoolId,DeletionId,SubmissionId,AttachmentId,
                FileSizeBytes,FileSha256,ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc
            FROM verification.SignatureAttachmentDeletion
            WHERE ContentDeletedAtUtc IS NULL ORDER BY CreatedAtUtc,DeletionId
            """, c))
        {
            query.Parameters.Add("@maximum", SqlDbType.Int).Value = maximum;
            await using var rows = await query.ExecuteReaderAsync(cancellationToken);
            while (await rows.ReadAsync(cancellationToken))
                pending.Add(new(rows.GetGuid(2),
                    $"verificationPeriods/{rows.GetString(0)}/schoolVerifications/{rows.GetString(1)}",
                    rows.GetGuid(3), rows.GetGuid(4), rows.GetInt32(5), rows.GetString(6),
                    new(rows.GetString(7), rows.GetGuid(8), rows.GetString(9)), Utc(rows.GetDateTime(10)), null));
        }
        var completed = 0;
        foreach (var receipt in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await CompleteContentDeletionAsync(receipt, SignatureAttachmentDeletionStatus.CleanupPending,
                cancellationToken);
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
            || target!.Kind != VerificationTargetKind.SchoolVerification || actor is null)
            return new(SignatureAttachmentDeletionStatus.InvalidRequest);
        var denied = await Access(actor, target, cancellationToken);
        if (denied is not null) return new(denied.Value);
        try
        {
            var result = await RecordAsync(actor, request, target, cancellationToken);
            if (result.Receipt is null) return result;
            return await CompleteContentDeletionAsync(result.Receipt, result.Status, cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (Unavailable(e))
        { return new(SignatureAttachmentDeletionStatus.DataUnavailable); }
    }

    private async Task<SignatureAttachmentDeletionResult> RecordAsync(VerificationActor actor,
        SignatureAttachmentDeletionRequest request, VerificationTarget target, CancellationToken ct)
    {
        VerificationResourceName.TryParse(target.Name, out var school);
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        var snapshot = await SqlSchoolProgressReadRepository.ReadWithinTransactionAsync(c, t, school!, ct);
        if (snapshot is null) return new(SignatureAttachmentDeletionStatus.NotFound);
        var key = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] { actor.Issuer, actor.Subject.ToString("D"),
            target.Name, request.RequestId.ToString("D") }));
        var replay = await Find(c, t, target, "RequestKey=@key", "@key", SqlDbType.Binary, key, ct);
        if (replay is not null)
            return replay.Actor.Issuer == actor.Issuer && replay.Actor.Subject == actor.Subject
                && replay.SubmissionId == request.SubmissionId && replay.AttachmentId == request.AttachmentId
                ? new(SignatureAttachmentDeletionStatus.Replayed, replay)
                : new(SignatureAttachmentDeletionStatus.RequestIdReused);
        var priorFile = await Find(c, t, target, "SubmissionId=@submission AND AttachmentId=@attachment",
            "@submission", SqlDbType.UniqueIdentifier, request.SubmissionId, ct, request.AttachmentId);
        if (priorFile is not null) return new(SignatureAttachmentDeletionStatus.AlreadyDeleted, priorFile);

        var stage = snapshot.FirstStage;
        if (stage is null) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        var now = await Now(c, t, ct);
        if (now < stage.OpenTime) return new(SignatureAttachmentDeletionStatus.PeriodNotOpen);
        if (now >= stage.CloseTime) return new(SignatureAttachmentDeletionStatus.PeriodClosed);
        long requirement; byte[] before; Guid? current; bool? submitted;
        using (var root = Command(c, t, target,
            "SELECT RequirementRevision,Version,CurrentSignatureEvidenceId,HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school"))
        await using (var rows = await root.ExecuteReaderAsync(ct))
        {
            if (!await rows.ReadAsync(ct)) return new(SignatureAttachmentDeletionStatus.NotFound);
            requirement = rows.GetInt64(0); before = (byte[])rows[1]; current = rows.IsDBNull(2) ? null : rows.GetGuid(2);
            submitted = rows.IsDBNull(3) ? null : rows.GetBoolean(3);
        }
        if (submitted is null) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        if (submitted is false || current is null) return new(SignatureAttachmentDeletionStatus.NotCurrent);
        if (!await IsCurrentGroup(c, t, target, request.SubmissionId, current.Value, requirement, ct))
            return new(SignatureAttachmentDeletionStatus.NotCurrent);
        Guid attempt; VerificationActor original;
        using (var submission = Command(c, t, target, """
            SELECT AttemptId,ActorIssuer,ActorSubject,LegacyUserKey,RequirementRevision
            FROM verification.SignatureSubmission
            WHERE PeriodId=@period AND SchoolId=@school AND SubmissionId=@submission
            """))
        {
            Put(submission, "@submission", SqlDbType.UniqueIdentifier, request.SubmissionId);
            await using var rows = await submission.ExecuteReaderAsync(ct);
            if (!await rows.ReadAsync(ct)) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
            if (rows.GetInt64(4) != requirement) return new(SignatureAttachmentDeletionStatus.NotCurrent);
            attempt = rows.GetGuid(0); original = new(rows.GetString(1), rows.GetGuid(2), rows.GetString(3));
        }
        var manifest = await new SqlSignatureUploadManifestStore(c, t).LoadForVerificationAsync(original, target, attempt, ct);
        if (manifest is null) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        var matches = manifest.Value.Attempt.Files.Where(x => x.Id == request.AttachmentId).ToArray();
        if (matches.Length != 1) return new(SignatureAttachmentDeletionStatus.NotFound);
        var deletedFiles = new HashSet<Guid>();
        using (var deleted = Command(c, t, target, "SELECT AttachmentId FROM verification.SignatureAttachmentDeletion WHERE PeriodId=@period AND SchoolId=@school AND SubmissionId=@submission"))
        {
            Put(deleted, "@submission", SqlDbType.UniqueIdentifier, request.SubmissionId);
            await using var rows = await deleted.ExecuteReaderAsync(ct);
            while (await rows.ReadAsync(ct)) deletedFiles.Add(rows.GetGuid(0));
        }
        var attachments = new List<SignatureAttachmentState>();
        foreach (var item in manifest.Value.Attempt.Files) attachments.Add(new(item.Id, deletedFiles.Remove(item.Id)));
        if (deletedFiles.Count != 0) return new(SignatureAttachmentDeletionStatus.DataUnavailable);
        var group = new SignatureGroupState(request.SubmissionId, requirement, attachments);
        VerificationWork work;
        try
        {
            work = new(target.Period, stage.OpenTime, stage.CloseTime,
                [new(target.Name, requirement, true, [], SubmittedRequirementRevision: current == request.SubmissionId ? requirement : null,
                    SignatureGroup: group)]);
        }
        catch (ArgumentException) { return new(SignatureAttachmentDeletionStatus.DataUnavailable); }
        var decision = work.DeleteSignatureAttachment(target.Name, request.SubmissionId, request.AttachmentId, now);
        if (decision != SignatureDeletionDecision.Deleted) return new(DeletionStatus(decision));
        var schoolState = work.ObserveSchool(target.Name);
        var file = matches[0];
        var deletion = Guid.NewGuid(); var pending = Guid.NewGuid();
        using (var evidence = Command(c, t, target, """
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
            VALUES(@period,@school,@pending,@revision,@submitted,NULL,@now,@source)
            """))
        {
            Put(evidence, "@pending", SqlDbType.UniqueIdentifier, pending); Put(evidence, "@revision", SqlDbType.BigInt, schoolState.RequirementRevision);
            Put(evidence, "@submitted", SqlDbType.BigInt, (object?)schoolState.SubmittedRequirementRevision ?? DBNull.Value);
            Put(evidence, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            Put(evidence, "@source", SqlDbType.NVarChar, "native-signature-delete-v1:" + deletion.ToString("N"), -1);
            await evidence.ExecuteNonQueryAsync(ct);
        }
        using (var insert = Command(c, t, target, """
            INSERT verification.SignatureAttachmentDeletion(PeriodId,SchoolId,DeletionId,SubmissionId,AttachmentId,
                PreviousEvidenceId,PendingEvidenceId,RequirementRevision,FileSizeBytes,FileSha256,
                ActorIssuer,ActorSubject,LegacyUserKey,RequestKey,RequestId,CreatedAtUtc)
            VALUES(@period,@school,@deletion,@submission,@attachment,@previous,@pending,@revision,@size,@hash,
                @issuer,@subject,@user,@key,@request,@now)
            """))
        {
            Put(insert, "@deletion", SqlDbType.UniqueIdentifier, deletion);
            Put(insert, "@submission", SqlDbType.UniqueIdentifier, request.SubmissionId);
            Put(insert, "@attachment", SqlDbType.UniqueIdentifier, request.AttachmentId);
            Put(insert, "@previous", SqlDbType.UniqueIdentifier, current.Value);
            Put(insert, "@pending", SqlDbType.UniqueIdentifier, pending);
            Put(insert, "@revision", SqlDbType.BigInt, requirement);
            Put(insert, "@size", SqlDbType.Int, file.File.SizeBytes);
            Put(insert, "@hash", SqlDbType.Char, file.File.Sha256, 64);
            Identity(insert, actor); Put(insert, "@key", SqlDbType.Binary, key, 32);
            Put(insert, "@request", SqlDbType.UniqueIdentifier, request.RequestId);
            Put(insert, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            await insert.ExecuteNonQueryAsync(ct);
        }
        byte[] after;
        using (var update = Command(c, t, target, """
            UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=@pending
            WHERE PeriodId=@period AND SchoolId=@school AND Version=@before AND RequirementRevision=@revision
              AND HasSubmittedSignature=1 AND CurrentSignatureEvidenceId=@previous;
            IF @@ROWCOUNT<>1 THROW 51055,'School changed during signature attachment deletion',1;
            SELECT Version FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school;
            """))
        {
            Put(update, "@pending", SqlDbType.UniqueIdentifier, pending);
            Put(update, "@before", SqlDbType.Binary, before, 8);
            Put(update, "@revision", SqlDbType.BigInt, requirement);
            Put(update, "@previous", SqlDbType.UniqueIdentifier, current.Value);
            after = (byte[])(await update.ExecuteScalarAsync(ct))!;
        }
        using (var audit = Command(c, t, target, """
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@deletion,@issuer,@subject,@user,'DeleteSignatureAttachment',@schoolName,
                @before,@after,@reason,@request,@now)
            """))
        {
            Put(audit, "@deletion", SqlDbType.UniqueIdentifier, deletion); Identity(audit, actor);
            Put(audit, "@schoolName", SqlDbType.VarChar, target.Name, 256);
            Put(audit, "@before", SqlDbType.Binary, before, 8); Put(audit, "@after", SqlDbType.Binary, after, 8);
            Put(audit, "@reason", SqlDbType.NVarChar, JsonSerializer.Serialize(new { formatVersion = 1,
                submissionId = request.SubmissionId, attachmentId = request.AttachmentId, pendingEvidenceId = pending,
                fileSizeBytes = file.File.SizeBytes, fileSha256 = file.File.Sha256 }), -1);
            Put(audit, "@request", SqlDbType.UniqueIdentifier, request.RequestId);
            Put(audit, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            await audit.ExecuteNonQueryAsync(ct);
        }
        var denied = await Access(actor, target, ct);
        if (denied is not null) return new(denied.Value);
        now = await Now(c, t, ct);
        if (now < stage.OpenTime) return new(SignatureAttachmentDeletionStatus.PeriodNotOpen);
        if (now >= stage.CloseTime) return new(SignatureAttachmentDeletionStatus.PeriodClosed);
        await t.CommitAsync(ct);
        return new(SignatureAttachmentDeletionStatus.CleanupPending,
            new(deletion, target.Name, request.SubmissionId, request.AttachmentId, file.File.SizeBytes,
                file.File.Sha256, actor, now, null));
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
        // The state transition is already committed. Finish bounded cleanup even if the caller disconnects.
        _ = caller; // Once invalidation commits, cleanup is bounded independently of the HTTP caller.
        if (receipt.ContentDeletedAt is not null)
            return new(status == SignatureAttachmentDeletionStatus.CleanupPending
                ? SignatureAttachmentDeletionStatus.Deleted : status, receipt);
        using var budget = new CancellationTokenSource(cleanupTimeout);
        try
        {
            await files.DeleteAsync(new(receipt.AttachmentId, receipt.FileSizeBytes, receipt.FileSha256), budget.Token);
            await using var c = await database.OpenAsync(budget.Token);
            using var mark = new SqlCommand("""
                UPDATE verification.SignatureAttachmentDeletion SET ContentDeletedAtUtc=SYSUTCDATETIME()
                WHERE PeriodId=@period AND SchoolId=@school AND DeletionId=@deletion AND ContentDeletedAtUtc IS NULL;
                SELECT ContentDeletedAtUtc FROM verification.SignatureAttachmentDeletion
                WHERE PeriodId=@period AND SchoolId=@school AND DeletionId=@deletion;
                """, c);
            VerificationResourceName.TryParse(receipt.SchoolName, out var name);
            Put(mark, "@period", SqlDbType.VarChar, name!.Period, 63);
            Put(mark, "@school", SqlDbType.VarChar, name.School!, 63);
            Put(mark, "@deletion", SqlDbType.UniqueIdentifier, receipt.DeletionId);
            var value = await mark.ExecuteScalarAsync(budget.Token);
            if (value is not DateTime date) return new(SignatureAttachmentDeletionStatus.CleanupPending, receipt);
            var done = receipt with { ContentDeletedAt = new(DateTime.SpecifyKind(date, DateTimeKind.Utc)) };
            return new(status == SignatureAttachmentDeletionStatus.CleanupPending
                ? SignatureAttachmentDeletionStatus.Deleted : status, done);
        }
        catch (Exception e) when (e is IOException or OperationCanceledException or SqlException or VerificationPersistenceUnavailableException)
        { return new(SignatureAttachmentDeletionStatus.CleanupPending, receipt); }
    }

    private static async Task<bool> IsCurrentGroup(SqlConnection c, SqlTransaction t, VerificationTarget school,
        Guid submission, Guid current, long requirement, CancellationToken ct)
    {
        using var query = Command(c, t, school, """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM verification.SignatureSubmission s
                JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=s.PeriodId AND e.SchoolId=s.SchoolId AND e.EvidenceId=s.SubmissionId
                WHERE s.PeriodId=@period AND s.SchoolId=@school AND s.SubmissionId=@submission AND s.SubmissionId=@current
                  AND s.RequirementRevision=@revision AND e.SubmittedRequirementRevision=@revision
                  AND e.SourceRevision=CONCAT(N'native-signature-v1:',CONVERT(nvarchar(64),s.ManifestHash,2))
            ) OR EXISTS (
                SELECT 1 FROM verification.SignatureAttachmentDeletion d
                JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=d.PeriodId AND e.SchoolId=d.SchoolId AND e.EvidenceId=d.PendingEvidenceId
                WHERE d.PeriodId=@period AND d.SchoolId=@school AND d.SubmissionId=@submission
                  AND d.PendingEvidenceId=@current AND d.RequirementRevision=@revision
                  AND e.SubmittedRequirementRevision IS NULL AND e.SubmissionReference IS NULL
                  AND e.SourceRevision=CONCAT(N'native-signature-delete-v1:',REPLACE(CONVERT(nvarchar(36),d.DeletionId),N'-',N''))
            ) THEN 1 ELSE 0 END
            """);
        Put(query, "@submission", SqlDbType.UniqueIdentifier, submission);
        Put(query, "@current", SqlDbType.UniqueIdentifier, current);
        Put(query, "@revision", SqlDbType.BigInt, requirement);
        return Convert.ToInt32(await query.ExecuteScalarAsync(ct)) == 1;
    }

    private static async Task<SignatureAttachmentDeletionReceipt?> Find(SqlConnection c, SqlTransaction t,
        VerificationTarget school, string predicate, string parameterName, SqlDbType type, object value, CancellationToken ct,
        Guid? attachment = null)
    {
        using var query = Command(c, t, school, $"""
            SELECT DeletionId,SubmissionId,AttachmentId,FileSizeBytes,FileSha256,ActorIssuer,ActorSubject,LegacyUserKey,
                CreatedAtUtc,ContentDeletedAtUtc
            FROM verification.SignatureAttachmentDeletion WITH(UPDLOCK,HOLDLOCK)
            WHERE PeriodId=@period AND SchoolId=@school AND {predicate}
            """);
        Put(query, parameterName, type, value, type == SqlDbType.Binary ? 32 : 0);
        if (attachment is { } id) Put(query, "@attachment", SqlDbType.UniqueIdentifier, id);
        await using var rows = await query.ExecuteReaderAsync(ct);
        return await rows.ReadAsync(ct) ? new(rows.GetGuid(0), school.Name, rows.GetGuid(1), rows.GetGuid(2),
            rows.GetInt32(3), rows.GetString(4), new(rows.GetString(5), rows.GetGuid(6), rows.GetString(7)),
            Utc(rows.GetDateTime(8)), rows.IsDBNull(9) ? null : Utc(rows.GetDateTime(9))) : null;
    }

    private async Task<SignatureAttachmentDeletionStatus?> Access(VerificationActor actor, VerificationTarget school, CancellationToken ct)
    {
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.DeleteSignatureAttachment, school, ct);
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? SignatureAttachmentDeletionStatus.AccessUnavailable : SignatureAttachmentDeletionStatus.Denied;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
    private static bool Unavailable(SqlException e) => e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, VerificationTarget school, string sql)
    { var cmd = new SqlCommand(sql, c, t); Put(cmd, "@period", SqlDbType.VarChar, school.Period, 63); Put(cmd, "@school", SqlDbType.VarChar, school.School!, 63); return cmd; }
    private static void Identity(SqlCommand cmd, VerificationActor actor)
    { Put(cmd, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(cmd, "@subject", SqlDbType.UniqueIdentifier, actor.Subject); Put(cmd, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
}
