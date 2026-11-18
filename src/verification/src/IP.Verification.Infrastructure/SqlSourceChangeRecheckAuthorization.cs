using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Source receipts reopen only the exact changed checks. They are never administrator unlock grants.
internal static class SqlSourceChangeRecheckAuthorization
{
    private const string Change = "native-source-change-v1:";
    private const string Check = "native-source-check-v1:";

    internal static async Task<Guid?> FindAsync(SqlConnection c, SqlTransaction t, VerificationResourceName resource,
        long requirement, Guid evidenceId, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            SELECT ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,
                VerifiedAtUtc,SourceRevision
            FROM verification.SchoolSignatureEvidence
            WHERE PeriodId=@period AND SchoolId=@school AND EvidenceId=@evidence
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidenceId;
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        var observation = new SignatureEvidenceObservation(
            $"verificationPeriods/{resource.Period}/schoolVerifications/{resource.School}", evidenceId,
            reader.GetInt64(0), reader.IsDBNull(1) ? null : reader.GetInt64(1),
            reader.IsDBNull(2) ? null : reader.GetString(2),
            Utc(reader.GetDateTime(3)), reader.GetString(4));
        await reader.DisposeAsync();
        if (observation.ObservedRequirementRevision != requirement || !VerificationTarget.TryParse(observation.SchoolName, out var school)) return null;
        using (var history = new SqlCommand("""
            SELECT COUNT(*) FROM verification.SignatureSubmission
            WHERE PeriodId=@period AND SchoolId=@school
            """, c, t))
        {
            history.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
            history.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
            if ((int)(await history.ExecuteScalarAsync(ct))! == 0) return null;
        }
        return await VerifyPendingAsync(c, t, observation, school!, resource.Check, ct);
    }

