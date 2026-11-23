using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Isolated SQL only. No production authority adapter or API registration exists.
public sealed class SqlSourceChangeApplyRepository(IsolatedSqlDatabase database, ISourceChangeBatchAuthority authority)
{
    public async Task<SourceChangeApplyResult> ApplyAsync(string sourceSystem, string sourceBatchId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sourceSystem) || sourceSystem.Length > 128
            || string.IsNullOrWhiteSpace(sourceBatchId) || sourceBatchId.Length > 256)
            return new(SourceChangeApplyStatus.InvalidSourceEvidence);
        var observed = await authority.ReadCommittedVisibleAsync(sourceSystem, sourceBatchId, cancellationToken);
        if (observed is null) return new(SourceChangeApplyStatus.SourceUnavailable);
        var evidenceHash = observed.SourceEvidenceSha256?.ToArray();
        var changes = observed.Changes?.ToArray();
        if (!string.Equals(observed.SourceSystem, sourceSystem, StringComparison.Ordinal)
            || !string.Equals(observed.SourceBatchId, sourceBatchId, StringComparison.Ordinal)
            || !VerificationResourceName.TryParse(observed.Parent, out var period) || period!.School is not null
            || observed.Actor is null || string.IsNullOrWhiteSpace(observed.Actor.Issuer)
            || observed.Actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(observed.Actor.LegacyUserKey)
            || evidenceHash is not { Length: 32 }
            || evidenceHash.All(value => value == 0)
            || changes is null || observed.ExpectedPairCount <= 0
            || changes.Length != observed.ExpectedPairCount)
            return new(SourceChangeApplyStatus.InvalidSourceEvidence);
        if (changes.Any(x => x is null)) return new(SourceChangeApplyStatus.InvalidSourceEvidence);
        var payloadHash = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            sourceSystem, sourceBatchId, observed.Parent, observed.Actor, observed.ExpectedPairCount,
            Changes = changes.OrderBy(x => x.Name, StringComparer.Ordinal).ToArray()
        }));
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var existing = await Receipt(c, t, sourceSystem, sourceBatchId, cancellationToken);
            if (existing is not null)
            {
                if (!CryptographicOperations.FixedTimeEquals(existing.Value.PayloadHash, payloadHash)
                    || !CryptographicOperations.FixedTimeEquals(existing.Value.EvidenceHash, evidenceHash))
                    return new(SourceChangeApplyStatus.BatchIdReused);
                using var count = new SqlCommand("SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt", c, t);
                count.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = existing.Value.Id;
                return (int)(await count.ExecuteScalarAsync(cancellationToken))! == existing.Value.PairCount
                    ? new(SourceChangeApplyStatus.Replayed, existing.Value.Id, existing.Value.PairCount)
                    : new(SourceChangeApplyStatus.DataUnavailable);
            }
            var selected = await SqlSourceChangeApplyPreflightRepository.SelectWithinTransactionAsync(c, t,
                period, changes, observed.ExpectedPairCount, cancellationToken);
            if (selected is null) return new(SourceChangeApplyStatus.Stale);
            var stage = await SqlReportCheckReadRepository.Stage(c, t, period.Period, cancellationToken);
            if (stage is null) return new(SourceChangeApplyStatus.DataUnavailable);
            var now = await Now(c, t, cancellationToken);
            if (now < stage.OpenTime) return new(SourceChangeApplyStatus.PeriodNotOpen);
            if (now >= stage.CloseTime) return new(SourceChangeApplyStatus.PeriodClosed);
            var receiptId = Guid.NewGuid();
            using (var header = new SqlCommand("""
                INSERT verification.SourceChangeReceipt(ReceiptId,SourceSystem,SourceBatchId,PayloadHash,
                    SourceEvidenceHash,ExpectedPairCount,AppliedAtUtc)
                VALUES(@receipt,@system,@batch,@payload,@evidence,@count,@now)
                """, c, t))
            {
                header.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receiptId;
                header.Parameters.Add("@system", SqlDbType.NVarChar, 128).Value = sourceSystem;
                header.Parameters.Add("@batch", SqlDbType.NVarChar, 256).Value = sourceBatchId;
                header.Parameters.Add("@payload", SqlDbType.Binary, 32).Value = payloadHash;
                header.Parameters.Add("@evidence", SqlDbType.Binary, 32).Value = evidenceHash;
                header.Parameters.Add("@count", SqlDbType.Int).Value = selected.Count;
                header.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
                await header.ExecuteNonQueryAsync(cancellationToken);
            }
            foreach (var group in selected.GroupBy(x => x.School, StringComparer.Ordinal).OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                var school = group.Key;
                var root = await ReadSchool(c, t, period.Period, school, cancellationToken);
                if (root is null || root.Requirement is <= 0 or long.MaxValue || root.HasSubmitted is null
                    || root.Applicability is null) return new(SourceChangeApplyStatus.DataUnavailable);
                if (!await SubmissionConsistent(c, t, period.Period, school, root, cancellationToken))
                    return new(SourceChangeApplyStatus.DataUnavailable);
                var next = root.Requirement + 1;
                foreach (var pair in group)
                {
                    if (!VerificationResourceName.TryParse(pair.Name, out var check) || check!.Check is null)
                        return new(SourceChangeApplyStatus.InvalidSourceEvidence);
                    var versions = await ChangeCheck(c, t, check, pair, cancellationToken);
                    if (versions is null) return new(SourceChangeApplyStatus.Stale);
                    using var line = new SqlCommand("""
                        INSERT verification.SourceChangePair(ReceiptId,PeriodId,SchoolId,CheckId,
                            PreviousDataRevision,NewDataRevision,BeforeCheckVersion,AfterCheckVersion,
                            BeforeRequirementRevision,AfterRequirementRevision)
                        VALUES(@receipt,@period,@school,@check,@old,@next,@before,@after,@oldRequirement,@newRequirement)
                        """, c, t);
                    line.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receiptId;
                    line.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = check.Period;
                    line.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school;
                    line.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = check.Check;
                    line.Parameters.Add("@old", SqlDbType.NVarChar, -1).Value = pair.PreviousDataRevision;
                    line.Parameters.Add("@next", SqlDbType.NVarChar, -1).Value = pair.NewDataRevision;
                    line.Parameters.Add("@before", SqlDbType.Binary, 8).Value = versions.Value.Before;
                    line.Parameters.Add("@after", SqlDbType.Binary, 8).Value = versions.Value.After;
                    line.Parameters.Add("@oldRequirement", SqlDbType.BigInt).Value = root.Requirement;
                    line.Parameters.Add("@newRequirement", SqlDbType.BigInt).Value = next;
                    await line.ExecuteNonQueryAsync(cancellationToken);
                }
                var evidenceId = Guid.NewGuid();
                using (var pending = new SqlCommand("""
                    INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,
                        ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,
                        VerifiedAtUtc,SourceRevision)
                    VALUES(@period,@school,@evidence,@revision,NULL,NULL,@now,@source)
                    """, c, t))
                {
                    pending.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period.Period;
                    pending.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school;
                    pending.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidenceId;
                    pending.Parameters.Add("@revision", SqlDbType.BigInt).Value = next;
                    pending.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
                    pending.Parameters.Add("@source", SqlDbType.NVarChar, -1).Value = "native-source-change-v1:" + receiptId.ToString("N");
                    await pending.ExecuteNonQueryAsync(cancellationToken);
                }
                byte[] afterSchool;
                using (var update = new SqlCommand("""
                    UPDATE verification.SchoolVerification
                    SET RequirementRevision=@next,CurrentSignatureEvidenceId=@evidence
                    OUTPUT INSERTED.Version
                    WHERE PeriodId=@period AND SchoolId=@school AND Version=@before AND RequirementRevision=@old
                    """, c, t))
                {
                    update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period.Period;
                    update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school;
                    update.Parameters.Add("@next", SqlDbType.BigInt).Value = next;
                    update.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidenceId;
                    update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
                    update.Parameters.Add("@old", SqlDbType.BigInt).Value = root.Requirement;
                    afterSchool = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                        ?? throw new InvalidOperationException("School changed during source application.");
                }
                using (var audit = new SqlCommand("""
                    INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,
                        Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
                    VALUES(@id,@issuer,@subject,@user,'ApplySourceChange',@schoolName,@before,@after,@reason,@receipt,@now)
                    """, c, t))
                {
                    audit.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
                    audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = observed.Actor.Issuer;
                    audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = observed.Actor.Subject;
                    audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = observed.Actor.LegacyUserKey;
                    audit.Parameters.Add("@schoolName", SqlDbType.VarChar, 256).Value = period.Name + "/schoolVerifications/" + school;
                    audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = root.Version;
                    audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = afterSchool;
                    audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(new
                    {
                        sourceSystem, sourceBatchId, receiptId, beforeRequirementRevision = root.Requirement,
                        afterRequirementRevision = next, affectedChecks = group.Select(x => x.Name).ToArray()
                    });
                    audit.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receiptId;
                    audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now.UtcDateTime;
                    await audit.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            using (var count = new SqlCommand("SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt", c, t))
            {
                count.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receiptId;
                if ((int)(await count.ExecuteScalarAsync(cancellationToken))! != selected.Count)
                    throw new InvalidOperationException("Source pair count changed during application.");
            }
            if (await Now(c, t, cancellationToken) >= stage.CloseTime)
                return new(SourceChangeApplyStatus.PeriodClosed);
            await t.CommitAsync(cancellationToken);
            return new(SourceChangeApplyStatus.Committed, receiptId, selected.Count);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            throw new VerificationPersistenceUnavailableException();
        }
    }

    private sealed record School(long Requirement, bool? HasSubmitted, long? Applicability, Guid? Evidence, byte[] Version);
    private async Task<School?> ReadSchool(SqlConnection c, SqlTransaction t, string period, string school,
        CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT RequirementRevision,HasSubmittedSignature,CurrentApplicabilityRevision,
                CurrentSignatureEvidenceId,Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK)
            WHERE PeriodId=@period AND SchoolId=@school
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school;
        await using var r = await query.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetInt64(0), r.IsDBNull(1) ? null : r.GetBoolean(1),
            r.IsDBNull(2) ? null : r.GetInt64(2), r.IsDBNull(3) ? null : r.GetGuid(3), (byte[])r[4]) : null;
    }

    private async Task<bool> SubmissionConsistent(SqlConnection c, SqlTransaction t, string period,
        string school, School root, CancellationToken ct)
    {
        using var query = new SqlCommand(root.HasSubmitted == true ? """
            SELECT COUNT(*) FROM verification.SchoolSignatureEvidence e
            JOIN verification.SignatureSubmission n ON n.PeriodId=e.PeriodId AND n.SchoolId=e.SchoolId
                AND n.SubmissionId=e.EvidenceId
            WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
              AND e.ObservedRequirementRevision=@revision AND e.SubmittedRequirementRevision=@revision
            """ : """
            SELECT COUNT(*) FROM verification.SchoolSignatureEvidence
            WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school;
        if (root.HasSubmitted == true)
        {
            if (root.Evidence is null) return false;
            var resourceName = $"verificationPeriods/{period}/schoolVerifications/{school}";
            if (!VerificationResourceName.TryParse(resourceName, out var resource)) return false;
            var pending = await new SqlSourceChangeRecheckAuthorization(c, t).FindAsync(resource!, root.Requirement,
                root.Evidence.Value, ct);
            if (pending is not null) return true;
            query.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = root.Evidence.Value;
            query.Parameters.Add("@revision", SqlDbType.BigInt).Value = root.Requirement;
        }
        return (int)(await query.ExecuteScalarAsync(ct))! == (root.HasSubmitted == true ? 1 : 0);
    }

    private async Task<(byte[] Before, byte[] After)?> ChangeCheck(SqlConnection c, SqlTransaction t,
        VerificationResourceName check, ValidatedSourceChangePair pair, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT r.Version,f.State FROM verification.ReportCheck r WITH(XLOCK,HOLDLOCK)
            JOIN verification.ReportConfig f ON f.PeriodId=r.PeriodId AND f.ReportId=r.ReportId AND f.Stage='first'
            WHERE r.PeriodId=@period AND r.SchoolId=@school AND r.CheckId=@check
              AND r.DataRevision COLLATE Latin1_General_100_BIN2=@old
            """, c, t);
        query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = check.Period;
        query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = check.School!;
        query.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = check.Check!;
        query.Parameters.Add("@old", SqlDbType.NVarChar, -1).Value = pair.PreviousDataRevision;
        byte[] before; string state;
        await using (var reader = await query.ExecuteReaderAsync(ct))
        {
            if (!await reader.ReadAsync(ct)) return null;
            before = (byte[])reader[0]; state = reader.GetString(1);
        }
        if (state != "OPEN") return null;
        using var update = new SqlCommand("""
            UPDATE verification.ReportCheck
            SET DataRevision=@next,State='PENDING',CurrentResponseRevision=NULL
            OUTPUT INSERTED.Version
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND Version=@before
              AND DataRevision COLLATE Latin1_General_100_BIN2=@old
            """, c, t);
        update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = check.Period;
        update.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = check.School!;
        update.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = check.Check!;
        update.Parameters.Add("@next", SqlDbType.NVarChar, -1).Value = pair.NewDataRevision;
        update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
        update.Parameters.Add("@old", SqlDbType.NVarChar, -1).Value = pair.PreviousDataRevision;
        return await update.ExecuteScalarAsync(ct) is byte[] after ? (before, after) : null;
    }

    private async Task<(Guid Id, byte[] PayloadHash, byte[] EvidenceHash, int PairCount)?> Receipt(
        SqlConnection c, SqlTransaction t, string system, string batch, CancellationToken ct)
    {
        using var query = new SqlCommand("""
            SELECT ReceiptId,PayloadHash,SourceEvidenceHash,ExpectedPairCount
            FROM verification.SourceChangeReceipt WITH(UPDLOCK,HOLDLOCK)
            WHERE SourceSystem=@system AND SourceBatchId=@batch
            """, c, t);
        query.Parameters.Add("@system", SqlDbType.NVarChar, 128).Value = system;
        query.Parameters.Add("@batch", SqlDbType.NVarChar, 256).Value = batch;
        await using var r = await query.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? (r.GetGuid(0), (byte[])r[1], (byte[])r[2], r.GetInt32(3)) : null;
    }

    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return new(DateTime.SpecifyKind((DateTime)(await command.ExecuteScalarAsync(ct))!, DateTimeKind.Utc));
    }
}
