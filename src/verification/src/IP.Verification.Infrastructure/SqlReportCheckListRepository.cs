using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;
using static IP.Verification.Infrastructure.SqlReportCheckReadRepository;

namespace IP.Verification.Infrastructure;

public sealed class SqlReportCheckListRepository(IsolatedSqlDatabase database, IReportGroupOrderingSource ordering,
    SchoolProgressReadPolicy policy, TimeProvider clock) : IReportCheckListRepository
{
    public async Task<ReportCheckListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> readableNames, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(parent, out var school) || school!.School is null || school.Check is not null || readableNames is null)
            throw new ArgumentException("A canonical school parent and exact report read scope are required.");
        var scope = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in readableNames)
        {
            if (!VerificationResourceName.TryParse(name, out var check) || check!.Check is null || check.Period != school.Period || check.School != school.School)
                throw new ArgumentException("Read scope must contain canonical report checks in the requested school and period.");
            scope.Add(check.Check);
        }
        ReportCheckListSnapshot snapshot;
        try
        {
            await using var connection = await database.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Same stage -> configs -> school -> checks -> membership -> history lock order as Get.
            // Membership is read in full, independently of the caller's check scope.
            var stage = await Stage(connection, transaction, school.Period, cancellationToken);
            var configs = await Configs(connection, transaction, school.Period, cancellationToken);
            long requirement;
            long? applicabilityRevision;
            using (var root = new SqlCommand("SELECT RequirementRevision,CurrentApplicabilityRevision FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId=@school", connection, transaction))
            {
                root.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
                root.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
                await using var row = await root.ExecuteReaderAsync(cancellationToken);
                if (!await row.ReadAsync(cancellationToken)) return null;
                requirement = row.GetInt64(0);
                applicabilityRevision = row.IsDBNull(1) ? null : row.GetInt64(1);
            }
            var checks = await Checks(connection, transaction, school, requirement, scope, cancellationToken);
            var membership = applicabilityRevision is { } revision
                ? await Membership(connection, transaction, school, revision, cancellationToken) : null;
            var currentNames = membership?.Names?.ToHashSet(StringComparer.Ordinal) ?? [];
            var visible = checks.Where(x => currentNames.Contains(x.Name)).ToArray();
            var responses = await Responses(connection, transaction, school, visible, cancellationToken);
            using var time = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
            var observedAt = Utc((DateTime)(await time.ExecuteScalarAsync(cancellationToken))!);
            snapshot = new(parent, requirement, stage, membership, null, observedAt,
                visible.Select(x => new ReportCheckListEntry(x, configs.GetValueOrDefault(x.ReportId), responses.GetValueOrDefault(x.Name), null,
                    configs.GetValueOrDefault(x.ReportId)?.DisplayOrder)).ToArray());
            await transaction.CommitAsync(cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            throw new VerificationPersistenceUnavailableException();
        }
        // Release the SQL connection and all locks before calling the external catalog. Only captured
        // target DisplayOrder is used; no second SQL read or distributed snapshot is claimed.
        cancellationToken.ThrowIfCancellationRequested();
        var rows = snapshot.Checks!;
        if (rows.Count == 0 || rows.Any(x => x.Config is null || x.ReportOrder is null)) return snapshot;
        var reports = rows.Select(x => "reports/" + x.Check.ReportId).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var period = "verificationPeriods/" + school.Period;
        ReportGroupOrderingSnapshot? source;
        try { source = await ordering.ReadAsync(period, Array.AsReadOnly(reports), cancellationToken); }
        catch (CatalogUnavailableException) { cancellationToken.ThrowIfCancellationRequested(); return snapshot; }
        cancellationToken.ThrowIfCancellationRequested();
        var now = clock.GetUtcNow();
        if (source is null || source.Period != period || string.IsNullOrWhiteSpace(source.Revision)
            || source.ObservedAt > now || now - source.ObservedAt > policy.MaximumSnapshotAge
            || source.Entries is null || source.Entries.Count != reports.Length) return snapshot;
        var groups = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var entry in source.Entries)
            if (entry is null || entry.GroupOrder is null || !reports.Contains(entry.Report, StringComparer.Ordinal)
                || !groups.TryAdd(entry.Report, entry.GroupOrder.Value)) return snapshot;
        var orderEntries = new List<OrderingEntry>();
        foreach (var row in rows.OrderBy(x => x.Check.Name, StringComparer.Ordinal))
            orderEntries.Add(new(row.Check.Name, row.Config!.Name, row.Check.ReportId,
                groups["reports/" + row.Check.ReportId], row.ReportOrder));
        var effectiveRevision = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new OrderingEvidence(source.Period, source.Revision, orderEntries))));
        cancellationToken.ThrowIfCancellationRequested();
        var orderedChecks = new List<ReportCheckListEntry>();
        foreach (var row in rows)
            orderedChecks.Add(row with { GroupOrder = groups["reports/" + row.Check.ReportId] });
        return snapshot with { OrderingRevision = effectiveRevision, Checks = orderedChecks.ToArray() };
    }

    private sealed record OrderingEntry(string Name, string Config, string ReportId, int Group, int? Report);
    private sealed record OrderingEvidence(string Period, string Revision,
        [property: JsonPropertyName("orders")] IReadOnlyList<OrderingEntry> Orders);
    private sealed record ResponsePointer(string CheckId, long Revision);

    private async Task<List<ReportSnapshot>> Checks(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        long requirement, HashSet<string> scope, CancellationToken token)
    {
        var rows = new List<ReportSnapshot>();
        if (scope.Count == 0) return rows;
        using var cmd = new SqlCommand("""
            SELECT CheckId,ReportId,DataRevision,ResponseRevision,CurrentResponseRevision,State,Version
            FROM verification.ReportCheck WHERE PeriodId=@period AND SchoolId=@school
            AND CheckId IN (SELECT value FROM OPENJSON(@checks)) ORDER BY CheckId
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@checks",SqlDbType.NVarChar,-1).Value = JsonSerializer.Serialize(scope.Order(StringComparer.Ordinal));
        await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token)) rows.Add(new(school.Name + "/reportChecks/" + r.GetString(0),r.GetString(1),r.GetString(2),r.GetInt64(3),
            r.IsDBNull(4) ? null : r.GetInt64(4),r.GetString(5),ETag((byte[])r[6]),requirement));
        return rows;
    }
    private async Task<ReportCheckListMembership?> Membership(SqlConnection c, SqlTransaction t, VerificationResourceName school, long revision, CancellationToken token)
    {
        int expected; DateTimeOffset establishedAt; string source;
        using (var cmd = new SqlCommand("""
            SELECT ExpectedReportCount,EstablishedAtUtc,SourceRevision FROM verification.SchoolApplicabilityRevision
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision
            """, c, t))
        {
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            cmd.Parameters.Add("@revision",SqlDbType.BigInt).Value = revision;
            await using var r = await cmd.ExecuteReaderAsync(token);
            if (!await r.ReadAsync(token)) return null;
            expected=r.GetInt32(0); establishedAt=Utc(r.GetDateTime(1)); source=r.GetString(2);
        }
        using var members = new SqlCommand("""
            SELECT CheckId FROM verification.SchoolApplicabilityMember
            WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision ORDER BY CheckId
            """, c, t);
        members.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        members.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        members.Parameters.Add("@revision",SqlDbType.BigInt).Value = revision;
        var names = new List<string>(); await using var reader = await members.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token)) names.Add(school.Name + "/reportChecks/" + reader.GetString(0));
        return new(revision,expected,names.ToArray(),source,establishedAt);
    }
    private async Task<Dictionary<string,CurrentCheckResponse>> Responses(SqlConnection c, SqlTransaction t, VerificationResourceName school,
        IReadOnlyList<ReportSnapshot> checks, CancellationToken token)
    {
        var rows = new Dictionary<string,CurrentCheckResponse>(StringComparer.Ordinal);
        var pointers = new List<ResponsePointer>();
        foreach (var check in checks)
            if (check.CurrentResponseRevision is { } revision)
                pointers.Add(new(check.Name.Split('/')[5], revision));
        if (pointers.Count == 0) return rows;
        using var cmd = new SqlCommand("""
            SELECT h.CheckId,h.ResponseRevision,h.DataRevision,h.RecordedAtUtc
            FROM verification.CheckResponseHistory h
            JOIN OPENJSON(@pointers) WITH(CheckId varchar(63) '$.CheckId',Revision bigint '$.Revision') p
              ON p.CheckId=h.CheckId AND p.Revision=h.ResponseRevision
            WHERE h.PeriodId=@period AND h.SchoolId=@school ORDER BY h.CheckId
            """, c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@pointers",SqlDbType.NVarChar,-1).Value = JsonSerializer.Serialize(pointers);
        await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token))
        {
            var name=school.Name + "/reportChecks/" + r.GetString(0);
            rows.Add(name,new(name,r.GetInt64(1),r.GetString(2),Utc(r.GetDateTime(3))));
        }
        return rows;
    }
}
