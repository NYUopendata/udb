using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlUnlockGrantCreationRepository(IsolatedSqlDatabase database,
    ResourceAuthorizer authorizer, TimeSpan retention) : IUnlockGrantCreationRepository
{
    public async Task<UnlockGrantWriteResult?> FindReplayAsync(VerificationActor actor, CreateUnlockGrant request,
        CancellationToken cancellationToken)
    {
        if (request.RequestId is null) return null;
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            return await Replay(c, null, actor, request, await Now(c, null, cancellationToken), cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<UnlockGrantWriteResult> CreateAsync(VerificationActor actor, CreateUnlockGrant request,
        CancellationToken cancellationToken)
    {
        if (!VerificationResourceName.TryParse(request.SchoolName, out var school) || school!.School is null || school.Check is not null)
            throw new ArgumentException("A canonical school is required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            // Stage -> configs -> school -> evidence -> idempotency, matching existing school write order.
            var snapshot = await SqlSchoolProgressReadRepository.ReadWithinTransactionAsync(c, t, school, cancellationToken);
            if (snapshot is null) return new(UnlockGrantStatus.NotFound);
            var now = await Now(c, t, cancellationToken);
            if (request.RequestId is not null)
            {
                var replay = await Replay(c, t, actor, request, now, cancellationToken);
                if (replay is not null) return replay;
                await RemoveExpired(c, t, actor, request, now, cancellationToken);
            }
            if (snapshot.ETag != request.SchoolVerificationEtag) return new(UnlockGrantStatus.VersionConflict);
            if (snapshot.FirstStage is null || snapshot.FirstStage.Name != $"verificationPeriods/{school.Period}/stages/first"
                || snapshot.FirstStage.OpenTime >= snapshot.FirstStage.CloseTime || snapshot.Facts.RequirementRevision <= 0)
                return new(UnlockGrantStatus.DataUnavailable);
            if (now < snapshot.FirstStage.OpenTime) return new(UnlockGrantStatus.PeriodNotOpen);
            if (now >= snapshot.FirstStage.CloseTime) return new(UnlockGrantStatus.PeriodClosed);
            var revision = snapshot.Facts.RequirementRevision;
            Guid? currentEvidence; bool? submitted; byte[] before;
            using (var root = Command(c, t, school, """
                SELECT CurrentSignatureEvidenceId,HasSubmittedSignature,Version
                FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school
                """))
            await using (var reader = await root.ExecuteReaderAsync(cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken)) return new(UnlockGrantStatus.NotFound);
                currentEvidence = reader.IsDBNull(0) ? null : reader.GetGuid(0);
                submitted = reader.IsDBNull(1) ? null : reader.GetBoolean(1);
                before = (byte[])reader[2];
            }
            if (submitted is null) return new(UnlockGrantStatus.DataUnavailable);
            if (submitted is false || currentEvidence is null) return new(UnlockGrantStatus.NotSigned);
            using (var proof = Command(c, t, school, """
                SELECT COUNT(*) FROM verification.SchoolSignatureEvidence e
                JOIN verification.SignatureSubmission n ON n.PeriodId=e.PeriodId AND n.SchoolId=e.SchoolId AND n.SubmissionId=e.EvidenceId
                WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
                  AND e.ObservedRequirementRevision=@revision AND e.SubmittedRequirementRevision=@revision
                """))
            {
                Put(proof, "@evidence", SqlDbType.UniqueIdentifier, currentEvidence.Value);
                Put(proof, "@revision", SqlDbType.BigInt, revision);
                if ((int)(await proof.ExecuteScalarAsync(cancellationToken))! != 1) return new(UnlockGrantStatus.NotSigned);
            }
            if (request.Scope == "REPORT_CHECK" && !await CurrentCheck(c, t, school, request.ReportCheck!, cancellationToken))
                return new(UnlockGrantStatus.NotFound);
            var denied = await Access(actor, school, cancellationToken);
            if (denied is not null) return new(denied.Value);
            var grantId = Guid.NewGuid(); var evidenceId = Guid.NewGuid();
            var source = "native-unlock-v1:" + grantId.ToString("N");
            var grantName = school.Name + "/unlockGrants/" + grantId.ToString("N");
            using (var grant = Command(c, t, school, """
                INSERT verification.UnlockGrant(PeriodId,SchoolId,GrantId,Stage,Scope,CheckId,Reason,
                    CreatedRequirementRevision,ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc)
                VALUES(@period,@school,@grant,'first',@scope,@check,@reason,@revision,@issuer,@subject,@user,@now);
                SELECT Version FROM verification.UnlockGrant WHERE PeriodId=@period AND SchoolId=@school AND GrantId=@grant;
                """))
            {
                Put(grant, "@grant", SqlDbType.UniqueIdentifier, grantId); Put(grant, "@scope", SqlDbType.VarChar, request.Scope, 16);
                Put(grant, "@check", SqlDbType.VarChar, request.ReportCheck is null ? DBNull.Value : CheckId(request.ReportCheck), 63);
                Put(grant, "@reason", SqlDbType.NVarChar, request.Reason, -1); Put(grant, "@revision", SqlDbType.BigInt, revision);
                Identity(grant, actor); Put(grant, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                _ = (byte[])(await grant.ExecuteScalarAsync(cancellationToken))!;
            }
            using (var evidence = Command(c, t, school, """
                INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                    SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
                VALUES(@period,@school,@evidence,@revision,NULL,NULL,@now,@source)
                """))
            {
                Put(evidence, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
                Put(evidence, "@revision", SqlDbType.BigInt, checked(revision + 1));
                Put(evidence, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                Put(evidence, "@source", SqlDbType.NVarChar, source, -1);
                await evidence.ExecuteNonQueryAsync(cancellationToken);
            }
            byte[] after;
            using (var update = Command(c, t, school, """
                UPDATE verification.SchoolVerification
                SET RequirementRevision=@next,CurrentSignatureEvidenceId=@evidence
                OUTPUT INSERTED.Version
                WHERE PeriodId=@period AND SchoolId=@school AND Version=@before
                  AND RequirementRevision=@previous AND HasSubmittedSignature=1
                  AND CurrentSignatureEvidenceId=@oldEvidence
                """))
            {
                Put(update, "@next", SqlDbType.BigInt, checked(revision + 1));
                Put(update, "@previous", SqlDbType.BigInt, revision);
                Put(update, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
                Put(update, "@oldEvidence", SqlDbType.UniqueIdentifier, currentEvidence.Value);
                Put(update, "@before", SqlDbType.Binary, before, 8);
                after = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                    ?? throw new InvalidOperationException("School changed during unlock.");
            }
            byte[] grantVersion;
            using (var version = Command(c, t, school, "SELECT Version FROM verification.UnlockGrant WHERE PeriodId=@period AND SchoolId=@school AND GrantId=@grant"))
            {
                Put(version, "@grant", SqlDbType.UniqueIdentifier, grantId);
                grantVersion = (byte[])(await version.ExecuteScalarAsync(cancellationToken))!;
            }
            var response = new UnlockGrantSnapshot(grantName, request.Scope, request.ReportCheck, request.Reason,
                UnlockGrantRepresentationVersion.Compute(SqlReportConfigRepository.ETag(grantVersion),
                    snapshot.FirstStage.ETag, "ACTIVE"), now, snapshot.FirstStage.CloseTime, actor);
            using (var audit = Command(c, t, school, """
                INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,
                    BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
                VALUES(@audit,@issuer,@subject,@user,'CreateUnlockGrant',@name,@before,@after,@reason,@trace,@now)
                """))
            {
                Put(audit, "@audit", SqlDbType.UniqueIdentifier, Guid.NewGuid()); Identity(audit, actor);
                Put(audit, "@name", SqlDbType.VarChar, grantName, 256); Put(audit, "@before", SqlDbType.Binary, before, 8);
                Put(audit, "@after", SqlDbType.Binary, after, 8); Put(audit, "@reason", SqlDbType.NVarChar, request.Reason, -1);
                Put(audit, "@trace", SqlDbType.UniqueIdentifier, request.RequestId ?? Guid.NewGuid());
                Put(audit, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                await audit.ExecuteNonQueryAsync(cancellationToken);
            }
            if (request.RequestId is Guid requestId)
            {
                using var receipt = Command(c, t, school, """
                    INSERT verification.IdempotencyRecord(KeyHash,ActorIssuer,ActorSubject,Operation,ResourceName,
                        RequestId,PayloadHash,ResponseJson,CreatedAtUtc,ExpiresAtUtc)
                    VALUES(@key,@issuer,@subject,'CreateUnlockGrant',@name,@request,@payload,@response,@now,@expires)
                    """);
                Put(receipt, "@key", SqlDbType.Binary, Key(actor, request), 32); Identity(receipt, actor);
                Put(receipt, "@name", SqlDbType.VarChar, request.SchoolName, 256);
                Put(receipt, "@request", SqlDbType.UniqueIdentifier, requestId);
                Put(receipt, "@payload", SqlDbType.Binary, Payload(request), 32);
                Put(receipt, "@response", SqlDbType.NVarChar, JsonSerializer.Serialize(response), -1);
                Put(receipt, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                Put(receipt, "@expires", SqlDbType.DateTime2, now.Add(retention).UtcDateTime);
                await receipt.ExecuteNonQueryAsync(cancellationToken);
            }
            denied = await Access(actor, school, cancellationToken);
            if (denied is not null) return new(denied.Value);
            if (await Now(c, t, cancellationToken) >= snapshot.FirstStage.CloseTime)
                return new(UnlockGrantStatus.PeriodClosed);
            await t.CommitAsync(cancellationToken);
            return new(UnlockGrantStatus.Committed, response);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (Unavailable(error)) { throw new VerificationPersistenceUnavailableException(); }
    }

    private static async Task<bool> CurrentCheck(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        string reportCheck, CancellationToken ct)
    {
        using var query = Command(c, t, school, """
            SELECT COUNT(*) FROM verification.SchoolVerification s
            JOIN verification.SchoolApplicabilityMember m ON m.PeriodId=s.PeriodId AND m.SchoolId=s.SchoolId
                AND m.ApplicabilityRevision=s.CurrentApplicabilityRevision
            JOIN verification.ReportCheck r ON r.PeriodId=m.PeriodId AND r.SchoolId=m.SchoolId AND r.CheckId=m.CheckId
            JOIN verification.ReportConfig f ON f.PeriodId=r.PeriodId AND f.ReportId=r.ReportId AND f.Stage='first'
            WHERE s.PeriodId=@period AND s.SchoolId=@school AND m.CheckId=@check
            """);
        Put(query, "@check", SqlDbType.VarChar, CheckId(reportCheck), 63);
        return (int)(await query.ExecuteScalarAsync(ct))! == 1;
    }

    private async Task<UnlockGrantStatus?> Access(VerificationActor actor, VerificationResourceName school, CancellationToken ct)
    {
        VerificationTarget.TryParse(school.Name, out var target);
        var decision = await authorizer.AuthorizeAsync(actor, VerificationOperation.CreateUnlockGrant, target!, ct);
        return decision.Status == AccessStatus.Allowed ? null : decision.Status == AccessStatus.Unavailable
            ? UnlockGrantStatus.AccessUnavailable : UnlockGrantStatus.Denied;
    }

    private static async Task<UnlockGrantWriteResult?> Replay(SqlConnection c, SqlTransaction? t,
        VerificationActor actor, CreateUnlockGrant request, DateTimeOffset now, CancellationToken ct)
    {
        if (request.RequestId is null) return null;
        using var query = new SqlCommand("""
            SELECT ActorIssuer,ActorSubject,Operation,ResourceName,RequestId,PayloadHash,ResponseJson,ExpiresAtUtc
            FROM verification.IdempotencyRecord WITH(UPDLOCK,HOLDLOCK) WHERE KeyHash=@key
            """, c, t);
        Put(query, "@key", SqlDbType.Binary, Key(actor, request), 32);
        await using var reader = await query.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        if (reader.GetString(0) != actor.Issuer || reader.GetGuid(1) != actor.Subject || reader.GetString(2) != "CreateUnlockGrant"
            || reader.GetString(3) != request.SchoolName || reader.GetGuid(4) != request.RequestId)
            throw new InvalidOperationException("Unlock replay scope integrity failure.");
        if (Utc(reader.GetDateTime(7)) <= now) return null;
        if (!CryptographicOperations.FixedTimeEquals((byte[])reader[5], Payload(request)))
            return new(UnlockGrantStatus.RequestIdReused);
        return new(UnlockGrantStatus.Replayed, JsonSerializer.Deserialize<UnlockGrantSnapshot>(reader.GetString(6))
            ?? throw new InvalidOperationException("Unlock replay receipt is invalid."));
    }

    private static async Task RemoveExpired(SqlConnection c, SqlTransaction t, VerificationActor actor,
        CreateUnlockGrant request, DateTimeOffset now, CancellationToken ct)
    {
        using var remove = new SqlCommand("DELETE verification.IdempotencyRecord WHERE KeyHash=@key AND ExpiresAtUtc<=@now", c, t);
        Put(remove, "@key", SqlDbType.Binary, Key(actor, request), 32);
        Put(remove, "@now", SqlDbType.DateTime2, now.UtcDateTime);
        await remove.ExecuteNonQueryAsync(ct);
    }

    private static string CheckId(string name) => name[(name.LastIndexOf('/') + 1)..];
    private static byte[] Key(VerificationActor actor, CreateUnlockGrant request) => Digest([
        actor.Issuer, actor.Subject.ToString("D"), "CreateUnlockGrant", request.SchoolName, request.RequestId!.Value.ToString("D")]);
    private static byte[] Payload(CreateUnlockGrant request) => Digest([
        request.Scope, request.ReportCheck ?? "", request.Reason, request.SchoolVerificationEtag]);
    private static byte[] Digest(string[] fields) => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(fields));
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction? t, CancellationToken ct)
    { using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", c, t); return Utc((DateTime)(await clock.ExecuteScalarAsync(ct))!); }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, VerificationResourceName school, string sql)
    { var command = new SqlCommand(sql, c, t); Put(command, "@period", SqlDbType.VarChar, school.Period, 63);
        Put(command, "@school", SqlDbType.VarChar, school.School!, 63); return command; }
    private static void Identity(SqlCommand cmd, VerificationActor actor)
    { Put(cmd, "@issuer", SqlDbType.NVarChar, actor.Issuer, -1); Put(cmd, "@subject", SqlDbType.UniqueIdentifier, actor.Subject);
        Put(cmd, "@user", SqlDbType.NVarChar, actor.LegacyUserKey, -1); }
    private static void Put(SqlCommand cmd, string name, SqlDbType type, object value, int size = 0)
        => (size == 0 ? cmd.Parameters.Add(name, type) : cmd.Parameters.Add(name, type, size)).Value = value;
    private static bool Unavailable(SqlException error)
        => error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);
}
