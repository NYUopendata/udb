using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Verifies exact native signature or pending-unlock observations. It grants no mutation permission.
public sealed class SqlNativeSignatureEvidenceVerifier : ISignatureEvidenceVerifier
{
    private readonly IsolatedSqlDatabase database;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan dependencyTimeout;
    public SqlNativeSignatureEvidenceVerifier(IsolatedSqlDatabase database, ISignatureFileStore files, TimeSpan dependencyTimeout)
    {
        if (dependencyTimeout <= TimeSpan.Zero || dependencyTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(dependencyTimeout));
        this.database = database; this.files = files; this.dependencyTimeout = dependencyTimeout;
    }
    public async Task<bool> VerifyAsync(SignatureEvidenceObservation observation, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (observation is null || observation.EvidenceId == Guid.Empty || observation.ObservedRequirementRevision <= 0
            || !VerificationTarget.TryParse(observation.SchoolName, out var school) || school!.Kind != VerificationTargetKind.SchoolVerification)
            return false;
        if (observation.SubmittedRequirementRevision is null && observation.SubmissionReference is null)
            return observation.SourceRevision.StartsWith("native-applicability-change-v1:", StringComparison.Ordinal)
                ? await VerifyApplicabilityChangeAsync(observation, school, cancellationToken)
                : observation.SourceRevision.StartsWith("native-source-change-v1:", StringComparison.Ordinal)
                ? await VerifySourceChangeAsync(observation, school, cancellationToken)
                : observation.SourceRevision.StartsWith("native-signature-delete-v1:", StringComparison.Ordinal)
                ? await VerifyDeletedAttachmentAsync(observation, school, cancellationToken)
                : observation.SourceRevision.StartsWith("native-post-upload-check-v1:", StringComparison.Ordinal)
                ? await VerifyPostUploadCheckAsync(observation, school, cancellationToken)
                : observation.SourceRevision.StartsWith("native-source-check-v1:", StringComparison.Ordinal)
                ? await VerifySourceCheckAsync(observation, school, cancellationToken)
                : observation.SourceRevision.StartsWith("native-unlock-check-v1:", StringComparison.Ordinal)
                ? await VerifyUnlockedCheckAsync(observation, school, cancellationToken)
                : await VerifyUnlockAsync(observation, school, cancellationToken);
        if (observation.SubmittedRequirementRevision != observation.ObservedRequirementRevision) return false;
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken); budget.CancelAfter(dependencyTimeout);
        var ct = budget.Token;
        try
        {
            PreparedSignatureUpload manifest;
            await using (var c = await database.OpenAsync(ct))
            await using (var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct))
            {
                Header? header;
                using (var query = new SqlCommand("""
                    SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,e.VerifiedAtUtc,e.SourceRevision,
                        n.AttemptId,n.FormatVersion,n.RequirementRevision,n.SummaryEtag,n.ManifestHash,
                        n.ActorIssuer,n.ActorSubject,n.LegacyUserKey,n.CreatedAtUtc
                    FROM verification.SchoolSignatureEvidence e
                    JOIN verification.SignatureSubmission n ON n.PeriodId=e.PeriodId AND n.SchoolId=e.SchoolId AND n.SubmissionId=e.EvidenceId
                    WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
                    """, c, t))
                {
                    query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                    query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                    query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
                    await using var r = await query.ExecuteReaderAsync(ct);
                    header = await r.ReadAsync(ct) ? new(new(observation.SchoolName, observation.EvidenceId, r.GetInt64(0),
                        r.IsDBNull(1) ? null : r.GetInt64(1), r.IsDBNull(2) ? null : r.GetString(2), Utc(r.GetDateTime(3)), r.GetString(4)),
                        r.GetGuid(5), r.GetInt32(6), r.GetInt64(7), r.GetString(8), (byte[])r[9], new(r.GetString(10), r.GetGuid(11), r.GetString(12)), Utc(r.GetDateTime(13))) : null;
                }
                if (header is null || header.Observation != observation || header.Format != 1 || header.Requirement != observation.ObservedRequirementRevision
                    || header.CreatedAt != observation.VerifiedAt || header.Actor.Subject == Guid.Empty
                    || string.IsNullOrWhiteSpace(header.Actor.Issuer) || string.IsNullOrWhiteSpace(header.Actor.LegacyUserKey)
                    || observation.SubmissionReference != school.Name + "/signatureSubmissions/" + observation.EvidenceId.ToString("N")
                    || observation.SourceRevision != "native-signature-v1:" + Convert.ToHexString(header.Hash)) return false;
                var prepared = await new SqlSignatureUploadManifestStore(c, t).LoadForVerificationAsync(header.Actor, school, header.Attempt, ct);
                if (prepared is null || !CryptographicOperations.FixedTimeEquals(prepared.Value.Hash, header.Hash)) return false;
                manifest = prepared.Value.Attempt;
                if (manifest.RequirementRevision != header.Requirement || manifest.SummaryEtag != header.SummaryEtag || manifest.CreatedAt > header.CreatedAt) return false;
                await t.CommitAsync(ct);
            }
            // Immutable captured identities only; no newer school root is mixed into the caller's snapshot.
            // Release SQL connections/locks before external file I/O.
            foreach (var file in manifest.Files)
            {
                var bytes = await files.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), ct);
                if (bytes is null || bytes.Length != file.File.SizeBytes || Convert.ToHexString(SHA256.HashData(bytes)) != file.File.Sha256) return false;
            }
            cancellationToken.ThrowIfCancellationRequested();
            return true;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (ct.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (IOException) { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }
    private sealed record Header(SignatureEvidenceObservation Observation, Guid Attempt, int Format, long Requirement,
        string SummaryEtag, byte[] Hash, VerificationActor Actor, DateTimeOffset CreatedAt);

    private async Task<bool> VerifyDeletedAttachmentAsync(SignatureEvidenceObservation observation,
        VerificationTarget school, CancellationToken cancellationToken)
    {
        const string prefix = "native-signature-delete-v1:";
        if (!Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var deletionId)
            || deletionId == Guid.Empty) return false;
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            using var query = new SqlCommand("""
                SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                    e.VerifiedAtUtc,e.SourceRevision,d.SubmissionId,d.AttachmentId,d.PreviousEvidenceId,
                    d.RequirementRevision,d.FileSizeBytes,d.FileSha256,d.ActorIssuer,d.ActorSubject,d.LegacyUserKey,
                    d.RequestId,d.CreatedAtUtc,d.ContentDeletedAtUtc,s.AttemptId,s.ActorIssuer,s.ActorSubject,
                    s.LegacyUserKey,s.RequirementRevision,a.Operation,a.ResourceName,a.ActorIssuer,a.ActorSubject,
                    a.LegacyUserKey,a.RequestId,a.OccurredAtUtc,a.Reason,
                    p.ObservedRequirementRevision,p.SubmittedRequirementRevision,p.SourceRevision
                FROM verification.SchoolSignatureEvidence e
                JOIN verification.SignatureAttachmentDeletion d ON d.PeriodId=e.PeriodId AND d.SchoolId=e.SchoolId
                    AND d.PendingEvidenceId=e.EvidenceId AND d.DeletionId=@deletion
                JOIN verification.SignatureSubmission s ON s.PeriodId=d.PeriodId AND s.SchoolId=d.SchoolId
                    AND s.SubmissionId=d.SubmissionId
                JOIN verification.AuditEvent a ON a.AuditId=d.DeletionId
                JOIN verification.SchoolSignatureEvidence p ON p.PeriodId=d.PeriodId AND p.SchoolId=d.SchoolId
                    AND p.EvidenceId=d.PreviousEvidenceId
                WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
                """, c, t);
            query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
            query.Parameters.Add("@deletion", SqlDbType.UniqueIdentifier).Value = deletionId;
            await using var r = await query.ExecuteReaderAsync(budget.Token);
            if (!await r.ReadAsync(budget.Token)) return false;
            var submission = r.GetGuid(5); var attachment = r.GetGuid(6); var prior = r.GetGuid(7);
            var size = r.GetInt32(9); var hash = r.GetString(10); var actor = new VerificationActor(r.GetString(11), r.GetGuid(12), r.GetString(13));
            var original = new VerificationActor(r.GetString(18), r.GetGuid(19), r.GetString(20));
            var created = Utc(r.GetDateTime(15));
            var previousSource = r.GetString(32);
            var previousValid = prior == submission
                ? r.GetInt64(30) == observation.ObservedRequirementRevision && !r.IsDBNull(31)
                    && previousSource.StartsWith("native-signature-v1:", StringComparison.Ordinal)
                : r.GetInt64(30) == observation.ObservedRequirementRevision && r.IsDBNull(31)
                    && previousSource.StartsWith("native-signature-delete-v1:", StringComparison.Ordinal);
            if (r.GetInt64(0) != observation.ObservedRequirementRevision || !r.IsDBNull(1) || !r.IsDBNull(2)
                || Utc(r.GetDateTime(3)) != observation.VerifiedAt || r.GetString(4) != observation.SourceRevision
                || r.GetInt64(8) != observation.ObservedRequirementRevision || size <= 0 || hash.Length != 64
                || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer)
                || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || created != observation.VerifiedAt
                || !r.IsDBNull(16) && Utc(r.GetDateTime(16)) < created
                || r.GetInt64(21) != observation.ObservedRequirementRevision
                || r.GetString(22) != "DeleteSignatureAttachment" || r.GetString(23) != school.Name
                || r.GetString(24) != actor.Issuer || r.GetGuid(25) != actor.Subject
                || r.GetString(26) != actor.LegacyUserKey || r.GetGuid(27) != r.GetGuid(14)
                || Utc(r.GetDateTime(28)) != created || !previousValid) return false;
            var reason = r.GetString(29);
            try
            {
                using var parsed = JsonDocument.Parse(reason);
                var value = parsed.RootElement;
                if (value.GetProperty("formatVersion").GetInt32() != 1
                    || value.GetProperty("submissionId").GetGuid() != submission
                    || value.GetProperty("attachmentId").GetGuid() != attachment
                    || value.GetProperty("pendingEvidenceId").GetGuid() != observation.EvidenceId
                    || value.GetProperty("fileSizeBytes").GetInt32() != size
                    || value.GetProperty("fileSha256").GetString() != hash) return false;
            }
            catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
            { return false; }
            var attempt = r.GetGuid(17);
            await r.DisposeAsync();
            var prepared = await new SqlSignatureUploadManifestStore(c, t).LoadForVerificationAsync(original, school,
                attempt, budget.Token);
            return prepared is not null && prepared.Value.Attempt.Files.Count(x => x.Id == attachment
                && x.File.SizeBytes == size && x.File.Sha256 == hash) == 1;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    private async Task<bool> VerifyPostUploadCheckAsync(SignatureEvidenceObservation observation,
        VerificationTarget school, CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await VerifyPostUploadCheckWithinTransactionAsync(c, t, observation, school, budget.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    private async Task<bool> VerifyApplicabilityChangeAsync(SignatureEvidenceObservation observation,
        VerificationTarget school, CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await SqlSchoolApplicabilityChangeRepository.VerifyPendingWithinTransactionAsync(
                c, t, observation, school, budget.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    internal static async Task<bool> VerifyPostUploadCheckWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken ct)
    {
        const string prefix = "native-post-upload-check-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var auditId)
            || auditId == Guid.Empty || observation.ObservedRequirementRevision <= 1) return false;
        string reason; string operation; string check; long? currentResponse;
        using (var query = new SqlCommand("""
            SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                e.VerifiedAtUtc,e.SourceRevision,a.Operation,a.ResourceName,a.Reason,a.OccurredAtUtc,
                a.AfterVersion,x.Version,x.State,x.CurrentResponseRevision,x.CheckId
            FROM verification.SchoolSignatureEvidence e
            JOIN verification.AuditEvent a ON a.AuditId=@audit
            JOIN verification.ReportCheck x ON x.PeriodId=e.PeriodId AND x.SchoolId=e.SchoolId
                AND a.ResourceName=CONCAT('verificationPeriods/',e.PeriodId,'/schoolVerifications/',e.SchoolId,'/reportChecks/',x.CheckId)
            WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
            """, c, t))
        {
            query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
            query.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = auditId;
            await using var rows = await query.ExecuteReaderAsync(ct);
            if (!await rows.ReadAsync(ct)) return false;
            operation = rows.GetString(5); check = rows.GetString(13);
            currentResponse = rows.IsDBNull(12) ? null : rows.GetInt64(12);
            if (rows.GetInt64(0) != observation.ObservedRequirementRevision || !rows.IsDBNull(1) || !rows.IsDBNull(2)
                || Utc(rows.GetDateTime(3)) != observation.VerifiedAt || rows.GetString(4) != observation.SourceRevision
                || operation is not ("RespondReportCheck" or "WithdrawReportCheck")
                || rows.GetString(6) != school.Name + "/reportChecks/" + check
                || Utc(rows.GetDateTime(8)) != observation.VerifiedAt
                || !CryptographicOperations.FixedTimeEquals((byte[])rows[9], (byte[])rows[10])
                || (operation == "RespondReportCheck" && (rows.GetString(11) != "COMPLETED" || currentResponse is null))
                || (operation == "WithdrawReportCheck" && (rows.GetString(11) != "PENDING" || currentResponse is not null))) return false;
            reason = rows.GetString(7);
        }
        Guid prior;
        try
        {
            using var parsed = JsonDocument.Parse(reason);
            var value = parsed.RootElement;
            if (value.GetProperty("beforeRequirementRevision").GetInt64() != observation.ObservedRequirementRevision - 1
                || value.GetProperty("afterRequirementRevision").GetInt64() != observation.ObservedRequirementRevision
                || value.GetProperty("afterSignatureEvidenceId").GetGuid() != observation.EvidenceId
                || (currentResponse is null ? value.GetProperty("afterResponseRevision").ValueKind != JsonValueKind.Null
                    : value.GetProperty("afterResponseRevision").GetInt64() != currentResponse)) return false;
            prior = value.GetProperty("beforeSignatureEvidenceId").GetGuid();
            if (prior == Guid.Empty || prior == observation.EvidenceId) return false;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or KeyNotFoundException)
        { return false; }
        using var previous = new SqlCommand("""
            SELECT ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,SourceRevision
            FROM verification.SchoolSignatureEvidence
            WHERE PeriodId=@period AND SchoolId=@school AND EvidenceId=@prior
            """, c, t);
        previous.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        previous.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        previous.Parameters.Add("@prior", SqlDbType.UniqueIdentifier).Value = prior;
        await using var old = await previous.ExecuteReaderAsync(ct);
        if (!await old.ReadAsync(ct) || old.GetInt64(0) != observation.ObservedRequirementRevision - 1) return false;
        var source = old.GetString(3);
        return old.IsDBNull(1) && old.IsDBNull(2)
            ? source.StartsWith("native-post-upload-check-v1:", StringComparison.Ordinal)
                || source.StartsWith("native-signature-delete-v1:", StringComparison.Ordinal)
                || source.StartsWith("native-unlock", StringComparison.Ordinal)
                || source.StartsWith("native-source", StringComparison.Ordinal)
                || source.StartsWith("native-applicability-change-v1:", StringComparison.Ordinal)
            : old.GetInt64(1) == old.GetInt64(0)
                && old.GetString(2) == school.Name + "/signatureSubmissions/" + prior.ToString("N")
                && source.StartsWith("native-signature-v1:", StringComparison.Ordinal);
    }

    private async Task<bool> VerifySourceCheckAsync(SignatureEvidenceObservation observation,
        VerificationTarget school, CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await new SqlSourceChangeRecheckAuthorization(c, t).VerifyPendingAsync(observation, school, null, budget.Token) is not null;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    private async Task<bool> VerifySourceChangeAsync(SignatureEvidenceObservation observation,
        VerificationTarget school, CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await VerifySourceChangeWithinTransactionAsync(c, t, observation, school, budget.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    internal static async Task<bool> VerifySourceChangeWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken ct)
    {
        const string prefix = "native-source-change-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var receipt)
            || receipt == Guid.Empty || observation.ObservedRequirementRevision <= 1) return false;
            using var query = new SqlCommand("""
                SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                    e.VerifiedAtUtc,e.SourceRevision,r.SourceEvidenceHash,r.ExpectedPairCount,r.AppliedAtUtc,
                    (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId),
                    (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId
                        AND p.PeriodId=e.PeriodId AND p.SchoolId=e.SchoolId),
                    (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId
                        AND p.PeriodId=e.PeriodId AND p.SchoolId=e.SchoolId
                        AND p.BeforeRequirementRevision=e.ObservedRequirementRevision-1
                        AND p.AfterRequirementRevision=e.ObservedRequirementRevision),
                    (SELECT COUNT(*) FROM verification.AuditEvent a WHERE a.Operation='ApplySourceChange'
                        AND a.ResourceName=@schoolName AND a.RequestId=r.ReceiptId
                        AND a.OccurredAtUtc=r.AppliedAtUtc
                        AND JSON_VALUE(a.Reason,'$.receiptId')=@receiptText)
                FROM verification.SchoolSignatureEvidence e
                JOIN verification.SourceChangeReceipt r ON r.ReceiptId=@receipt
                WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
                """, c, t);
            query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
            query.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receipt;
            query.Parameters.Add("@schoolName", SqlDbType.VarChar, 256).Value = school.Name;
            query.Parameters.Add("@receiptText", SqlDbType.NVarChar, 36).Value = receipt.ToString("D");
            await using var r = await query.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) return false;
            var schoolPairs = r.GetInt32(9);
            return r.GetInt64(0) == observation.ObservedRequirementRevision
                && r.IsDBNull(1) && r.IsDBNull(2)
                && Utc(r.GetDateTime(3)) == observation.VerifiedAt
                && r.GetString(4) == observation.SourceRevision
                && ((byte[])r[5]).Any(value => value != 0)
                && r.GetInt32(6) > 0 && r.GetInt32(6) == r.GetInt32(8)
                && Utc(r.GetDateTime(7)) == observation.VerifiedAt
                && schoolPairs > 0 && schoolPairs == r.GetInt32(10)
                && r.GetInt32(11) == 1;
    }
    private async Task<bool> VerifyUnlockAsync(SignatureEvidenceObservation observation, VerificationTarget school,
        CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await VerifyUnlockWithinTransactionAsync(c, t, observation, school, budget.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    internal static async Task<bool> VerifyUnlockWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken ct)
    {
        const string prefix = "native-unlock-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var grantId)
            || grantId == Guid.Empty || observation.ObservedRequirementRevision <= 1) return false;
            using var query = new SqlCommand("""
                SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                       e.VerifiedAtUtc,e.SourceRevision,g.CreatedRequirementRevision,g.CreatedAtUtc,
                       g.ConsumedSubmissionId,g.ConsumedAtUtc
                FROM verification.SchoolSignatureEvidence e
                JOIN verification.UnlockGrant g ON g.PeriodId=e.PeriodId AND g.SchoolId=e.SchoolId AND g.GrantId=@grant
                WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence AND g.Stage='first'
                """, c, t);
            query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
            query.Parameters.Add("@grant", SqlDbType.UniqueIdentifier).Value = grantId;
            await using var r = await query.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) return false;
            return r.GetInt64(0) == observation.ObservedRequirementRevision
                && r.IsDBNull(1) && r.IsDBNull(2)
                && Utc(r.GetDateTime(3)) == observation.VerifiedAt
                && r.GetString(4) == observation.SourceRevision
                && r.GetInt64(5) == observation.ObservedRequirementRevision - 1
                && Utc(r.GetDateTime(6)) == observation.VerifiedAt
                && r.IsDBNull(7) && r.IsDBNull(8);
    }
    private async Task<bool> VerifyUnlockedCheckAsync(SignatureEvidenceObservation observation, VerificationTarget school,
        CancellationToken cancellationToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
            return await VerifyUnlockedCheckWithinTransactionAsync(c, t, observation, school, budget.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }

    // Used by both progress confirmation and the locked school write. A forged pending row
    // must never become a new permission merely because its grant ID has the right shape.
    internal static async Task<bool> VerifyUnlockedCheckWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken ct)
    {
        const string prefix = "native-unlock-check-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)) return false;
        var parts = observation.SourceRevision[prefix.Length..].Split(':');
        if (parts.Length != 2 || !Guid.TryParseExact(parts[0], "N", out var grant) || grant == Guid.Empty
            || !Guid.TryParseExact(parts[1], "N", out var audit) || audit == Guid.Empty
            || observation.ObservedRequirementRevision <= 2) return false;
        using var query = new SqlCommand("""
                SELECT e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                       e.VerifiedAtUtc,e.SourceRevision,g.CreatedRequirementRevision,g.CreatedAtUtc,
                       g.ConsumedSubmissionId,g.Scope,g.CheckId,a.Operation,a.ResourceName,a.Reason,
                       a.OccurredAtUtc,a.AfterVersion,x.Version,x.CheckId
                FROM verification.SchoolSignatureEvidence e
                JOIN verification.UnlockGrant g ON g.PeriodId=e.PeriodId AND g.SchoolId=e.SchoolId AND g.GrantId=@grant
                JOIN verification.AuditEvent a ON a.AuditId=@audit
                JOIN verification.ReportCheck x ON x.PeriodId=e.PeriodId AND x.SchoolId=e.SchoolId
                    AND a.ResourceName=CONCAT('verificationPeriods/',e.PeriodId,'/schoolVerifications/',e.SchoolId,'/reportChecks/',x.CheckId)
                WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence AND g.Stage='first'
                """, c, t);
        query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
        query.Parameters.Add("@grant", SqlDbType.UniqueIdentifier).Value = grant;
        query.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = audit;
        await using var r = await query.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return false;
        var requirement = r.GetInt64(0); var verified = Utc(r.GetDateTime(3)); var created = r.GetInt64(5);
        var check = r.GetString(16); var checkName = school.Name + "/reportChecks/" + check;
        if (requirement != observation.ObservedRequirementRevision || !r.IsDBNull(1) || !r.IsDBNull(2)
            || verified != observation.VerifiedAt || r.GetString(4) != observation.SourceRevision
            || created <= 0 || created >= requirement - 1 || Utc(r.GetDateTime(6)) > verified
            || !r.IsDBNull(7) || r.GetString(8) is not ("SCHOOL_PERIOD" or "REPORT_CHECK")
            || r.GetString(8) == "REPORT_CHECK" && (r.IsDBNull(9) || r.GetString(9) != check)
            || r.GetString(10) is not ("RespondReportCheck" or "WithdrawReportCheck")
            || r.GetString(11) != checkName || r.IsDBNull(12) || Utc(r.GetDateTime(13)) != verified
            || !CryptographicOperations.FixedTimeEquals((byte[])r[14], (byte[])r[15])) return false;
        try
        {
            using var reason = JsonDocument.Parse(r.GetString(12));
            return reason.RootElement.TryGetProperty("beforeRequirementRevision", out var before)
                && reason.RootElement.TryGetProperty("afterRequirementRevision", out var after)
                && before.GetInt64() == requirement - 1 && after.GetInt64() == requirement;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException)
        { return false; }
    }
    private static DateTimeOffset Utc(DateTime time) => new(DateTime.SpecifyKind(time, DateTimeKind.Utc));
}
