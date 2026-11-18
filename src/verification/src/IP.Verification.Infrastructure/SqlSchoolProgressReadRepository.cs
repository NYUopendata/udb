using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed partial class SqlSchoolProgressReadRepository(IsolatedSqlDatabase database, ISignatureEvidenceVerifier signatures) : ISchoolProgressReadRepository, ISchoolProgressListRepository
{
    public async Task<SchoolProgressReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(schoolName, out var school) || school!.School is null || school.Check is not null)
            throw new ArgumentException("A canonical school verification name is required.");
        SchoolProgressReadSnapshot snapshot; SignatureEvidenceObservation? observation; bool? hasSubmitted; bool hasSubmissionEvidence;
        try
        {
            await using (var connection = await database.OpenAsync(cancellationToken))
            await using (var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken))
            {
                // Match existing response/Close order: First stage -> configs -> school -> checks/evidence.
                var stage = await Stage(connection, transaction, school.Period, cancellationToken);
                var configs = await Configs(connection, transaction, school.Period, cancellationToken);
                var captured = await CaptureSchool(connection, transaction, school, configs, cancellationToken);
                if (captured is null) return null;
                snapshot = Snapshot(captured, stage, await ObservationTime(connection, transaction, cancellationToken));
                observation = captured.Observation; hasSubmitted = captured.Root.HasSubmitted; hasSubmissionEvidence = captured.HasSubmissionEvidence;
                await transaction.CommitAsync(cancellationToken);
            }
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            // SqlClient may report a SQL exception while aborting a pending command.
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (IsSourceUnavailable(error))
        {
            // Translate only this SQL read boundary, not external signature verifier failures.
            // No automatic retry: callers must reauthorize and obtain a fresh complete snapshot.
            throw new VerificationPersistenceUnavailableException();
        }
        return await ConfirmSignature(snapshot, observation, hasSubmitted, hasSubmissionEvidence, cancellationToken);
    }

    private sealed record SchoolCapture(string SchoolName, SchoolRoot Root, ManifestRow? Manifest,
        List<ReportProgressFact> Rows, List<object> Versions, bool Valid, SignatureEvidenceObservation? Observation, bool HasSubmissionEvidence);

    // Caller holds the serializable stage -> configs -> school lock sequence. The ETag is the
    // same complete school projection returned by GET; signature trust is checked before entry.
    internal static async Task<SchoolProgressReadSnapshot?> ReadWithinTransactionAsync(SqlConnection connection,
        SqlTransaction transaction, VerificationResourceName school, CancellationToken cancellationToken)
    {
        var stage = await Stage(connection, transaction, school.Period, cancellationToken);
        var configs = await Configs(connection, transaction, school.Period, cancellationToken);
        var captured = await CaptureSchool(connection, transaction, school, configs, cancellationToken, write: true);
        return captured is null ? null : Snapshot(captured, stage,
            await ObservationTime(connection, transaction, cancellationToken));
    }

    private static async Task<SchoolCapture?> CaptureSchool(SqlConnection connection, SqlTransaction transaction,
        VerificationResourceName school, Dictionary<string, ConfigRow> configs, CancellationToken cancellationToken, bool write = false)
    {
        var root = await Root(connection, transaction, school, cancellationToken, write);
        if (root is null) return null;
        SignatureEvidenceObservation? observation = null;
        var schoolName = school.Name;
        var manifest = root.Applicability is { } revision ? await Manifest(connection, transaction, school, revision, cancellationToken) : null;
        var rows = new List<ReportProgressFact>(); var versions = new List<object>(); var valid = manifest is not null;
        if (root.Applicability is { } current)
        {
            using var cmd = Command(connection, transaction, """
                SELECT m.CheckId,c.ReportId,c.DataRevision,c.ResponseRevision,c.CurrentResponseRevision,c.State,c.Version,h.DataRevision,h.ResponseRevision
                FROM verification.SchoolApplicabilityMember m
                LEFT JOIN verification.ReportCheck c ON c.PeriodId=m.PeriodId AND c.SchoolId=m.SchoolId AND c.CheckId=m.CheckId
                LEFT JOIN verification.CheckResponseHistory h ON h.PeriodId=c.PeriodId AND h.SchoolId=c.SchoolId AND h.CheckId=c.CheckId AND h.ResponseRevision=c.CurrentResponseRevision
                WHERE m.PeriodId=@period AND m.SchoolId=@school AND m.ApplicabilityRevision=@revision ORDER BY m.CheckId
                """, school);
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
            observation = await Evidence(connection, transaction, school, evidence, cancellationToken);
        var hasSubmissionEvidence = false;
        if (root.HasSubmitted is false)
        {
            // A native absence assertion cannot override any retained submission history, even without a current pointer.
            using var history = Command(connection, transaction, """
                SELECT TOP(1) 1 FROM verification.SchoolSignatureEvidence
                WHERE PeriodId=@period AND SchoolId=@school AND SubmittedRequirementRevision IS NOT NULL
                """, school);
            hasSubmissionEvidence = await history.ExecuteScalarAsync(cancellationToken) is not null;
        }
        return new(schoolName, root, manifest, rows, versions, valid, observation, hasSubmissionEvidence);
    }

    private static SchoolProgressReadSnapshot Snapshot(SchoolCapture captured, StageSnapshot? stage, DateTimeOffset observedAt)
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

    private static async Task<DateTimeOffset> ObservationTime(SqlConnection connection, SqlTransaction transaction, CancellationToken token)
    {
        using var clock = new SqlCommand("SELECT SYSUTCDATETIME()", connection, transaction);
        return Utc((DateTime)(await clock.ExecuteScalarAsync(token))!);
    }

    private async Task<SchoolProgressReadSnapshot> ConfirmSignature(SchoolProgressReadSnapshot snapshot,
        SignatureEvidenceObservation? observation, bool? hasSubmitted, bool hasSubmissionEvidence, CancellationToken cancellationToken)
    {
        var facts = snapshot.Facts; var schoolName = facts.Name; var stage = snapshot.FirstStage; var observedAt = snapshot.SnapshotTime;
        if (hasSubmitted is false)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // This is a read fact, not an external observation or permission to mutate a submitted school.
            return snapshot with { Facts = facts with { Signature = hasSubmissionEvidence
                ? null : new SignatureProgressFact(schoolName, facts.RequirementRevision, null) } };
        }
        // Confirm the exact captured source assertion after releasing SQL locks. Never combine it with a newer DB read.
        // Application checks snapshot age after this potentially slow step. The verifier must bound external calls.
        if (facts.Reports is { Count: > 0 } && observation is not null && stage is not null
            && observation.ObservedRequirementRevision == facts.RequirementRevision && observation.VerifiedAt <= observedAt
            && !string.IsNullOrWhiteSpace(observation.SourceRevision)
            && (observation.SubmittedRequirementRevision is null && observation.SubmissionReference is null
                || observation.SubmittedRequirementRevision is > 0 && observation.SubmittedRequirementRevision <= observation.ObservedRequirementRevision
                    && !string.IsNullOrWhiteSpace(observation.SubmissionReference)))
        {
            var candidate = new SignatureProgressFact(schoolName, facts.RequirementRevision, observation.SubmittedRequirementRevision);
            if (SchoolProgress.Evaluate(facts with { Signature = candidate }).State != SchoolProgressState.DataUnavailable
                && await signatures.VerifyAsync(observation, cancellationToken)) facts = facts with { Signature = candidate };
        }
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot with { Facts = facts };
    }

    private static bool IsSourceUnavailable(SqlException error)
        => error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20);

    private sealed record SchoolRoot(long Requirement, string Version, long? Applicability, Guid? Signature, bool? HasSubmitted);
    private sealed record ManifestRow(int ExpectedCount, DateTimeOffset EstablishedAt, string SourceRevision);
    private sealed record ConfigRow(string Name, string State, string Version);
    private static async Task<StageSnapshot?> Stage(SqlConnection c, SqlTransaction t, string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT OpenTimeUtc,CloseTimeUtc,Version,CreatedAtUtc FROM verification.VerificationStage WHERE PeriodId=@period AND Stage='first'", c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new("verificationPeriods/" + period + "/stages/first", Utc(r.GetDateTime(0)), Utc(r.GetDateTime(1)),
            "\"" + Convert.ToBase64String((byte[])r[2]) + "\"", r.IsDBNull(3) ? null : Utc(r.GetDateTime(3))) : null;
    }
    private static async Task<Dictionary<string, ConfigRow>> Configs(SqlConnection c, SqlTransaction t, string period, CancellationToken token)
    {
        using var cmd = new SqlCommand("SELECT ReportId,ConfigId,State,Version FROM verification.ReportConfig WHERE PeriodId=@period AND Stage='first'", c, t);
        cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = period;
        var rows = new Dictionary<string, ConfigRow>(StringComparer.Ordinal); await using var r = await cmd.ExecuteReaderAsync(token);
        while (await r.ReadAsync(token)) rows.Add(r.GetString(0), new("verificationPeriods/" + period + "/reportConfigs/" + r.GetString(1), r.GetString(2), Convert.ToHexString((byte[])r[3])));
        return rows;
    }
    private static async Task<SchoolRoot?> Root(SqlConnection c, SqlTransaction t, VerificationResourceName school, CancellationToken token, bool write = false)
    {
        using var cmd = Command(c, t, "SELECT RequirementRevision,Version,CurrentApplicabilityRevision,CurrentSignatureEvidenceId,HasSubmittedSignature FROM verification.SchoolVerification "
            + (write ? "WITH(UPDLOCK,HOLDLOCK) " : "") + "WHERE PeriodId=@period AND SchoolId=@school", school);
        await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(r.GetInt64(0), Convert.ToHexString((byte[])r[1]), r.IsDBNull(2) ? null : r.GetInt64(2), r.IsDBNull(3) ? null : r.GetGuid(3), r.IsDBNull(4) ? null : r.GetBoolean(4)) : null;
    }
    private static async Task<ManifestRow?> Manifest(SqlConnection c, SqlTransaction t, VerificationResourceName school, long revision, CancellationToken token)
    {
        using var cmd = Command(c, t, "SELECT ExpectedReportCount,EstablishedAtUtc,SourceRevision FROM verification.SchoolApplicabilityRevision WHERE PeriodId=@period AND SchoolId=@school AND ApplicabilityRevision=@revision", school);
        cmd.Parameters.Add("@revision", SqlDbType.BigInt).Value = revision; await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(r.GetInt32(0), Utc(r.GetDateTime(1)), r.GetString(2)) : null;
    }
    private static async Task<SignatureEvidenceObservation?> Evidence(SqlConnection c, SqlTransaction t, VerificationResourceName school, Guid evidence, CancellationToken token)
    {
        using var cmd = Command(c, t, "SELECT ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period AND SchoolId=@school AND EvidenceId=@evidence", school);
        cmd.Parameters.Add("@evidence", SqlDbType.UniqueIdentifier).Value = evidence; await using var r = await cmd.ExecuteReaderAsync(token);
        return await r.ReadAsync(token) ? new(school.Name, evidence, r.GetInt64(0), r.IsDBNull(1) ? null : r.GetInt64(1), r.IsDBNull(2) ? null : r.GetString(2), Utc(r.GetDateTime(3)), r.GetString(4)) : null;
    }
    private static SqlCommand Command(SqlConnection c, SqlTransaction t, string sql, VerificationResourceName school)
    {
        var cmd = new SqlCommand(sql, c, t); cmd.Parameters.Add("@period", SqlDbType.VarChar, 63).Value = school.Period;
        cmd.Parameters.Add("@school", SqlDbType.VarChar, 63).Value = school.School!; return cmd;
    }
    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
