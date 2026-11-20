using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlVerificationSummaryReadRepository(IsolatedSqlDatabase database) : IVerificationSummaryReadRepository
{
    public async Task<VerificationSummaryReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null || school.Check is not null)
            throw new ArgumentException("A canonical school verification name is required.");
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var snapshot = await new SqlVerificationSummarySnapshotReader(c, t).ReadAsync(school, false, cancellationToken);
            await t.CommitAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return snapshot;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            // Availability only; target/integrity/programming faults are not absence. No implicit retry.
            throw new VerificationPersistenceUnavailableException();
        }
    }

}
