using System.Data;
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
                var reader = new SqlSchoolProgressSnapshotReader(connection, transaction);
                // Match existing response/Close order: First stage -> configs -> school -> checks/evidence.
                var stage = await reader.Stage(school.Period, cancellationToken);
                var configs = await reader.Configs(school.Period, cancellationToken);
                var captured = await reader.CaptureSchool(school, configs, cancellationToken);
                if (captured is null) return null;
                snapshot = reader.Snapshot(captured, stage, await reader.ObservationTime(cancellationToken));
                observation = captured.Observation; hasSubmitted = captured.Root.HasSubmitted; hasSubmissionEvidence = captured.HasSubmissionEvidence;
                await transaction.CommitAsync(cancellationToken);
            }
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        {
            // SqlClient may report a SQL exception while aborting a pending command.
            throw new OperationCanceledException(cancellationToken);
        }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        {
            // Translate only this SQL read boundary, not external signature verifier failures.
            // No automatic retry: callers must reauthorize and obtain a fresh complete snapshot.
            throw new VerificationPersistenceUnavailableException();
        }
        return await ConfirmSignature(snapshot, observation, hasSubmitted, hasSubmissionEvidence, cancellationToken);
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

}
