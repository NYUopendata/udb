using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Isolated SQL only. No API registration or source-change write is enabled by this reader.
public sealed class SqlSourceChangeCurrentRepository(IsolatedSqlDatabase database) : ISourceChangeCurrentRepository
{
    public async Task<SourceChangeCurrentSnapshot?> ReadAsync(string parent, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(parent, out var period) || period!.School is not null)
            throw new ArgumentException("A canonical verification period is required.", nameof(parent));
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var result = await new SqlSourceChangeCurrentReader(connection, transaction).ReadAsync(period, cancellationToken);
            if (result is null) return null;
            cancellationToken.ThrowIfCancellationRequested();
            await transaction.CommitAsync(cancellationToken);
            return result;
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
}
