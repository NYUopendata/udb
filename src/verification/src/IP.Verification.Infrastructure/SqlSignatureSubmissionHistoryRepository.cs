using System.Data;
using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Read roles and retention are approved; the API layer enforces current scoped authorization.
public sealed class SqlSignatureSubmissionHistoryRepository : ISignatureSubmissionHistoryRepository
{
    private readonly IsolatedSqlDatabase database;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan fileReadTimeout;

    public SqlSignatureSubmissionHistoryRepository(IsolatedSqlDatabase database, ISignatureFileStore files,
        TimeSpan fileReadTimeout)
    {
        if (fileReadTimeout <= TimeSpan.Zero || fileReadTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(fileReadTimeout));
        this.database = database; this.files = files; this.fileReadTimeout = fileReadTimeout;
    }

    public async Task<SignatureSubmissionHistoryListResult> ListAsync(string schoolName, int pageSize,
        SignatureSubmissionHistoryCursor? cursor = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(schoolName, out var school)
            || school!.Kind != VerificationTargetKind.SchoolVerification)
            throw new ArgumentException("A school verification name is required.", nameof(schoolName));
        if (pageSize is < 1 or > 200) throw new ArgumentOutOfRangeException(nameof(pageSize));
        byte[]? upper = null, after = null;
        if (cursor is not null)
        {
            if (cursor.SchoolName != schoolName || cursor.AfterSubmissionId == Guid.Empty)
                throw new ArgumentException("The checkpoint does not belong to this school.", nameof(cursor));
            upper = Version(cursor.UpperSchoolVersion, nameof(cursor));
            after = Version(cursor.AfterSchoolVersion, nameof(cursor));
            if (CompareVersion(after, upper) > 0)
                throw new ArgumentException("The checkpoint is outside its upper bound.", nameof(cursor));
        }
        var page = new List<(Guid Id, byte[] Version)>();
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var root = new SqlCommand("SELECT HasSubmittedSignature FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school!.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school!.School!;
                var value = await root.ExecuteScalarAsync(cancellationToken);
                if (value is null) return new(SignatureSubmissionHistoryStatus.NotFound);
                if (value is DBNull) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            }
            if (upper is null)
            {
                using var newest = new SqlCommand("SELECT MAX(SchoolVersion) FROM verification.SignatureSubmission WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t);
                newest.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school!.Period;
                newest.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school!.School!;
                var value = await newest.ExecuteScalarAsync(cancellationToken);
                if (value is null or DBNull)
                {
                    await t.CommitAsync(cancellationToken);
                    return new(SignatureSubmissionHistoryStatus.Found, Array.Empty<SignatureSubmissionHistory>());
                }
                upper = (byte[])value;
            }
            using (var query = new SqlCommand("""
                SELECT TOP (@take) SubmissionId,SchoolVersion
                FROM verification.SignatureSubmission WITH(HOLDLOCK)
                WHERE PeriodId=@period AND SchoolId=@school AND SchoolVersion<=@upper
                    AND (@after IS NULL OR SchoolVersion>@after
                        OR (SchoolVersion=@after AND SubmissionId>@afterId))
                ORDER BY SchoolVersion,SubmissionId
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school!.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school!.School!;
                query.Parameters.Add("@take", SqlDbType.Int).Value = pageSize + 1;
                query.Parameters.Add("@upper", SqlDbType.Binary, 8).Value = upper;
                query.Parameters.Add("@after", SqlDbType.Binary, 8).Value = (object?)after ?? DBNull.Value;
                query.Parameters.Add("@afterId", SqlDbType.UniqueIdentifier).Value = cursor?.AfterSubmissionId ?? Guid.Empty;
                await using var reader = await query.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                    page.Add((reader.GetGuid(0), (byte[])reader[1]));
            }
            await t.CommitAsync(cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }

        var hasMore = page.Count > pageSize;
        if (hasMore) page.RemoveAt(page.Count - 1);
        var submissions = new List<SignatureSubmissionHistory>(page.Count);
        foreach (var row in page)
        {
            var detail = await ReadAsync(schoolName, row.Id, cancellationToken);
            if (detail.Status != SignatureSubmissionHistoryStatus.Found || detail.Submission is null)
                return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            submissions.Add(detail.Submission);
        }
        var next = hasMore ? new SignatureSubmissionHistoryCursor(schoolName,
            Convert.ToHexString(upper!), Convert.ToHexString(page[^1].Version), page[^1].Id) : null;
        return new(SignatureSubmissionHistoryStatus.Found, submissions.AsReadOnly(), next);
    }

    private static byte[] Version(string hex, string parameter)
    {
        if (hex.Length != 16) throw new ArgumentException("An eight-byte version is required.", parameter);
        try { return Convert.FromHexString(hex); }
        catch (FormatException) { throw new ArgumentException("An eight-byte version is required.", parameter); }
    }

    private static int CompareVersion(byte[] left, byte[] right)
    {
        for (var i = 0; i < 8; i++)
        {
            var difference = left[i].CompareTo(right[i]);
            if (difference != 0) return difference;
        }
        return 0;
    }

    public async Task<SignatureSubmissionHistoryResult> ReadAsync(string schoolName, Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var school = Scope(schoolName, submissionId);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            long rootRevision; Guid? currentEvidence; bool? submitted;
            using (var root = new SqlCommand("SELECT RequirementRevision,CurrentSignatureEvidenceId,HasSubmittedSignature FROM verification.SchoolVerification WITH(HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                await using var r = await root.ExecuteReaderAsync(cancellationToken);
                if (!await r.ReadAsync(cancellationToken)) return new(SignatureSubmissionHistoryStatus.NotFound);
                rootRevision = r.GetInt64(0);
                currentEvidence = r.IsDBNull(1) ? null : r.GetGuid(1);
                submitted = r.IsDBNull(2) ? null : r.GetBoolean(2);
            }
            if (submitted is null) return new(SignatureSubmissionHistoryStatus.DataUnavailable);

            Guid attemptId; int format; long revision; string summary; byte[] hash;
            VerificationActor actor; DateTimeOffset created; long observed; long? evidenceRevision;
            string? reference; DateTimeOffset verified; string source;
            using (var query = new SqlCommand("""
                SELECT n.AttemptId,n.FormatVersion,n.RequirementRevision,n.SummaryEtag,n.ManifestHash,
                    n.ActorIssuer,n.ActorSubject,n.LegacyUserKey,n.CreatedAtUtc,
                    e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                    e.VerifiedAtUtc,e.SourceRevision
                FROM verification.SignatureSubmission n
                LEFT JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=n.PeriodId AND e.SchoolId=n.SchoolId
                    AND e.EvidenceId=n.SubmissionId
                WHERE n.PeriodId=@period AND n.SchoolId=@school AND n.SubmissionId=@submission
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submissionId;
                await using var r = await query.ExecuteReaderAsync(cancellationToken);
                if (!await r.ReadAsync(cancellationToken)) return new(SignatureSubmissionHistoryStatus.NotFound);
                if (r.IsDBNull(9) || r.IsDBNull(12) || r.IsDBNull(13))
                    return new(SignatureSubmissionHistoryStatus.DataUnavailable);
                attemptId = r.GetGuid(0); format = r.GetInt32(1); revision = r.GetInt64(2);
                summary = r.GetString(3); hash = (byte[])r[4];
                actor = new(r.GetString(5), r.GetGuid(6), r.GetString(7));
                created = Utc(r.GetDateTime(8)); observed = r.GetInt64(9);
                evidenceRevision = r.IsDBNull(10) ? null : r.GetInt64(10);
                reference = r.IsDBNull(11) ? null : r.GetString(11);
                verified = Utc(r.GetDateTime(12)); source = r.GetString(13);
            }
            var name = schoolName + "/signatureSubmissions/" + submissionId.ToString("N");
            if (format != 1 || revision <= 0 || observed != revision || evidenceRevision != revision
                || reference != name || verified != created || actor.Subject == Guid.Empty
                || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
                || source != "native-signature-v1:" + Convert.ToHexString(hash))
                return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            var manifest = await new SqlSignatureUploadManifestStore(c, t).LoadForVerificationAsync(actor, school,
                attemptId, cancellationToken);
            if (manifest is null || !CryptographicOperations.FixedTimeEquals(manifest.Value.Hash, hash)
                || manifest.Value.Attempt.RequirementRevision != revision
                || manifest.Value.Attempt.SummaryEtag != summary
                || manifest.Value.Attempt.CreatedAt > created)
                return new(SignatureSubmissionHistoryStatus.DataUnavailable);

            var declared = manifest.Value.Attempt.Files.ToDictionary(x => x.Id);
            var deleted = new HashSet<Guid>();
            using (var query = new SqlCommand("""
                SELECT AttachmentId,FileSizeBytes,FileSha256
                FROM verification.SignatureAttachmentDeletion
                WHERE PeriodId=@period AND SchoolId=@school AND SubmissionId=@submission
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submissionId;
                await using var r = await query.ExecuteReaderAsync(cancellationToken);
                while (await r.ReadAsync(cancellationToken))
                {
                    var id = r.GetGuid(0);
                    if (!declared.TryGetValue(id, out var file) || !deleted.Add(id)
                        || file.File.SizeBytes != r.GetInt32(1)
                        || !string.Equals(file.File.Sha256, r.GetString(2), StringComparison.Ordinal))
                        return new(SignatureSubmissionHistoryStatus.DataUnavailable);
                }
            }
            var attachments = manifest.Value.Attempt.Files.Select(x => new SignatureHistoryAttachment(x.Id,
                x.File.DisplayName, x.File.ContentType, x.File.SizeBytes, x.File.Sha256,
                deleted.Contains(x.Id))).ToArray();
            var current = submitted.Value && rootRevision == revision && currentEvidence == submissionId;
            await t.CommitAsync(cancellationToken);
            return new(SignatureSubmissionHistoryStatus.Found,
                new(name, revision, summary, actor, created, current, Array.AsReadOnly(attachments)));
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<SignatureAttachmentContentResult> ReadAttachmentAsync(string schoolName, Guid submissionId,
        Guid attachmentId, CancellationToken cancellationToken = default)
    {
        if (attachmentId == Guid.Empty) throw new ArgumentException("An attachment identity is required.", nameof(attachmentId));
        var first = await ReadAsync(schoolName, submissionId, cancellationToken);
        if (first.Status == SignatureSubmissionHistoryStatus.NotFound)
            return new(SignatureAttachmentContentStatus.NotFound);
        if (first.Status != SignatureSubmissionHistoryStatus.Found)
            return new(SignatureAttachmentContentStatus.DataUnavailable);
        var file = first.Submission!.Files.SingleOrDefault(x => x.Id == attachmentId);
        if (file is null) return new(SignatureAttachmentContentStatus.NotFound);
        if (file.Deleted) return new(SignatureAttachmentContentStatus.Deleted, file);
        byte[]? content;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(fileReadTimeout);
        try { content = await files.ReadAsync(new(file.Id, file.SizeBytes, file.Sha256), timeout.Token); }
        catch (SignatureFileIntegrityException) { return new(SignatureAttachmentContentStatus.IntegrityMismatch, file); }
        catch (IOException) { return new(SignatureAttachmentContentStatus.FilesUnavailable, file); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        { return new(SignatureAttachmentContentStatus.FilesUnavailable, file); }
        if (content is null) return new(SignatureAttachmentContentStatus.FilesUnavailable, file);
        if (content.Length != file.SizeBytes || !string.Equals(Convert.ToHexString(SHA256.HashData(content)),
                file.Sha256, StringComparison.Ordinal)) return new(SignatureAttachmentContentStatus.IntegrityMismatch, file);
        // A deletion can commit while external bytes are being read. Recheck the durable deletion fact.
        var after = await ReadAsync(schoolName, submissionId, cancellationToken);
        if (after.Status != SignatureSubmissionHistoryStatus.Found)
            return new(after.Status == SignatureSubmissionHistoryStatus.NotFound
                ? SignatureAttachmentContentStatus.NotFound : SignatureAttachmentContentStatus.DataUnavailable);
        var currentFile = after.Submission!.Files.SingleOrDefault(x => x.Id == attachmentId);
        if (currentFile is null || (currentFile with { Deleted = false }) != file)
            return new(SignatureAttachmentContentStatus.DataUnavailable);
        if (currentFile.Deleted) return new(SignatureAttachmentContentStatus.Deleted, currentFile);
        return new(SignatureAttachmentContentStatus.Found, file, content);
    }

    private static VerificationTarget Scope(string schoolName, Guid submissionId)
    {
        if (submissionId == Guid.Empty || !VerificationTarget.TryParse(schoolName, out var school)
            || school!.Kind != VerificationTargetKind.SchoolVerification)
            throw new ArgumentException("A school and submission identity are required.");
        return school!;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
