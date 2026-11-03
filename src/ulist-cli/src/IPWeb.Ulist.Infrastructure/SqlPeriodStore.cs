using System.Data;
using IPWeb.Ulist.Application;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>補建缺少的期間；檢查、SEQ_RPT配號與新增使用同一交易，不依賴批次ledger。</summary>
public sealed class SqlPeriodStore(string connectionString) : IPeriodStore
{
    public async Task<PeriodCreateResult> CreateAsync(PeriodCreateRequest request, CancellationToken cancellationToken = default)
    {
        request.Validate();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var commitAttempted = false;
        try
        {
            // The legacy unique index includes key/serial and cannot prevent duplicate year/semester.
            // UPDLOCK/HOLDLOCK also protects the missing ranges from other SQL writers until commit.
            var changes = new List<PeriodChange>();
            await using (var query = new SqlCommand("""
                SELECT P.SEMESTER,P.PERIOD_KEY,P.ACTIVE,
                    (SELECT COUNT_BIG(*) FROM dbo.SYS_B_PERIOD X WHERE X.PERIOD_KEY=P.PERIOD_KEY) AS KEY_COUNT
                FROM dbo.SYS_B_PERIOD P WITH (UPDLOCK,HOLDLOCK)
                WHERE P.[YEAR]=@year AND (@semester IS NULL OR P.SEMESTER=@semester)
                ORDER BY P.SEMESTER,P.RPT_SEQ;
                """, connection, transaction))
            {
                query.Parameters.Add("@year", SqlDbType.Int).Value = request.Year;
                query.Parameters.Add("@semester", SqlDbType.Int).Value = (object?)request.Semester ?? DBNull.Value;
                var existing = new Dictionary<int, string>();
                await using var reader = await query.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var semester = reader.GetInt32(0);
                    if (!request.Semesters.Contains(semester)) continue;
                    if (!existing.TryAdd(semester, reader.GetString(1))) throw new PeriodConflictException("PeriodAmbiguous");
                    if (reader.GetString(2) != "Y") throw new PeriodConflictException("PeriodInactive");
                    if (reader.GetInt64(3) != 1) throw new PeriodConflictException("PeriodKeyAmbiguous");
                }
                changes.AddRange(request.Semesters.Select(s => new PeriodChange(s, existing.GetValueOrDefault(s),
                    existing.ContainsKey(s) ? "Existing" : "WouldCreate")));
            }
            var missing = changes.Count(p => p.Status == "WouldCreate");
            if (!request.Commit || missing == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new(missing == 0 ? "AlreadyExists" : "Preview", false, connection.Database, request.Year, 0, request.Operator, changes);
            }
            var keys = await new SqlReportKeyAllocator().ReserveAsync(connection, transaction, missing, cancellationToken);
            var index = 0;
            for (var i = 0; i < changes.Count; i++)
            {
                if (changes[i].Status != "WouldCreate") continue;
                var key = keys[index++];
                await using var insert = new SqlCommand("""
                    IF EXISTS (SELECT 1 FROM dbo.SYS_B_PERIOD WITH (UPDLOCK,HOLDLOCK) WHERE PERIOD_KEY=@key)
                        THROW 51051,'PeriodKeyCollision',1;
                    INSERT dbo.SYS_B_PERIOD
                        (PERIOD_KEY,PERIOD_SERIAL_KEY,[YEAR],SEMESTER,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                    VALUES (@key,1,@year,@semester,'Y',CONVERT(varchar(10),GETDATE(),111)+' '+CONVERT(varchar(8),GETDATE(),108),@operator,1);
                    """, connection, transaction);
                insert.Parameters.Add("@key", SqlDbType.VarChar, 12).Value = key;
                insert.Parameters.Add("@year", SqlDbType.Int).Value = request.Year;
                insert.Parameters.Add("@semester", SqlDbType.Int).Value = changes[i].Semester;
                insert.Parameters.Add("@operator", SqlDbType.VarChar, 12).Value = request.Operator;
                await insert.ExecuteNonQueryAsync(cancellationToken);
                changes[i] = new(changes[i].Semester, key, "Created");
            }
            commitAttempted = true;
            await transaction.CommitAsync(cancellationToken);
            return new("Created", true, connection.Database, request.Year, missing, request.Operator, changes);
        }
        catch
        {
            if (transaction.Connection is not null)
                try { await transaction.RollbackAsync(CancellationToken.None); }
                catch (Exception e) when (e is SqlException or InvalidOperationException) { }
            if (commitAttempted) throw new PeriodCommitUnknownException();
            throw;
        }
    }
}
