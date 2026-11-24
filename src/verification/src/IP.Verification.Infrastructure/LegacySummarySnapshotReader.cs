using System.Data;
using System.Globalization;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Complete current school assignment on the legacy tables, read in one serializable snapshot.
// Borrows the caller's transaction; callers retain commit/rollback and connection ownership.
// Lock order: period, FORM, school-period SIGNATURE row (exclusive when a submission will follow),
// school checks, then response history. Membership is the applicable FORM_UNIVERSITY rows themselves;
// the expected count comes from the assignment evidence on SIGNATURE and is compared by the projection.
internal sealed class LegacySummarySnapshotReader(SqlConnection connection, SqlTransaction transaction)
{
    public async Task<VerificationSummaryReadSnapshot?> ReadAsync(string schoolName, bool lockSchoolForWrite, CancellationToken cancellationToken)
    {
        var ids = new LegacyResourceIdentifier();
        if (!VerificationResourceName.TryParse(schoolName, out var resource) || resource!.School is null || resource.Check is not null
            || !ids.TryDecode(resource.Period, out var period) || !ids.TryDecode(resource.School, out var school)) return null;
        using (var gate = new SqlCommand("SELECT COUNT(*) FROM dbo.SYS_B_PERIOD WITH(HOLDLOCK) WHERE PERIOD_KEY=@period", connection, transaction))
        {
            gate.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            if ((int)(await gate.ExecuteScalarAsync(cancellationToken))! != 1) return null;
        }
        StageSnapshot? stage = null;
        using (var window = new SqlCommand("""
            SELECT OPEN_AT_UTC,CLOSE_AT_UTC,ROW_VERSION FROM dbo.QA_OPENDATA_STAT_AUDIT_STAGE_WINDOW
            WHERE PERIOD_KEY=@period AND SECTION=N'First'
            """, connection, transaction))
        {
            window.Parameters.Add("@period", SqlDbType.VarChar, 12).Value = period;
            await using var r = await window.ExecuteReaderAsync(cancellationToken);
            if (await r.ReadAsync(cancellationToken))
                stage = new($"verificationPeriods/{resource.Period}/stages/first", Utc(r.GetDateTime(0)), Utc(r.GetDateTime(1)), Version((byte[])r[2]), null);
        }
        var forms = new List<(string Resource, string Form)>();
        using (var configs = new SqlCommand("""
            SELECT RESOURCE_ID,QA_OPENDATA_STAT_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM
            WHERE PERIOD_KEY=@period AND SECTION=N'First' AND ACTIVE=N'Y' ORDER BY RESOURCE_ID
            """, connection, transaction))
        {
            configs.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            await using var r = await configs.ExecuteReaderAsync(cancellationToken);
            while (await r.ReadAsync(cancellationToken)) forms.Add((r.GetString(0), r.GetString(1)));
        }
        var reader = new LegacyFormResourceReader();
        var snapshots = new Dictionary<string, ReportConfigSnapshot>(StringComparer.Ordinal);
        foreach (var (resourceId, _) in forms)
        {
            var config = await reader.ReadAsync(connection, transaction, $"verificationPeriods/{resource.Period}/reportConfigs/{resourceId}", cancellationToken);
            if (config is not null) snapshots[resourceId] = config;
        }
        long requirement; long? revision; int? expected; string? source; DateTimeOffset? established;
        using (var root = new SqlCommand($"""
            SELECT REQUIREMENT_REVISION,APPLICABILITY_REVISION,EXPECTED_REPORT_COUNT,APPLICABILITY_SOURCE_REVISION,
                APPLICABILITY_ESTABLISHED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE {(lockSchoolForWrite ? "WITH(XLOCK,HOLDLOCK)" : "WITH(HOLDLOCK)")}
            WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
                AND REQUIREMENT_REVISION IS NOT NULL AND ACTIVE=N'Y'
            """, connection, transaction))
        {
            root.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            root.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school;
            await using var r = await root.ExecuteReaderAsync(cancellationToken);
            if (!await r.ReadAsync(cancellationToken)) return null;
            requirement = r.GetInt64(0);
            revision = r.IsDBNull(1) ? null : r.GetInt64(1);
            expected = r.IsDBNull(2) ? null : r.GetInt32(2);
            source = r.IsDBNull(3) ? null : r.GetString(3);
            established = r.IsDBNull(4) ? null : Utc(r.GetDateTime(4));
            if (await r.ReadAsync(cancellationToken)) throw new InvalidOperationException("Ambiguous school-period signature row.");
        }
        var checks = new List<(ReportSnapshot Check, string Form, string? Result, long Generation)>();
        using (var rows = new SqlCommand("""
            SELECT f.RESOURCE_ID,f.QA_OPENDATA_STAT_KEY,u.DATA_REVISION,u.RESPONSE_REVISION,u.CHECK_STATUS,u.ROW_VERSION,
                u.CURRENT_RESULT_KEY,u.APPLICABILITY_GENERATION
            FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY u
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.QA_OPENDATA_STAT_KEY=u.QA_OPENDATA_STAT_KEY
            WHERE f.PERIOD_KEY=@period AND f.SECTION=N'First' AND f.ACTIVE=N'Y'
                AND u.UNIVERSITY_KEY=@school AND u.IS_APPLICABLE=1
            ORDER BY f.RESOURCE_ID
            """, connection, transaction))
        {
            rows.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            rows.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
            await using var r = await rows.ExecuteReaderAsync(cancellationToken);
            while (await r.ReadAsync(cancellationToken))
            {
                var resourceId = r.GetString(0); var result = r.IsDBNull(6) ? null : r.GetString(6);
                var report = snapshots.TryGetValue(resourceId, out var config) ? config.ReportId : "";
                checks.Add((new(schoolName + "/reportChecks/" + resourceId, report, r.IsDBNull(2) ? "" : r.GetString(2), r.GetInt64(3),
                    result is null ? null : r.GetInt64(3), r.GetString(4), Version((byte[])r[5]), requirement), r.GetString(1), result, r.GetInt64(7)));
            }
        }
        var observedAt = await Now(cancellationToken);
        // Unknown assignment evidence is never a known empty assignment.
        if (revision is null || expected is null || source is null || established is null)
            return new(schoolName, requirement, revision ?? 0, source ?? "", established ?? default, expected ?? -1, stage, observedAt, null);
        var applicability = new ReportCheckApplicability(schoolName, revision.Value, expected.Value, checks.Count, true, source, established.Value);
        var entries = new List<SummaryCheckSnapshot>();
        foreach (var (check, form, result, generation) in checks)
        {
            var response = result is null ? null : await Response(form, school, result, generation, check, cancellationToken);
            CurrentCheckResponse? pointer = response is null ? null
                : new(check.Name, response.ResponseRevision, response.DataRevision, response.CreateTime);
            var config = snapshots.GetValueOrDefault(check.Name[(check.Name.LastIndexOf('/') + 1)..]);
            entries.Add(new(new(check, stage, config, applicability, pointer, observedAt), response));
        }
        return new(schoolName, requirement, revision.Value, source, established.Value, expected.Value, stage, observedAt, entries.AsReadOnly());
    }