    // A null check is school-level reseal or progress confirmation; a check ID requires exact pair membership.
    internal static async Task<Guid?> VerifyPendingAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, string? checkId, CancellationToken ct)
    {
        if (observation.SubmittedRequirementRevision is not null || observation.SubmissionReference is not null) return null;
        var source = observation.SourceRevision;
        var initial = source.StartsWith(Change, StringComparison.Ordinal);
        var later = source.StartsWith(Check, StringComparison.Ordinal);
        if (!initial && !later) return null;
        var parts = source[(initial ? Change : Check).Length..].Split(':');
        if (parts.Length != (initial ? 1 : 2) || !Guid.TryParseExact(parts[0], "N", out var receipt) || receipt == Guid.Empty
            || later && (!Guid.TryParseExact(parts[1], "N", out var auditId) || auditId == Guid.Empty)) return null;
        using var cmd = new SqlCommand("""
            SELECT r.SourceEvidenceHash,r.ExpectedPairCount,r.AppliedAtUtc,
                (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId),
                (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId
                    AND p.PeriodId=@period AND p.SchoolId=@school),
                (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId
                    AND p.PeriodId=@period AND p.SchoolId=@school
                    AND p.AfterRequirementRevision<=@sourceRequirement),
                (SELECT COUNT(*) FROM verification.AuditEvent a WHERE a.Operation='ApplySourceChange'
                    AND a.ResourceName=@schoolName AND a.RequestId=r.ReceiptId
                    AND a.OccurredAtUtc=r.AppliedAtUtc AND JSON_VALUE(a.Reason,'$.receiptId')=@receiptText)
            FROM verification.SourceChangeReceipt r WHERE r.ReceiptId=@receipt
            """, c, t);
        cmd.Parameters.Add("@receipt", SqlDbType.UniqueIdentifier).Value = receipt;
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@schoolName", SqlDbType.VarChar, 256).Value = school.Name;
        cmd.Parameters.Add("@sourceRequirement", SqlDbType.BigInt).Value = observation.ObservedRequirementRevision;
        cmd.Parameters.Add("@receiptText", SqlDbType.NVarChar, 36).Value = receipt.ToString("D");
        await using var rows = await cmd.ExecuteReaderAsync(ct);
        if (!await rows.ReadAsync(ct)) return null;
        var applied = Utc(rows.GetDateTime(2));
        var valid = ((byte[])rows[0]).Any(value => value != 0) && rows.GetInt32(1) > 0
            && rows.GetInt32(1) == rows.GetInt32(3) && rows.GetInt32(4) > 0
            && rows.GetInt32(4) == rows.GetInt32(5) && rows.GetInt32(6) == 1
            && (initial ? observation.VerifiedAt == applied : observation.VerifiedAt >= applied);
        await rows.DisposeAsync();
        if (!valid) return null;
        if (later)
        {
            var auditCheck = await VerifyCheckAuditAsync(c, t, observation, school, parts[1], ct);
            if (auditCheck is null || !await IsChangedCheckAsync(c, t, school, auditCheck,
                observation.ObservedRequirementRevision, ct)) return null;
        }
        if (checkId is not null && !await IsChangedCheckAsync(c, t, school, checkId,
            observation.ObservedRequirementRevision, ct)) return null;
        return receipt;
    }

    private static async Task<bool> IsChangedCheckAsync(SqlConnection c, SqlTransaction t,
        VerificationTarget school, string checkId, long observedRequirement, CancellationToken ct)
    {
        using var cmd = new SqlCommand("""
            SELECT TOP (1) p.NewDataRevision,x.DataRevision,r.SourceEvidenceHash,r.ExpectedPairCount,
                (SELECT COUNT(*) FROM verification.SourceChangePair q WHERE q.ReceiptId=r.ReceiptId),
                (SELECT COUNT(*) FROM verification.AuditEvent a WHERE a.Operation='ApplySourceChange'
                    AND a.ResourceName=@schoolName AND a.RequestId=r.ReceiptId
                    AND a.OccurredAtUtc=r.AppliedAtUtc AND JSON_VALUE(a.Reason,'$.receiptId')=CONVERT(nvarchar(36),r.ReceiptId))
            FROM verification.SourceChangePair p
            JOIN verification.SourceChangeReceipt r ON r.ReceiptId=p.ReceiptId
            JOIN verification.ReportCheck x ON x.PeriodId=p.PeriodId AND x.SchoolId=p.SchoolId AND x.CheckId=p.CheckId
            WHERE p.PeriodId=@period AND p.SchoolId=@school AND p.CheckId=@check
                AND p.AfterRequirementRevision>@signed AND p.AfterRequirementRevision<=@observed
            ORDER BY p.AfterRequirementRevision DESC
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = checkId;
        cmd.Parameters.Add("@schoolName", SqlDbType.VarChar, 256).Value = school.Name;
        cmd.Parameters.Add("@observed", SqlDbType.BigInt).Value = observedRequirement;
        using (var latest = new SqlCommand("""
            SELECT MAX(RequirementRevision) FROM verification.SignatureSubmission
            WHERE PeriodId=@period AND SchoolId=@school
            """, c, t))
        {
            latest.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            latest.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            var signed = await latest.ExecuteScalarAsync(ct);
            if (signed is null or DBNull) return false;
            cmd.Parameters.Add("@signed", SqlDbType.BigInt).Value = signed;
        }
        await using var rows = await cmd.ExecuteReaderAsync(ct);
        return await rows.ReadAsync(ct) && string.Equals(rows.GetString(0), rows.GetString(1), StringComparison.Ordinal)
            && ((byte[])rows[2]).Any(value => value != 0) && rows.GetInt32(3) > 0
            && rows.GetInt32(3) == rows.GetInt32(4) && rows.GetInt32(5) == 1;
    }

    private static async Task<string?> VerifyCheckAuditAsync(SqlConnection c, SqlTransaction t,
        SignatureEvidenceObservation observation, VerificationTarget school, string auditText, CancellationToken ct)
    {
        if (!Guid.TryParseExact(auditText, "N", out var audit)) return null;
        using var cmd = new SqlCommand("""
            SELECT a.Operation,a.ResourceName,a.Reason,a.OccurredAtUtc,a.AfterVersion,
                x.Version,x.CheckId,e.ObservedRequirementRevision,e.SubmittedRequirementRevision,
                e.SubmissionReference,e.VerifiedAtUtc,e.SourceRevision
            FROM verification.AuditEvent a
            JOIN verification.ReportCheck x ON a.ResourceName=CONCAT('verificationPeriods/',x.PeriodId,
                '/schoolVerifications/',x.SchoolId,'/reportChecks/',x.CheckId)
            JOIN verification.SchoolSignatureEvidence e ON e.PeriodId=x.PeriodId AND e.SchoolId=x.SchoolId
            WHERE a.AuditId=@audit AND x.PeriodId=@period AND x.SchoolId=@school AND e.EvidenceId=@evidence
            """, c, t);
        cmd.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = audit;
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = observation.EvidenceId;
        await using var rows = await cmd.ExecuteReaderAsync(ct);
        if (!await rows.ReadAsync(ct)) return null;
        if (rows.GetString(0) is not ("RespondReportCheck" or "WithdrawReportCheck")
            || rows.GetString(1) != school.Name + "/reportChecks/" + rows.GetString(6)
            || rows.IsDBNull(2) || Utc(rows.GetDateTime(3)) != observation.VerifiedAt
            || !CryptographicOperations.FixedTimeEquals((byte[])rows[4], (byte[])rows[5])
            || rows.GetInt64(7) != observation.ObservedRequirementRevision || !rows.IsDBNull(8) || !rows.IsDBNull(9)
            || Utc(rows.GetDateTime(10)) != observation.VerifiedAt || rows.GetString(11) != observation.SourceRevision)
            return null;
        try
        {
            using var json = JsonDocument.Parse(rows.GetString(2));
            return json.RootElement.TryGetProperty("beforeRequirementRevision", out var before)
                && json.RootElement.TryGetProperty("afterRequirementRevision", out var after)
                && before.GetInt64() == observation.ObservedRequirementRevision - 1
                && after.GetInt64() == observation.ObservedRequirementRevision ? rows.GetString(6) : null;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException) { return null; }
    }

    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
