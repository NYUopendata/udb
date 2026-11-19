using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class LegacyConsolidatedUpdateRepository(LegacyConsolidatedSqlDatabase database) : IReportConfigUpdateRepository
{
    public async Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor, ReportConfigUpdateWrite request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ArgumentNullException.ThrowIfNull(request);
        if (!ReportConfigName.TryParse(request.Name, out var name) ||
            !new LegacyResourceIdentifier().TryDecode(name!.Period, out var period))
            throw new ArgumentException("Canonical configuration name required.");
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || actor.Issuer.Length > 512 ||
            string.IsNullOrWhiteSpace(actor.LegacyUserKey) || actor.LegacyUserKey.Length > 12)
            throw new ArgumentException("Complete audit identity required.");
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        // Same period -> FORM -> LOG order as Create and Close.
        using (var gate = new SqlCommand("SELECT PERIOD_KEY FROM dbo.SYS_B_PERIOD WITH(UPDLOCK,HOLDLOCK) WHERE PERIOD_KEY=@period", connection, transaction))
        {
            gate.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            if (await gate.ExecuteScalarAsync(cancellationToken) is not string actual || actual != period)
                return new(ConfigUpdateStatus.NotFound);
        }
        var reader = new LegacyFormResourceReader();
        var key = await reader.ResolveKeyAsync(connection, transaction, period, name.Config, true, cancellationToken);
        if (key is null) return new(ConfigUpdateStatus.NotFound);
        var current = await reader.ReadAsync(connection, transaction, request.Name, cancellationToken);
        if (current is null) return new(ConfigUpdateStatus.NotFound);
        if (current.ETag != request.ETag) return new(ConfigUpdateStatus.VersionConflict);
        if ((request.ExpectedReportId is not null && current.ReportId != request.ExpectedReportId) ||
            (request.ExpectedSection is not null && current.Stage != request.ExpectedSection))
            return new(ConfigUpdateStatus.ImmutableConflict);
        if (request.DisplayOrder is null || current.DisplayOrder == request.DisplayOrder)
            return new(ConfigUpdateStatus.Unchanged, current);
        var userSerial = await new LegacyAuditUserReader().ReadAsync(connection, transaction, actor.LegacyUserKey, cancellationToken);
        var before = Convert.FromBase64String(current.ETag[1..^1]);
        var serial = await new LegacyFormUpdateWriter().UpdateAsync(connection, transaction, key, before,
            actor, userSerial, request.DisplayOrder.Value, Guid.NewGuid(), cancellationToken);
        if (serial is null) throw new InvalidOperationException("FORM modification serial cannot advance.");
        var updated = await reader.ReadAsync(connection, transaction, request.Name, cancellationToken)
            ?? throw new InvalidOperationException("Updated FORM missing.");
        await transaction.CommitAsync(cancellationToken);
        return new(ConfigUpdateStatus.Updated, updated);
    }
}
