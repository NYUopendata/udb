using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Borrows one serializable transaction; callers retain commit/rollback and connection ownership.
// External signature verification belongs outside this SQL snapshot reader.
internal sealed class SqlSchoolProgressSnapshotReader(SqlConnection connection, SqlTransaction transaction)
{
    internal sealed record SchoolCapture(string SchoolName, SchoolRoot Root, ManifestRow? Manifest,
        List<ReportProgressFact> Rows, List<object> Versions, bool Valid, SignatureEvidenceObservation? Observation, bool HasSubmissionEvidence);

    // Caller holds the serializable stage -> configs -> school lock sequence. The ETag is the
    // same complete school projection returned by GET; signature trust is checked before entry.
    internal async Task<SchoolProgressReadSnapshot?> ReadForWriteAsync(VerificationResourceName school, CancellationToken cancellationToken)
    {
        var stage = await Stage(school.Period, cancellationToken);
        var configs = await Configs(school.Period, cancellationToken);
        var captured = await CaptureSchool(school, configs, cancellationToken, write: true);
        return captured is null ? null : Snapshot(captured, stage,
            await ObservationTime(cancellationToken));
    }

    internal async Task<SchoolCapture?> CaptureSchool(VerificationResourceName school, Dictionary<string, ConfigRow> configs, CancellationToken cancellationToken, bool write = false)
    {
        var root = await Root(school, cancellationToken, write);
        if (root is null) return null;
        SignatureEvidenceObservation? observation = null;
        var schoolName = school.Name;
        var manifest = root.Applicability is { } revision ? await Manifest(school, revision, cancellationToken) : null;
        var rows = new List<ReportProgressFact>(); var versions = new List<object>(); var valid = manifest is not null;
        if (root.Applicability is { } current)
        {
            using var cmd = new SqlCommand("""
                SELECT m.CheckId,c.ReportId,c.DataRevision,c.ResponseRevision,c.CurrentResponseRevision,c.State,c.Version,h.DataRevision,h.ResponseRevision
                FROM verification.SchoolApplicabilityMember m
                LEFT JOIN verification.ReportCheck c ON c.PeriodId=m.PeriodId AND c.SchoolId=m.SchoolId AND c.CheckId=m.CheckId
                LEFT JOIN verification.CheckResponseHistory h ON h.PeriodId=c.PeriodId AND h.SchoolId=c.SchoolId AND h.CheckId=c.CheckId AND h.ResponseRevision=c.CurrentResponseRevision
                WHERE m.PeriodId=@period AND m.SchoolId=@school AND m.ApplicabilityRevision=@revision ORDER BY m.CheckId
                """, connection, transaction);
            cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = current;
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                if (reader.IsDBNull(1)) { valid = false; continue; }
                var check = reader.GetString(0); var report = reader.GetString(1); var data = reader.GetString(2);
                var response = reader.GetInt64(3); long? currentResponse = reader.IsDBNull(4) ? null : reader.GetInt64(4); var state = reader.GetString(5);
                var version = Convert.ToHexString((byte[])reader[6]); var historyData = reader.IsDBNull(7) ? null : reader.GetString(7);
                long? historyRevision = reader.IsDBNull(8) ? null : reader.GetInt64(8);
                configs.TryGetValue(report, out var config);
                versions.Add(new { check, report, data, response, currentResponse, state, version, historyData, historyRevision, config });
                if (config is null || config.State is not ("OPEN" or "CLOSED") || string.IsNullOrWhiteSpace(data)) { valid = false; continue; }
                CheckProgressState effective;
                if (state == "PENDING" && currentResponse is null && response >= 0) effective = CheckProgressState.Pending;
                else if (state == "COMPLETED" && response > 0 && currentResponse == response && historyRevision == currentResponse && historyData is not null)
                    effective = string.Equals(data, historyData, StringComparison.Ordinal) ? CheckProgressState.Completed : CheckProgressState.RecheckRequired;
                else { valid = false; continue; }
                rows.Add(new(schoolName + "/reportChecks/" + check, report, root.Requirement, effective));
            }
        }
        if (root.Signature is { } evidence)
            observation = await Evidence(school, evidence, cancellationToken);
        var hasSubmissionEvidence = false;
        if (root.HasSubmitted is false)
        {
            // A native absence assertion cannot override any retained submission history, even without a current pointer.
            using var history = new SqlCommand("""
                SELECT TOP(1) 1 FROM verification.SchoolSignatureEvidence
                WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL
                """, connection, transaction);
            history.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
            history.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
            hasSubmissionEvidence = await history.ExecuteScalarAsync(cancellationToken) is not null;
        }
        return new(schoolName, root, manifest, rows, versions, valid, observation, hasSubmissionEvidence);
    }

    internal SchoolProgressReadSnapshot Snapshot(SchoolCapture captured, StageSnapshot? stage, DateTimeOffset observedAt)
    {
        var schoolName = captured.SchoolName; var root = captured.Root; var manifest = captured.Manifest;
        var versions = captured.Versions; var observation = captured.Observation;
        var valid = captured.Valid && manifest!.EstablishedAt <= observedAt && !string.IsNullOrWhiteSpace(manifest.SourceRevision)
            && manifest.ExpectedCount == captured.Rows.Count;
        var facts = new SchoolProgressFacts(schoolName, root.Requirement, manifest?.ExpectedCount ?? -1, valid ? captured.Rows.ToArray() : null, null);
        var etag = "\"" + Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            { schoolName, root, stage, manifest, versions, observation, captured.HasSubmissionEvidence }))) + "\"";
        return new(facts, etag, observedAt, stage);
    }

    internal async Task<DateTimeOffset> ObservationTime(CancellationToken token)
    {
        using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
        return Utc((DateTime)(await clock.ExecuteScalarAsync(token))!);
    }

    internal sealed record SchoolRoot(long Requirement, string Version, long? Applicability, Guid? Signature, bool? HasSubmitted);
    internal sealed record ManifestRow(int ExpectedCount, DateTimeOffset EstablishedAt, string SourceRevision);
    internal sealed record ConfigRow(string Name, string State, string Version);
    internal async Task<StageSnapshot?> Stage(string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT OpenTimeUtc,CloseTimeUtc,Version,CreatedAtUtc FROM verification.VerificationStage WHERE PeriodId=@period AND Stage='first'", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new("verificationPeriods/" + period + "/stages/first", Utc(r.GetDateTime(0)), Utc(r.GetDateTime(1)),
            "\"" + Convert.ToBase64String((byte[])r[2]) + "\"", r.IsDBNull(3) ? null : Utc(r.GetDateTime(3))) : null;
    }
    internal async Task<Dictionary<string, ConfigRow>> Configs(string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT ReportId,ConfigId,State,Version FROM verification.ReportConfig WHERE PeriodId=@period AND Stage='first'", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        var rows = new Dictionary<string, ConfigRow>(StringComparer.Ordinal); await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token)) rows.Add(r.GetString(0), new("verificationPeriods/" + period + "/reportConfigs/" + r.GetString(1), r.GetString(2), Convert.ToHexString((byte[])r[3])));
        return rows;
    }
    private async Task<SchoolRoot?> Root(VerificationResourceName school, CancellationToken token, bool write = false)
    {
        using var cmd = new SqlCommand("SELECT RequirementRevision,Version,CurrentApplicabilityRevision,CurrentSignatureEvidenceId,HasSubmittedSignature FROM verification.SchoolVerification "
            + (write ? "WITH(UPDLOCK,HOLDLOCK) " : "") + "WHERE PeriodId=@period AND SchoolId=@school", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(r.GetInt64(0), Convert.ToHexString((byte[])r[1]), r.IsDBNull(2) ? null : r.GetInt64(2), r.IsDBNull(3) ? null : r.GetGuid(3), r.IsDBNull(4) ? null : r.GetBoolean(4)) : null;
    }
    private async Task<ManifestRow?> Manifest(VerificationResourceName school, long revision, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT ExpectedReportCount,EstablishedAtUtc,SourceRevision FROM verification.SchoolApplicabilityRevision WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision; await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(r.GetInt32(0), Utc(r.GetDateTime(1)), r.GetString(2)) : null;
    }
    private async Task<SignatureEvidenceObservation?> Evidence(VerificationResourceName school, Guid evidence, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period AND SchoolId=@school AND EvidenceId=@evidence", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!;
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidence; await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(school.Name, evidence, r.GetInt64(0), r.IsDBNull(1) ? null : r.GetInt64(1), r.IsDBNull(2) ? null : r.GetString(2), Utc(r.GetDateTime(3)), r.GetString(4)) : null;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    internal sealed record RosterRow(long Revision, string Version, int ExpectedCount, DateTimeOffset EstablishedAt, string SourceRevision);
    internal sealed record RosterMember(string SchoolId, string StatisticalCode);
    internal async Task<RosterRow?> Roster(string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("""
            SELECT s.CurrentRosterRevision,s.Version,r.ExpectedSchoolCount,r.EstablishedAtUtc,r.SourceRevision
            FROM verification.PeriodSchoolRoster s
            LEFT JOIN verification.PeriodSchoolRosterRevision r ON r.PeriodId=s.PeriodId AND r.RosterRevision=s.CurrentRosterRevision
            WHERE s.PeriodId=@period
            """, connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        await using var r = await cmd.ExecuteReaderAsync(token);
        if (!await r.ReadAsync(token) || r.IsDBNull(0) || r.IsDBNull(2)) return null;
        return new(r.GetInt64(0), Convert.ToHexString((byte[])r[1]), r.GetInt32(2), Utc(r.GetDateTime(3)), r.GetString(4));
    }
    internal async Task<List<RosterMember>> RosterMembers(string period, long revision, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT SchoolId,StatisticalCode FROM verification.PeriodSchoolRosterMember WHERE PeriodId=@period AND RosterRevision=@revision ORDER BY SchoolId", connection, transaction);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period; cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision;
        var rows = new List<RosterMember>(); await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token)) rows.Add(new(r.GetString(0), r.GetString(1)));
        return rows;
    }
}
