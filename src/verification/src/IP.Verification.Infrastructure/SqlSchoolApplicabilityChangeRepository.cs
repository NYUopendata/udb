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
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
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
            var progress = new SqlSchoolProgressSnapshotReader(c, t);
            var snapshot = await progress.ReadForWriteAsync(school, cancellationToken);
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
            using (var update = new SqlCommand("""
                UPDATE verification.SchoolVerification
                SET CurrentApplicabilityRevision=@applicability,RequirementRevision=@requirement,
                    CurrentSignatureEvidenceId=COALESCE(@evidence,CurrentSignatureEvidenceId)
                OUTPUT INSERTED.Version
                WHERE PeriodId=@period AND SchoolId=@school AND Version=@before
                    AND CurrentApplicabilityRevision=@priorApplicability AND RequirementRevision=@priorRequirement
                """, c, t))
            {
                update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                update.Parameters.Add("@applicability", SqlDbType.BigInt).Value = nextApplicability;
                update.Parameters.Add("@requirement", SqlDbType.BigInt).Value = nextRequirement;
                update.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = (object?)pendingEvidence ?? DBNull.Value;
                update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
                update.Parameters.Add("@priorApplicability", SqlDbType.BigInt).Value = root.Applicability.Value;
                update.Parameters.Add("@priorRequirement", SqlDbType.BigInt).Value = root.Requirement;
                after = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                    ?? throw new InvalidOperationException("School changed during applicability transaction.");
            }
            await AuditAndProvenance(c, t, actor, request, source, delta, school, root, nextApplicability,
                nextRequirement, changeId, pendingEvidence, after, now, cancellationToken);
            var changed = await progress.ReadForWriteAsync(school, cancellationToken);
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
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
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
        cmd.Parameters.Add("@change", SqlDbType.UniqueIdentifier).Value = change;
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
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
    private async Task<SchoolRoot?> Root(SqlConnection c, SqlTransaction t, VerificationResourceName school, CancellationToken ct)
    {
        using var cmd = new SqlCommand("SELECT RequirementRevision,CurrentApplicabilityRevision,CurrentSignatureEvidenceId,HasSubmittedSignature,Version FROM verification.SchoolVerification WITH(UPDLOCK,HOLDLOCK) WHERE PeriodId=@period AND SchoolId=@school", c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetInt64(0), r.IsDBNull(1) ? null : r.GetInt64(1),
            r.IsDBNull(2) ? null : r.GetGuid(2), r.IsDBNull(3) ? null : r.GetBoolean(3), (byte[])r[4]) : null;
    }

    // Null revision reads the distinct historical universe; current revision reads the active set.
    private sealed record Member(string CheckId, string DataRevision, string Version, long ResponseRevision, long? CurrentResponseRevision, bool Completed);
    private async Task<Dictionary<string, Member?>> Members(SqlConnection c, SqlTransaction t,
        VerificationResourceName school, long? revision, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            SELECT DISTINCT x.ReportId,x.CheckId,x.DataRevision,x.Version,x.ResponseRevision,x.CurrentResponseRevision,x.State, r.DataRevision AS ResponseDataRevision FROM verification.SchoolApplicabilityMember m
            LEFT JOIN verification.ReportCheck x ON x.PeriodId=m.PeriodId AND x.SchoolId=m.SchoolId AND x.CheckId=m.CheckId
            LEFT JOIN verification.CheckResponseHistory r ON r.PeriodId=x.PeriodId AND r.SchoolId=x.SchoolId AND r.CheckId=x.CheckId AND r.ResponseRevision=x.CurrentResponseRevision
            WHERE m.PeriodId=@period AND m.SchoolId=@school AND (@revision IS NULL OR m.ApplicabilityRevision=@revision)
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = (object?)revision ?? DBNull.Value;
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

    private async Task InsertCheck(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        SchoolApplicabilityReportSource item, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision,ResponseRevision,State)
            VALUES(@period,@school,@report,@report,@data,0,'PENDING')
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = item.ReportId;
        cmd.Parameters.Add("@data", SqlDbType.NVarChar, -1).Value = item.DataRevision;
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task ResetCheck(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        string check, string data, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            UPDATE verification.ReportCheck SET State='PENDING',CurrentResponseRevision=NULL,DataRevision=@data
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check;
            SELECT @@ROWCOUNT;
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = check;
        cmd.Parameters.Add("@data", SqlDbType.NVarChar, -1).Value = data;
        if (Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) != 1)
            throw new InvalidOperationException("Historical check is missing during reintroduction.");
    }

    private async Task Manifest(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        long revision, string[] checks, SchoolApplicabilitySourceSnapshot source, DateTimeOffset now, CancellationToken ct)
    {
        using (var cmd = new SqlCommand("""
            INSERT verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision,ExpectedReportCount,EstablishedAtUtc,SourceRevision)
            VALUES(@period,@school,@revision,@count,@now,@source)
            """, c, t))
        {
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            cmd.Parameters.Add("@count", SqlDbType.Int).Value = checks.Length;
            cmd.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            cmd.Parameters.Add("@source", SqlDbType.NVarChar, -1).Value = source.SourceRevision;
            await cmd.ExecuteNonQueryAsync(ct);
        }
        foreach (var check in checks.Order(StringComparer.Ordinal))
        {
            using var cmd = new SqlCommand("""
                INSERT verification.SchoolApplicabilityMember(PeriodId,SchoolId,ApplicabilityRevision,CheckId)
                VALUES(@period,@school,@revision,@report)
                """, c, t);
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            cmd.Parameters.Add("@report", SqlDbType.VarChar, 63).Value = check;
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }

    private async Task PendingEvidence(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        Guid evidence, long requirement, Guid change, DateTimeOffset now, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
            VALUES(@period,@school,@evidence,@revision,NULL,NULL,@now,@source)
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidence;
        cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = requirement;
        cmd.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
        cmd.Parameters.Add("@source", SqlDbType.NVarChar, -1).Value = "native-applicability-change-v1:" + change.ToString("N");
        await cmd.ExecuteNonQueryAsync(ct);
    }

    // Property names and order are the stored audit Reason contract; pending-evidence verification reads Reason back.
    private sealed record AuditReason(string Reason, long? beforeApplicabilityRevision, long afterApplicabilityRevision,
        long beforeRequirementRevision, long afterRequirementRevision, Guid? previousEvidenceId, Guid? pendingEvidenceId,
        IReadOnlyList<string> RetainedReportIds, IReadOnlyList<string> NewPendingReportIds,
        IReadOnlyList<string> ReintroducedPendingReportIds, IReadOnlyList<string> RemovedReportIds, string SourceRevision);
    private async Task AuditAndProvenance(SqlConnection c, SqlTransaction t, VerificationActor actor,
        ChangeSchoolApplicability request, SchoolApplicabilitySourceSnapshot source, SchoolApplicabilityDelta delta,
        VerificationResourceName school, SchoolRoot root, long nextApplicability, long nextRequirement,
        Guid change, Guid? pending, byte[] after, DateTimeOffset now, CancellationToken ct)
    {
        var reason = JsonSerializer.Serialize(new AuditReason(request.Reason, root.Applicability, nextApplicability,
            root.Requirement, nextRequirement, root.Evidence, pending, delta.RetainedReportIds, delta.NewPendingReportIds,
            delta.ReintroducedPendingReportIds, delta.RemovedReportIds, source.SourceRevision));
        using (var cmd = new SqlCommand("""
            INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
            VALUES(@change,@issuer,@subject,@user,'ChangeSchoolApplicability',@name,@before,@after,@reason,@request,@now)
            """, c, t))
        {
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            cmd.Parameters.Add("@change", SqlDbType.UniqueIdentifier).Value = change;
            cmd.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
            cmd.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
            cmd.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
            cmd.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = school.Name;
            cmd.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
            cmd.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
            cmd.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = reason;
            cmd.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request.RequestId ?? change;
            cmd.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
            await cmd.ExecuteNonQueryAsync(ct);
        }
        using var provenance = new SqlCommand("""
            INSERT verification.SchoolApplicabilityChange(ChangeId,PeriodId,SchoolId,BeforeApplicabilityRevision,
                AfterApplicabilityRevision,BeforeRequirementRevision,AfterRequirementRevision,BeforeSchoolVersion,
                AfterSchoolVersion,PreviousEvidenceId,PendingEvidenceId,HasSubmittedAtChange,SourceRevision,
                SourceObservedAtUtc,DesiredSetHash,ActorIssuer,ActorSubject,LegacyUserKey,Reason,RequestId,AppliedAtUtc)
            VALUES(@change,@period,@school,@oldApplicability,@newApplicability,@oldRequirement,@newRequirement,
                @before,@after,@previous,@pending,@submitted,@source,@observed,@hash,@issuer,@subject,@user,
                @reason,@request,@now)
            """, c, t);
        provenance.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        provenance.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        provenance.Parameters.Add("@change", SqlDbType.UniqueIdentifier).Value = change;
        provenance.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
        provenance.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        provenance.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
        provenance.Parameters.Add("@oldApplicability", SqlDbType.BigInt).Value = root.Applicability!.Value;
        provenance.Parameters.Add("@newApplicability", SqlDbType.BigInt).Value = nextApplicability;
        provenance.Parameters.Add("@oldRequirement", SqlDbType.BigInt).Value = root.Requirement;
        provenance.Parameters.Add("@newRequirement", SqlDbType.BigInt).Value = nextRequirement;
        provenance.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
        provenance.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
        provenance.Parameters.Add("@previous", SqlDbType.UniqueIdentifier).Value = (object?)root.Evidence ?? DBNull.Value;
        provenance.Parameters.Add("@pending", SqlDbType.UniqueIdentifier).Value = (object?)pending ?? DBNull.Value;
        provenance.Parameters.Add("@submitted", SqlDbType.Bit).Value = root.HasSubmitted!.Value;
        provenance.Parameters.Add("@source", SqlDbType.NVarChar, -1).Value = source.SourceRevision;
        provenance.Parameters.Add("@observed", SqlDbType.DateTime2).Value = source.ObservedAt.UtcDateTime;
        provenance.Parameters.Add("@hash", SqlDbType.Binary, 32).Value = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            request.DesiredReportConfigs.Order(StringComparer.Ordinal).ToArray()));
        provenance.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = request.Reason;
        provenance.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = (object?)request.RequestId ?? DBNull.Value;
        provenance.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
        await provenance.ExecuteNonQueryAsync(ct);
    }

    private async Task<SchoolApplicabilityChangeResult?> Replay(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, ChangeSchoolApplicability request, DateTimeOffset now, CancellationToken ct)
    {
        if (request.RequestId is null) return null;
        using var cmd = new SqlCommand("""
            SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc
            FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
            """, c, t);
        cmd.Parameters.Add("@key", SqlDbType.Binary, 32).Value = Key(actor, request);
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
        cmd.Parameters.Add("@key", SqlDbType.Binary, 32).Value = Key(actor, request);
        cmd.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
        cmd.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
        cmd.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
        cmd.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = request.SchoolName;
        cmd.Parameters.Add("@request", SqlDbType.UniqueIdentifier).Value = request.RequestId!.Value;
        cmd.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = Payload(request);
        cmd.Parameters.Add("@response", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(response);
        cmd.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
        cmd.Parameters.Add("@expires", SqlDbType.DateTime2).Value = now.Add(retention).UtcDateTime;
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
            || request.DesiredReportConfigs is null) throw new ArgumentException("Invalid applicability request or actor.");
        foreach (var desired in request.DesiredReportConfigs)
            if (!ReportConfigName.TryParse(desired, out var config) || config!.Period != school.Period)
                throw new ArgumentException("Invalid applicability request or actor.");
        return school;
    }

    private static byte[] Key(VerificationActor actor, ChangeSchoolApplicability request) => Digest([
        actor.Issuer, actor.Subject.ToString("D"), Operation, request.SchoolName, request.RequestId!.Value.ToString("D")]);
    private static byte[] Payload(ChangeSchoolApplicability request) => Digest([
        request.SchoolVerificationEtag, request.Reason, .. request.DesiredReportConfigs.Order(StringComparer.Ordinal)]);
    private static byte[] Digest(string[] parts) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(parts));
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction? t, CancellationToken ct)
    { using var cmd = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return SqlReportCheckReadRepository.Utc((DateTime)(await cmd.ExecuteScalarAsync(ct))!); }
}
