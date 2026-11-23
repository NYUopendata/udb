using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlBatchOperationListRepository(IsolatedSqlDatabase database) : IBatchOperationListRepository
{
    public async Task<BatchOperationListRead> ReadAsync(string parent, BatchOperationWindow window, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationTarget.TryParse(parent, out var scope) || scope!.Kind != VerificationTargetKind.SchoolVerification || window is null || window.Limit <= 0
            || (window.Upper is not null && !window.Upper.IsValidFor(parent))
            || (window.After is not null && (window.Upper is null || !window.After.IsValidFor(parent) || window.After.CompareTo(window.Upper) > 0)))
            throw new ArgumentException("A canonical school and valid bounded operation window are required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // All admissions and item commits take this same school lock exclusively.
            // Keep its read lock across navigation and complete journal validation.
            if (!await SqlBatchRespondRepository.School(c, t, parent, false, cancellationToken)) return new(BatchJournalReadStatus.NotFound);
            var positions = new List<BatchOperationPosition>();
            using (var query = new SqlCommand("""
                SELECT TOP(@take) OperationId,CreatedAtUtc FROM verification.BatchRespondOperation
                WHERE PeriodId=@period AND SchoolId=@school
                  AND (@done IS NULL OR (@done=0 AND State='RUNNING') OR (@done=1 AND State IN('COMPLETED','FAILED')))
                  AND (@upperTime IS NULL OR CreatedAtUtc<@upperTime OR
                    (CreatedAtUtc=@upperTime AND OperationId COLLATE Latin1_General_100_BIN2<=@upperId COLLATE Latin1_General_100_BIN2))
                  AND (@afterTime IS NULL OR CreatedAtUtc<@afterTime OR
                    (CreatedAtUtc=@afterTime AND OperationId COLLATE Latin1_General_100_BIN2<@afterId COLLATE Latin1_General_100_BIN2))
                ORDER BY CreatedAtUtc DESC,OperationId COLLATE Latin1_General_100_BIN2 DESC
                """, c, t))
            {
                query.Parameters.Add("@take", SqlDbType.BigInt).Value = (long)window.Limit + 1;
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = scope.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = scope.School!;
                query.Parameters.Add("@done", SqlDbType.Bit).Value = (object?)window.Done ?? DBNull.Value;
                query.Parameters.Add("@upperTime", SqlDbType.DateTime2).Value = (object?)window.Upper?.CreateTime.UtcDateTime ?? DBNull.Value;
                query.Parameters.Add("@upperId", SqlDbType.VarChar, 63).Value = (object?)window.Upper?.Name.Split('/')[^1] ?? DBNull.Value;
                query.Parameters.Add("@afterTime", SqlDbType.DateTime2).Value = (object?)window.After?.CreateTime.UtcDateTime ?? DBNull.Value;
                query.Parameters.Add("@afterId", SqlDbType.VarChar, 63).Value = (object?)window.After?.Name.Split('/')[^1] ?? DBNull.Value;
                await using var reader = await query.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var name = parent + "/operations/" + reader.GetString(0);
                    if (!VerificationOperationName.TryParse(name, out _)) return new(BatchJournalReadStatus.DataUnavailable);
                    positions.Add(new(SqlReportCheckReadRepository.Utc(reader.GetDateTime(1)), name));
                }
            }
            var operations = new List<BatchOperationSnapshot>();
            foreach (var position in positions)
            {
                VerificationOperationName.TryParse(position.Name, out var name);
                var read = await SqlBatchRespondRepository.ReadLocked(c, t, name!, true, cancellationToken);
                // Validate the lookahead too: corruption is not proof of another usable page.
                if (read.Status != BatchJournalReadStatus.Found || read.Operation!.CreateTime != position.CreateTime
                    || (window.Done is not null && (read.Operation.State != BatchOperationState.Running) != window.Done))
                    return new(BatchJournalReadStatus.DataUnavailable);
                operations.Add(read.Operation);
            }
            var snapshot = new BatchOperationListSnapshot(parent, window.Upper ?? positions.FirstOrDefault(),
                operations.Take(window.Limit).ToArray(), operations.Count > window.Limit);
            await t.CommitAsync(cancellationToken);
            return new(BatchJournalReadStatus.Found, snapshot);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }
}
