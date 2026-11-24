using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Complete signature group submission on the legacy tables, following the old system's conventions:
// SYS_B_FILE gets one row per file (FILE_KEY from SEQ_RPT, FILE_ID "{FILE_KEY}-SignatureFile", DATA_KEY =
// AUDIT_SIGNATURE_KEY); SIGNATURE points at the new group (CURRENT_SUBMISSION_KEY, HAVE_FILE=Y, serial +1);
// SIGNATURE_LOG records the submission with the requirement revision it signed. All in one transaction.
// Re-uploading before the deadline needs no unlock (signature replacement ruling); unlock grants are not on
// this path yet. The period-start cutover means a HAVE_FILE-only signature in the current period is a data anomaly.
public sealed class LegacyConsolidatedSignatureSubmissionRepository : ISignatureSubmissionRepository
{
    private const string ResultSequence = "SEQ_RPT";
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly ResourceAuthorizer authorizer;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan fileReadTimeout;

    public LegacyConsolidatedSignatureSubmissionRepository(LegacyConsolidatedSqlDatabase database, ResourceAuthorizer authorizer,
        ISignatureFileStore files, TimeSpan fileReadTimeout)
    {
        if (fileReadTimeout <= TimeSpan.Zero || fileReadTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(fileReadTimeout));
        this.database = database; this.authorizer = authorizer; this.files = files; this.fileReadTimeout = fileReadTimeout;
    }

