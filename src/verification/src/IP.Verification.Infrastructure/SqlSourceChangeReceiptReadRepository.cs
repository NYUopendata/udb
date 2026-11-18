using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Isolated SQL reconciliation only. This read has no source-system dependency or public route.
public sealed class SqlSourceChangeReceiptReadRepository(IsolatedSqlDatabase database)
{
    public async Task<SourceChangeReceiptLookupResult> ReadAsync(string sourceSystem, string sourceBatchId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sourceSystem) || sourceSystem.Length > 128
            || string.IsNullOrWhiteSpace(sourceBatchId) || sourceBatchId.Length > 256)
            throw new ArgumentException("A source system and batch ID are required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using var query = new SqlCommand("""
                SELECT r.ReceiptId,r.PayloadHash,r.SourceEvidenceHash,r.ExpectedPairCount,r.AppliedAtUtc,
                    (SELECT COUNT(*) FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId),
                    (SELECT COUNT(*) FROM (SELECT DISTINCT p.PeriodId,p.SchoolId
                        FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId) schools),
                    (SELECT COUNT(*) FROM (SELECT DISTINCT p.PeriodId,p.SchoolId
                        FROM verification.SourceChangePair p WHERE p.ReceiptId=r.ReceiptId) schools
                        JOIN verification.AuditEvent a ON a.Operation='ApplySourceChange'
                            AND a.ResourceName=CONCAT('verificationPeriods/',schools.PeriodId,
                                '/schoolVerifications/',schools.SchoolId)
                            AND a.RequestId=r.ReceiptId AND a.OccurredAtUtc=r.AppliedAtUtc
                            AND JSON_VALUE(a.Reason,'$.receiptId')=CONVERT(nvarchar(36),r.ReceiptId))
                FROM verification.SourceChangeReceipt r
                WHERE r.SourceSystem=@system AND r.SourceBatchId=@batch
                """, c, t);
            query.Parameters.Add("@system", SqlDbType.NVarChar, 128).Value = sourceSystem;
            query.Parameters.Add("@batch", SqlDbType.NVarChar, 256).Value = sourceBatchId;
            await using var rows = await query.ExecuteReaderAsync(cancellationToken);
            if (!await rows.ReadAsync(cancellationToken)) return new(SourceChangeReceiptLookupStatus.NotFound);
            var id = rows.GetGuid(0); var payload = (byte[])rows[1]; var source = (byte[])rows[2];
            var expected = rows.GetInt32(3); var applied = new DateTimeOffset(DateTime.SpecifyKind(rows.GetDateTime(4), DateTimeKind.Utc));
            var valid = id != Guid.Empty && payload.Length == 32 && payload.Any(value => value != 0)
                && source.Length == 32 && source.Any(value => value != 0)
                && expected > 0 && expected == rows.GetInt32(5)
                && rows.GetInt32(6) > 0 && rows.GetInt32(6) == rows.GetInt32(7);
            await rows.DisposeAsync();
            if (!valid) return new(SourceChangeReceiptLookupStatus.DataUnavailable);
            await t.CommitAsync(cancellationToken);
            return new(SourceChangeReceiptLookupStatus.Found, id, expected,
                Convert.ToHexString(payload), Convert.ToHexString(source), applied);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
