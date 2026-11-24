using System.Data;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// One serializable snapshot of the school's complete current assignment on the legacy tables.
public sealed class LegacyConsolidatedSummaryReadRepository(LegacyConsolidatedSqlDatabase database) : IVerificationSummaryReadRepository
{
    public async Task<VerificationSummaryReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var snapshot = await new LegacySummarySnapshotReader(connection, transaction).ReadAsync(schoolName, false, cancellationToken);
        if (snapshot is null) return null;
        await transaction.CommitAsync(cancellationToken);
        return snapshot;
    }
}
