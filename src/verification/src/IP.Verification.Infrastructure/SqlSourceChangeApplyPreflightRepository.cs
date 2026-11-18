using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Isolated SQL preparation only. The selected pairs are not a write authorization:
// the eventual writer must call SelectWithinTransactionAsync and commit its changes
// while holding that same serializable transaction.
public sealed class SqlSourceChangeApplyPreflightRepository(IsolatedSqlDatabase database)
{
    public async Task<IReadOnlyList<ValidatedSourceChangePair>?> SelectAsync(string parentName,
        IReadOnlyList<SourceChangeCandidate> changes, int expectedPairCount, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(parentName, out var period) || period!.School is not null)
            throw new ArgumentException("A canonical verification period is required.", nameof(parentName));
        ArgumentNullException.ThrowIfNull(changes);
        var copied = changes.ToArray();
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var selected = await SelectWithinTransactionAsync(connection, transaction, period, copied,
                expectedPairCount, cancellationToken);
            if (selected is null) return null;
            cancellationToken.ThrowIfCancellationRequested();
            await transaction.CommitAsync(cancellationToken);
            return selected;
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

    internal static async Task<IReadOnlyList<ValidatedSourceChangePair>?> SelectWithinTransactionAsync(
        SqlConnection connection, SqlTransaction transaction, VerificationResourceName period,
        IReadOnlyList<SourceChangeCandidate> changes, int expectedPairCount, CancellationToken cancellationToken)
    {
        if (transaction.IsolationLevel != IsolationLevel.Serializable)
            throw new ArgumentException("Source-change preflight requires a serializable transaction.", nameof(transaction));
        var current = await SqlSourceChangeCurrentRepository.ReadWithinTransactionAsync(connection, transaction,
            period, cancellationToken);
        return current is null ? null : SourceChangePairValidation.CopyValidated(period.Name,
            current.Checks, changes, expectedPairCount);
    }
}
