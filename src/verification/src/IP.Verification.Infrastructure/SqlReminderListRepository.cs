using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReminderListRepository(IsolatedSqlDatabase database) : IReminderListRepository
{
    public async Task<ReminderListRead> ReadAsync(string parent, ReminderListWindow window, CancellationToken cancellationToken)
    {
        if (!VerificationResourceName.TryParse(parent, out var school) || school!.School is null
            || school.Check is not null || window is null || window.Limit is < 1 or > 200
            || window.Upper is not null && !window.Upper.IsValid()
            || window.After is not null && (!window.After.IsValid() || window.Upper is null))
            throw new ArgumentException("A canonical bounded reminder list is required.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var root = new SqlCommand("""
                SELECT 1 FROM verification.SchoolVerification WITH(HOLDLOCK)
                WHERE PeriodId=@period AND SchoolId=@school
                """, connection, transaction))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                if (await root.ExecuteScalarAsync(cancellationToken) is null) return new(ReminderListReadStatus.NotFound);
            }
            var ids = new List<ReminderPosition>();
            using (var query = new SqlCommand("""
                SELECT TOP(@limit) ReminderId,CreatedAtUtc
                FROM verification.ReminderRequest WITH(HOLDLOCK)
                WHERE PeriodId=@period AND SchoolId=@school
                  AND (@upperTime IS NULL OR CreatedAtUtc<@upperTime
                    OR (CreatedAtUtc=@upperTime AND CONVERT(char(36),ReminderId) COLLATE Latin1_General_100_BIN2
                        <=CONVERT(char(36),@upperId) COLLATE Latin1_General_100_BIN2))
                  AND (@afterTime IS NULL OR CreatedAtUtc<@afterTime
                    OR (CreatedAtUtc=@afterTime AND CONVERT(char(36),ReminderId) COLLATE Latin1_General_100_BIN2
                        <CONVERT(char(36),@afterId) COLLATE Latin1_General_100_BIN2))
                ORDER BY CreatedAtUtc DESC,CONVERT(char(36),ReminderId) COLLATE Latin1_General_100_BIN2 DESC
                """, connection, transaction))
            {
                query.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                query.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                query.Parameters.Add("@limit", SqlDbType.Int).Value = window.Limit + 1;
                query.Parameters.Add("@upperTime", SqlDbType.DateTime2).Value =
                    window.Upper is null ? DBNull.Value : window.Upper.CreateTime.UtcDateTime;
                query.Parameters.Add("@upperId", SqlDbType.UniqueIdentifier).Value = window.Upper?.ReminderId ?? Guid.Empty;
                query.Parameters.Add("@afterTime", SqlDbType.DateTime2).Value =
                    window.After is null ? DBNull.Value : window.After.CreateTime.UtcDateTime;
                query.Parameters.Add("@afterId", SqlDbType.UniqueIdentifier).Value = window.After?.ReminderId ?? Guid.Empty;
                await using var rows = await query.ExecuteReaderAsync(cancellationToken);
                while (await rows.ReadAsync(cancellationToken))
                    ids.Add(new(new DateTimeOffset(DateTime.SpecifyKind(rows.GetDateTime(1), DateTimeKind.Utc)), rows.GetGuid(0)));
            }
            var upper = window.Upper ?? ids.FirstOrDefault();
            var hasMore = ids.Count > window.Limit;
            var facts = new List<ReminderStatusFact>();
            var reader = new SqlReminderStatusReader(connection, transaction);
            foreach (var position in ids.Take(window.Limit))
            {
                var fact = await reader.ReadAsync(school, position.ReminderId, cancellationToken);
                if (fact is null || fact.CreatedAt != position.CreateTime)
                    return new(ReminderListReadStatus.DataUnavailable);
                facts.Add(fact);
            }
            await transaction.CommitAsync(cancellationToken);
            return new(ReminderListReadStatus.Found, new(parent, upper, facts.AsReadOnly(), hasMore));
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

}
