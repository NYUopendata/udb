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
                using var count = Command(c, t, "SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt");
                Put(count, "@receipt", SqlDbType.UniqueIdentifier, existing.Value.Id);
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
            using (var header = Command(c, t, """
                INSERT verification.SourceChangeReceipt(ReceiptId,SourceSystem,SourceBatchId,PayloadHash,
                    SourceEvidenceHash,ExpectedPairCount,AppliedAtUtc)
                VALUES(@receipt,@system,@batch,@payload,@evidence,@count,@now)
                """))
            {
                Put(header, "@receipt", SqlDbType.UniqueIdentifier, receiptId);
                Put(header, "@system", SqlDbType.NVarChar, sourceSystem, 128);
                Put(header, "@batch", SqlDbType.NVarChar, sourceBatchId, 256);
                Put(header, "@payload", SqlDbType.Binary, payloadHash, 32);
                Put(header, "@evidence", SqlDbType.Binary, evidenceHash, 32);
                Put(header, "@count", SqlDbType.Int, selected.Count);
                Put(header, "@now", SqlDbType.DateTime2, now.UtcDateTime);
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
                    using var line = Command(c, t, """
                        INSERT verification.SourceChangePair(ReceiptId,PeriodId,SchoolId,CheckId,
                            PreviousDataRevision,NewDataRevision,BeforeCheckVersion,AfterCheckVersion,
                            BeforeRequirementRevision,AfterRequirementRevision)
                        VALUES(@receipt,@period,@school,@check,@old,@next,@before,@after,@oldRequirement,@newRequirement)
                        """);
                    Put(line, "@receipt", SqlDbType.UniqueIdentifier, receiptId);
                    Put(line, "@period", SqlDbType.VarChar, check.Period, 63);
                    Put(line, "@school", SqlDbType.VarChar, school, 63);
                    Put(line, "@check", SqlDbType.VarChar, check.Check, 63);
                    Put(line, "@old", SqlDbType.NVarChar, pair.PreviousDataRevision, -1);
                    Put(line, "@next", SqlDbType.NVarChar, pair.NewDataRevision, -1);
                    Put(line, "@before", SqlDbType.Binary, versions.Value.Before, 8);
                    Put(line, "@after", SqlDbType.Binary, versions.Value.After, 8);
                    Put(line, "@oldRequirement", SqlDbType.BigInt, root.Requirement);
                    Put(line, "@newRequirement", SqlDbType.BigInt, next);
                    await line.ExecuteNonQueryAsync(cancellationToken);
                }
                var evidenceId = Guid.NewGuid();
                using (var pending = Command(c, t, """
                    INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,
                        ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,
                        VerifiedAtUtc,SourceRevision)
                    VALUES(@period,@school,@evidence,@revision,NULL,NULL,@now,@source)
                    """))
                {
                    Put(pending, "@period", SqlDbType.VarChar, period.Period, 63);
                    Put(pending, "@school", SqlDbType.VarChar, school, 63);
                    Put(pending, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
                    Put(pending, "@revision", SqlDbType.BigInt, next);
                    Put(pending, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                    Put(pending, "@source", SqlDbType.NVarChar, "native-source-change-v1:" + receiptId.ToString("N"), -1);
                    await pending.ExecuteNonQueryAsync(cancellationToken);
                }
                byte[] afterSchool;
                using (var update = Command(c, t, """
                    UPDATE verification.SchoolVerification
                    SET RequirementRevision=@next,CurrentSignatureEvidenceId=@evidence
                    OUTPUT INSERTED.Version
                    WHERE PeriodId=@period AND SchoolId=@school AND Version=@before AND RequirementRevision=@old
                    """))
                {
                    Put(update, "@period", SqlDbType.VarChar, period.Period, 63);
                    Put(update, "@school", SqlDbType.VarChar, school, 63);
                    Put(update, "@next", SqlDbType.BigInt, next);
                    Put(update, "@evidence", SqlDbType.UniqueIdentifier, evidenceId);
                    Put(update, "@before", SqlDbType.Binary, root.Version, 8);
                    Put(update, "@old", SqlDbType.BigInt, root.Requirement);
                    afterSchool = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                        ?? throw new InvalidOperationException("School changed during source application.");
                }
                using (var audit = Command(c, t, """
                    INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,
                        Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
                    VALUES(@id,@issuer,@subject,@user,'ApplySourceChange',@schoolName,@before,@after,@reason,@receipt,@now)
                    """))
                {
                    Put(audit, "@id", SqlDbType.UniqueIdentifier, Guid.NewGuid());
                    Put(audit, "@issuer", SqlDbType.NVarChar, observed.Actor.Issuer, -1);
                    Put(audit, "@subject", SqlDbType.UniqueIdentifier, observed.Actor.Subject);
                    Put(audit, "@user", SqlDbType.NVarChar, observed.Actor.LegacyUserKey, -1);
                    Put(audit, "@schoolName", SqlDbType.VarChar, period.Name + "/schoolVerifications/" + school, 256);
                    Put(audit, "@before", SqlDbType.Binary, root.Version, 8);
                    Put(audit, "@after", SqlDbType.Binary, afterSchool, 8);
                    Put(audit, "@reason", SqlDbType.NVarChar, JsonSerializer.Serialize(new
                    {
                        sourceSystem, sourceBatchId, receiptId, beforeRequirementRevision = root.Requirement,
                        afterRequirementRevision = next, affectedChecks = group.Select(x => x.Name).ToArray()
                    }), -1);
                    Put(audit, "@receipt", SqlDbType.UniqueIdentifier, receiptId);
                    Put(audit, "@now", SqlDbType.DateTime2, now.UtcDateTime);
                    await audit.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            using (var count = Command(c, t, "SELECT COUNT(*) FROM verification.SourceChangePair WHERE ReceiptId=@receipt"))
            {
                Put(count, "@receipt", SqlDbType.UniqueIdentifier, receiptId);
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
    private static async Task<School?> ReadSchool(SqlConnection c, SqlTransaction t, string period, string school,
        CancellationToken ct)
    {
        using var query = Command(c, t, """
            SELECT RequirementRevision,HasSubmittedSignature,CurrentApplicabilityRevision,
                CurrentSignatureEvidenceId,Version FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK)
            WHERE PeriodId=@period AND SchoolId=@school
            """);
        Put(query, "@period", SqlDbType.VarChar, period, 63);
        Put(query, "@school", SqlDbType.VarChar, school, 63);
        await using var r = await query.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new(r.GetInt64(0), r.IsDBNull(1) ? null : r.GetBoolean(1),
            r.IsDBNull(2) ? null : r.GetInt64(2), r.IsDBNull(3) ? null : r.GetGuid(3), (byte[])r[4]) : null;
    }

    private static async Task<bool> SubmissionConsistent(SqlConnection c, SqlTransaction t, string period,
        string school, School root, CancellationToken ct)
    {
        using var query = Command(c, t, root.HasSubmitted == true ? """
            SELECT COUNT(*) FROM verification.SchoolSignatureEvidence e
            JOIN verification.SignatureSubmission n ON n.PeriodId=e.PeriodId AND n.SchoolId=e.SchoolId
                AND n.SubmissionId=e.EvidenceId
            WHERE e.PeriodId=@period AND e.SchoolId=@school AND e.EvidenceId=@evidence
              AND e.ObservedRequirementRevision=@revision AND e.SubmittedRequirementRevision=@revision
            """ : """
            SELECT COUNT(*) FROM verification.SchoolSignatureEvidence
            WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL
            """);
        Put(query, "@period", SqlDbType.VarChar, period, 63);
        Put(query, "@school", SqlDbType.VarChar, school, 63);
        if (root.HasSubmitted == true)
        {
            if (root.Evidence is null) return false;
            var resourceName = $"verificationPeriods/{period}/schoolVerifications/{school}";
            if (!VerificationResourceName.TryParse(resourceName, out var resource)) return false;
            var pending = await SqlSourceChangeRecheckAuthorization.FindAsync(c, t, resource!, root.Requirement,
                root.Evidence.Value, ct);
            if (pending is not null) return true;
            Put(query, "@evidence", SqlDbType.UniqueIdentifier, root.Evidence.Value);
            Put(query, "@revision", SqlDbType.BigInt, root.Requirement);
        }
        return (int)(await query.ExecuteScalarAsync(ct))! == (root.HasSubmitted == true ? 1 : 0);
    }

    private static async Task<(byte[] Before, byte[] After)?> ChangeCheck(SqlConnection c, SqlTransaction t,
        VerificationResourceName check, ValidatedSourceChangePair pair, CancellationToken ct)
    {
        using var query = Command(c, t, """
            SELECT r.Version,f.State FROM verification.ReportCheck r WITH(XLOCK,HOLDLOCK)
            JOIN verification.ReportConfig f ON f.PeriodId=r.PeriodId AND f.ReportId=r.ReportId AND f.Stage='first'
            WHERE r.PeriodId=@period AND r.SchoolId=@school AND r.CheckId=@check
              AND r.DataRevision COLLATE Latin1_General_100_BIN2=@old
            """);
        Put(query, "@period", SqlDbType.VarChar, check.Period, 63);
        Put(query, "@school", SqlDbType.VarChar, check.School!, 63);
        Put(query, "@check", SqlDbType.VarChar, check.Check!, 63);
        Put(query, "@old", SqlDbType.NVarChar, pair.PreviousDataRevision, -1);
        byte[] before; string state;
        await using (var reader = await query.ExecuteReaderAsync(ct))
        {
            if (!await reader.ReadAsync(ct)) return null;
            before = (byte[])reader[0]; state = reader.GetString(1);
        }
        if (state != "OPEN") return null;
        using var update = Command(c, t, """
            UPDATE verification.ReportCheck
            SET DataRevision=@next,State='PENDING',CurrentResponseRevision=NULL
            OUTPUT INSERTED.Version
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND Version=@before
              AND DataRevision COLLATE Latin1_General_100_BIN2=@old
            """);
        Put(update, "@period", SqlDbType.VarChar, check.Period, 63);
        Put(update, "@school", SqlDbType.VarChar, check.School!, 63);
        Put(update, "@check", SqlDbType.VarChar, check.Check!, 63);
        Put(update, "@next", SqlDbType.NVarChar, pair.NewDataRevision, -1);
        Put(update, "@before", SqlDbType.Binary, before, 8);
        Put(update, "@old", SqlDbType.NVarChar, pair.PreviousDataRevision, -1);
        return await update.ExecuteScalarAsync(ct) is byte[] after ? (before, after) : null;
    }

    private static async Task<(Guid Id, byte[] PayloadHash, byte[] EvidenceHash, int PairCount)?> Receipt(
        SqlConnection c, SqlTransaction t, string system, string batch, CancellationToken ct)
    {
        using var query = Command(c, t, """
            SELECT ReceiptId,PayloadHash,SourceEvidenceHash,ExpectedPairCount
            FROM verification.SourceChangeReceipt WITH(UPDLOCK,HOLDLOCK)
            WHERE SourceSystem=@system AND SourceBatchId=@batch
            """);
        Put(query, "@system", SqlDbType.NVarChar, system, 128);
        Put(query, "@batch", SqlDbType.NVarChar, batch, 256);
        await using var r = await query.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? (r.GetGuid(0), (byte[])r[1], (byte[])r[2], r.GetInt32(3)) : null;
    }

    private static async Task<DateTimeOffset> Now(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = Command(c, t, "SELECT SYSUTCDATETIME()");
        return new(DateTime.SpecifyKind((DateTime)(await command.ExecuteScalarAsync(ct))!, DateTimeKind.Utc));
    }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, string sql) => new(sql, c, t);
    private static void Put(SqlCommand command, string name, SqlDbType type, object value, int? size = null)
    {
        var parameter = size is { } length ? command.Parameters.Add(name, type, length) : command.Parameters.Add(name, type);
        parameter.Value = value;
    }
}
