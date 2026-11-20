using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReminderStatusRepository(IsolatedSqlDatabase database) : IReminderStatusRepository
{
    public async Task<ReminderStatusFact?> ReadAsync(string schoolName, Guid reminderId, CancellationToken cancellationToken)
    {
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null
            || school.Check is not null || reminderId == Guid.Empty)
            throw new ArgumentException("A canonical reminder scope is required.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var result = await new SqlReminderStatusReader(connection, transaction).ReadAsync(school, reminderId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

}