    private async Task<CheckResponseView?> Response(string form, string school, string result, long generation,
        ReportSnapshot check, CancellationToken token)
    {
        using var history = new SqlCommand("""
            SELECT DATA_REVISION,COMMENT,ACTOR_ISSUER,ACTOR_SUBJECT,TRX_USER_KEY,RECORDED_AT_UTC
            FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
            WHERE QA_OPENDATA_STAT_KEY=@form AND UNIVERSITY_KEY=@school AND AUDIT_RESULT_KEY=@result
              AND APPLICABILITY_GENERATION=@generation AND RESPONSE_REVISION=@revision AND EVENT_TYPE='RESPONDED'
            """, connection, transaction);
        history.Parameters.Add("@form", SqlDbType.NVarChar, 50).Value = form;
        history.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
        history.Parameters.Add("@result", SqlDbType.NVarChar, 12).Value = result;
        history.Parameters.Add("@generation", SqlDbType.BigInt).Value = generation;
        history.Parameters.Add("@revision", SqlDbType.BigInt).Value = check.ResponseRevision;
        await using var r = await history.ExecuteReaderAsync(token);
        if (!await r.ReadAsync(token)) return null;
        var view = new CheckResponseView(check.Name + "/responses/" + check.ResponseRevision.ToString(CultureInfo.InvariantCulture),
            r.IsDBNull(1) ? "" : r.GetString(1), r.GetString(0), check.ResponseRevision,
            new VerificationActor(r.GetString(2), r.GetGuid(3), r.GetString(4)), Utc(r.GetDateTime(5)));
        if (await r.ReadAsync(token)) throw new InvalidOperationException("Ambiguous response history.");
        return view;
    }

    private async Task<DateTimeOffset> Now(CancellationToken token)
    {
        using var command = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
        return Utc((DateTime)(await command.ExecuteScalarAsync(token))!);
    }
    private static string Version(byte[] value) => "\"" + Convert.ToBase64String(value) + "\"";
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
