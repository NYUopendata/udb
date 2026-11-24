using System.Data;
using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Signature submission history on the legacy tables. Read roles and retention are approved; the API layer enforces
// current scoped authorization. A submission is its SIGNATURE_LOG row (requirement revision, summary digest, actor,
// attempt key), the immutable attempt manifest it captured, and its SYS_B_FILE members; a member deactivated by a
// single-file deletion is reported as deleted only when its SYS_B_FILE_LOG tombstone agrees. Any disagreement fails
// closed as DataUnavailable. Historical periods without requirement revisions are not served here.
public sealed class LegacyConsolidatedSignatureSubmissionHistoryRepository : ISignatureSubmissionHistoryRepository
{
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan fileReadTimeout;

    public LegacyConsolidatedSignatureSubmissionHistoryRepository(LegacyConsolidatedSqlDatabase database, ISignatureFileStore files,
        TimeSpan fileReadTimeout)
    {
        if (fileReadTimeout <= TimeSpan.Zero || fileReadTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(fileReadTimeout));
        this.database = database; this.files = files; this.fileReadTimeout = fileReadTimeout;
    }

    private sealed record Root(long Requirement, Guid? Current, bool Unmanaged);

    public async Task<SignatureSubmissionHistoryListResult> ListAsync(string schoolName, int pageSize,
        SignatureSubmissionHistoryCursor? cursor = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(schoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification)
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
            var school = new LegacySignatureUploadManifestStore(c, t).Resolve(target);
            var root = await ReadRoot(c, t, school, cancellationToken);
            if (root is null) return new(SignatureSubmissionHistoryStatus.NotFound);
            if (root.Unmanaged) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            if (upper is null)
            {
                using var newest = new SqlCommand("""
                    SELECT MAX(SIGNATURE_AFTER_VERSION) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WITH(HOLDLOCK)
                    WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First' AND SIGNATURE_SUBMISSION_KEY IS NOT NULL
                    """, c, t);
                newest.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
                newest.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
                var value = await newest.ExecuteScalarAsync(cancellationToken);
                if (value is null or DBNull)
                {
                    await t.CommitAsync(cancellationToken);
                    return new(SignatureSubmissionHistoryStatus.Found, Array.Empty<SignatureSubmissionHistory>());
                }
                upper = (byte[])value;
            }
            using (var query = new SqlCommand("""
                SELECT TOP (@take) SIGNATURE_SUBMISSION_KEY,SIGNATURE_AFTER_VERSION
                FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WITH(HOLDLOCK)
                WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First' AND SIGNATURE_SUBMISSION_KEY IS NOT NULL
                    AND SIGNATURE_AFTER_VERSION<=@upper
                    AND (@after IS NULL OR SIGNATURE_AFTER_VERSION>@after
                        OR (SIGNATURE_AFTER_VERSION=@after AND SIGNATURE_SUBMISSION_KEY>@afterId))
                ORDER BY SIGNATURE_AFTER_VERSION,SIGNATURE_SUBMISSION_KEY
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
                query.Parameters.Add("@take", SqlDbType.Int).Value = pageSize + 1;
                query.Parameters.Add("@upper", SqlDbType.Binary, 8).Value = upper;
                query.Parameters.Add("@after", SqlDbType.Binary, 8).Value = (object?)after ?? DBNull.Value;
                query.Parameters.Add("@afterId", SqlDbType.UniqueIdentifier).Value = cursor?.AfterSubmissionId ?? Guid.Empty;
                await using var reader = await query.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    if (reader.IsDBNull(1)) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
                    page.Add((reader.GetGuid(0), (byte[])reader[1]));
                }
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

    public async Task<SignatureSubmissionHistoryResult> ReadAsync(string schoolName, Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (submissionId == Guid.Empty || !VerificationTarget.TryParse(schoolName, out var target)
            || target!.Kind != VerificationTargetKind.SchoolVerification)
            throw new ArgumentException("A school and submission identity are required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var store = new LegacySignatureUploadManifestStore(c, t);
            var school = store.Resolve(target);
            var root = await ReadRoot(c, t, school, cancellationToken);
            if (root is null) return new(SignatureSubmissionHistoryStatus.NotFound);
            if (root.Unmanaged) return new(SignatureSubmissionHistoryStatus.DataUnavailable);

            Guid attemptId; long revision; byte[] summary; int expected; VerificationActor actor; DateTimeOffset created;
            using (var query = new SqlCommand("""
                SELECT SIGNATURE_ATTEMPT_KEY,REQUIREMENT_REVISION,SUMMARY_SHA256,EXPECTED_FILE_COUNT,ACTOR_ISSUER,ACTOR_SUBJECT,
                    TRX_USER_KEY,SUBMITTED_AT_UTC
                FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG WITH(HOLDLOCK)
                WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First' AND SIGNATURE_SUBMISSION_KEY=@submission
                """, c, t))
            {
                query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
                query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submissionId;
                await using var r = await query.ExecuteReaderAsync(cancellationToken);
                if (!await r.ReadAsync(cancellationToken)) return new(SignatureSubmissionHistoryStatus.NotFound);
                if (r.IsDBNull(0)) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
                attemptId = r.GetGuid(0); revision = r.GetInt64(1); summary = (byte[])r[2]; expected = r.GetInt32(3);
                actor = new(r.GetString(4), r.GetGuid(5), r.GetString(6));
                created = Utc(r.GetDateTime(7));
                if (await r.ReadAsync(cancellationToken)) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            }
            if (revision <= 0 || string.IsNullOrWhiteSpace(actor.Issuer) || actor.Subject == Guid.Empty
                || string.IsNullOrWhiteSpace(actor.LegacyUserKey))
                return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            var attempt = await store.LoadForVerificationAsync(actor, school, attemptId, cancellationToken);
            if (attempt is null || attempt.RequirementRevision != revision || attempt.Files.Count != expected
                || attempt.CreatedAt > created
                || !CryptographicOperations.FixedTimeEquals(new LegacySignatureSummaryDigest().Of(attempt.SummaryEtag), summary))
                return new(SignatureSubmissionHistoryStatus.DataUnavailable);

            var declared = attempt.Files.ToDictionary(x => x.Id.ToString("N") + ".blob");
            var deleted = new HashSet<Guid>();
            var seen = 0;
            using (var query = new SqlCommand("""
                SELECT f.FILE_PATH,f.FILE_SIZE,f.CONTENT_SHA256,f.ACTIVE,
                    (SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG l WHERE l.FILE_KEY=f.FILE_KEY AND l.DELETION_KEY IS NOT NULL
                        AND l.SIGNATURE_SUBMISSION_KEY=f.SIGNATURE_SUBMISSION_KEY AND l.FILE_SIZE=f.FILE_SIZE
                        AND l.CONTENT_SHA256=f.CONTENT_SHA256 AND l.FILE_PATH=f.FILE_PATH)
                FROM dbo.SYS_B_FILE f WITH(HOLDLOCK)
                WHERE f.SIGNATURE_SUBMISSION_KEY=@submission
                """, c, t))
            {
                query.Parameters.Add("@submission", SqlDbType.UniqueIdentifier).Value = submissionId;
                await using var r = await query.ExecuteReaderAsync(cancellationToken);
                while (await r.ReadAsync(cancellationToken))
                {
                    seen++;
                    var active = r.GetString(3) == "Y";
                    var tombstones = r.GetInt32(4);
                    if (!declared.TryGetValue(r.GetString(0), out var file) || file.File.SizeBytes != r.GetInt32(1)
                        || r.IsDBNull(2) || !string.Equals(file.File.Sha256, Convert.ToHexString((byte[])r[2]), StringComparison.Ordinal)
                        || (active ? tombstones != 0 : tombstones != 1) || (!active && !deleted.Add(file.Id)))
                        return new(SignatureSubmissionHistoryStatus.DataUnavailable);
                }
            }
            if (seen != declared.Count) return new(SignatureSubmissionHistoryStatus.DataUnavailable);
            var attachments = attempt.Files.Select(x => new SignatureHistoryAttachment(x.Id,
                x.File.DisplayName, x.File.ContentType, x.File.SizeBytes, x.File.Sha256,
                deleted.Contains(x.Id))).ToArray();
            // Current means the school still points at this complete group at its signed requirement revision; a group
            // that lost a file to deletion is no longer a valid signature.
            var current = root.Current == submissionId && root.Requirement == revision && deleted.Count == 0;
            await t.CommitAsync(cancellationToken);
            return new(SignatureSubmissionHistoryStatus.Found,
                new(schoolName + "/signatureSubmissions/" + submissionId.ToString("N"), revision, attempt.SummaryEtag, actor,
                    created, current, Array.AsReadOnly(attachments)));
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

    // Period-start cutover: a current-period school whose HAVE_FILE was set without a managed submission is a data
    // anomaly, never a history to report.
    private async Task<Root?> ReadRoot(SqlConnection c, SqlTransaction t, LegacySignatureUploadManifestStore.LegacySchool school,
        CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT s.REQUIREMENT_REVISION,s.CURRENT_SUBMISSION_KEY,s.HAVE_FILE,
                CASE WHEN EXISTS(SELECT 1 FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG g WHERE g.PERIOD_KEY=s.PERIOD_KEY
                    AND g.UNIVERSITY_KEY=s.UNIVERSITY_KEY AND g.SECTION=N'First' AND g.SIGNATURE_SUBMISSION_KEY IS NOT NULL) THEN 1 ELSE 0 END
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s WITH(HOLDLOCK)
            WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school AND s.SECTION=N'First'
                AND s.REQUIREMENT_REVISION IS NOT NULL AND s.ACTIVE=N'Y'
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = school.Period;
        query.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school.School;
        await using var r = await query.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var current = r.IsDBNull(1) ? (Guid?)null : r.GetGuid(1);
        var root = new Root(r.GetInt64(0), current, r.GetString(2) == "Y" && current is null && r.GetInt32(3) == 0);
        if (await r.ReadAsync(ct)) throw new InvalidOperationException("Ambiguous school-period signature row.");
        return root;
    }

    private byte[] Version(string hex, string parameter)
    {
        if (hex.Length != 16) throw new ArgumentException("An eight-byte version is required.", parameter);
        try { return Convert.FromHexString(hex); }
        catch (FormatException) { throw new ArgumentException("An eight-byte version is required.", parameter); }
    }

    private int CompareVersion(byte[] left, byte[] right)
    {
        for (var i = 0; i < 8; i++)
        {
            var difference = left[i].CompareTo(right[i]);
            if (difference != 0) return difference;
        }
        return 0;
    }

    private DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
