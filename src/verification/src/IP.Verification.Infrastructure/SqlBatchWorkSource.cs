using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlBatchWorkSource(IsolatedSqlDatabase database) : IBatchWorkSource
{
    public async Task<BatchWorkPage> ReadAsync(BatchWorkCursor? after, int limit, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (limit <= 0 || after is not null && new[] { after.Period, after.School, after.Operation }.Any(x => string.IsNullOrEmpty(x) || x.Length > 63))
            throw new ArgumentException("A positive scan limit and valid internal position are required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            var keys = new List<BatchWorkCursor>();
            // Discovery is only a hint. Dispose this reader before acquiring school locks,
            // then validate each complete journal under the same fence used by all writers.
            using (var query = new SqlCommand("""
                SELECT TOP(@limit) o.PeriodId,o.SchoolId,o.OperationId
                FROM verification.BatchRespondOperation o
                WHERE o.State='RUNNING' AND EXISTS(
                    SELECT 1 FROM verification.BatchRespondItem i
                    WHERE i.PeriodId=o.PeriodId AND i.SchoolId=o.SchoolId AND i.OperationId=o.OperationId AND i.State='PENDING')
                  AND (@period IS NULL
                    OR o.PeriodId COLLATE Latin1_General_100_BIN2>@period COLLATE Latin1_General_100_BIN2
                    OR (o.PeriodId COLLATE Latin1_General_100_BIN2=@period COLLATE Latin1_General_100_BIN2
                      AND o.SchoolId COLLATE Latin1_General_100_BIN2>@school COLLATE Latin1_General_100_BIN2)
                    OR (o.PeriodId COLLATE Latin1_General_100_BIN2=@period COLLATE Latin1_General_100_BIN2
                      AND o.SchoolId COLLATE Latin1_General_100_BIN2=@school COLLATE Latin1_General_100_BIN2
                      AND o.OperationId COLLATE Latin1_General_100_BIN2>@operation COLLATE Latin1_General_100_BIN2))
                ORDER BY o.PeriodId COLLATE Latin1_General_100_BIN2,o.SchoolId COLLATE Latin1_General_100_BIN2,o.OperationId COLLATE Latin1_General_100_BIN2
                """, c))
            {
                query.Parameters.Add("@limit", SqlDbType.Int).Value = limit;
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = (object?)after?.Period ?? DBNull.Value;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = (object?)after?.School ?? DBNull.Value;
                query.Parameters.Add("@operation", SqlDbType.VarChar, 63).Value = (object?)after?.Operation ?? DBNull.Value;
                await using var reader = await query.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken)) keys.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
            }
            var candidates = new List<BatchWorkCandidate>();
            var unavailable = 0;
            foreach (var key in keys)
            {
                var name = $"verificationPeriods/{key.Period}/schoolVerifications/{key.School}/operations/{key.Operation}";
                if (!VerificationOperationName.TryParse(name, out var parsed)) { unavailable++; continue; }
                await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
                var exists = await SqlBatchRespondRepository.School(c, t, parsed!.Parent, false, cancellationToken);
                var read = await SqlBatchRespondRepository.ReadLocked(c, t, parsed, exists, cancellationToken);
                if (read.Status == BatchJournalReadStatus.DataUnavailable) unavailable++;
                else if (read.Status == BatchJournalReadStatus.Found && read.Operation!.State == BatchOperationState.Running
                    && read.Operation.Journal.Items.Any(x => x.State == BatchItemState.Pending))
                    candidates.Add(new(name, read.Operation.Journal.Actor));
                await t.CommitAsync(cancellationToken);
            }
            return new(candidates, keys.Count == limit ? keys[^1] : null, unavailable);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
