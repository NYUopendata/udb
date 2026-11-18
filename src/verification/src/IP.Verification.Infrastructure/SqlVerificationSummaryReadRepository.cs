using System.Data;
using System.Globalization;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;
using static IP.Verification.Infrastructure.SqlReportCheckReadRepository;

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
            var snapshot = await ReadWithinTransactionAsync(c, t, school, false, cancellationToken);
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

    // The owning transaction retains stage/config/root/check/member/history locks through final mutation.
    internal static async Task<VerificationSummaryReadSnapshot?> ReadWithinTransactionAsync(SqlConnection c, SqlTransaction t,
        VerificationResourceName school, bool lockSchoolForWrite, CancellationToken cancellationToken)
    {
        // Keep the established stage -> configs -> school -> checks -> membership -> history order.
        // Every SELECT retains locks until the snapshot is complete; no independent per-check calls.
        var stage = await Stage(c, t, school.Period, cancellationToken);
        var configs = await Configs(c, t, school.Period, cancellationToken);
        var schoolName = school.Name;
        long requirement; long? revision;
        var rootHint = lockSchoolForWrite ? " WITH(XLOCK,HOLDLOCK)" : "";
        using (var cmd = Command(c, t, school, "SELECT RequirementRevision,CurrentApplicabilityRevision FROM verification.SchoolVerification" + rootHint + " WHERE PeriodId=@period AND SchoolId=@school"))
        {
            await using var r = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await r.ReadAsync(cancellationToken)) return null;
            requirement = r.GetInt64(0); revision = r.IsDBNull(1) ? null : r.GetInt64(1);
        }
        var checks = await Checks(c, t, school, requirement, cancellationToken);
        var membership = revision is { } current ? await Membership(c, t, school, current, cancellationToken) : null;
        var members = membership?.Names.ToHashSet(StringComparer.Ordinal) ?? [];
        var applicable = checks.Where(x => members.Contains(x.Name)).ToArray();
        var responses = await Responses(c, t, school, applicable, cancellationToken);
        using var time = new SqlCommand("SELECT SYSUTCDATETIME()", c, t);
        var observedAt = Utc((DateTime)(await time.ExecuteScalarAsync(cancellationToken))!);
        // Missing assignment evidence is an invalid snapshot, never known absence or known zero.
        // Preserve the complete member count independently of successfully joined checks.
        var app = membership is null ? null : new ReportCheckApplicability(schoolName, revision!.Value,
            membership.Expected, membership.Names.Count, true, membership.Source, membership.EstablishedAt);
        var rows = applicable.Select(check =>
        {
            var response = responses.GetValueOrDefault(check.Name);
            CurrentCheckResponse? pointer = response is null ? null : new(check.Name, response.ResponseRevision, response.DataRevision, response.CreateTime);
            return new SummaryCheckSnapshot(new(check, stage, configs.GetValueOrDefault(check.ReportId), app, pointer, observedAt), response);
        }).ToArray();
        // Even an orphaned member in an otherwise zero assignment must fail closed.
        var completeMembers = membership is not null && applicable.Length == membership.Names.Count;
        return new VerificationSummaryReadSnapshot(schoolName, requirement, revision ?? 0, membership?.Source ?? "",
            membership?.EstablishedAt ?? default, membership?.Expected ?? -1, stage, observedAt,
            completeMembers ? Array.AsReadOnly(rows) : null);
    }

    private static async Task<List<ReportSnapshot>> Checks(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        long requirement, CancellationToken token)
    {
        using var cmd = Command(c, t, school, """
            SELECT CheckId,ReportId,DataRevision,ResponseRevision,CurrentResponseRevision,State,Version
            FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school ORDER BY CheckId
            """);
        var rows = new List<ReportSnapshot>();
        await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token)) rows.Add(new(school.Name + "/reportChecks/" + r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt64(3),
            r.IsDBNull(4) ? null : r.GetInt64(4), r.GetString(5), ETag((byte[])r[6]), requirement));
        return rows;
    }
    private sealed record MembershipSnapshot(int Expected, string Source, DateTimeOffset EstablishedAt, IReadOnlyList<string> Names);
    private static async Task<MembershipSnapshot?> Membership(SqlConnection c, SqlTransaction t, VerificationResourceName school, long revision, CancellationToken token)
    {
        int expected; string source; DateTimeOffset establishedAt;
        using (var cmd = Command(c, t, school, """
            SELECT ExpectedReportCount,SourceRevision,EstablishedAtUtc FROM verification.SchoolApplicabilityRevision
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision
            """))
        {
            cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
            await using var r = await cmd.ExecuteReaderAsync(token);
            if (!await r.ReadAsync(token)) return null;
            expected = r.GetInt32(0); source = r.GetString(1); establishedAt = Utc(r.GetDateTime(2));
        }
        using var members = Command(c, t, school, """
            SELECT CheckId FROM verification.SchoolApplicabilityMember
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision ORDER BY CheckId
            """);
        members.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        var names = new List<string>(); await using var reader = await members.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token)) names.Add(school.Name + "/reportChecks/" + reader.GetString(0));
        return new(expected, source, establishedAt, names.AsReadOnly());
    }
    private static async Task<Dictionary<string, CheckResponseView>> Responses(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        IReadOnlyList<ReportSnapshot> checks, CancellationToken token)
    {
        var rows = new Dictionary<string, CheckResponseView>(StringComparer.Ordinal);
        var pointers = checks.Where(x => x.CurrentResponseRevision is not null)
            .Select(x => new { CheckId = x.Name.Split('/')[5], Revision = x.CurrentResponseRevision }).ToArray();
        if (pointers.Length == 0) return rows;
        using var cmd = Command(c, t, school, """
            SELECT h.CheckId,h.ResponseRevision,h.DataRevision,h.Comment,h.ActorIssuer,h.ActorSubject,h.LegacyUserKey,h.RecordedAtUtc
            FROM verification.CheckResponseHistory h
            JOIN OPENJSON(@pointers) WITH(CheckId varchar(63) '$.CheckId',Revision bigint '$.Revision') p
              ON p.CheckId=h.CheckId AND p.Revision=h.ResponseRevision
            WHERE h.PeriodId=@period AND h.SchoolId=@school ORDER BY h.CheckId
            """);
        cmd.Parameters.Add("@pointers", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(pointers);
        await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token))
        {
            var name = school.Name + "/reportChecks/" + r.GetString(0); var revision = r.GetInt64(1);
            rows.Add(name, new(name + "/responses/" + revision.ToString(CultureInfo.InvariantCulture), r.GetString(3), r.GetString(2), revision,
                new(r.GetString(4), r.GetGuid(5), r.GetString(6)), Utc(r.GetDateTime(7))));
        }
        return rows;
    }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, VerificationResourceName school, string sql)
    {
        var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        return cmd;
    }
}
