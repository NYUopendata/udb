using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Infrastructure;

public sealed partial class SqlSignatureUploadJournal(IsolatedSqlDatabase database) : ISignatureUploadJournal
{
    private readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };

    public async Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan plan, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var request = SignatureUploadPlanValidation.Copy(actor, plan);
        var school = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            await using var t = (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            using (var setup = new SqlCommand("SET XACT_ABORT ON", c, t)) await setup.ExecuteNonQueryAsync(cancellationToken);
            var result = await new SqlSignatureUploadManifestStore(c, t).PrepareAsync(actor, request, school, cancellationToken);
            await t.CommitAsync(cancellationToken);
            return result;
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

    public async Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, string schoolName, Guid attemptId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var school = SignatureUploadPlanValidation.ValidateScope(actor, schoolName, attemptId);
        try
        {
            await using var c = await database.OpenAsync(cancellationToken);
            return await new SqlSignatureUploadManifestStore(c, null).FindAsync(actor, school, attemptId, cancellationToken);
        }
        catch (SqlException) when (cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException(cancellationToken); }
        catch (SqlException error) when (error.Errors.Cast<SqlError>().Any(x => x.Number is -2 or 1205 or 1222 || x.Class >= 20))
        { throw new VerificationPersistenceUnavailableException(); }
    }

}
