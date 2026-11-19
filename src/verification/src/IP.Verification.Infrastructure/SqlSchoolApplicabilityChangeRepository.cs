using IP.Verification.Domain;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Isolated SQL writer. The production source and HTTP composition remain separate gates.
public sealed class SqlSchoolApplicabilityChangeRepository(IsolatedSqlDatabase database,
    ResourceAuthorizer authorizer, TimeSpan retention) : ISchoolApplicabilityChangeRepository
{
    private const string Operation = "ChangeSchoolApplicability";

    public async Task<SchoolApplicabilityChangeResult?> FindReplayAsync(VerificationActor actor,
        ChangeSchoolApplicability request, CancellationToken cancellationToken)
    {
        if (request.RequestId is null) return null;
        Validate(actor, request);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            return await Replay(c, null, actor, request, await Now(c, null, cancellationToken), cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<SchoolApplicabilityChangeResult> ChangeAsync(VerificationActor actor,
        SchoolApplicabilityChangeWrite write, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(write);
        var school = Validate(actor, write.Request);
        var source = SchoolApplicabilitySourceValidation.CopyValidated(write.Source, school.Name,
            write.Request.DesiredReportConfigs);
        if (source is null || write.MaximumSourceAge <= TimeSpan.Zero || retention <= TimeSpan.Zero)
            throw new ArgumentException("A complete trusted source and positive age/retention are required.");
        var request = write.Request;
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            // The progress capture owns the established stage -> configs -> school lock order.
            var snapshot = await SqlSchoolProgressReadRepository.ReadWithinTransactionAsync(c, t, school, cancellationToken);
            if (snapshot is null) return new(SchoolApplicabilityChangeStatus.NotFound);
            var now = await Now(c, t, cancellationToken);
            var replay = await Replay(c, t, actor, request, now, cancellationToken);
            if (replay is not null) return replay;
            if (snapshot.ETag != request.SchoolVerificationEtag)
                return new(SchoolApplicabilityChangeStatus.VersionConflict);
            var stage = snapshot.FirstStage;
            if (stage is null || stage.Name != $"verificationPeriods/{school.Period}/stages/first"
                || stage.OpenTime >= stage.CloseTime || snapshot.Facts.Reports is null)
                return new(SchoolApplicabilityChangeStatus.DataUnavailable);
            if (source.ObservedAt > now || now - source.ObservedAt > write.MaximumSourceAge)
                return new(SchoolApplicabilityChangeStatus.SourceExpired);
            var root = await Root(c, t, school, cancellationToken);
            if (root is null || root.Applicability is null || root.Applicability <= 0
                || root.Requirement is <= 0 or long.MaxValue || root.Applicability == long.MaxValue
                || root.HasSubmitted is null || root.HasSubmitted == true && root.Evidence is null)
                return new(SchoolApplicabilityChangeStatus.DataUnavailable);
            if (root.HasSubmitted == true && !await SqlPreUploadCheckRepository.TrustedCurrentEvidence(
                c, t, school, root.Requirement, root.Evidence!.Value, cancellationToken))
                return new(SchoolApplicabilityChangeStatus.DataUnavailable);
            var configs = await SqlReportCheckReadRepository.Configs(c, t, school.Period, cancellationToken);
            var desired = new Dictionary<string, SchoolApplicabilityReportSource>(StringComparer.Ordinal);
            foreach (var item in source.Reports)
            {
                if (!configs.TryGetValue(item.ReportId, out var config) || config.Name != item.ReportConfigName
                    || config.ETag != item.ReportConfigETag || config.State != "OPEN")
                    return new(SchoolApplicabilityChangeStatus.ConfigurationChanged);
                desired.Add(item.ReportId, item);
            }
            var current = await Members(c, t, school, root.Applicability.Value, cancellationToken);
            var history = await Members(c, t, school, null, cancellationToken);
            if (current.Count != snapshot.Facts.ExpectedReportCount || current.Values.Any(x => x is null)
                || history.Values.Any(x => x is null)) return new(SchoolApplicabilityChangeStatus.DataUnavailable);
            VerificationWork work;
            ApplicabilityResult decision;
            try
            {
                var checks = new List<CheckState>();
                foreach (var member in history)
                {
                    var item = member.Value!;
                    checks.Add(new(item.CheckId, item.Version, item.DataRevision, item.ResponseRevision,
                        item.CurrentResponseRevision, item.Completed, false, member.Key, current.ContainsKey(member.Key)));
                }
                work = new(school.Period, stage.OpenTime, stage.CloseTime,
                    [new(school.Name, root.Requirement, root.HasSubmitted.Value, checks,
                        current.Count, null, root.Applicability, true)]);
                var requested = new List<DesiredReport>();
                foreach (var item in desired) requested.Add(new(item.Key, item.Value.DataRevision));
                decision = work.ChangeApplicability(school.Name, requested, now);
            }
            catch (ArgumentException) { return new(SchoolApplicabilityChangeStatus.DataUnavailable); }
            if (decision.Decision == ApplicabilityDecision.NotOpen) return new(SchoolApplicabilityChangeStatus.PeriodNotOpen);
            if (decision.Decision == ApplicabilityDecision.Closed) return new(SchoolApplicabilityChangeStatus.PeriodClosed);
            if (decision.Decision == ApplicabilityDecision.DataRevisionConflict) return new(SchoolApplicabilityChangeStatus.ConfigurationChanged);
            if (decision.Decision == ApplicabilityDecision.Unchanged)
                return new(SchoolApplicabilityChangeStatus.Unchanged,
                    new(school.Name, root.Applicability.Value, root.Requirement, current.Count, snapshot.ETag, now));
            if (decision.Decision != ApplicabilityDecision.Changed) return new(SchoolApplicabilityChangeStatus.DataUnavailable);
            var delta = decision.Delta!;
            var changedSchool = work.ObserveSchool(school.Name);
            var access = await Access(actor, school, cancellationToken);
            if (access is not null) return new(access.Value);
            var nextApplicability = changedSchool.ApplicabilityRevision!.Value;
            var nextRequirement = changedSchool.RequirementRevision;
            foreach (var report in delta.NewPendingReportIds)
                await InsertCheck(c, t, school, desired[report], cancellationToken);
            foreach (var report in delta.ReintroducedPendingReportIds)
                await ResetCheck(c, t, school, history[report]!.CheckId, desired[report].DataRevision, cancellationToken);
            var members = desired.Keys.ToDictionary(report => report,
                report => history.TryGetValue(report, out var old) ? old!.CheckId : report, StringComparer.Ordinal);
            await Manifest(c, t, school, nextApplicability, members.Values.ToArray(), source, now, cancellationToken);
            var changeId = Guid.NewGuid();
            var pendingEvidence = decision.InvalidateSignature ? Guid.NewGuid() : (Guid?)null;
            if (pendingEvidence is { } evidence)
                await PendingEvidence(c, t, school, evidence, nextRequirement, changeId, now, cancellationToken);
            byte[] after;
            using (var update = Command(c, t, school, """
                UPDATE verification.SchoolVerification
                SET CurrentApplicabilityRevision=@applicability,RequirementRevision=@requirement,
                    CurrentSignatureEvidenceId=COALESCE(@evidence,CurrentSignatureEvidenceId)
                OUTPUT INSERTED.Version
                WHERE PeriodId=@period AND SchoolId=@school AND Version=@before
                    AND CurrentApplicabilityRevision=@priorApplicability AND RequirementRevision=@priorRequirement
                """))
            {
                Put(update, "@applicability", SqlDbType.BigInt, nextApplicability);
                Put(update, "@requirement", SqlDbType.BigInt, nextRequirement);
                Put(update, "@evidence", SqlDbType.UniqueIdentifier, (object?)pendingEvidence ?? DBNull.Value);
                Put(update, "@before", SqlDbType.Binary, root.Version, 8);
                Put(update, "@priorApplicability", SqlDbType.BigInt, root.Applicability.Value);
                Put(update, "@priorRequirement", SqlDbType.BigInt, root.Requirement);
                after = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                    ?? throw new InvalidOperationException("School changed during applicability transaction.");
            }
            await AuditAndProvenance(c, t, actor, request, source, delta, school, root, nextApplicability,
                nextRequirement, changeId, pendingEvidence, after, now, cancellationToken);
            var changed = await SqlSchoolProgressReadRepository.ReadWithinTransactionAsync(c, t, school, cancellationToken);
            if (changed is null || changed.Facts.Reports is null || changed.Facts.ExpectedReportCount != desired.Count)
                throw new InvalidOperationException("Applicability result is inconsistent.");
            var response = new SchoolApplicabilityChangeSnapshot(school.Name, nextApplicability,
                nextRequirement, desired.Count, changed.ETag, now);
            if (request.RequestId is not null)
                await SaveReceipt(c, t, actor, request, response, now, cancellationToken);
            access = await Access(actor, school, cancellationToken);
            if (access is not null) return new(access.Value);
            var commitTime = await Now(c, t, cancellationToken);
            if (commitTime >= stage.CloseTime) return new(SchoolApplicabilityChangeStatus.PeriodClosed);
            if (commitTime - source.ObservedAt > write.MaximumSourceAge)
                return new(SchoolApplicabilityChangeStatus.SourceExpired);
            await t.CommitAsync(cancellationToken);
            return new(SchoolApplicabilityChangeStatus.Committed, response);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    private sealed record SchoolRoot(long Requirement, long? Applicability, Guid? Evidence, bool? HasSubmitted, byte[] Version);

    internal static async Task<bool> VerifyPendingWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, CancellationToken ct)
    {
        const string prefix = "native-applicability-change-v1:";
        if (!observation.SourceRevision.StartsWith(prefix, StringComparison.Ordinal)
            || !Guid.TryParseExact(observation.SourceRevision[prefix.Length..], "N", out var change)
            || change == Guid.Empty || observation.SubmittedRequirementRevision is not null
            || observation.SubmissionReference is not null) return false;
        using var cmd = new SqlCommand("""
            SELECT x.AfterRequirementRevision,x.BeforeRequirementRevision,x.PendingEvidenceId,
                x.HasSubmittedAtChange,x.AppliedAtUtc,x.BeforeSchoolVersion,x.AfterSchoolVersion,
                b.ExpectedReportCount,n.ExpectedReportCount,
                (SELECT COUNT(*) FROM verification.SchoolApplicabilityMember m
                    WHERE m.PeriodId=x.PeriodId AND m.SchoolId=x.SchoolId
                        AND m.ApplicabilityRevision=x.BeforeApplicabilityRevision),
                (SELECT COUNT(*) FROM verification.SchoolApplicabilityMember m
                    WHERE m.PeriodId=x.PeriodId AND m.SchoolId=x.SchoolId
                        AND m.ApplicabilityRevision=x.AfterApplicabilityRevision),
                a.Operation,a.ResourceName,a.BeforeVersion,a.AfterVersion,a.OccurredAtUtc,
                a.ActorIssuer,a.ActorSubject,a.LegacyUserKey,
                e.ObservedRequirementRevision,e.SubmittedRequirementRevision,e.SubmissionReference,
                e.VerifiedAtUtc,e.SourceRevision,
                x.ActorIssuer,x.ActorSubject,x.LegacyUserKey,x.RequestId,a.RequestId,
                x.Reason,a.Reason
            FROM verification.SchoolApplicabilityChange x
            JOIN verification.AuditEvent a ON a.AuditId=x.ChangeId
            JOIN verification.SchoolApplicabilityRevision b ON b.PeriodId=x.PeriodId AND b.SchoolId=x.SchoolId
                AND b.ApplicabilityRevision=x.BeforeApplicabilityRevision
            JOIN verification.SchoolApplicabilityRevision n ON n.PeriodId=x.PeriodId AND n.SchoolId=x.SchoolId
                AND n.ApplicabilityRevision=x.AfterApplicabilityRevision
            JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=x.PeriodId AND e.SchoolId=x.SchoolId
                AND e.EvidenceId=x.PendingEvidenceId
            WHERE x.ChangeId=@change AND x.PeriodId=@period AND x.SchoolId=@school
                AND x.PendingEvidenceId=@evidence
            """, c, t);
        Put(cmd, "@change", SqlDbType.UniqueIdentifier, change);
        Put(cmd, "@period", SqlDbType.VarChar, school.Period, 63);
        Put(cmd, "@school", SqlDbType.VarChar, school.School!, 63);
        Put(cmd, "@evidence", SqlDbType.UniqueIdentifier, observation.EvidenceId);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return false;
        string? auditReason;
        try
        {
            using var audit = JsonDocument.Parse(r.GetString(30));
            auditReason = audit.RootElement.TryGetProperty("Reason", out var reason)
                && reason.ValueKind == JsonValueKind.String ? reason.GetString() : null;
        }
        catch (JsonException) { return false; }
        var before = (byte[])r[5]; var after = (byte[])r[6];
        return r.GetInt64(0) == observation.ObservedRequirementRevision
            && r.GetInt64(1) + 1 == r.GetInt64(0) && r.GetGuid(2) == observation.EvidenceId
            && r.GetBoolean(3) && SqlReportCheckReadRepository.Utc(r.GetDateTime(4)) == observation.VerifiedAt
            && r.GetInt32(7) == r.GetInt32(9) && r.GetInt32(8) == r.GetInt32(10)
            && r.GetString(11) == Operation && r.GetString(12) == school.Name
            && CryptographicOperations.FixedTimeEquals(before, (byte[])r[13])
            && CryptographicOperations.FixedTimeEquals(after, (byte[])r[14])
            && SqlReportCheckReadRepository.Utc(r.GetDateTime(15)) == observation.VerifiedAt
            && !string.IsNullOrWhiteSpace(r.GetString(16)) && r.GetGuid(17) != Guid.Empty
            && !string.IsNullOrWhiteSpace(r.GetString(18))
            && r.GetInt64(19) == observation.ObservedRequirementRevision
            && r.IsDBNull(20) && r.IsDBNull(21)
            && SqlReportCheckReadRepository.Utc(r.GetDateTime(22)) == observation.VerifiedAt
            && r.GetString(23) == observation.SourceRevision
            && r.GetString(24) == r.GetString(16) && r.GetGuid(25) == r.GetGuid(17)
            && r.GetString(26) == r.GetString(18)
            && r.GetGuid(28) == (r.IsDBNull(27) ? change : r.GetGuid(27))
            && r.GetString(29) == auditReason;
    }
    private static async Task<SchoolRoot?> Root(SqlConnection c, SqlTransaction t, VerificationResourceName school, CancellationToken ct)
    {
        using var cmd = Command(c, t, school, "SELECT RequirementRevision,CurrentApplicabilityRevision,CurrentSignatureEvidenceId,HasSubmittedSignature,Version FROM verification.SchoolVerification WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school");
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetInt64(0), r.IsDBNull(1) ? null : r.GetInt64(1),
            r.IsDBNull(2) ? null : r.GetGuid(2), r.IsDBNull(3) ? null : r.GetBoolean(3), (byte[])r[4]) : null;
    }

    // Null revision reads the distinct historical universe; current revision reads the active set.
    private sealed record Member(string CheckId, string DataRevision, string Version, long ResponseRevision, long? CurrentResponseRevision, bool Completed);
    private static async Task<Dictionary<string, Member?>> Members(SqlConnection c, SqlTransaction t,
        VerificationResourceName school, long? revision, CancellationToken ct)
    {
        using var cmd = Command(c, t, school, """
            SELECT DISTINCT x.ReportId,x.CheckId,x.DataRevision,x.Version,x.ResponseRevision,x.CurrentResponseRevision,x.State, r.DataRevision AS ResponseDataRevision FROM verification.SchoolApplicabilityMember m
            LEFT JOIN verification.ReportCheck x ON x.PeriodId=m.PeriodId AND x.SchoolId=m.SchoolId AND x.CheckId=m.CheckId
            LEFT JOIN verification.CheckResponseHistory r ON r.PeriodId=x.PeriodId AND r.SchoolId=x.SchoolId AND r.CheckId=x.CheckId AND r.ResponseRevision=x.CurrentResponseRevision
            WHERE m.PeriodId=@period AND m.SchoolId=@school AND (@revision IS NULL OR m.ApplicabilityRevision=@revision)
            """);
        Put(cmd, "@revision", SqlDbType.BigInt, (object?)revision ?? DBNull.Value);
        var rows = new Dictionary<string, Member?>(StringComparer.Ordinal);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            if (r.IsDBNull(0)) return new(StringComparer.Ordinal) { [""] = null };
            if (!rows.TryAdd(r.GetString(0), r.IsDBNull(1) || r.IsDBNull(2)
                ? null : new(r.GetString(1), r.GetString(2), Convert.ToHexString((byte[])r[3]), r.GetInt64(4),
                    r.IsDBNull(5) ? null : r.GetInt64(5), r.GetString(6) == "COMPLETED" && !r.IsDBNull(7) && r.GetString(7) == r.GetString(2))))
                return new(StringComparer.Ordinal) { [""] = null };
        }
        return rows;
    }

    private static async Task InsertCheck(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        SchoolApplicabilityReportSource item, CancellationToken ct)
    {
        using var cmd = Command(c, t, school, """
            INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision,ResponseRevision,State)
            VALUES(@period,@school,@report,@report,@data,0,'PENDING')
            """);
        Put(cmd, "@report", SqlDbType.VarChar, item.ReportId, 63);
        Put(cmd, "@data", SqlDbType.NVarChar, item.DataRevision, -1);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task ResetCheck(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        string check, string data, CancellationToken ct)
    {
        using var cmd = Command(c, t, school, """
            UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL,DataRevision=@data
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check;
            SELECT @@ROWCOUNT;
            """);
        Put(cmd, "@check", SqlDbType.VarChar, check, 63);
        Put(cmd, "@data", SqlDbType.NVarChar, data, -1);
        if (Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) != 1)
            throw new InvalidOperationException("Historical check is missing during reintroduction.");
    }

    private static async Task Manifest(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        long revision, string[] checks, SchoolApplicabilitySourceSnapshot source, DateTimeOffset now, CancellationToken ct)
    {
        using (var cmd = Command(c, t, school, """
            INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision)
            VALUES(@period,@school,@revision,@count,@now,@source)
            """))
        {
            Put(cmd, "@revision", SqlDbType.BigInt, revision); Put(cmd, "@count", SqlDbType.Int, checks.Length);
            Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            Put(cmd, "@source", SqlDbType.NVarChar, source.SourceRevision, -1);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        foreach (var check in checks.Order(StringComparer.Ordinal))
        {
            using var cmd = Command(c, t, school, """
                INSERT verification.SchoolApplicabilityMember(PeriodId,SchoolId,ApplicabilityRevision,CheckId)
                VALUES(@period,@school,@revision,@report)
                """);
            Put(cmd, "@revision", SqlDbType.BigInt, revision);
            Put(cmd, "@report", SqlDbType.VarChar, check, 63);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }

    private static async Task PendingEvidence(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        Guid evidence, long requirement, Guid change, DateTimeOffset now, CancellationToken ct)
    {
        using var cmd = Command(c, t, school, """
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
            VALUES(@period,@school,@evidence,@revision,NULL,NULL,@now,@source)
            """);
        Put(cmd, "@evidence", SqlDbType.UniqueIdentifier, evidence);
        Put(cmd, "@revision", SqlDbType.BigInt, requirement);
        Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime);
        Put(cmd, "@source", SqlDbType.NVarChar, "native-applicability-change-v1:" + change.ToString("N"), -1);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task AuditAndProvenance(SqlConnection c, SqlTransaction t, VerificationActor actor,
        ChangeSchoolApplicability request, SchoolApplicabilitySourceSnapshot source, SchoolApplicabilityDelta delta,
        VerificationResourceName school, SchoolRoot root, long nextApplicability, long nextRequirement,
        Guid change, Guid? pending, byte[] after, DateTimeOffset now, CancellationToken ct)
    {
        var reason = JsonSerializer.Serialize(new { request.Reason, beforeApplicabilityRevision = root.Applicability,
            afterApplicabilityRevision = nextApplicability, beforeRequirementRevision = root.Requirement,
            afterRequirementRevision = nextRequirement, previousEvidenceId = root.Evidence,
            pendingEvidenceId = pending, delta.RetainedReportIds, delta.NewPendingReportIds,
            delta.ReintroducedPendingReportIds, delta.RemovedReportIds, source.SourceRevision });
        using (var cmd = Command(c, t, school, """
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@change,@issuer,@subject,@user,'ChangeSchoolApplicability',@name,@before,@after,@reason,@request,@now)
            """))
        {
            Put(cmd, "@change", SqlDbType.UniqueIdentifier, change); Identity(cmd, actor);
            Put(cmd, "@name", SqlDbType.VarChar, school.Name, 256);
            Put(cmd, "@before", SqlDbType.Binary, root.Version, 8); Put(cmd, "@after", SqlDbType.Binary, after, 8);
            Put(cmd, "@reason", SqlDbType.NVarChar, reason, -1);
            Put(cmd, "@request", SqlDbType.UniqueIdentifier, request.RequestId ?? change);
            Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        using var provenance = Command(c, t, school, """
            INSERT verification.SchoolApplicabilityChange(ChangeId,PeriodId,SchoolId,BeforeApplicabilityRevision,
                AfterApplicabilityRevision,BeforeRequirementRevision,AfterRequirementRevision,BeforeSchoolVersion,
                AfterSchoolVersion,PreviousEvidenceId,PendingEvidenceId,HasSubmittedAtChange,SourceRevision,
                SourceObservedAtUtc,DesiredSetHash,ActorIssuer,ActorSubject,LegacyUserKey,Reason,RequestId,AppliedAtUtc)
            VALUES(@change,@period,@school,@oldApplicability,@newApplicability,@oldRequirement,@newRequirement,
                @before,@after,@previous,@pending,@submitted,@source,@observed,@hash,@issuer,@subject,@user,
                @reason,@request,@now)
            """);
        Put(provenance, "@change", SqlDbType.UniqueIdentifier, change); Identity(provenance, actor);
        Put(provenance, "@oldApplicability", SqlDbType.BigInt, root.Applicability!.Value);
        Put(provenance, "@newApplicability", SqlDbType.BigInt, nextApplicability);
        Put(provenance, "@oldRequirement", SqlDbType.BigInt, root.Requirement);
        Put(provenance, "@newRequirement", SqlDbType.BigInt, nextRequirement);
        Put(provenance, "@before", SqlDbType.Binary, root.Version, 8);
        Put(provenance, "@after", SqlDbType.Binary, after, 8);
        Put(provenance, "@previous", SqlDbType.UniqueIdentifier, (object?)root.Evidence ?? DBNull.Value);
        Put(provenance, "@pending", SqlDbType.UniqueIdentifier, (object?)pending ?? DBNull.Value);
        Put(provenance, "@submitted", SqlDbType.Bit, root.HasSubmitted!.Value);
        Put(provenance, "@source", SqlDbType.NVarChar, source.SourceRevision, -1);
        Put(provenance, "@observed", SqlDbType.DateTime2, source.ObservedAt.UtcDateTime);
        Put(provenance, "@hash", SqlDbType.Binary, SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            request.DesiredReportConfigs.Order(StringComparer.Ordinal).ToArray())), 32);
        Put(provenance, "@reason", SqlDbType.NVarChar, request.Reason, -1);
        Put(provenance, "@request", SqlDbType.UniqueIdentifier, (object?)request.RequestId ?? DBNull.Value);
        Put(provenance, "@now", SqlDbType.DateTime2, now.UtcDateTime);
        await provenance.ExecuteNonQueryAsync(ct);
    }

    private static async Task<SchoolApplicabilityChangeResult?> Replay(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, ChangeSchoolApplicability request, DateTimeOffset now, CancellationToken ct)
    {
        if (request.RequestId is null) return null;
        using var cmd = new SqlCommand("""
            SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc
            FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
            """, c, t);
        Put(cmd, "@key", SqlDbType.Binary, Key(actor, request), 32);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        if (r.GetString(0) != actor.Issuer || r.GetGuid(1) != actor.Subject || r.GetString(2) != Operation
            || r.GetString(3) != request.SchoolName || r.GetGuid(4) != request.RequestId)
            throw new InvalidOperationException("Applicability receipt scope integrity failure.");
        if (SqlReportCheckReadRepository.Utc(r.GetDateTime(7)) <= now) return null;
        if (!CryptographicOperations.FixedTimeEquals((byte[])r[5], Payload(request)))
            return new(SchoolApplicabilityChangeStatus.RequestIdReused);
        return new(SchoolApplicabilityChangeStatus.Replayed,
            JsonSerializer.Deserialize<SchoolApplicabilityChangeSnapshot>(r.GetString(6))
                ?? throw new InvalidOperationException("Applicability receipt is invalid."));
    }

    private async Task SaveReceipt(SqlConnection c, SqlTransaction t, VerificationActor actor,
        ChangeSchoolApplicability request, SchoolApplicabilityChangeSnapshot response, DateTimeOffset now, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            DELETE verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc<=@now;
            INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,
                RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
            VALUES(@key,@issuer,@subject,'ChangeSchoolApplicability',@name,@request,@payload,@response,@now,@expires)
            """, c, t);
        Put(cmd, "@key", SqlDbType.Binary, Key(actor, request), 32); Identity(cmd, actor);
        Put(cmd, "@name", SqlDbType.VarChar, request.SchoolName, 256);
        Put(cmd, "@request", SqlDbType.UniqueIdentifier, request.RequestId!.Value);
        Put(cmd, "@payload", SqlDbType.Binary, Payload(request), 32);
        Put(cmd, "@response", SqlDbType.NVarChar, JsonSerializer.Serialize(response), -1);
        Put(cmd, "@now", SqlDbType.DateTime2, now.UtcDateTime);
        Put(cmd, "@expires", SqlDbType.DateTime2, now.Add(retention).UtcDateTime);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task<SchoolApplicabilityChangeStatus?> Access(VerificationActor actor,
        VerificationResourceName school, CancellationToken ct)
    {
        VerificationTarget.TryParse(school.Name, out var target);
        var decision = await authorizer.AuthorizeAsync(actor,
            VerificationOperation.ChangeSchoolApplicability, target!, ct);
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? SchoolApplicabilityChangeStatus.AccessUnavailable : SchoolApplicabilityChangeStatus.Denied;
    }

    private static VerificationResourceName Validate(VerificationActor actor, ChangeSchoolApplicability request)
    {
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (!VerificationResourceName.TryParse(request.SchoolName, out var school) || school!.School is null
            || school.Check is not null || actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer)
            || string.IsNullOrWhiteSpace(actor.LegacyUserKey) || string.IsNullOrWhiteSpace(request.Reason)
            || !ReportConfigCreationWrite.ValidRequestId(request.RequestId)
            || request.DesiredReportConfigs is null || request.DesiredReportConfigs.Any(x => !ReportConfigName.TryParse(x, out var config)
                || config!.Period != school.Period)) throw new ArgumentException("Invalid applicability request or actor.");
        return school;
    }

    private static byte[] Key(VerificationActor actor, ChangeSchoolApplicability request) => Digest([
        actor.Issuer, actor.Subject.ToString("D"), Operation, request.SchoolName, request.RequestId!.Value.ToString("D")]);
    private static byte[] Payload(ChangeSchoolApplicability request) => Digest([
        request.SchoolVerificationEtag, request.Reason, .. request.DesiredReportConfigs.Order(StringComparer.Ordinal)]);
    private static byte[] Digest(string[] parts) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(parts));
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction? t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return SqlReportCheckReadRepository.Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, VerificationResourceName school, string sql)
    { var cmd = new SqlCommand(sql, c, t); Put(cmd, "@period", SqlDbType.VarChar, school.Period, 63);
        Put(cmd, "@school", SqlDbType.VarChar, school.School!, 63); return cmd; }
    private static void Identity(SqlCommand cmd, VerificationActor actor)
    { Put(cmd, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(cmd, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
        Put(cmd, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
    private static bool Unavailable(SqlException error)
        => error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);
}
