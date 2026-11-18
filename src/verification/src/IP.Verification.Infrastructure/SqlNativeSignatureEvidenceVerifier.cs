using System.Data;
using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Verifies only an exact native submission observation. It grants no file download or mutation permission.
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
            return await VerifyUnlockAsync(observation, school, cancellationToken);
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
                var prepared = await SqlSignatureUploadJournal.LoadForVerificationAsync(c, t, header.Actor, school, header.Attempt, ct);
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
    private async Task<bool> VerifyUnlockAsync(SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken cancellationToken)
    {
        const string prefix = "native-unlock-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var grantId)
            || grantId == Guid.Empty || observation.ObservedRequirementRevision <= 1) return false;
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(dependencyTimeout);
        try
        {
            await using var c = await database.OpenAsync(budget.Token);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, budget.Token);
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
            await using var r = await query.ExecuteReaderAsync(budget.Token);
            if (!await r.ReadAsync(budget.Token)) return false;
            return r.GetInt64(0) == observation.ObservedRequirementRevision
                && r.IsDBNull(1) && r.IsDBNull(2)
                && Utc(r.GetDateTime(3)) == observation.VerifiedAt
                && r.GetString(4) == observation.SourceRevision
                && r.GetInt64(5) == observation.ObservedRequirementRevision - 1
                && Utc(r.GetDateTime(6)) == observation.VerifiedAt
                && r.IsDBNull(7) && r.IsDBNull(8);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return false; }
        catch (SqlException) when (budget.IsCancellationRequested)
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { cancellationToken.ThrowIfCancellationRequested(); return false; }
    }
    private static DateTimeOffset Utc(DateTime time) => new(DateTime.SpecifyKind(time, DateTimeKind.Utc));
}
