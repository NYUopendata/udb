using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportCheckReadRepository(IsolatedSqlDatabase database) : IReportCheckReadRepository
{
    public async Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(name, out var resource) || resource!.Check is null)
            throw new ArgumentException("A canonical first-stage report check name is required.");
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Same order as existing response/Close readers and writers. No caller-specific filtering
            // is permitted in the current membership count, even for a single-check request.
            var stage = await Stage(connection, transaction, resource.Period, cancellationToken);
            var configs = await Configs(connection, transaction, resource.Period, cancellationToken);
            long requirement;
            long? applicabilityRevision;
            using (var root = new SqlCommand("SELECT RequirementRevision,CurrentApplicabilityRevision FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school", connection, transaction))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
                await using var row = await root.ExecuteReaderAsync(cancellationToken);
                if (!await row.ReadAsync(cancellationToken)) return null;
                requirement = row.GetInt64(0);
                applicabilityRevision = row.IsDBNull(1) ? null : row.GetInt64(1);
            }
            var check = await Check(connection, transaction, resource, requirement, cancellationToken);
            if (check is null) return null;
            var applicability = applicabilityRevision is { } revision
                ? await Applicability(connection, transaction, resource, revision, cancellationToken) : null;
            var response = check.CurrentResponseRevision is { } current
                ? await Response(connection, transaction, resource, current, cancellationToken) : null;
            configs.TryGetValue(check.ReportId, out var config);
            using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
            var observedAt = Utc((DateTime)(await clock.ExecuteScalarAsync(cancellationToken))!);
            var snapshot = new ReportCheckReadSnapshot(check, stage, config, applicability, response, observedAt);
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
            // Translate only SQL availability faults; integrity/programming/target-guard failures remain errors.
            // No retry: the caller must reauthorize and obtain a new consistent snapshot.
            throw new VerificationPersistenceUnavailableException();
        }
    }

    internal static async Task<StageSnapshot?> Stage(SqlConnection c, SqlTransaction t, string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT OpenTimeUtc,CloseTimeUtc,Version,CreatedAtUtc FROM verification.VerificationStage WHERE PeriodId=@period AND Stage='first'", c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new("verificationPeriods/" + period + "/stages/first", Utc(r.GetDateTime(0)), Utc(r.GetDateTime(1)),
            ETag((byte[])r[2]), r.IsDBNull(3) ? null : Utc(r.GetDateTime(3))) : null;
    }
    internal static async Task<Dictionary<string, ReportConfigSnapshot>> Configs(SqlConnection c, SqlTransaction t, string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT ConfigId,ReportId,State,Version,ClosedAtUtc,DisplayOrder,CreatedAtUtc,UpdatedAtUtc FROM verification.ReportConfig WHERE PeriodId=@period AND Stage='first'", c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        var rows = new Dictionary<string, ReportConfigSnapshot>(StringComparer.Ordinal);
        await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token))
        {
            var report = r.GetString(1);
            rows.Add(report, new("verificationPeriods/" + period + "/reportConfigs/" + r.GetString(0), report, "first", r.GetString(2),
                ETag((byte[])r[3]), r.IsDBNull(4) ? null : Utc(r.GetDateTime(4)), r.IsDBNull(5) ? null : r.GetInt32(5),
                r.IsDBNull(6) ? null : Utc(r.GetDateTime(6)), r.IsDBNull(7) ? null : Utc(r.GetDateTime(7))));
        }
        return rows;
    }
    internal static async Task<ReportSnapshot?> Check(SqlConnection c, SqlTransaction t, VerificationResourceName resource, long requirement, CancellationToken token)
    {
        using var cmd = new SqlCommand("""
            SELECT ReportId,DataRevision,ResponseRevision,CurrentResponseRevision,State,Version
            FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        cmd.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(resource.Name, r.GetString(0), r.GetString(1), r.GetInt64(2),
            r.IsDBNull(3) ? null : r.GetInt64(3), r.GetString(4), ETag((byte[])r[5]), requirement) : null;
    }
    internal static async Task<ReportCheckApplicability?> Applicability(SqlConnection c, SqlTransaction t, VerificationResourceName resource, long revision, CancellationToken token)
    {
        int expected; DateTimeOffset establishedAt; string source;
        using (var cmd = new SqlCommand("""
            SELECT ExpectedReportCount,EstablishedAtUtc,SourceRevision FROM verification.SchoolApplicabilityRevision
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision
            """, c, t))
        {
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
            cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            await using var r = await cmd.ExecuteReaderAsync(token);
            if (!await r.ReadAsync(token)) return null;
            expected = r.GetInt32(0); establishedAt = Utc(r.GetDateTime(1)); source = r.GetString(2);
        }
        using var count = new SqlCommand("""
            SELECT COUNT(*),COALESCE(MAX(CASE WHEN CheckId=@check THEN 1 ELSE 0 END),0)
            FROM verification.SchoolApplicabilityMember
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision
            """, c, t);
        count.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        count.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        count.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        count.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        await using var members = await count.ExecuteReaderAsync(token); await members.ReadAsync(token);
        return new("verificationPeriods/" + resource.Period + "/schoolVerifications/" + resource.School,
            revision, expected, members.GetInt32(0), members.GetInt32(1) == 1, source, establishedAt);
    }
    internal static async Task<CurrentCheckResponse?> Response(SqlConnection c, SqlTransaction t, VerificationResourceName resource, long revision, CancellationToken token)
    {
        using var cmd = new SqlCommand("""
            SELECT ResponseRevision,DataRevision,RecordedAtUtc FROM verification.CheckResponseHistory
            WHERE PeriodId=@period AND SchoolId=@school AND CheckId=@check AND ResponseRevision=@revision
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = resource.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = resource.School!;
        cmd.Parameters.Add("@check", SqlDbType.VarChar, 63).Value = resource.Check!;
        cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(resource.Name, r.GetInt64(0), r.GetString(1), Utc(r.GetDateTime(2))) : null;
    }
    internal static string ETag(byte[] version) => "\"" + Convert.ToBase64String(version) + "\"";
    internal static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
