using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlPreUploadCheckRepository : IPreUploadCheckRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly IsolatedSqlDatabase database;
    private readonly TimeSpan retention;
    public SqlPreUploadCheckRepository(IsolatedSqlDatabase database, TimeSpan idempotencyRetention)
    {
        if (idempotencyRetention <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(idempotencyRetention));
        this.database = database; retention = idempotencyRetention;
    }

    public async Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested(); Validate(actor, request);
        try { return await ExecuteTransaction(actor, request, cancellationToken); }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private async Task<PreUploadCheckWriteResult> ExecuteTransaction(VerificationActor actor, PreUploadCheckWrite request,
        CancellationToken ct)
    {
        await using var c = await database.OpenAsync(ct);
        await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(ct);
        var result = await ExecuteWithinTransactionAsync(c, t, actor, request, ct);
        if (result.Status == PreUploadCheckWriteStatus.Committed) await t.CommitAsync(ct);
        return result;
    }

    // The owner MUST roll back all work on any non-success result, including a late deadline.
    // Committed here means ready for the owning transaction to commit; this method never commits.
    internal async Task<PreUploadCheckWriteResult> ExecuteWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        VerificationActor actor, PreUploadCheckWrite request, CancellationToken ct)
    {
        var resource = Validate(actor, request);
        var command = request.Command;
        var operation = command.Operation == PreUploadCheckOperation.Respond ? "RespondReportCheck" : "WithdrawReportCheck";
        var trace = request.RequestId ?? Guid.NewGuid();
        var key = Digest([actor.Issuer, actor.Subject.ToString("D"), operation, resource.Name, trace.ToString("D")]);
        var payload = command.Operation == PreUploadCheckOperation.Respond
            ? Digest([command.ETag, command.DataRevision!, command.Comment!]) : Digest([command.ETag]);
        // Same lock order as current readers, configuration Close and other school mutations.
        var stage = await SqlReportCheckReadRepository.Stage(c, t, resource.Period, ct);
        var configs = await SqlReportCheckReadRepository.Configs(c, t, resource.Period, ct);
        var root = await Root(c, t, resource, ct);
        if (request.RequestId is not null)
        {
            var replay = await ReadReceipt(c, t, actor, request, operation, key, payload, ct);
            if (replay is not null) return replay;
        }
        if (root is null) return new(PreUploadCheckWriteStatus.NotFound);
        var check = await SqlReportCheckReadRepository.Check(c, t, resource, root.Requirement, ct);
        if (check is null) return new(PreUploadCheckWriteStatus.NotFound);
        var applicability = root.Applicability is { } revision
            ? await SqlReportCheckReadRepository.Applicability(c, t, resource, revision, ct) : null;
        var response = check.CurrentResponseRevision is { } current
            ? await SqlReportCheckReadRepository.Response(c, t, resource, current, ct) : null;
        configs.TryGetValue(check.ReportId, out var config);
        // A false native fact and any observed prior submission contradict each other. Fail closed;
        // neither an obsolete pointer nor an absent file can silently erase submission history.
        if (root.HasSubmitted == false)
        {
            using var history = Command(c, t, resource, "SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL");
            if ((int)(await history.ExecuteScalarAsync(ct))! != 0) return new(PreUploadCheckWriteStatus.DataUnavailable);
        }
        var grant = root.HasSubmitted is true && root.CurrentEvidence is { } currentEvidence
            ? await ActiveGrant(c, t, resource, root.Requirement, currentEvidence, ct) : null;
        var sourceReceipt = root.HasSubmitted is true && root.CurrentEvidence is { } sourceEvidence
            ? await SqlSourceChangeRecheckAuthorization.FindAsync(c, t, resource, root.Requirement, sourceEvidence, ct) : null;
        if (root.HasSubmitted is true)
        {
            if (root.CurrentEvidence is not { } priorEvidence) return new(PreUploadCheckWriteStatus.DataUnavailable);
            if (grant is null && sourceReceipt is null
                && !await TrustedCurrentEvidence(c, t, resource, root.Requirement, priorEvidence, ct))
                return new(PreUploadCheckWriteStatus.DataUnavailable);
        }
        var now = await Now(c, t, ct);
        var snapshot = new ReportCheckReadSnapshot(check, stage, config, applicability, response, now);
        var submission = root.HasSubmitted is { } submitted
            ? new SchoolSubmissionHistory($"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}",
                root.Requirement, submitted, grant is not null || sourceReceipt is not null) : null;
        var decision = PreUploadReportCheckPolicy.Evaluate(command, snapshot, submission);
        if (decision.Outcome != PreUploadCheckOutcome.Ready) return new(Map(decision.Outcome));
        var change = decision.Transition!;
        var before = ParseETag(command.ETag);
        var auditId = Guid.NewGuid();
        Guid? newEvidence = root.HasSubmitted is true ? Guid.NewGuid() : null;
        if (newEvidence is { } evidenceId)
        {
            using var pending = Command(c, t, resource, """
                INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                    SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
                VALUES(@period,@school,@evidence,@requirement,NULL,NULL,@now,@source)
                """);
            Put(pending, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
            Put(pending, "@requirement", SqlDbType.BigInt, change.RequirementRevision);
            Put(pending, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            Put(pending, "@source", SqlDbType.NVarChar,
                grant is { } activeGrant
                    ? "native-unlock-check-v1:" + activeGrant.ToString("N") + ":" + auditId.ToString("N")
                    : sourceReceipt is { } source
                    ? "native-source-check-v1:" + source.ToString("N") + ":" + auditId.ToString("N")
                    : "native-post-upload-check-v1:" + auditId.ToString("N"), -1);
            await pending.ExecuteNonQueryAsync(ct);
        }
        if (command.Operation == PreUploadCheckOperation.Respond)
        {
            using var history = Command(c, t, resource, """
                INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey,RecordedAtUtc)
                VALUES(@period,@school,@check,@revision,@data,@comment,@issuer,@subject,@user,@now)
                """);
            Identity(history, actor); Put(history, "@revision", SqlDbType.BigInt, change.ResponseRevision);
            Put(history, "@data", SqlDbType.NVarChar, change.DataRevision, -1); Put(history, "@comment", SqlDbType.NVarChar, change.NewResponseComment!, -1);
            Put(history, "@now", SqlDbType.DateTime2, now.UtcDateTime); await history.ExecuteNonQueryAsync(ct);
        }
        byte[] after;
        using (var update = Command(c, t, resource, """
            UPDATE verification.ReportCheck SET ResponseRevision=@revision,CurrentResponseRevision=@current,State=@state
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND Version=@before;
            IF @@ROWCOUNT<>1 THROW 51032,'Check changed during command',1;
            UPDATE verification.SchoolVerification
            SET RequirementRevision=@requirement,
                CurrentSignatureEvidenceId=COALESCE(@newEvidence,CurrentSignatureEvidenceId)
            WHERE PeriodId=@period AND SchoolId=@school AND RequirementRevision=@oldRequirement
              AND ((HasSubmittedSignature=0 AND @newEvidence IS NULL) OR
                   (HasSubmittedSignature=1 AND CurrentSignatureEvidenceId=@priorEvidence AND @newEvidence IS NOT NULL));
            IF @@ROWCOUNT<>1 THROW 51033,'School changed during command',1;
            SELECT Version FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check;
            """))
        {
            Put(update, "@revision", SqlDbType.BigInt, change.ResponseRevision); Put(update, "@current", SqlDbType.BigInt, (object?)change.CurrentResponseRevision ?? DBNull.Value);
            Put(update, "@state", SqlDbType.VarChar, change.State, 16); Put(update, "@before", SqlDbType.Binary, before, 8);
            Put(update, "@requirement", SqlDbType.BigInt, change.RequirementRevision); Put(update, "@oldRequirement", SqlDbType.BigInt, root.Requirement);
            Put(update, "@newEvidence", SqlDbType.UniqueIdentifier, (object?)newEvidence ?? DBNull.Value);
            Put(update, "@priorEvidence", SqlDbType.UniqueIdentifier, (object?)root.CurrentEvidence ?? DBNull.Value);
            after = (byte[])(await update.ExecuteScalarAsync(ct))!;
        }
        using (var audit = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@id,@issuer,@subject,@user,@operation,@name,@before,@after,@reason,@request,@now)
            """, c, t))
        {
            Identity(audit, actor); Put(audit, "@id", SqlDbType.UniqueIdentifier, auditId); Put(audit, "@operation", SqlDbType.VarChar, operation, 64);
            Put(audit, "@name", SqlDbType.VarChar, resource.Name, 256); Put(audit, "@before", SqlDbType.Binary, before, 8); Put(audit, "@after", SqlDbType.Binary, after, 8);
            Put(audit, "@reason", SqlDbType.NVarChar, JsonSerializer.Serialize(new { beforeResponseRevision = check.CurrentResponseRevision,
                afterResponseRevision = change.CurrentResponseRevision, beforeRequirementRevision = root.Requirement,
                afterRequirementRevision = change.RequirementRevision, beforeSignatureEvidenceId = root.CurrentEvidence,
                afterSignatureEvidenceId = newEvidence }, Json), -1);
            Put(audit, "@request", SqlDbType.UniqueIdentifier, trace); Put(audit, "@now", SqlDbType.DateTime2, now.UtcDateTime); await audit.ExecuteNonQueryAsync(ct);
        }
        var view = new ReportCheckView(resource.Name, config!.Name, change.DataRevision, change.ResponseRevision,
            command.Operation == PreUploadCheckOperation.Respond ? CheckProgressState.Completed : CheckProgressState.Pending,
            change.CurrentResponseRevision is { } pointer ? resource.Name + "/responses/" + pointer.ToString(CultureInfo.InvariantCulture) : null,
            SqlReportCheckReadRepository.ETag(after));
        var receipt = new PersistedCheckMutation(1, command.Operation, view, change.RequirementRevision, actor, now);
        if (request.RequestId is not null)
        {
            using var save = new SqlCommand("""
                INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                VALUES(@key,@issuer,@subject,@operation,@name,@request,@payload,@response,@now,@expires)
                """, c, t);
            Put(save, "@key", SqlDbType.Binary, key, 32); Put(save, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(save, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
            Put(save, "@operation", SqlDbType.VarChar, operation, 64); Put(save, "@name", SqlDbType.VarChar, resource.Name, 256); Put(save, "@request", SqlDbType.UniqueIdentifier, trace);
            Put(save, "@payload", SqlDbType.Binary, payload, 32); Put(save, "@response", SqlDbType.NVarChar, JsonSerializer.Serialize(receipt, Json), -1);
            Put(save, "@now", SqlDbType.DateTime2, now.UtcDateTime); Put(save, "@expires", SqlDbType.DateTime2, now.Add(retention).UtcDateTime); await save.ExecuteNonQueryAsync(ct);
        }
        // Delayed audit/receipt writes must not commit new school work after the locked period's deadline.
        var commitTime = await Now(c, t, ct);
        if (commitTime < stage!.OpenTime) return new(PreUploadCheckWriteStatus.PeriodNotOpen);
        if (commitTime >= stage.CloseTime) return new(PreUploadCheckWriteStatus.PeriodClosed);
        return new(PreUploadCheckWriteStatus.Committed, receipt);
    }

    private sealed record SchoolRoot(long Requirement, long? Applicability, bool? HasSubmitted, Guid? CurrentEvidence);
    internal static async Task<bool> TrustedCurrentEvidence(SqlConnection c, SqlTransaction t,
        VerificationResourceName resource, long requirement, Guid evidenceId, CancellationToken ct)
    {
        SignatureEvidenceObservation? observation;
        using (var read = Command(c, t, resource, """
            SELECT ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision
            FROM verification.SchoolSignatureEvidence
            WHERE PeriodId=@period AND SchoolId=@school AND EvidenceId=@evidence
            """))
        {
            Put(read, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
            await using var rows = await read.ExecuteReaderAsync(ct);
            observation = await rows.ReadAsync(ct) ? new(
                $"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}", evidenceId,
                rows.GetInt64(0), rows.IsDBNull(1) ? null : rows.GetInt64(1),
                rows.IsDBNull(2) ? null : rows.GetString(2),
                SqlReportCheckReadRepository.Utc(rows.GetDateTime(3)), rows.GetString(4)) : null;
        }
        if (observation is null || observation.ObservedRequirementRevision != requirement
            || !VerificationTarget.TryParse(observation.SchoolName, out var school)) return false;
        if (observation.SubmittedRequirementRevision == requirement
            && observation.SubmissionReference == observation.SchoolName + "/signatureSubmissions/" + evidenceId.ToString("N"))
        {
            using var submission = Command(c, t, resource, """
                SELECT CASE WHEN EXISTS(SELECT 1 FROM verification.SignatureSubmission
                    WHERE PeriodId=@period AND SchoolId=@school AND SubmissionId=@evidence
                      AND RequirementRevision=@requirement
                      AND @source=CONCAT(N'native-signature-v1:',CONVERT(nvarchar(64),ManifestHash,2))) THEN 1 ELSE 0 END
                """);
            Put(submission, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
            Put(submission, "@requirement", SqlDbType.BigInt, requirement);
            Put(submission, "@source", SqlDbType.NVarChar, observation.SourceRevision, -1);
            return Convert.ToInt32(await submission.ExecuteScalarAsync(ct)) == 1;
        }
        if (observation.SubmittedRequirementRevision is not null || observation.SubmissionReference is not null)
            return false;
        if (observation.SourceRevision.StartsWith("native-post-upload-check-v1:", StringComparison.Ordinal))
            return await SqlNativeSignatureEvidenceVerifier.VerifyPostUploadCheckWithinTransactionAsync(
                c, t, observation, school!, ct);
        if (observation.SourceRevision.StartsWith("native-unlock-check-v1:", StringComparison.Ordinal))
            return await SqlNativeSignatureEvidenceVerifier.VerifyUnlockedCheckWithinTransactionAsync(
                c, t, observation, school!, ct);
        if (observation.SourceRevision.StartsWith("native-unlock-v1:", StringComparison.Ordinal))
            return await SqlNativeSignatureEvidenceVerifier.VerifyUnlockWithinTransactionAsync(
                c, t, observation, school!, ct);
        if (observation.SourceRevision.StartsWith("native-source-check-v1:", StringComparison.Ordinal))
            return await SqlSourceChangeRecheckAuthorization.VerifyPendingAsync(
                c, t, observation, school!, null, ct) is not null;
        if (observation.SourceRevision.StartsWith("native-source-change-v1:", StringComparison.Ordinal))
            return await SqlNativeSignatureEvidenceVerifier.VerifySourceChangeWithinTransactionAsync(
                c, t, observation, school!, ct);
        if (observation.SourceRevision.StartsWith("native-applicability-change-v1:", StringComparison.Ordinal))
            return await SqlSchoolApplicabilityChangeRepository.VerifyPendingWithinTransactionAsync(
                c, t, observation, school!, ct);
        if (observation.SourceRevision.StartsWith("native-signature-delete-v1:", StringComparison.Ordinal)
            && Guid.TryParseExact(observation.SourceRevision["native-signature-delete-v1:".Length..], "N", out var deletion))
        {
            using var deleted = Command(c, t, resource, """
                SELECT CASE WHEN EXISTS(SELECT 1 FROM verification.SignatureAttachmentDeletion
                    WHERE PeriodId=@period AND SchoolId=@school AND DeletionId=@deletion
                      AND PendingEvidenceId=@evidence AND RequirementRevision=@requirement) THEN 1 ELSE 0 END
                """);
            Put(deleted, "@deletion", SqlDbType.UniqueIdentifier, deletion);
            Put(deleted, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
            Put(deleted, "@requirement", SqlDbType.BigInt, requirement);
            return Convert.ToInt32(await deleted.ExecuteScalarAsync(ct)) == 1;
        }
        return false;
    }

    private static async Task<SchoolRoot?> Root(SqlConnection c, SqlTransaction t, VerificationResourceName resource, CancellationToken ct)
    {
        using var cmd = Command(c, t, resource, "SELECT RequirementRevision,CurrentApplicabilityRevision,HasSubmittedSignature,CurrentSignatureEvidenceId FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school");
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetInt64(0), r.IsDBNull(1) ? null : r.GetInt64(1),
            r.IsDBNull(2) ? null : r.GetBoolean(2), r.IsDBNull(3) ? null : r.GetGuid(3)) : null;
    }
    // A school-level caller passes no check to settle the currently active grant at re-upload.
    internal static async Task<Guid?> ActiveGrant(SqlConnection c, SqlTransaction t, VerificationResourceName resource,
        long requirement, Guid currentEvidence, CancellationToken ct)
    {
        using var query = Command(c, t, resource, """
            SELECT g.GrantId,g.CreatedRequirementRevision,g.CreatedAtUtc,e.ObservedRequirementRevision,
                   e.SubmittedRequirementRevision,e.SubmissionReference,e.VerifiedAtUtc,e.SourceRevision
            FROM verification.UnlockGrant g
            JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=g.PeriodId AND e.SchoolId=g.SchoolId
                AND e.EvidenceId=@evidence
            WHERE g.PeriodId=@period AND g.SchoolId=@school AND g.ConsumedSubmissionId IS NULL
              AND g.Stage='first' AND (g.Scope='SCHOOL_PERIOD' OR (g.Scope='REPORT_CHECK' AND (@check IS NULL OR g.CheckId=@check)))
            """);
        Put(query, "@evidence", SqlDbType.UniqueIdentifier, currentEvidence);
        Guid? matched = null;
        SignatureEvidenceObservation? laterObservation = null;
        var schoolName = $"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}";
        await using (var rows = await query.ExecuteReaderAsync(ct))
        {
            while (await rows.ReadAsync(ct))
            {
                var grant = rows.GetGuid(0); var created = rows.GetInt64(1); var start = SqlReportCheckReadRepository.Utc(rows.GetDateTime(2));
                var observed = rows.GetInt64(3); var verified = SqlReportCheckReadRepository.Utc(rows.GetDateTime(6));
                var source = rows.GetString(7);
                if (created <= 0 || created >= requirement || created == long.MaxValue) continue;
                var first = source == "native-unlock-v1:" + grant.ToString("N")
                    && observed == created + 1 && verified == start;
                var checkPrefix = "native-unlock-check-v1:" + grant.ToString("N") + ":";
                var later = source.StartsWith(checkPrefix, StringComparison.Ordinal) && observed > created + 1
                    && verified >= start && Guid.TryParseExact(source[checkPrefix.Length..], "N", out var audit)
                    && audit != Guid.Empty;
                if (observed != requirement || !rows.IsDBNull(4)
                    || !rows.IsDBNull(5) || !(first || later)) continue;
                if (matched is not null) return null; // Ambiguous active authorization fails closed.
                matched = grant;
                if (later)
                    laterObservation = new(schoolName, currentEvidence, observed, null, null, verified, source);
            }
        }
        if (laterObservation is not null)
        {
            if (!VerificationTarget.TryParse(schoolName, out var school)
                || !await SqlNativeSignatureEvidenceVerifier.VerifyUnlockedCheckWithinTransactionAsync(
                    c, t, laterObservation, school!, ct)) return null;
        }
        return matched;
    }
    private sealed record StoredReceipt(byte[] Payload, string Content, DateTimeOffset ExpiresAt);
    private static async Task<PreUploadCheckWriteResult?> ReadReceipt(SqlConnection c, SqlTransaction t, VerificationActor actor,
        PreUploadCheckWrite request, string operation, byte[] key, byte[] payload, CancellationToken ct)
    {
        StoredReceipt? stored = null;
        using (var lookup = new SqlCommand("SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key", c, t))
        {
            Put(lookup, "@key", SqlDbType.Binary, key, 32); await using var r = await lookup.ExecuteReaderAsync(ct);
            if (await r.ReadAsync(ct))
            {
                if (r.GetString(0) != actor.Issuer || r.GetGuid(1) != actor.Subject || r.GetString(2) != operation
                    || r.GetString(3) != request.Command.Name || r.GetGuid(4) != request.RequestId)
                    throw new InvalidOperationException("Command receipt scope integrity failure.");
                stored = new((byte[])r[5], r.GetString(6), SqlReportCheckReadRepository.Utc(r.GetDateTime(7)));
            }
        }
        if (stored is null) return null;
        // Obtain time after the receipt row/range lock, not before a potentially long wait.
        if (stored.ExpiresAt > await Now(c, t, ct))
        {
            if (!CryptographicOperations.FixedTimeEquals(stored.Payload, payload)) return new(PreUploadCheckWriteStatus.RequestIdReused);
            PersistedCheckMutation? receipt;
            try { receipt = JsonSerializer.Deserialize<PersistedCheckMutation>(stored.Content, Json); }
            catch (JsonException e) { throw new InvalidOperationException("Command receipt format is invalid.", e); }
            ValidateReceipt(receipt, actor, request.Command);
            return new(PreUploadCheckWriteStatus.Replayed, receipt);
        }
        using var remove = new SqlCommand("DELETE verification.IdempotencyRecord WHERE KeyHash=@key", c, t); Put(remove, "@key", SqlDbType.Binary, key, 32);
        await remove.ExecuteNonQueryAsync(ct); // Rolled back too if the new request fails any precondition.
        return null;
    }
    private static void ValidateReceipt(PersistedCheckMutation? receipt, VerificationActor actor, PreUploadCheckCommand command)
    {
        var view = receipt?.Resource; var original = receipt?.Actor;
        if (receipt is null || receipt.FormatVersion != 1 || receipt.Operation != command.Operation
            || receipt.RequirementRevision <= 1 || receipt.UpdateTime == default || original is null
            || original.Issuer != actor.Issuer || original.Subject != actor.Subject || string.IsNullOrWhiteSpace(original.LegacyUserKey)
            || view is null || view.Name != command.Name || view.ResponseRevision <= 0 || string.IsNullOrWhiteSpace(view.DataRevision)
            || !VerificationResourceName.TryParse(command.Name, out var target)
            || !ReportConfigName.TryParse(view.ReportConfig, out var config) || config!.Period != target!.Period
            || (command.Operation == PreUploadCheckOperation.Respond
                ? view.State != CheckProgressState.Completed || view.DataRevision != command.DataRevision
                    || view.CurrentResponse != command.Name + "/responses/" + view.ResponseRevision.ToString(CultureInfo.InvariantCulture)
                : view.State != CheckProgressState.Pending || view.CurrentResponse is not null))
            throw new InvalidOperationException("Command receipt content integrity failure.");
        try { ParseETag(view.ETag); } catch (ArgumentException e) { throw new InvalidOperationException("Command receipt version is invalid.", e); }
    }
    private static VerificationResourceName Validate(VerificationActor actor, PreUploadCheckWrite request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        var command = request.Command;
        if (command is null || !Enum.IsDefined(command.Operation) || !VerificationResourceName.TryParse(command.Name, out var resource) || resource!.Check is null
            || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)
            || (command.Operation == PreUploadCheckOperation.Respond ? string.IsNullOrWhiteSpace(command.DataRevision) || command.Comment is null
                : command.DataRevision is not null || command.Comment is not null)) throw new ArgumentException("Invalid check command identity or input.");
        ParseETag(command.ETag); return resource;
    }
    private static byte[] ParseETag(string value)
    {
        if (value is null || value.Length != 14 || value[0] != '"' || value[^1] != '"') throw new ArgumentException("A canonical check version is required.");
        Span<byte> bytes = stackalloc byte[8];
        if (!Convert.TryFromBase64String(value[1..^1], bytes, out var count) || count != 8 || Convert.ToBase64String(bytes) != value[1..^1])
            throw new ArgumentException("A canonical check version is required.");
        return bytes.ToArray();
    }
    private static PreUploadCheckWriteStatus Map(PreUploadCheckOutcome outcome) => outcome switch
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
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return SqlReportCheckReadRepository.Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
    private static byte[] Digest(string[] values) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values, Json));
    private static void Identity(SqlCommand cmd, VerificationActor actor)
    { Put(cmd, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(cmd, "@subject", SqlDbType.UniqueIdentifier, actor.Subject); Put(cmd, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, VerificationResourceName resource, string sql)
    { var cmd = new SqlCommand(sql, c, t); Put(cmd, "@period", SqlDbType.VarChar, resource.Period, 63); Put(cmd, "@school", SqlDbType.VarChar, resource.School!, 63); Put(cmd, "@check", SqlDbType.VarChar, (object?)resource.Check ?? DBNull.Value, 63); return cmd; }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
}
