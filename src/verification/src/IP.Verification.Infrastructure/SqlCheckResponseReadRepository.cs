using System.Data;
using System.Globalization;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlCheckResponseReadRepository(IsolatedSqlDatabase database) : ICheckResponseReadRepository
{
    public async Task<CheckResponseReadSnapshot?> ReadAsync(string parent, CheckResponseWindow window, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(parent, out var resource) || resource!.Check is null || !ValidWindow(window))
            throw new ArgumentException("A canonical report check and bounded history query are required.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Preserve response/Close lock order. Window/completion/applicability are not history visibility rules.
            await SqlReportCheckReadRepository.Stage(connection, transaction, resource.Period, cancellationToken);
            var configs = await SqlReportCheckReadRepository.Configs(connection, transaction, resource.Period, cancellationToken);
            using (var root = new SqlCommand("""
                SELECT Version FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school
                """, connection, transaction))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
                if (await root.ExecuteScalarAsync(cancellationToken) is null) return null;
            }
            string report; long lastRevision;
            using (var check = new SqlCommand("""
                SELECT ReportId,ResponseRevision FROM verification.ReportCheck
                WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check
                """, connection, transaction))
            {
                check.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
                check.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
                check.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
                await using var reader = await check.ExecuteReaderAsync(cancellationToken);
                if (!await reader.ReadAsync(cancellationToken)) return null;
                report = reader.GetString(0); lastRevision = reader.GetInt64(1);
            }
            // Only constant SQL fragments are selected here; every identifier/value from the query is a parameter.
            var predicate = window.ExactRevision is not null ? "AND ResponseRevision=@exact" : window.Descending
                ? "AND ResponseRevision<=@upper AND (@after IS NULL OR ResponseRevision<@after)"
                : "AND ResponseRevision<=@upper AND (@after IS NULL OR ResponseRevision>@after)";
            var order = window.Descending ? "DESC" : "ASC";
            using var history = new SqlCommand("""
                SELECT TOP(@limit) ResponseRevision,Comment,DataRevision,ActorIssuer,ActorSubject,LegacyUserKey,RecordedAtUtc
                FROM verification.CheckResponseHistory
                WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check
                """ + " " + predicate + " ORDER BY ResponseRevision " + order, connection, transaction);
            history.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
            history.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
            history.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
            history.Parameters.Add("@limit", SqlDbType.Int).Value = window.Limit;
            if (window.ExactRevision is { } exact) history.Parameters.Add("@exact", SqlDbType.BigInt).Value = exact;
            else
            {
                history.Parameters.Add("@upper", SqlDbType.BigInt).Value = window.UpperRevision ?? lastRevision;
                history.Parameters.Add("@after", SqlDbType.BigInt).Value = (object?)window.AfterRevision ?? DBNull.Value;
            }
            var rows = new List<CheckResponseView>();
            await using (var reader = await history.ExecuteReaderAsync(cancellationToken))
                while (await reader.ReadAsync(cancellationToken))
                {
                    var revision = reader.GetInt64(0);
                    rows.Add(new(parent + "/responses/" + revision.ToString(CultureInfo.InvariantCulture), reader.GetString(1), reader.GetString(2),
                        revision, new(reader.GetString(3), reader.GetGuid(4), reader.GetString(5)), SqlReportCheckReadRepository.Utc(reader.GetDateTime(6))));
                }
            configs.TryGetValue(report, out var config);
            using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
            var observedAt = SqlReportCheckReadRepository.Utc((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!);
            var snapshot = new CheckResponseReadSnapshot(parent, config?.Name, config?.Stage, lastRevision, observedAt, rows.ToArray());
            await transaction.CommitAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return snapshot;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            // Availability only; target-guard and programming/integrity failures remain distinct. No automatic retry.
            throw new VerificationPersistenceUnavailableException();
        }
    }

    private static bool ValidWindow(CheckResponseWindow? window)
    {
        if (window is null || window.Limit <= 0) return false;
        if (window.ExactRevision is { } exact)
            return exact > 0 && window.UpperRevision is null && window.AfterRevision is null && !window.Descending && window.Limit == 1;
        if (window.UpperRevision is < 0) return false;
        if (window.AfterRevision is not { } after) return true;
        return window.UpperRevision is { } upper && after > 0 && after <= upper
            && (window.Descending ? after > 1 : after < upper);
    }
}