    public async Task<SignatureSubmissionCommitResult> CommitAsync(VerificationActor actor, SignatureSubmissionCommit request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request); cancellationToken.ThrowIfCancellationRequested();
        var target = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId);
        var denied = await Access(actor, target, cancellationToken);
        if (denied is not null) return new(denied.Value);
        try { return await Execute(actor, request.AttemptId, null, true, target, cancellationToken); }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<SignatureSubmissionCommitResult> InspectAsync(VerificationActor actor, SignatureSubmissionInspection request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request); cancellationToken.ThrowIfCancellationRequested();
        var target = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId ?? Guid.NewGuid());
        if (request.RequirementRevision <= 0 || string.IsNullOrWhiteSpace(request.SummaryEtag)) throw new ArgumentException("Invalid signature inspection.");
        var denied = await Access(actor, target, cancellationToken);
        if (denied is not null) return new(denied.Value);
        try { return await Execute(actor, request.AttemptId, request, false, target, cancellationToken); }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private sealed record SchoolRow(string SignatureKey, Guid? CurrentSubmission, bool LegacyFileOnly, bool ManagedHistory,
        long Requirement, byte[] Version);

    private async Task<SignatureSubmissionCommitResult> Execute(VerificationActor actor, Guid? attemptId,
        SignatureSubmissionInspection? inspection, bool commit, VerificationTarget target, CancellationToken ct)
    {
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        // Summary first: period -> FORM -> SIGNATURE (exclusive when committing) -> checks -> history.
        var snapshot = await new LegacySummarySnapshotReader(c, t).ReadAsync(target.Name, commit, ct);
        if (snapshot is null) return new(SignatureSubmissionCommitStatus.NotFound);
        var store = new LegacySignatureUploadManifestStore(c, t);
        var school = store.Resolve(target);
        PreparedSignatureUpload? candidate = null; byte[]? candidateHash = null;
        if (attemptId is Guid idToInspect)
        {
            var prepared = await store.LoadForSubmissionAsync(actor, school, idToInspect, ct);
            if (prepared is null) return new(SignatureSubmissionCommitStatus.NotFound);
            (candidate, candidateHash) = prepared.Value;
            if (inspection is not null && (inspection.RequirementRevision != candidate.RequirementRevision || inspection.SummaryEtag != candidate.SummaryEtag))
                return new(SignatureSubmissionCommitStatus.SummaryOutdated);
            var replay = await Receipt(c, t, school, candidate, candidateHash, ct);
            if (replay is not null)
            {
                var deniedReplay = await Access(actor, target, ct);
                return deniedReplay is null
                    ? new(SignatureSubmissionCommitStatus.Replayed, replay.Value.Receipt, await Current(c, t, school, replay.Value.Submission, replay.Value.Receipt, ct))
                    : new(deniedReplay.Value);
            }
        }
        var root = await Root(c, t, school, ct);
        if (root is null) return new(SignatureSubmissionCommitStatus.NotFound);
        // Old-system signatures belong to historical periods; here they are a data anomaly, never adopted.
        if (root.LegacyFileOnly) return new(SignatureSubmissionCommitStatus.DataUnavailable);
        var summary = VerificationSummaryReadService.Project(target, snapshot, snapshot.SnapshotTime, TimeSpan.Zero);
        if (summary.Outcome != VerificationSummaryOutcome.Success) return new(summary.Outcome switch
        {
            VerificationSummaryOutcome.ChecksIncomplete => SignatureSubmissionCommitStatus.ChecksIncomplete,
            VerificationSummaryOutcome.SignatureNotApplicable => SignatureSubmissionCommitStatus.SignatureNotApplicable,
            _ => SignatureSubmissionCommitStatus.DataUnavailable
        });
        var work = new SignatureWorkRestoration().Restore(target, snapshot, root.ManagedHistory);
        var requiredRevision = candidate?.RequirementRevision ?? inspection!.RequirementRevision;
        var window = SignatureFailure(work.InspectSignatureUpload(target.Name, requiredRevision, snapshot.SnapshotTime));
        if (window is not null) return new(window.Value);
        var summaryEtag = candidate?.SummaryEtag ?? inspection!.SummaryEtag;
        if (summary.Resource!.SignatureRequirementRevision != requiredRevision || summary.Resource.ETag != summaryEtag)
            return new(SignatureSubmissionCommitStatus.SummaryOutdated);
        if (!commit)
        {
            var deniedInspection = await Access(actor, target, ct);
            if (deniedInspection is not null) return new(deniedInspection.Value);
            window = SignatureFailure(work.InspectSignatureUpload(target.Name, requiredRevision, await Now(c, t, ct)));
            return new(window ?? SignatureSubmissionCommitStatus.ReadyToStore);
        }
        var attempt = candidate ?? throw new InvalidOperationException("Final submission requires a prepared attempt.");
        var hash = candidateHash!;
        var fileFailure = await VerifyFiles(attempt, ct);
        if (fileFailure is not null) return new(fileFailure.Value);
        var id = Guid.NewGuid();
        var attachments = new List<SignatureAttachmentState>();
        foreach (var item in attempt.Files) attachments.Add(new(item.Id, false));
        var accepted = work.UploadSignature(target.Name, new SignatureGroupState(id, attempt.RequirementRevision, attachments),
            attempt.Files.Count, await Now(c, t, ct));
        if (accepted != SignatureDecision.Submitted) return new(SignatureFailure(accepted) ?? SignatureSubmissionCommitStatus.DataUnavailable);
        var acceptedRevision = work.ObserveSchool(target.Name).SubmittedRequirementRevision
            ?? throw new InvalidOperationException("Aggregate accepted upload without a submitted requirement.");
        if (acceptedRevision != root.Requirement) return new(SignatureSubmissionCommitStatus.SummaryOutdated);
        // Legacy FILE_NAME is varchar(150) in the database code page; a name it cannot hold exactly is rejected.
        if (!await NamesFit(c, t, attempt, ct)) return new(SignatureSubmissionCommitStatus.InvalidRequest);
        var userSerial = await new LegacyAuditUserReader().ReadAsync(c, t, actor.LegacyUserKey, ct);
        var now = await Now(c, t, ct);
        foreach (var file in attempt.Files) await InsertFile(c, t, root, file, id, actor, userSerial, now, ct);
        byte[] after;
        using (var update = new SqlCommand("""
            UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE
            SET CURRENT_SUBMISSION_KEY=@submission,HAVE_FILE=N'Y',AUDIT_SIGNATURE_SERIAL_KEY=AUDIT_SIGNATURE_SERIAL_KEY+1,
                TRX_DATE=CONVERT(nvarchar(19),DATEADD(hour,8,@now),120),TRX_USER_KEY=@user,TRX_USER_SERIAL_KEY=@userSerial
            OUTPUT INSERTED.ROW_VERSION
            WHERE AUDIT_SIGNATURE_KEY=@key AND PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
                AND ROW_VERSION=@before AND REQUIREMENT_REVISION=@revision AND AUDIT_SIGNATURE_SERIAL_KEY<2147483647
                AND ((@prior IS NULL AND CURRENT_SUBMISSION_KEY IS NULL) OR CURRENT_SUBMISSION_KEY=@prior)
            """, c, t))
        {
            update.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = id;
            update.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            update.Parameters.Add("@user", SqlDbType.NVarChar, 12).Value = actor.LegacyUserKey;
            update.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
            update.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = root.SignatureKey;
            update.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
            update.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
            update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
            update.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision;
            update.Parameters.Add("@prior", SqlDbType.UniqueIdentifier).Value = (object?)root.CurrentSubmission ?? DBNull.Value;
            after = await update.ExecuteScalarAsync(ct) as byte[] ?? throw new InvalidOperationException("School changed during signature submission.");
        }
        using (var log = new SqlCommand("""
            INSERT dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG(AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,
                HAVE_FILE,COMMENT,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,SECTION,
                SIGNATURE_SUBMISSION_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,SUBMITTED_AT_UTC,ACTOR_ISSUER,
                ACTOR_SUBJECT,SIGNATURE_ATTEMPT_KEY,SIGNATURE_AFTER_VERSION)
            SELECT AUDIT_SIGNATURE_KEY,AUDIT_SIGNATURE_SERIAL_KEY,PERIOD_KEY,UNIVERSITY_KEY,HAVE_FILE,COMMENT,ACTIVE,'Update',
                TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,'','',SECTION,@submission,@revision,@summary,@count,@now,@issuer,
                @subject,@attempt,@after
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE AUDIT_SIGNATURE_KEY=@key AND PERIOD_KEY=@period AND UNIVERSITY_KEY=@school;
            IF @@ROWCOUNT<>1 THROW 51070,'Signature submission history was not recorded',1;
            """, c, t))
        {
            log.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = id;
            log.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision;
            log.Parameters.Add("@summary", SqlDbType.Binary, 32).Value = SummaryDigest(attempt.SummaryEtag);
            log.Parameters.Add("@count", SqlDbType.Int).Value = attempt.Files.Count;
            log.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            log.Parameters.Add("@issuer", SqlDbType.NVarChar, 512).Value = actor.Issuer;
            log.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            log.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
            log.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
            log.Parameters.Add("@key", SqlDbType.NVarChar, 12).Value = root.SignatureKey;
            log.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
            log.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
            await log.ExecuteNonQueryAsync(ct);
        }
        var receipt = new SignatureSubmissionReceipt(target.Name + "/signatureSubmissions/" + id.ToString("N"), attempt.AttemptId,
            acceptedRevision, attempt.SummaryEtag, Convert.ToHexString(hash), actor, now, ETag(after));
        // Denial, late deadline, cancellation or any failed write disposes this uncommitted transaction.
        var late = await Access(actor, target, ct); if (late is not null) return new(late.Value);
        window = SignatureFailure(work.InspectSignatureUpload(target.Name, requiredRevision, await Now(c, t, ct)));
        if (window is not null) return new(window.Value);
        await t.CommitAsync(ct);
        return new(SignatureSubmissionCommitStatus.Committed, receipt, true);
    }

    private async Task<SchoolRow?> Root(SqlConnection c, SqlTransaction t, LegacySignatureUploadManifestStore.LegacySchool school, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT s.AUDIT_SIGNATURE_KEY,s.CURRENT_SUBMISSION_KEY,s.HAVE_FILE,s.REQUIREMENT_REVISION,s.ROW_VERSION,
                CASE WHEN EXISTS(SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG g WHERE g.PERIOD_KEY=s.PERIOD_KEY
                    AND g.UNIVERSITY_KEY=s.UNIVERSITY_KEY AND g.SECTION=N'First' AND g.SIGNATURE_SUBMISSION_KEY IS NOT NULL) THEN 1 ELSE 0 END
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s
            WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school AND s.SECTION=N'First'
                AND s.REQUIREMENT_REVISION IS NOT NULL AND s.ACTIVE=N'Y'
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
        query.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
        await using var r = await query.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var current = r.IsDBNull(1) ? (Guid?)null : r.GetGuid(1);
        var managed = r.GetInt32(5) == 1;
        var row = new SchoolRow(r.GetString(0), current, r.GetString(2) == "Y" && current is null && !managed,
            current is not null || managed, r.GetInt64(3), (byte[])r[4]);
        if (await r.ReadAsync(ct)) throw new InvalidOperationException("Ambiguous school-period signature row.");
        return row;
    }

    private async Task<bool> NamesFit(SqlConnection c, SqlTransaction t, PreparedSignatureUpload attempt, CancellationToken ct)
    {
        foreach (var file in attempt.Files)
        {
            using var check = new SqlCommand("""
                SELECT CASE WHEN CONVERT(nvarchar(300),CONVERT(varchar(150),@name COLLATE Chinese_Taiwan_Stroke_CI_AS))=@name
                    AND DATALENGTH(CONVERT(varchar(300),@name COLLATE Chinese_Taiwan_Stroke_CI_AS))<=150 THEN 1 ELSE 0 END
                """, c, t);
            check.Parameters.Add("@name", SqlDbType.NVarChar, 300).Value = file.File.DisplayName;
            if (file.File.DisplayName.Length > 150 || (int)(await check.ExecuteScalarAsync(ct))! != 1) return false;
        }
        return true;
    }

    private async Task InsertFile(SqlConnection c, SqlTransaction t, SchoolRow root, ReservedSignatureFile file, Guid submission,
        VerificationActor actor, int userSerial, DateTimeOffset now, CancellationToken ct)
    {
        var key = await new LegacySequenceAllocator().AllocateAsync(c, t, ResultSequence, ct);
        using var insert = new SqlCommand("""
            INSERT dbo.SYS_B_FILE(FILE_KEY,FILE_SERIAL_KEY,DATA_KEY,FILE_ID,FILE_NAME,FILE_PATH,FILE_SIZE,ACTIVE,
                TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,SIGNATURE_SUBMISSION_KEY,CONTENT_SHA256)
            VALUES(@key,1,@data,@id,CONVERT(varchar(150),@name),@path,@size,'Y',CONVERT(varchar(19),DATEADD(hour,8,@now),120),
                @user,@userSerial,@submission,@sha)
            """, c, t);
        insert.Parameters.Add("@key", SqlDbType.VarChar, 12).Value = key;
        insert.Parameters.Add("@data", SqlDbType.VarChar, 12).Value = root.SignatureKey;
        insert.Parameters.Add("@id", SqlDbType.VarChar, 100).Value = key + "-SignatureFile";
        insert.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = file.File.DisplayName;
        // The attachment id is the immutable storage key; the file store resolves it inside its configured root.
        insert.Parameters.Add("@path", SqlDbType.VarChar, 250).Value = file.Id.ToString("N") + ".blob";
        insert.Parameters.Add("@size", SqlDbType.Int).Value = file.File.SizeBytes;
        insert.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
        insert.Parameters.Add("@user", SqlDbType.VarChar, 12).Value = actor.LegacyUserKey;
        insert.Parameters.Add("@userSerial", SqlDbType.Int).Value = userSerial;
        insert.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submission;
        insert.Parameters.Add("@sha", SqlDbType.Binary, 32).Value = Convert.FromHexString(file.File.Sha256);
        await insert.ExecuteNonQueryAsync(ct);
    }

    private async Task<(SignatureSubmissionReceipt Receipt, Guid Submission)?> Receipt(SqlConnection c, SqlTransaction t,
        LegacySignatureUploadManifestStore.LegacySchool school, PreparedSignatureUpload a, byte[] hash, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT PERIOD_KEY,UNIVERSITY_KEY,SIGNATURE_SUBMISSION_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,
                ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,SUBMITTED_AT_UTC,SIGNATURE_AFTER_VERSION
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WHERE SIGNATURE_ATTEMPT_KEY=@attempt
            """, c, t);
        query.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = a.AttemptId;
        await using var r = await query.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var actor = new VerificationActor(r.GetString(6), r.GetGuid(7), r.GetString(8));
        var created = new DateTimeOffset(DateTime.SpecifyKind(r.GetDateTime(9), DateTimeKind.Utc));
        if (r.GetString(0) != school.Period || r.GetString(1) != school.School || r.GetGuid(2) == Guid.Empty
            || r.GetInt64(3) != a.RequirementRevision || !CryptographicOperations.FixedTimeEquals((byte[])r[4], SummaryDigest(a.SummaryEtag))
            || r.GetInt32(5) != a.Files.Count || actor.Issuer != a.Actor.Issuer || actor.Subject != a.Actor.Subject
            || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || created < a.CreatedAt)
            throw new InvalidOperationException("Legacy signature receipt integrity failure.");
        var submission = r.GetGuid(2);
        return (new(school.Name + "/signatureSubmissions/" + submission.ToString("N"), a.AttemptId, a.RequirementRevision,
            a.SummaryEtag, Convert.ToHexString(hash), actor, created, ETag((byte[])r[10])), submission);
    }

    private async Task<bool> Current(SqlConnection c, SqlTransaction t, LegacySignatureUploadManifestStore.LegacySchool school,
        Guid submission, SignatureSubmissionReceipt receipt, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WITH(HOLDLOCK)
            WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First' AND ACTIVE=N'Y'
                AND CURRENT_SUBMISSION_KEY=@submission AND REQUIREMENT_REVISION=@requirement
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
        query.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
        query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submission;
        query.Parameters.Add("@requirement", SqlDbType.BigInt).Value = receipt.RequirementRevision;
        return (int)(await query.ExecuteScalarAsync(ct))! == 1;
    }

    private async Task<SignatureSubmissionCommitStatus?> VerifyFiles(PreparedSignatureUpload attempt, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct); timeout.CancelAfter(fileReadTimeout);
        try
        {
            foreach (var file in attempt.Files)
            {
                var bytes = await files.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), timeout.Token);
                if (bytes is null) return SignatureSubmissionCommitStatus.FilesUnavailable;
                if (bytes.Length != file.File.SizeBytes || Convert.ToHexString(SHA256.HashData(bytes)) != file.File.Sha256)
                    return SignatureSubmissionCommitStatus.FileIntegrityMismatch;
            }
        }
        catch (SignatureFileIntegrityException) { return SignatureSubmissionCommitStatus.FileIntegrityMismatch; }
        catch (IOException) { return SignatureSubmissionCommitStatus.FilesUnavailable; }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return SignatureSubmissionCommitStatus.FilesUnavailable; }
        return null;
    }

    private async Task<SignatureSubmissionCommitStatus?> Access(VerificationActor actor, VerificationTarget school, CancellationToken ct)
    {
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.UploadSignature, school, ct);
        return access.Status == AccessStatus.Allowed ? null : access.Status == AccessStatus.Unavailable
            ? SignatureSubmissionCommitStatus.AccessUnavailable : SignatureSubmissionCommitStatus.Denied;
    }

    private SignatureSubmissionCommitStatus? SignatureFailure(SignatureDecision decision) => decision switch
    {
        SignatureDecision.Ready => null,
        SignatureDecision.NotOpen => SignatureSubmissionCommitStatus.PeriodNotOpen,
        SignatureDecision.Closed => SignatureSubmissionCommitStatus.PeriodClosed,
        SignatureDecision.RevisionConflict => SignatureSubmissionCommitStatus.SummaryOutdated,
        SignatureDecision.NotApplicable => SignatureSubmissionCommitStatus.SignatureNotApplicable,
        SignatureDecision.ChecksIncomplete => SignatureSubmissionCommitStatus.ChecksIncomplete,
        SignatureDecision.FilesIncomplete => SignatureSubmissionCommitStatus.FilesUnavailable,
        _ => SignatureSubmissionCommitStatus.DataUnavailable
    };

    // "summary-v1.<SHA-256 hex>" as produced by VerificationSummaryReadService; anything else is not a summary version.
    private byte[] SummaryDigest(string etag)
    {
        const string prefix = "\"summary-v1.";
        if (!etag.StartsWith(prefix, StringComparison.Ordinal) || !etag.EndsWith('"') || etag.Length != prefix.Length + 65)
            throw new InvalidOperationException("Unsupported summary version.");
        return Convert.FromHexString(etag[prefix.Length..^1]);
    }

    private string ETag(byte[] value) => "\"" + Convert.ToBase64String(value) + "\"";

    private async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return new(DateTime.SpecifyKind((DateTime)(await command.ExecuteScalarAsync(ct))!, DateTimeKind.Utc));
    }
}
