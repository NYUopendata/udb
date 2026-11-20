using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;
using static IP.Verification.Infrastructure.SqlReportCheckReadRepository;

namespace IP.Verification.Infrastructure;

public sealed class SqlSignatureSubmissionRepository : ISignatureSubmissionRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly ResourceAuthorizer authorizer;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan fileReadTimeout;
    public SqlSignatureSubmissionRepository(IsolatedSqlDatabase database, ResourceAuthorizer authorizer,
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

    private async Task<SignatureSubmissionCommitResult> Execute(VerificationActor actor, Guid? attemptId,
        SignatureSubmissionInspection? inspection, bool commit, VerificationTarget target, CancellationToken ct)
    {
        VerificationResourceName.TryParse(target.Name, out var school);
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        var snapshot = await new SqlVerificationSummarySnapshotReader(c, t).ReadAsync(school!, commit, ct);
        if (snapshot is null) return new(SignatureSubmissionCommitStatus.NotFound);
        PreparedSignatureUpload? candidate = null; byte[]? candidateHash = null;
        if (attemptId is Guid idToInspect)
        {
            var prepared = await new SqlSignatureUploadManifestStore(c, t).LoadForSubmissionAsync(actor, target, idToInspect, ct);
            if (prepared is null) return new(SignatureSubmissionCommitStatus.NotFound);
            (candidate, candidateHash) = prepared.Value;
            if (inspection is not null && (inspection.RequirementRevision != candidate.RequirementRevision || inspection.SummaryEtag != candidate.SummaryEtag))
                return new(SignatureSubmissionCommitStatus.SummaryOutdated);
            var replay = await Receipt(c, t, candidate, candidateHash, ct);
            if (replay is not null)
            {
                var deniedReplay = await Access(actor, target, ct);
                return deniedReplay is null
                    ? new(SignatureSubmissionCommitStatus.Replayed, replay,
                        await Current(c, t, target, replay, ct))
                    : new(deniedReplay.Value);
            }
        }
        bool? submitted; byte[] before; Guid? priorEvidence;
        using (var root = new SqlCommand("SELECT HasSubmittedSignature,Version,CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school", c, t))
        {
            root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            await using var reader = await root.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return new(SignatureSubmissionCommitStatus.NotFound);
            submitted = reader.IsDBNull(0) ? null : reader.GetBoolean(0); before = (byte[])reader[1];
            priorEvidence = reader.IsDBNull(2) ? null : reader.GetGuid(2);
        }
        // Imported/unknown history is never silently adopted as native upload permission.
        if (submitted is null) return new(SignatureSubmissionCommitStatus.DataUnavailable);
        Guid? grant = null;
        if (submitted.Value)
        {
            if (priorEvidence is null) return new(SignatureSubmissionCommitStatus.DataUnavailable);
            using (var history = new SqlCommand("SELECT COUNT(*) FROM verification.SignatureSubmission WHERE PeriodId=@period AND SchoolId=@school", c, t))
            {
                history.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
                history.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
                if ((int)(await history.ExecuteScalarAsync(ct))! == 0) return new(SignatureSubmissionCommitStatus.DataUnavailable);
            }
            grant = await SqlPreUploadCheckRepository.ActiveGrant(c, t, school!, snapshot.RequirementRevision, priorEvidence.Value, ct);
        }
        else
        {
            using var history = new SqlCommand("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL", c, t);
            history.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            history.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            if ((int)(await history.ExecuteScalarAsync(ct))! != 0) return new(SignatureSubmissionCommitStatus.DataUnavailable);
        }
        var summary = VerificationSummaryReadService.Project(target, snapshot, snapshot.SnapshotTime, TimeSpan.Zero);
        if (summary.Outcome != VerificationSummaryOutcome.Success) return new(summary.Outcome switch
        {
            VerificationSummaryOutcome.ChecksIncomplete => SignatureSubmissionCommitStatus.ChecksIncomplete,
            VerificationSummaryOutcome.SignatureNotApplicable => SignatureSubmissionCommitStatus.SignatureNotApplicable,
            _ => SignatureSubmissionCommitStatus.DataUnavailable
        });
        var work = new SignatureWorkRestoration().Restore(target, snapshot, submitted.Value);
        var requiredRevision = candidate?.RequirementRevision ?? inspection!.RequirementRevision;
        var window = SignatureFailure(work.InspectSignatureUpload(target.Name, requiredRevision, snapshot.SnapshotTime));
        if (window is not null) return new(window.Value);
        if (summary.Resource!.SignatureRequirementRevision != (candidate?.RequirementRevision ?? inspection!.RequirementRevision)
            || summary.Resource.ETag != (candidate?.SummaryEtag ?? inspection!.SummaryEtag))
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
        var schoolState = work.ObserveSchool(target.Name);
        var acceptedRevision = schoolState.SubmittedRequirementRevision
            ?? throw new InvalidOperationException("Aggregate accepted upload without a submitted requirement.");
        var name = target.Name + "/signatureSubmissions/" + id.ToString("N");
        var now = await Now(c, t, ct); var source = "native-signature-v1:" + Convert.ToHexString(hash);
        using (var evidence = new SqlCommand("""
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
            VALUES(@period,@school,@id,@revision,@revision,@name,@now,@source)
            """, c, t))
        {
            evidence.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            evidence.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            evidence.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id; evidence.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision;
            evidence.Parameters.Add("@name", SqlDbType.NVarChar, -1).Value = name; evidence.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            evidence.Parameters.Add("@source", SqlDbType.NVarChar, -1).Value = source; await evidence.ExecuteNonQueryAsync(ct);
        }
        byte[] after;
        using (var update = new SqlCommand("""
            UPDATE verification.SchoolVerification SET HasSubmittedSignature=@submitted,CurrentSignatureEvidenceId=@id
            WHERE PeriodId=@period AND SchoolId=@school AND Version=@before AND RequirementRevision=@revision
              AND ((HasSubmittedSignature=0) OR
                   (HasSubmittedSignature=1 AND CurrentSignatureEvidenceId=@priorEvidence));
            IF @@ROWCOUNT<>1 THROW 51048,'School changed during signature submission',1;
            SELECT Version FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school;
            """, c, t))
        {
            update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            update.Parameters.Add("@submitted", SqlDbType.Bit).Value = schoolState.HasSignatureHistory;
            update.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id; update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            update.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision;
            update.Parameters.Add("@priorEvidence", SqlDbType.UniqueIdentifier).Value = (object?)priorEvidence ?? DBNull.Value;
            after = (byte[])(await update.ExecuteScalarAsync(ct))!;
        }
        var receipt = new SignatureSubmissionReceipt(name, attempt.AttemptId, acceptedRevision, attempt.SummaryEtag,
            Convert.ToHexString(hash), actor, now, ETag(after));
        using (var save = new SqlCommand("""
            INSERT verification.SignatureSubmission(PeriodId,SchoolId,SubmissionId,AttemptId,FormatVersion,RequirementRevision,
                SummaryEtag,ManifestHash,ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc,SchoolVersion)
            VALUES(@period,@school,@id,@attempt,1,@revision,@summary,@hash,@issuer,@subject,@user,@now,@after)
            """, c, t))
        {
            save.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            save.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            save.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id; save.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
            save.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision; save.Parameters.Add("@summary", SqlDbType.NVarChar, -1).Value = attempt.SummaryEtag;
            save.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = hash;
            save.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            save.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            save.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            save.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            save.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after; await save.ExecuteNonQueryAsync(ct);
        }
        if (grant is { } activeGrant)
        {
            using var consume = new SqlCommand("""
                UPDATE verification.UnlockGrant SET ConsumedSubmissionId=@submission,ConsumedAtUtc=@now
                WHERE PeriodId=@period AND SchoolId=@school AND GrantId=@grant AND ConsumedSubmissionId IS NULL
                  AND CreatedRequirementRevision<@revision;
                IF @@ROWCOUNT<>1 THROW 51050,'Unlock changed during signature submission',1;
                """, c, t);
            consume.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = target.Period;
            consume.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = target.School!;
            consume.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = id;
            consume.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            consume.Parameters.Add("@grant", SqlDbType.UniqueIdentifier).Value = activeGrant;
            consume.Parameters.Add("@revision", SqlDbType.BigInt).Value = acceptedRevision;
            await consume.ExecuteNonQueryAsync(ct);
        }
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@id,@issuer,@subject,@user,'CreateSignatureSubmission',@schoolName,@before,@after,@reason,@attempt,@now)
            """, c, t))
        {
            audit.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
            audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            audit.Parameters.Add("@schoolName", SqlDbType.VarChar, 256).Value = target.Name; audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
            audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after; audit.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = attempt.AttemptId;
            audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(new { formatVersion = 1, submission = name,
                attemptId = attempt.AttemptId, requirementRevision = acceptedRevision, manifestHash = receipt.ManifestHash });
            await audit.ExecuteNonQueryAsync(ct);
        }
        // Denial, late deadline, cancellation or any failed write disposes this uncommitted transaction.
        var denied = await Access(actor, target, ct); if (denied is not null) return new(denied.Value);
        window = SignatureFailure(work.InspectSignatureUpload(target.Name, requiredRevision, await Now(c, t, ct))); if (window is not null) return new(window.Value);
        await t.CommitAsync(ct);
        return new(SignatureSubmissionCommitStatus.Committed, receipt, true);
    }

    private async Task<bool> Current(SqlConnection c, SqlTransaction t, VerificationTarget school,
        SignatureSubmissionReceipt receipt, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT CASE WHEN HasSubmittedSignature=1 AND RequirementRevision=@requirement
                AND CurrentSignatureEvidenceId=@submission THEN 1 ELSE 0 END
            FROM verification.SchoolVerification WITH(HOLDLOCK)
            WHERE PeriodId=@period AND SchoolId=@school
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        query.Parameters.Add("@requirement", SqlDbType.BigInt).Value = receipt.RequirementRevision;
        query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = Guid.ParseExact(receipt.Name.Split('/')[^1], "N");
        return Convert.ToInt32(await query.ExecuteScalarAsync(ct)) == 1;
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

    private async Task<SignatureSubmissionReceipt?> Receipt(SqlConnection c, SqlTransaction t, PreparedSignatureUpload a, byte[] hash, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT PeriodId,SchoolId,SubmissionId,FormatVersion,RequirementRevision,SummaryEtag,ManifestHash,
                ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc,SchoolVersion
            FROM verification.SignatureSubmission WHERE AttemptId=@attempt
            """, c, t);
        query.Parameters.Add("@attempt", SqlDbType.UniqueIdentifier).Value = a.AttemptId;
        await using var r = await query.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var school = $"verificationPeriods/{r.GetString(0)}/schoolVerifications/{r.GetString(1)}";
        var actor = new VerificationActor(r.GetString(7), r.GetGuid(8), r.GetString(9));
        var created = Utc(r.GetDateTime(10));
        if (school != a.SchoolName || r.GetGuid(2) == Guid.Empty || r.GetInt32(3) != 1 || r.GetInt64(4) != a.RequirementRevision
            || r.GetString(5) != a.SummaryEtag || !CryptographicOperations.FixedTimeEquals((byte[])r[6], hash)
            || actor.Issuer != a.Actor.Issuer || actor.Subject != a.Actor.Subject || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || created < a.CreatedAt) throw new InvalidOperationException("Native signature receipt integrity failure.");
        return new(school + "/signatureSubmissions/" + r.GetGuid(2).ToString("N"), a.AttemptId, a.RequirementRevision,
            a.SummaryEtag, Convert.ToHexString(hash), actor, created, ETag((byte[])r[11]));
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
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
}
