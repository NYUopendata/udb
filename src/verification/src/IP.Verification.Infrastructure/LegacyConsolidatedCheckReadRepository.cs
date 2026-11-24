using System.Data;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// One serializable snapshot. Missing assignment evidence is unknown, never a fabricated complete roster.
public sealed class LegacyConsolidatedCheckReadRepository(LegacyConsolidatedSqlDatabase database) : IReportCheckReadRepository
{
    public async Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var state = await new LegacyCheckSnapshotReader(connection, transaction).ReadAsync(name, false, cancellationToken);
        if (state is null) return null;
        await transaction.CommitAsync(cancellationToken);
        return state.Snapshot;
    }
}
