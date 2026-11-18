using System.Data;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportConfigUpdateRepository(IsolatedSqlDatabase database) : IReportConfigUpdateRepository
{
    public async Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor, ReportConfigUpdateWrite request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(actor); ArgumentNullException.ThrowIfNull(request);
        if (!ReportConfigName.TryParse(request.Name, out var name)) throw new ArgumentException("A canonical configuration name is required.");
        var before = SqlReportConfigRepository.ParseETag(request.ETag);
        if (actor.Subject == Guid.Empty || string.IsNullOrWhiteSpace(actor.Issuer) || string.IsNullOrWhiteSpace(actor.LegacyUserKey)
            || (request.ExpectedReportId is not null && !ReportConfigName.TryParse("verificationPeriods/validation/reportConfigs/" + request.ExpectedReportId, out _))
            || (request.ExpectedSection is not null && request.ExpectedSection is not ("first" or "second")))
            throw new ArgumentException("Invalid update request or audit identity.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            // Locate the immutable stage outside the transaction, then revalidate under the config lock.
            var binding = await SqlReportConfigRepository.Read(connection, null, name!, false, cancellationToken);
            if (binding is null) return new(ConfigUpdateStatus.NotFound);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Shared stage lock first, then exclusive config lock: same order as Close and school writes.
            using (var stage = new SqlCommand("SET XACT_ABORT ON; SELECT Stage FROM verification.VerificationStage WHERE PeriodId=@period AND Stage=@stage", connection, transaction))
            {
                stage.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
                stage.Parameters.Add("@stage", SqlDbType.VarChar, 6).Value = binding.Stage;
                if (await stage.ExecuteScalarAsync(cancellationToken) is not string) return new(ConfigUpdateStatus.NotFound);
            }
            var current = await SqlReportConfigRepository.Read(connection, transaction, name!, true, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (current is null) return new(ConfigUpdateStatus.NotFound);
            if (current.Stage != binding.Stage || current.ReportId != binding.ReportId || current.ETag != request.ETag)
                return new(ConfigUpdateStatus.VersionConflict);
            if ((request.ExpectedReportId is not null && request.ExpectedReportId != current.ReportId)
                || (request.ExpectedSection is not null && request.ExpectedSection != current.Stage))
                return new(ConfigUpdateStatus.ImmutableConflict);
            // Existence, version and binding remain preconditions for a no-op. No UPDATE/audit/time advance.
            if (request.DisplayOrder is null || request.DisplayOrder == current.DisplayOrder)
                return new(ConfigUpdateStatus.Unchanged, current);
            DateTime now;
            using (var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction))
                now = DateTime.SpecifyKind((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!, DateTimeKind.Utc);
            byte[] after;
            using (var update = new SqlCommand("""
                UPDATE verification.ReportConfig SET DisplayOrder=@order,UpdatedAtUtc=@now
                OUTPUT INSERTED.Version WHERE PeriodId=@period AND ConfigId=@config AND Version=@before
                """, connection, transaction))
            {
                update.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = name!.Period;
                update.Parameters.Add("@config", SqlDbType.VarChar, 63).Value = name.Config;
                update.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
                update.Parameters.Add("@order", SqlDbType.Int).Value = request.DisplayOrder.Value;
                update.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
                after = await update.ExecuteScalarAsync(cancellationToken) as byte[]
                    ?? throw new InvalidOperationException("Configuration changed during persistence.");
            }
            using (var audit = new SqlCommand("""
                INSERT verification.AuditEvent(AuditId,ActorIssuer,ActorSubject,LegacyUserKey,Operation,ResourceName,BeforeVersion,AfterVersion,Reason,RequestId,OccurredAtUtc)
                VALUES(@audit,@issuer,@subject,@user,'UpdateReportConfig',@name,@before,@after,@reason,@trace,@now)
                """, connection, transaction))
            {
                audit.Parameters.Add("@audit", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
                audit.Parameters.Add("@issuer", SqlDbType.NVarChar, -1).Value = actor.Issuer;
                audit.Parameters.Add("@subject", SqlDbType.UniqueIdentifier).Value = actor.Subject;
                audit.Parameters.Add("@user", SqlDbType.NVarChar, -1).Value = actor.LegacyUserKey;
                audit.Parameters.Add("@name", SqlDbType.VarChar, 256).Value = name!.Name;
                audit.Parameters.Add("@before", SqlDbType.Binary, 8).Value = before;
                audit.Parameters.Add("@after", SqlDbType.Binary, 8).Value = after;
                audit.Parameters.Add("@reason", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(new { oldDisplayOrder = current.DisplayOrder, newDisplayOrder = request.DisplayOrder.Value });
                audit.Parameters.Add("@trace", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid();
                audit.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
                await audit.ExecuteNonQueryAsync(cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
            // Known success survives late cancellation; an ambiguous commit must be reconciled by Get/ETag.
            return new(ConfigUpdateStatus.Updated, current with
            { DisplayOrder = request.DisplayOrder, ETag = SqlReportConfigRepository.ETag(after), UpdateTime = new DateTimeOffset(now) });
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            // No blind retry and no classification of integrity/programming/guard failures as availability.
            throw new VerificationPersistenceUnavailableException();
        }
    }
}
