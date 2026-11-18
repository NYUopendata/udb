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
            var result = await ReadWithinTransactionAsync(connection, transaction, period, cancellationToken);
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

    // Reused by the source-change write gate; a caller must validate and mutate before
    // committing this same serializable transaction, never trust a detached snapshot.
    internal static async Task<SourceChangeCurrentSnapshot?> ReadWithinTransactionAsync(SqlConnection connection,
        SqlTransaction transaction, VerificationResourceName period, CancellationToken cancellationToken)
    {
        // Match the existing first-stage -> config -> roster -> school -> check read order.
        if (await SqlReportCheckReadRepository.Stage(connection, transaction, period.Period, cancellationToken) is null)
            return null;
        var configs = await SqlReportCheckReadRepository.Configs(connection, transaction, period.Period, cancellationToken);
        var roster = await ReadRoster(connection, transaction, period.Period, cancellationToken);
        if (roster is null) return null;
        var now = await DatabaseTime(connection, transaction, cancellationToken);
        if (roster.EstablishedAt > now || string.IsNullOrWhiteSpace(roster.SourceRevision)) return null;

        var schools = await ReadSchools(connection, transaction, period, roster.Revision, now, cancellationToken);
        if (schools is null || schools.Count != roster.ExpectedSchoolCount) return null;
        var checks = await ReadChecks(connection, transaction, period, roster.Revision, schools, configs, cancellationToken);
        if (checks is null) return null;
        return new(period.Name, roster.Revision, roster.ExpectedSchoolCount, roster.SourceRevision, now,
            checks.AsReadOnly());
    }

    private sealed record Roster(long Revision, int ExpectedSchoolCount, DateTimeOffset EstablishedAt, string SourceRevision);
    private static async Task<Roster?> ReadRoster(SqlConnection connection, SqlTransaction transaction,
        string period, CancellationToken ct)
    {
        using var command = Command(connection, transaction, period, """
            SELECT r.CurrentRosterRevision,v.ExpectedSchoolCount,v.EstablishedAtUtc,v.SourceRevision
            FROM verification.PeriodSchoolRoster r
            LEFT JOIN verification.PeriodSchoolRosterRevision v
                ON v.PeriodId=r.PeriodId AND v.RosterRevision=r.CurrentRosterRevision
            WHERE r.PeriodId=@period
            """);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct) || reader.IsDBNull(0) || reader.IsDBNull(1)
            || reader.IsDBNull(2) || reader.IsDBNull(3)) return null;
        return new(reader.GetInt64(0), reader.GetInt32(1), Utc(reader.GetDateTime(2)), reader.GetString(3));
    }

    private static async Task<Dictionary<string, int>?> ReadSchools(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName period, long revision, DateTimeOffset observedAt, CancellationToken ct)
    {
        using var command = Command(connection, transaction, period.Period, """
            SELECT m.SchoolId,m.StatisticalCode,s.CurrentApplicabilityRevision,
                a.ExpectedReportCount,a.EstablishedAtUtc,a.SourceRevision
            FROM verification.PeriodSchoolRosterMember m
            LEFT JOIN verification.SchoolVerification s ON s.PeriodId=m.PeriodId AND s.SchoolId=m.SchoolId
            LEFT JOIN verification.SchoolApplicabilityRevision a ON a.PeriodId=s.PeriodId AND a.SchoolId=s.SchoolId
                AND a.ApplicabilityRevision=s.CurrentApplicabilityRevision
            WHERE m.PeriodId=@period AND m.RosterRevision=@revision ORDER BY m.SchoolId
            """);
        command.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        var schools = new Dictionary<string, int>(StringComparer.Ordinal);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            if (reader.IsDBNull(0) || reader.IsDBNull(1) || reader.IsDBNull(2) || reader.IsDBNull(3)
                || reader.IsDBNull(4) || reader.IsDBNull(5)) return null;
            var id = reader.GetString(0);
            if (!VerificationResourceName.TryParse(period.Name + "/schoolVerifications/" + id, out var school)
                || school!.School is null || string.IsNullOrWhiteSpace(reader.GetString(1))
                || reader.GetInt32(3) < 0 || Utc(reader.GetDateTime(4)) > observedAt
                || string.IsNullOrWhiteSpace(reader.GetString(5)) || !schools.TryAdd(id, reader.GetInt32(3))) return null;
        }
        return schools;
    }

    private static async Task<List<CurrentSourceCheck>?> ReadChecks(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName period, long revision, Dictionary<string, int> schools,
        Dictionary<string, IP.Verification.Application.Persistence.ReportConfigSnapshot> configs, CancellationToken ct)
    {
        using var command = Command(connection, transaction, period.Period, """
            SELECT m.SchoolId,m.CheckId,c.ReportId,c.DataRevision
            FROM verification.SchoolApplicabilityMember m
            JOIN verification.SchoolVerification s ON s.PeriodId=m.PeriodId AND s.SchoolId=m.SchoolId
                AND s.CurrentApplicabilityRevision=m.ApplicabilityRevision
            JOIN verification.PeriodSchoolRosterMember roster ON roster.PeriodId=m.PeriodId
                AND roster.SchoolId=m.SchoolId AND roster.RosterRevision=@revision
            LEFT JOIN verification.ReportCheck c ON c.PeriodId=m.PeriodId AND c.SchoolId=m.SchoolId AND c.CheckId=m.CheckId
            WHERE m.PeriodId=@period ORDER BY m.SchoolId,m.CheckId
            """);
        command.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        var counts = schools.Keys.ToDictionary(x => x, _ => 0, StringComparer.Ordinal);
        var names = new HashSet<string>(StringComparer.Ordinal);
        var checks = new List<CurrentSourceCheck>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            if (reader.IsDBNull(0) || reader.IsDBNull(1) || reader.IsDBNull(2) || reader.IsDBNull(3)) return null;
            var school = reader.GetString(0); var check = reader.GetString(1); var report = reader.GetString(2);
            var data = reader.GetString(3); var name = period.Name + "/schoolVerifications/" + school + "/reportChecks/" + check;
            if (!schools.ContainsKey(school) || !VerificationResourceName.TryParse(name, out var parsed)
                || parsed!.Check is null || !names.Add(name) || string.IsNullOrWhiteSpace(data)
                || !configs.TryGetValue(report, out var config) || config.State is not ("OPEN" or "CLOSED")) return null;
            counts[school]++;
            checks.Add(new(name, data, true, true));
        }
        if (schools.Any(x => counts[x.Key] != x.Value)) return null;
        return checks;
    }

    private static async Task<DateTimeOffset> DatabaseTime(SqlConnection c, SqlTransaction t, CancellationToken ct)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        return Utc((DateTime)(await command.ExecuteScalarAsync(ct))!);
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, string period, string sql)
    {
        var command = new SqlCommand(sql, c, t);
        command.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        return command;
    }
}
