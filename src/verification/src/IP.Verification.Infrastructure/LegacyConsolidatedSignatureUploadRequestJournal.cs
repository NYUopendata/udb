using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

// Optional public requestId binding for signature uploads. The binding lives on the attempt row it owns,
// scoped to the verified principal, operation and school, and covers the entire ordered plan.
public sealed class LegacyConsolidatedSignatureUploadRequestJournal : ISignatureUploadRequestJournal
{
    private const string Operation = "PrepareSignatureUpload";
    private readonly JsonSerializerOptions json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
    private readonly LegacyConsolidatedSqlDatabase database;
    private readonly TimeSpan minimumRetention;

    public LegacyConsolidatedSignatureUploadRequestJournal(LegacyConsolidatedSqlDatabase database, TimeSpan minimumRetention)
    {
        if (minimumRetention <= TimeSpan.Zero || minimumRetention >= DateTimeOffset.MaxValue - DateTimeOffset.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(minimumRetention));
        this.database = database; this.minimumRetention = minimumRetention;
    }

    public async Task<SignatureUploadPrepareResult> PrepareRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default)
        => await Execute(actor, request, true, cancellationToken) ?? throw new InvalidOperationException("Missing preparation result.");

    public Task<SignatureUploadPrepareResult?> FindRequestAsync(VerificationActor actor, SignatureUploadRequestPlan request,
        CancellationToken cancellationToken = default) => Execute(actor, request, false, cancellationToken);

    private async Task<SignatureUploadPrepareResult?> Execute(VerificationActor actor, SignatureUploadRequestPlan request,
        bool create, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request); cancellationToken.ThrowIfCancellationRequested();
        if (request.RequestId is Guid id)
        {
            var text = id.ToString("D");
            if (text[14] != '4' || !"89ab".Contains(text[19])) throw new ArgumentException("requestId must be UUIDv4 when supplied.");
        }
        var plan = SignatureUploadPlanValidation.Copy(actor,
            new(Guid.NewGuid(), request.SchoolName, request.RequirementRevision, request.SummaryEtag, request.Files));
        var target = SignatureUploadPlanValidation.ValidateScope(actor, plan.SchoolName, plan.AttemptId);
        if (request.RequestId is null)
            return create ? await new LegacyConsolidatedSignatureUploadJournal(database).PrepareAsync(actor, plan, cancellationToken) : null;
        var binding = new LegacySignatureUploadManifestStore.RequestBinding(request.RequestId.Value,
            SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new[] {
                actor.Issuer, actor.Subject.ToString("D"), Operation, plan.SchoolName, request.RequestId.Value.ToString("D") })),
            Payload(plan.SchoolName, plan.RequirementRevision, plan.SummaryEtag, plan.Files), minimumRetention);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var store = new LegacySignatureUploadManifestStore(c, t);
            var school = store.Resolve(target);
            // Same school -> binding -> manifest order for every request; no file I/O inside this transaction.
            if (!await store.LockSchoolAsync(school, cancellationToken))
                return create ? new(SignatureUploadPrepareStatus.SchoolNotFound) : null;
            if (await store.FindBindingAsync(actor, school, binding, cancellationToken) is { } existing)
            {
                // The owned attempt must still carry exactly the plan the binding was created for.
                if (existing.Result.Attempt is { } owned && !CryptographicOperations.FixedTimeEquals(existing.StoredPayload,
                    Payload(owned.SchoolName, owned.RequirementRevision, owned.SummaryEtag, Files(owned))))
                    throw new InvalidOperationException("Signature request binding integrity failure.");
                return existing.Result;
            }
            if (!create) return null;
            var prepared = await store.PrepareAsync(actor, plan, school, binding, cancellationToken);
            if (prepared.Status != SignatureUploadPrepareStatus.Created || prepared.Attempt is null)
                throw new InvalidOperationException("Unable to reserve a new server-owned signature attempt.");
            await t.CommitAsync(cancellationToken);
            return prepared;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested) { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException e) when (e.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    private SignatureUploadFilePlan[] Files(PreparedSignatureUpload attempt)
    {
        var files = new SignatureUploadFilePlan[attempt.Files.Count];
        for (var i = 0; i < files.Length; i++) files[i] = attempt.Files[i].File;
        return files;
    }

    private byte[] Payload(string school, long revision, string summary, IReadOnlyList<SignatureUploadFilePlan> files)
        => SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new RequestPayload(school, revision, summary, files), json));

    // Property names and order are the stored request payload hash contract.
    private sealed record RequestPayload(string SchoolName, long RequirementRevision, string SummaryEtag,
        IReadOnlyList<SignatureUploadFilePlan> Files);
}
