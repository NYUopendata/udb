using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed partial class SqlSchoolProgressReadRepository
{
    public async Task<SchoolProgressListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> readableSchoolNames, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!VerificationResourceName.TryParse(parent, out var period) || period!.School is not null || readableSchoolNames is null)
            throw new ArgumentException("A canonical period and exact school read scope are required.");
        var scope = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in readableSchoolNames)
        {
            if (!VerificationResourceName.TryParse(name, out var school) || school!.School is null || school.Check is not null || school.Period != period.Period)
                throw new ArgumentException("Read scope must contain canonical schools in the requested period.");
            scope.Add(name);
        }
        var captured = new List<(SqlSchoolProgressSnapshotReader.RosterMember Member, SqlSchoolProgressSnapshotReader.SchoolCapture School)>();
        var snapshots = new List<SchoolProgressListEntry>(); DateTimeOffset observedAt; string rosterRevision;
        try
        {
            await using (var connection = await database.OpenAsync(cancellationToken))
            await using (var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken))
            {
                var reader = new SqlSchoolProgressSnapshotReader(connection, transaction);
                // Keep the shared stage/config lock order, then roster, then schools in ordinal order.
                // All school rows and the roster are captured before releasing any read locks.
                var stage = await reader.Stage(period.Period, cancellationToken);
                if (stage is null) return null;
                var configs = await reader.Configs(period.Period, cancellationToken);
                var roster = await reader.Roster(period.Period, cancellationToken);
                if (roster is null || roster.ExpectedCount < 0 || string.IsNullOrWhiteSpace(roster.SourceRevision)) return null;
                var members = await reader.RosterMembers(period.Period, roster.Revision, cancellationToken);
                // Validate the complete period roster before intersecting the trusted read scope.
                if (members.Count != roster.ExpectedCount || members.Any(x => string.IsNullOrWhiteSpace(x.StatisticalCode))) return null;
                foreach (var member in members)
                {
                    var name = parent + "/schoolVerifications/" + member.SchoolId;
                    if (!VerificationResourceName.TryParse(name, out var school) || school!.School is null || school.Check is not null) return null;
                    if (!scope.Contains(name)) continue;
                    var schoolFacts = await reader.CaptureSchool(school, configs, cancellationToken);
                    if (schoolFacts is null) return null;
                    captured.Add((member, schoolFacts));
                }
                observedAt = await reader.ObservationTime(cancellationToken);
                if (roster.EstablishedAt > observedAt) return null;
                // Include all members/codes: changes outside this actor's scope still change the roster version.
                // Progress and observation time do not change this identity.
                rosterRevision = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { parent, roster, members })));
                foreach (var item in captured)
                    snapshots.Add(new(item.School.SchoolName, item.Member.StatisticalCode, reader.Snapshot(item.School, stage, observedAt)));
                await transaction.CommitAsync(cancellationToken);
            }
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            throw new VerificationPersistenceUnavailableException();
        }
        // External assertions refer only to the captured school versions; never reread SQL here.
        // Deliberately outside SQL exception translation and outside the transaction/connection scope.
        for (var i = 0; i < snapshots.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entry = snapshots[i];
            snapshots[i] = entry with { Snapshot = await ConfirmSignature(entry.Snapshot, captured[i].School.Observation,
                captured[i].School.Root.HasSubmitted, captured[i].School.HasSubmissionEvidence, cancellationToken) };
        }
        cancellationToken.ThrowIfCancellationRequested();
        return new(parent, rosterRevision, snapshots.Count, observedAt, snapshots.ToArray());
    }

}
